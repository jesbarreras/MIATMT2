Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class FrmAddPLOth
    Private Sub FrmAddPLOth_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtCustomerPartNo.Focus()

        loadPallet()
        loadUOM()
    End Sub

    Private Sub loadPallet()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldPLID As New GridViewTextBoxColumn("PL ID")
        fldPLID.FieldName = "fldPLID"
        fldPLID.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldPLID)

        Dim fldPalletNo As New GridViewTextBoxColumn("PALLET NO.")
        fldPalletNo.FieldName = "fldPalletNo"
        fldPalletNo.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldPalletNo)

        Dim fldYear As New GridViewTextBoxColumn("YEAR")
        fldYear.FieldName = "fldYear"
        fldYear.IsVisible = False
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(fldYear)

        Dim palletNoYear As New GridViewTextBoxColumn("PALLET NO. / YEAR")
        palletNoYear.FieldName = "palletNoYear"
        palletNoYear.TextAlignment = ContentAlignment.MiddleCenter
        palletNoYear.Width = 120
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(palletNoYear)

        Dim used As New GridViewCheckBoxColumn("USED")
        used.FieldName = "used"
        used.Width = 50
        mcbPalletNo.MultiColumnComboBoxElement.Columns.Add(used)

        Dim dtPallet As DataTable = Slipknot.dbSelectManual("SELECT 
                                                             fldId, 
                                                             fldPLID,
                                                             IF(LENGTH(fldPalletNo) < 3,    LPAD(fldPalletNo, 2, 0), fldPalletNo) AS fldPalletNo, 
                                                             fldYear, 
                                                             CONCAT(IF(LENGTH(fldPalletNo) < 3, LPAD(fldPalletNo, 2, 0), fldPalletNo), ' / ' , fldYear) AS palletNoYear,
                                                             IF((SELECT fldID FROM tblItemPL WHERE fldPalletNumber = tblPalletNoPerPL.fldPalletNo AND fldPalletNumberYear = tblPalletNoPerPL.fldYear AND fldHeaderID = '" & txtId.Text & "' LIMIT 1) IS NULL, 0, 1) AS used
                                                             FROM 
                                                             tblPalletNoPerPL 
                                                             WHERE 
                                                             fldPLID = '" & txtId.Text & "' 
                                                             ORDER BY 
                                                             fldYear, fldPalletNo ASC")

        mcbPalletNo.DataSource = dtPallet

        mcbPalletNo.ValueMember = "fldPalletNo"
        mcbPalletNo.DisplayMember = "palletNoYear"
        mcbPalletNo.MultiColumnComboBoxElement.DropDownWidth = 220

        mcbPalletNo.SelectedIndex = -1

    End Sub

    Private Sub chkEnablePalletNo_Click(sender As Object, e As EventArgs) Handles chkEnablePalletNo.Click

        If chkEnablePalletNo.Checked Then
            mcbPalletNo.Enabled = False
        Else
            mcbPalletNo.Enabled = True
        End If

    End Sub

    Private Sub loadUOM()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldUOM FROM tblUOM ORDER BY fldUOM")

        ddUOM.DataSource = dt

        ddUOM.DisplayMember = "fldUOM"
        ddUOM.ValueMember = "fldUOM"

    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        Dim PalletNo As String = Nothing
        Dim PalletNoYear As String = Nothing

        If chkEnablePalletNo.Checked Then
            PalletNo = Convert.ToString(mcbPalletNo.SelectedValue)
            PalletNoYear = Convert.ToString(mcbPalletNo.EditorControl.CurrentRow.Cells("fldYear").Value)
        End If

        If KillSwitch.addNCV(txtId.Text, txtDesc.Text, txtCustomerPartNo.Text, txtPartName.Text, txtNote.Text, PalletNo, PalletNoYear, seNetWeight.Value, seGrossWight.Value, seNoOfBox.Value, seQtyPerBox.Value, ddUOM.Text) Then

            If frmAddPL.bwLoadData.IsBusy = False Then
                frmAddPL.bwLoadData.RunWorkerAsync()
            End If

            txtCustomerPartNo.Clear()
            txtPartName.Clear()
            txtNote.Clear()
            seNetWeight.Value = 0
            seGrossWight.Value = 0
            seNoOfBox.Value = 0
            seQtyPerBox.Value = 0

            txtCustomerPartNo.Focus()

            RadMessageBox.Show("Record added successfully", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)

        End If

    End Sub
End Class
