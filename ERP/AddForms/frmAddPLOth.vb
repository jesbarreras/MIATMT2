Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class FrmAddPLOth

    Private polyItemWeight As Decimal
    Private boxWeight As Decimal
    Private airlineMeasurement As Decimal
    Private containerComputation As Decimal
    Private Sub FrmAddPLOth_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtCustomerPartNo.Focus()

        loadBoxType()
        loadPalletType()
        loadPallet()
        loadBoxSizePreset()
        loadPalletSizePreset()

        loadUOM()

        Dim settings As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblSettings")

        If settings IsNot Nothing Then
            polyItemWeight = Convert.ToDecimal(settings.Item("fldPolyItemWeight"))
            boxWeight = Convert.ToDecimal(settings.Item("fldBoxWeight"))
            airlineMeasurement = Convert.ToDecimal(settings.Item("fldAirlineMeasurement"))
            containerComputation = Convert.ToDecimal(settings.Item("fldContainerComputation"))
        End If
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

        If KillSwitch.addNCV(txtId.Text,
                             txtDesc.Text,
                             txtCustomerPartNo.Text,
                             txtPartName.Text,
                             txtNote.Text,
                             PalletNo,
                             PalletNoYear,
                             seNetWeight.Value,
                             seGrossWight.Value,
                             Convert.ToDouble(txtM3.Text),
                             Convert.ToDouble(txtL.Text),
                             Convert.ToDouble(txtW.Text),
                             Convert.ToDouble(txtH.Text),
                             seNoOfBox.Value,
                             seQtyPerBox.Value,
                             ddUOM.Text) Then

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

    Private Sub loadBoxType()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblContainer")

        ddBoxType.DataSource = dt
        ddBoxType.ValueMember = "fldID"
        ddBoxType.DisplayMember = "fldType"

        ddBoxType.SelectedIndex = -1

    End Sub

    Private Sub loadBoxSizePreset()

        Dim fldPresetName As New GridViewTextBoxColumn("NAME")
        fldPresetName.FieldName = "fldPresetName"
        fldPresetName.Width = 230
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldPresetName)

        Dim fldLength As New GridViewDecimalColumn("LENGTH (cm)")
        fldLength.FieldName = "fldLength"
        fldLength.Width = 90
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldLength)
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns("fldLength").FormatString = "{0:N2}"

        Dim fldWidth As New GridViewDecimalColumn("WIDTH (cm)")
        fldWidth.FieldName = "fldWidth"
        fldWidth.Width = 90
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldWidth)
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns("fldWidth").FormatString = "{0:N2}"

        Dim fldHeight As New GridViewDecimalColumn("HEIGHT (cm)")
        fldHeight.FieldName = "fldHeight"
        fldHeight.Width = 90
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Add(fldHeight)
        mcbBoxSizePreset.MultiColumnComboBoxElement.Columns("fldHeight").FormatString = "{0:N2}"

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblBoxSizePreset WHERE fldPresetType = 'Box'")

        mcbBoxSizePreset.DataSource = dt
        mcbBoxSizePreset.ValueMember = "fldId"
        mcbBoxSizePreset.DisplayMember = "fldPresetName"
        mcbBoxSizePreset.MultiColumnComboBoxElement.DropDownWidth = 560

        mcbBoxSizePreset.SelectedIndex = -1
    End Sub

    Private Sub loadPalletType()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblPallet")

        ddPalletType.DataSource = dt
        ddPalletType.ValueMember = "fldID"
        ddPalletType.DisplayMember = "fldType"

        ddPalletType.SelectedIndex = -1

    End Sub

    Private Sub loadPalletSizePreset()

        Dim fldPresetName As New GridViewTextBoxColumn("NAME")
        fldPresetName.FieldName = "fldPresetName"
        fldPresetName.Width = 230
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldPresetName)

        Dim fldLength As New GridViewDecimalColumn("LENGTH (cm)")
        fldLength.FieldName = "fldLength"
        fldLength.Width = 90
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldLength)
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns("fldLength").FormatString = "{0:N2}"

        Dim fldWidth As New GridViewDecimalColumn("WIDTH (cm)")
        fldWidth.FieldName = "fldWidth"
        fldWidth.Width = 90
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldWidth)
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns("fldWidth").FormatString = "{0:N2}"

        Dim fldHeight As New GridViewDecimalColumn("HEIGHT (cm)")
        fldHeight.FieldName = "fldHeight"
        fldHeight.Width = 90
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns.Add(fldHeight)
        mcbPalletSizePreset.MultiColumnComboBoxElement.Columns("fldHeight").FormatString = "{0:N2}"

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblBoxSizePreset WHERE fldPresetType = 'Pallet'")

        mcbPalletSizePreset.DataSource = dt
        mcbPalletSizePreset.ValueMember = "fldId"
        mcbPalletSizePreset.DisplayMember = "fldPresetName"
        mcbPalletSizePreset.MultiColumnComboBoxElement.DropDownWidth = 560

        mcbPalletSizePreset.SelectedIndex = -1

    End Sub

    Private Sub changeNetGrossWeight()

        If ddBoxType.Text = "Polytainer" Then

            seNetWeight.Value = polyItemWeight

            Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldWeight FROM tblContainer WHERE fldID = '" & Convert.ToString(ddPalletType.SelectedValue) & "'")

            If row IsNot Nothing Then
                seGrossWight.Value = polyItemWeight + Convert.ToDecimal(row.Item("fldWeight"))
            Else
                seGrossWight.Value = 0
            End If

        Else

            seNetWeight.Value = 0
            seGrossWight.Value = 0

        End If

        If ddBoxType.Text = "Polytainer" Then

            mcbBoxSizePreset.SelectedIndex = -1
            mcbBoxSizePreset.Enabled = False

        Else
            mcbBoxSizePreset.Enabled = True
            mcbBoxSizePreset.Select()

            mcbBoxSizePreset.MultiColumnComboBoxElement.Columns.Clear()

            loadBoxSizePreset()

        End If

    End Sub

    Private Sub ddBoxType_SelectedIndexChanged(sender As Object, e As UI.Data.PositionChangedEventArgs) Handles ddBoxType.SelectedIndexChanged

        changeNetGrossWeight()

    End Sub

    Function computeNetWeight(ByVal boxType As String) As Decimal

        If boxType = "Polytainer" Then
            computeNetWeight = polyItemWeight
        Else
            computeNetWeight = 0
        End If

        Return computeNetWeight

    End Function

    Private Sub mcbBoxSizePreset_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbBoxSizePreset.SelectedIndexChanged

        changeBoxPreset

    End Sub

    Private Sub changeBoxPreset()

        If ddBoxType.Text = "Carton" Then

            If mcbBoxSizePreset.SelectedIndex <> -1 Then

                Dim length As Decimal = Convert.ToDecimal(mcbBoxSizePreset.EditorControl.CurrentRow.Cells("fldLength").Value)
                Dim width As Decimal = Convert.ToDecimal(mcbBoxSizePreset.EditorControl.CurrentRow.Cells("fldWidth").Value)
                Dim Height As Decimal = Convert.ToDecimal(mcbBoxSizePreset.EditorControl.CurrentRow.Cells("fldHeight").Value)

                Dim grossWeight As Decimal = (length * width * Height) / airlineMeasurement
                Dim netWeight As Decimal = grossWeight - boxWeight

                seNetWeight.Value = netWeight
                seGrossWight.Value = grossWeight

            End If

        End If

    End Sub

    Private Sub mcbPalletSizePreset_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPalletSizePreset.SelectedIndexChanged

        changePalletPreset

    End Sub
    Private Sub changePalletPreset()

        If mcbPalletSizePreset.SelectedIndex <> -1 Then

            Dim length As Double = Convert.ToDouble(mcbPalletSizePreset.EditorControl.CurrentRow.Cells("fldLength").Value)
            Dim width As Double = Convert.ToDouble(mcbPalletSizePreset.EditorControl.CurrentRow.Cells("fldWidth").Value)
            Dim Height As Double = Convert.ToDouble(mcbPalletSizePreset.EditorControl.CurrentRow.Cells("fldHeight").Value)

            Dim m3 As Double = (length * width * Height) / containerComputation

            txtM3.Text = m3
            txtL.Text = length
            txtW.Text = width
            txtH.Text = Height

        End If

    End Sub

End Class
