Imports System.ComponentModel
Imports System.Runtime.InteropServices.WindowsRuntime
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
'Imports Telerik.Windows.Documents.Spreadsheet.Expressions.Functions

Public Class frmImportItemCost
    Private Sub frmImportItemCost_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()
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

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 150
        gvData.Columns.Add(fldItemCode)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "fldCustomer"
        customer.Width = 120
        gvData.Columns.Add(customer)

        Dim customerCode As New GridViewTextBoxColumn("Customer Code")
        customerCode.FieldName = "fldCustomerCode"
        customerCode.Width = 120
        customerCode.IsVisible = False
        gvData.Columns.Add(customerCode)

        Dim fldDateEffect As New GridViewDateTimeColumn("Effectivity Date")
        fldDateEffect.FieldName = "fldDateEffect"
        fldDateEffect.Width = 150
        fldDateEffect.Format = DateTimePickerFormat.Custom
        fldDateEffect.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldDateEffect)
        gvData.Columns("fldDateEffect").FormatString = "{0:MMM dd, yyyy}"

        Dim fldPackCost As New GridViewDecimalColumn("Packing Cost")
        fldPackCost.FieldName = "fldPackCost"
        fldPackCost.Width = 150
        gvData.Columns.Add(fldPackCost)
        gvData.Columns("fldPackCost").FormatString = "{0:N2}"

        Dim fldShipCost As New GridViewDecimalColumn("Shipping Cost")
        fldShipCost.FieldName = "fldShipCost"
        fldShipCost.Width = 150
        gvData.Columns.Add(fldShipCost)
        gvData.Columns("fldShipCost").FormatString = "{0:N2}"

        Dim fldDepCost As New GridViewDecimalColumn("Depreciation Cost")
        fldDepCost.FieldName = "fldDepCost"
        fldDepCost.Width = 150
        gvData.Columns.Add(fldDepCost)
        gvData.Columns("fldDepCost").FormatString = "{0:N2}"

        Dim fldWarningColumn As New GridViewTextBoxColumn("Warning")
        fldWarningColumn.FieldName = "fldWarning"
        fldWarningColumn.Width = 120
        fldWarningColumn.ReadOnly = True
        gvData.Columns.Add(fldWarningColumn)

        Dim fldItemCodeOk As New GridViewCheckBoxColumn("Item Code Ok")
        fldItemCodeOk.FieldName = "fldItemCodeOk"
        fldItemCodeOk.Width = 100
        fldItemCodeOk.IsVisible = False
        gvData.Columns.Add(fldItemCodeOk)

        Dim fldCustomerOk As New GridViewCheckBoxColumn("Customer Ok")
        fldCustomerOk.FieldName = "fldCustomerOk"
        fldCustomerOk.Width = 100
        fldCustomerOk.IsVisible = False
        gvData.Columns.Add(fldCustomerOk)

        Dim fldPackCostOk As New GridViewCheckBoxColumn("Packing Cost Ok")
        fldPackCostOk.FieldName = "fldPackCostOk"
        fldPackCostOk.Width = 100
        fldPackCostOk.IsVisible = False
        gvData.Columns.Add(fldPackCostOk)

        Dim fldShipCostOk As New GridViewCheckBoxColumn("Shipping Cost Ok")
        fldShipCostOk.FieldName = "fldShipCostOk"
        fldShipCostOk.Width = 100
        fldShipCostOk.IsVisible = False
        gvData.Columns.Add(fldShipCostOk)

        Dim fldDepCostOk As New GridViewCheckBoxColumn("Depreciation Cost Ok")
        fldDepCostOk.FieldName = "fldDepCostOk"
        fldDepCostOk.Width = 100
        fldDepCostOk.IsVisible = False
        gvData.Columns.Add(fldDepCostOk)

        gvData.ReadOnly = True
        gvData.EnableSorting = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.AllowAddNewRow = False
        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = False
        gvData.EnableGrouping = False
        gvData.ShowGroupPanel = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.ShowRowHeaderColumn = False
        gvData.AllowAutoSizeColumns = True
        gvData.MultiSelect = True
        gvData.AllowDeleteRow = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbPaste.Click

        Try

            gvData.DataSource = Nothing

            Dim table As DataTable = Slipknot.getClipboard

            Dim joinResult As IEnumerable = (From T0 In table.AsEnumerable()
                                             Select New With
                                             {
                                               .fldItemCode = T0.Item(0),
                                               .fldCustomer = T0.Item(1),
                                               .fldDateEffect = Convert.ToDateTime(T0.Item(2)),
                                               .fldPackCost = Convert.ToDecimal(T0.Item(3)),
                                               .fldShipCost = Convert.ToDecimal(T0.Item(4)),
                                               .fldDepCost = Convert.ToDecimal(T0.Item(5)),
                                               .fldCustomerCode = getCustomerCode(.fldCustomer),
                                               .fldItemCodeOk = checkItemCode(.fldItemCode),
                                               .fldCustomerOk = checkCustomer(.fldCustomer),
                                               .fldPackCostOk = checkCost(.fldPackCost),
                                               .fldShipCostOk = checkCost(.fldShipCost),
                                               .fldDepCostOk = checkCost(.fldDepCost),
                                               .Status = checkNG(.fldItemCodeOk, .fldCustomerOk, .fldPackCostOk, .fldShipCostOk, .fldDepCostOk)
                                             }).ToList

            gvData.DataSource = joinResult

            countError()

        Catch ex As Exception
            RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

    End Sub

    Function checkItemCode(ByVal itemCode As String) As Boolean

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblItemMasterData WHERE fldItemCode = '" & itemCode & "' ")

        If row IsNot Nothing Then
            Return True

            Exit Function
        End If

        Return False
    End Function

    Function checkCustomer(ByVal customer As String) As Boolean
        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblCustomer WHERE fldCustomerName = '" & customer & "' ")

        If row IsNot Nothing Then
            Return True

            Exit Function
        End If

        Return False
    End Function

    Function checkCost(ByVal amount As String) As Boolean

        If IsNumeric(amount) Then
            Return True

            Exit Function
        End If

        Return False
    End Function

    Function checkNG(ByVal itemCodeOk As Boolean, ByVal customerOk As Boolean, ByVal packCostOk As Boolean, ByVal shipCostOk As Boolean, ByVal depCostOk As Boolean) As String

        If itemCodeOk = False Or customerOk = False Or packCostOk = False Or shipCostOk = False Or depCostOk = False Then
            Return "NG"

            Exit Function
        End If

        Return String.Empty

    End Function

    Function getCustomerCode(ByVal customerName As String) As String
        getCustomerCode = String.Empty

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldCustomerCode FROM tblCustomer WHERE fldCustomerName = '" & customerName & "' ")

        If row IsNot Nothing Then
            getCustomerCode = Convert.ToString(row.Item("fldCustomerCode"))
        End If

        Return getCustomerCode
    End Function

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbDeleteSelected_Click(sender As Object, e As EventArgs) Handles cbbDeleteSelected.Click
        If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
            Me.gvData.SelectedRows.CopyTo(rows, 0)

            For i As Integer = 0 To rows.Length - 1
                Me.gvData.Rows.Remove(rows(i))
            Next

            countError()
        End If
    End Sub

    Private Sub cbbClearList_Click(sender As Object, e As EventArgs) Handles cbbClearList.Click
        If RadMessageBox.Show("Are you sure you want to clear the list?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            gvData.DataSource = Nothing

            countError()
        End If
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
            e.CellElement.BackColor = Color.White

            If Convert.ToBoolean(e.CellElement.RowInfo.Cells("fldItemCodeOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Item code not found in list"
            ElseIf Convert.ToBoolean(e.CellElement.RowInfo.Cells("fldCustomerOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Invalid Customer"
            ElseIf Convert.ToBoolean(e.CellElement.RowInfo.Cells("fldPackCostOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Invalid Packing Cost"
            ElseIf Convert.ToBoolean(e.CellElement.RowInfo.Cells("fldShipCostOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Invalid Shipping Cost"
            ElseIf Convert.ToBoolean(e.CellElement.RowInfo.Cells("fldDepCostOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Invalid Depreciation Cost"
            Else
                If Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "OK" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = String.Empty Then
                    e.CellElement.RowInfo.Cells("fldWarning").Value = String.Empty
                End If
            End If

        End If

    End Sub

    Private lineNo As Integer
    Private lineStat As String
    Private Sub bwSave_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSave.DoWork
        aedType = 1

        Dim itemCode As String
        Dim customerCode As String
        Dim dateEffect As Date
        Dim packCost As Decimal
        Dim shipCost As Decimal
        Dim depCost As Decimal

        For counter As Integer = 0 To gvData.Rows.Count

            errorMessage = Nothing

            If Convert.ToString(gvData.Rows(counter).Cells("Status").Value) <> "NG" Then

                itemCode = Convert.ToString(gvData.Rows(counter).Cells("fldItemCode").Value)
                customerCode = Convert.ToString(gvData.Rows(counter).Cells("fldCustomerCode").Value)
                dateEffect = Convert.ToDateTime(gvData.Rows(counter).Cells("fldDateEffect").Value)
                packCost = Convert.ToDecimal(gvData.Rows(counter).Cells("fldPackCost").Value)
                shipCost = Convert.ToDecimal(gvData.Rows(counter).Cells("fldShipCost").Value)
                depCost = Convert.ToDecimal(gvData.Rows(counter).Cells("fldDepCost").Value)

                If KillSwitch.addItemCost(itemCode, customerCode, dateEffect, packCost, shipCost, depCost) Then
                    lineStat = "OK"
                Else
                    lineStat = "NG"
                End If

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
        gvData.CurrentRow.Cells(0).Value = lineStat
        gvData.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"

        countError()
    End Sub

    Private Sub countError()

        lblError.Text = String.Empty

        Dim err As Integer = 0

        For Each row As GridViewRowInfo In gvData.Rows
            If Convert.ToString(row.Cells("Status").Value) = "NG" Then
                err = err + 1
            End If
        Next

        If err > 0 Then
            lblError.Text = "There are " & err & " error(s) in grid, fixing is recommended before you proceed"
        End If

    End Sub

    Private Sub cbbStartImport_Click(sender As Object, e As EventArgs) Handles cbbStartImport.Click
        If bwSave.IsBusy = False Then
            If RadMessageBox.Show("Are you sure want to upload the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                bwSave.RunWorkerAsync()
            End If
        End If
    End Sub
End Class
