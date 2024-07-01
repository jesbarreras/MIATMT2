Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class frmAddPO

    Private Sub FrmEditPO_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpIssuedDate.Format = DateTimePickerFormat.Custom
        dtpIssuedDate.CustomFormat = "MMM dd, yyyy"
        dtpIssuedDate.Value = Today

        dtpETA.Format = DateTimePickerFormat.Custom
        dtpETA.CustomFormat = "MMM dd, yyyy"
        dtpETA.Value = Today

        loadCustomer()
        loadCurrency()
        loadCheckingCurrency()

        readyGrid()

    End Sub

    Private Sub loadCustomer()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer")

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.IsVisible = False
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.IsVisible = False
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.IsVisible = False
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldLocation)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.IsVisible = False
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.IsVisible = False
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("FAX No.")
        fldFaxNo.IsVisible = False
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.IsVisible = False
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldBusinessType)

        Dim fldContactPerson As New GridViewTextBoxColumn("Contact Person")
        fldContactPerson.IsVisible = False
        fldContactPerson.FieldName = "fldContactPerson"
        fldContactPerson.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldContactPerson)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        mcbCustomer.DataSource = dt
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldCustomerName"
        filterName.Operator = FilterOperator.Contains
        mcbCustomer.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub readyGrid()

        Dim fldStatColumn As New GridViewTextBoxColumn("Status")
        fldStatColumn.FieldName = "Status"
        fldStatColumn.Width = 60
        fldStatColumn.TextAlignment = ContentAlignment.MiddleCenter
        fldStatColumn.ReadOnly = True
        fldStatColumn.IsPinned = True
        fldStatColumn.PinPosition = PinnedColumnPosition.Left
        gvData.Columns.Add(fldStatColumn)

        Dim fldItemNo As New GridViewDecimalColumn("Item No.")
        fldItemNo.FieldName = "fldItemNo"
        fldItemNo.Width = 100
        gvData.Columns.Add(fldItemNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 170
        gvData.Columns.Add(fldCustomerPartNo)

        Dim fldUnitPrice1 As New GridViewDecimalColumn("Unit Price (User to FAS)")
        fldUnitPrice1.FieldName = "fldUnitPrice1"
        fldUnitPrice1.Width = 200
        gvData.Columns.Add(fldUnitPrice1)

        Dim fldUnitPrice2 As New GridViewDecimalColumn("Unit Price (FAS to FEAP)")
        fldUnitPrice2.FieldName = "fldUnitPrice2"
        fldUnitPrice2.Width = 200
        gvData.Columns.Add(fldUnitPrice2)

        Dim fldStdLot As New GridViewDecimalColumn("Std Lot")
        fldStdLot.FieldName = "fldStdLot"
        fldStdLot.Width = 110
        gvData.Columns.Add(fldStdLot)

        Dim fldQty As New GridViewDecimalColumn("Quantity")
        fldQty.FieldName = "fldQty"
        fldQty.Width = 100
        gvData.Columns.Add(fldQty)

        Dim fldRemarks As New GridViewDecimalColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 200
        gvData.Columns.Add(fldRemarks)

        Dim fldWarningColumn As New GridViewTextBoxColumn("Warning")
        fldWarningColumn.FieldName = "fldWarning"
        fldWarningColumn.Width = 300
        fldWarningColumn.ReadOnly = True
        gvData.Columns.Add(fldWarningColumn)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbPaste.Click

        Try

            gvData.DataSource = Nothing

            Dim table As DataTable = Slipknot.getClipboard

            Dim joinResult As IEnumerable = (From T0 In table.AsEnumerable()
                                             Select New With
                                             {
                                               .fldItemNo = T0.Item(0),
                                               .fldCustomerPartNo = T0.Item(1),
                                               .fldUnitPrice1 = T0.Item(2),
                                               .fldUnitPrice2 = T0.Item(3),
                                               .fldStdLot = T0.Item(4),
                                               .fldQty = T0.Item(5),
                                               .fldRemarks = T0.Item(6),
                                               .fldWarning = validateItem(.fldCustomerPartNo),
                                               .Status = If(.fldWarning = String.Empty, String.Empty, "NG")
                                             }).ToList

            gvData.DataSource = joinResult

        Catch ex As Exception
            RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvData.CellFormatting

        If (e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "OK") Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.LimeGreen
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        ElseIf e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "NG" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Red
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        Else
            e.CellElement.DrawFill = False
            e.CellElement.BackColor = DefaultBackColor

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString

        countGridError()
    End Sub

    Private Function validateItem(ByVal customerPartNo As String) As String

        validateItem = Nothing

        Dim row As DataRow = Nothing

        row = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterPerCustomer WHERE fldCustomerPartNo = '" & customerPartNo & "'")

        If row Is Nothing Then

            validateItem = "Customer Part No. not found in Masterlist"


            Return validateItem
            Exit Function

        End If

        Return validateItem
    End Function

    Private Sub cbbUpload_Click(sender As Object, e As EventArgs) Handles cbbUpload.Click

        If bwSave.IsBusy = False Then

            If RadMessageBox.Show("Are you sure want to upload the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                If KillSwitch.addPOHeader(txtPONo.Text, mcbCustomer.SelectedValue, dtpIssuedDate.Value, txtDestination.Text, dtpETA.Value, txtVendor.Text, txtTradeTerms.Text, txtPaymentTerms.Text, ddCurrency.Text, txtNote.Text, txtCompName1.Text, mcbPIC1.SelectedValue, txtDept1.Text, txtAddress1.Text, txtTelNo1.Text, txtFaxNo1.Text, txtCompName2.Text, mcbPIC2.SelectedValue, txtDept2.Text, txtAddress2.Text, txtTelNo2.Text, txtFaxNo2.Text, ddCurrencyChecking.Text) Then

                    bwSave.RunWorkerAsync()

                End If

            End If

        End If

    End Sub

    Private Sub countGridError()

        Dim errorCount As Integer = 0

        For Each row As GridViewRowInfo In gvData.Rows

            If row.Cells("Status").Value <> String.Empty Then
                errorCount = errorCount + 1
            End If

        Next

        If errorCount < 1 And gvData.Rows.Count > 0 Then
            cbbUpload.Enabled = True
        Else
            cbbUpload.Enabled = False
        End If

    End Sub

    Private Sub cbbDeleteRow_Click(sender As Object, e As EventArgs) Handles cbbDeleteRow.Click

        If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
            Me.gvData.SelectedRows.CopyTo(rows, 0)

            For i As Integer = 0 To rows.Length - 1
                Me.gvData.Rows.Remove(rows(i))
            Next

            countGridError()
        End If


    End Sub

    Private lineNo As Integer
    Private lineStat As String
    Private Sub bwSave_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSave.DoWork

        aedType = 1

        Dim fldItemNo As Integer
        Dim fldCustomerPartNo As String
        Dim fldUnitPrice1 As Decimal
        Dim fldUnitPrice2 As Decimal
        Dim fldStdLot As Decimal
        Dim fldQty As Decimal
        Dim fldRemarks As String

        For counter As Integer = 0 To gvData.Rows.Count - 1

            fldItemNo = Convert.ToInt32(gvData.Rows(counter).Cells("fldItemNo").Value)
            fldCustomerPartNo = Convert.ToString(gvData.Rows(counter).Cells("fldCustomerPartNo").Value)
            fldUnitPrice1 = Convert.ToDecimal(gvData.Rows(counter).Cells("fldUnitPrice1").Value)
            fldUnitPrice2 = Convert.ToDecimal(gvData.Rows(counter).Cells("fldUnitPrice2").Value)
            fldStdLot = Convert.ToDecimal(gvData.Rows(counter).Cells("fldStdLot").Value)
            fldQty = Convert.ToDecimal(gvData.Rows(counter).Cells("fldStdLot").Value)
            fldRemarks = Convert.ToString(gvData.Rows(counter).Cells("fldRemarks").Value)

            If KillSwitch.addPOItem(txtPONo.Text, fldItemNo, fldCustomerPartNo, fldUnitPrice1, fldUnitPrice2, fldStdLot, fldQty, fldRemarks) Then
                lineStat = "OK"
            Else
                lineStat = "NG"

            End If

            Dim percent As Double = counter / gvData.Rows.Count * 100
            lineNo = counter
            RadProgressBarElement1.Text = "Saving..."
            bwSave.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(50)

        Next

    End Sub

    Private Sub bwSave_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwSave.ProgressChanged
        gvData.CurrentRow = gvData.Rows(lineNo)
        gvData.CurrentRow.Cells("Status").Value = lineStat
        gvData.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage

    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"

        countGridError()
    End Sub

    Private Sub loadCurrency()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCurrency")

        ddCurrency.DataSource = dt

        ddCurrency.DisplayMember = "fldCurrency"
        ddCurrency.ValueMember = "fldCurrency"

    End Sub

    Private Sub loadCheckingCurrency()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCurrency")

        ddCurrencyChecking.DataSource = dt

        ddCurrencyChecking.DisplayMember = "fldCurrency"
        ddCurrencyChecking.ValueMember = "fldCurrency"

    End Sub

    Private Sub mcbCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbCustomer.SelectedIndexChanged

        If mcbCustomer.SelectedIndex <> -1 Then

            Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblCustomer WHERE fldCustomerCode = '" & mcbCustomer.SelectedValue & "'")

            If row IsNot Nothing Then

                txtDestination.Text = Convert.ToString(row.Item("fldDestination"))
                txtCompName1.Text = Convert.ToString(row.Item("fldDescription"))
                txtAddress1.Text = Convert.ToString(row.Item("fldAddress"))
                txtTelNo1.Text = Convert.ToString(row.Item("fldTelNo"))
                txtFaxNo1.Text = Convert.ToString(row.Item("fldFaxNo"))


            Else

                txtDestination.Clear()
                txtCompName1.Clear()
                txtAddress1.Clear()
                txtTelNo1.Clear()
                txtFaxNo1.Clear()

            End If

        Else

            txtDestination.Clear()
            txtCompName1.Clear()
            txtAddress1.Clear()
            txtTelNo1.Clear()
            txtFaxNo1.Clear()

        End If

    End Sub
End Class
