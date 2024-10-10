Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmAssignPalletNo

    Private checkInv As DataRow
    Private Sub FrmAssignPalletNo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        checkInv = Slipknot.rowSelectManual("SELECT fldId FROM tblHeaderPL WHERE fldId = '" & txtId.Text & "' AND fldClosed = 1 ")

        If checkInv IsNot Nothing Then
            btnAdd.Enabled = False
        End If

        dtpYear.Format = DateTimePickerFormat.Custom
        dtpYear.CustomFormat = "yyyy"
        dtpYear.Value = Today

        loadRecord()

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldPLID As New GridViewDecimalColumn("PL ID")
        fldPLID.FieldName = "fldPLID"
        fldPLID.IsVisible = False
        gvData.Columns.Add(fldPLID)

        Dim fldPalletNo As New GridViewDecimalColumn("PALLET NO.")
        fldPalletNo.FieldName = "fldPalletNo"
        fldPalletNo.Width = 100
        fldPalletNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldPalletNo)

        Dim fldYear As New GridViewTextBoxColumn("YEAR")
        fldYear.FieldName = "fldYear"
        fldYear.TextAlignment = ContentAlignment.MiddleCenter
        fldYear.Width = 100
        gvData.Columns.Add(fldYear)

        Dim used As New GridViewCheckBoxColumn("USED")
        used.FieldName = "used"
        used.Width = 50
        gvData.Columns.Add(used)

        If checkInv Is Nothing Then
            Dim fldDelete As New GridViewCommandColumn("")
            fldDelete.HeaderText = ""
            fldDelete.FieldName = "fldDelete"
            fldDelete.Width = 80
            fldDelete.UseDefaultText = True
            fldDelete.DefaultText = "Delete"
            fldDelete.TextAlignment = ContentAlignment.MiddleCenter
            gvData.Columns.Add(fldDelete)

            AddHandler gvData.CommandCellClick, AddressOf deleteRow
        End If

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.ShowGroupPanel = False
        gvData.ShowFilteringRow = False

    End Sub

    Private Sub loadRecord()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldName FROM tblHeaderPL WHERE fldId = '" & txtId.Text & "' ")

        If row IsNot Nothing Then

            txtPackingList.Text = Convert.ToString(row.Item("fldName"))

        End If

    End Sub

    Private myData As DataTable
    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        Slipknot.addParameter("parPLId", txtId.Text)
        myData = Slipknot.dbSelect("SP_SelectPalletNoPerPLByPLID")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmAssignPalletNo_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        If sePalletNoFrom.Value = 0 Then
            RadMessageBox.Show("Pallet No. From cannot be equal to zero", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If sePalletNoTo.Value = 0 Then
            RadMessageBox.Show("Pallet No. To cannot be equal to zero", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If RadMessageBox.Show("Please confirm your action, click yes to proceed", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            For i As Integer = sePalletNoFrom.Value To sePalletNoTo.Value

                'operationType = 0

                Slipknot.addParameter("parPLID", txtId.Text)
                Slipknot.addParameter("parPalletNo", i)
                Slipknot.addParameter("parYear", dtpYear.Value.ToString("yyyy"))

                Slipknot.dbAED("SP_InsertPalletPerPL")

            Next

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub deleteRow(ByVal sender As Object, ByVal e As EventArgs)

        If RadMessageBox.Show("Are you sure you want to delete this record?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            Slipknot.addParameter("parId", gvData.CurrentRow.Cells("fldId").Value)

            If Slipknot.dbAED("SP_DeletePalletNoPerPL") Then
                If bwLoadData.IsBusy = False Then
                    bwLoadData.RunWorkerAsync()
                End If
            End If

        End If

    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvData.CellFormatting

        If Convert.ToBoolean(e.CellElement.RowInfo.Cells("used").Value) Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = GradientStyles.Solid
            e.CellElement.BackColor = Color.Yellow
            e.CellElement.ForeColor = Color.Black
        Else
            e.CellElement.DrawFill = False
            e.CellElement.ForeColor = Color.White
        End If

    End Sub

End Class
