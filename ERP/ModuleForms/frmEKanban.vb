Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class FrmEKanban
    Private Sub FrmEKanban_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadFrom()
        loadTo()
        loadItemMaster()

        readyGrid()

        txtRequestName.Focus()
    End Sub

    Private Sub readyGrid()

        Dim fldPartNo As New GridViewTextBoxColumn("Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 150
        gvRequest.Columns.Add(fldPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 300
        gvRequest.Columns.Add(fldPartName)

        Dim fldQty As New GridViewDecimalColumn("Quantity")
        fldQty.FieldName = "fldQty"
        fldQty.Width = 120
        gvRequest.Columns.Add(fldQty)
        gvRequest.Columns("fldQty").FormatString = "{0:N2}"

        Dim fldKanbanID As New GridViewTextBoxColumn("Kanban ID")
        fldKanbanID.FieldName = "fldKanbanID"
        fldKanbanID.Width = 300
        fldKanbanID.IsVisible = False
        gvRequest.Columns.Add(fldKanbanID)

        gvRequest.ReadOnly = True
        gvRequest.AllowColumnReorder = False
        gvRequest.AllowRowReorder = False
        gvRequest.AllowAddNewRow = False
        gvRequest.AllowDeleteRow = False
        gvRequest.ShowGroupPanel = False

    End Sub

    Private Sub loadFrom()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllWarehouseCode")

        Dim dt2 As New DataTable
        dt2.Columns.Add("fldId", GetType(Integer))
        dt2.Columns.Add("fldCode", GetType(String))
        dt2.Columns.Add("fldDescription", GetType(String))
        dt2.Columns.Add("fldDateAdded", GetType(DateTime))
        dt2.Columns.Add("fldAddedBy", GetType(String))

        dt2.Rows.Add(0, DBNull.Value, "", "2016-01-01 00:01:01", "")

        dt.Merge(dt2, False)

        dt.DefaultView.Sort = "fldId ASC"

        Dim fldDescription As New GridViewTextBoxColumn("DESCRIPTION")
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 250
        mcbFrom.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldCode"
        fldCode.IsVisible = False
        fldCode.Width = 100
        mcbFrom.MultiColumnComboBoxElement.Columns.Add(fldCode)

        mcbFrom.DataSource = dt
        mcbFrom.ValueMember = "fldCode"
        mcbFrom.DisplayMember = "fldDescription"
        mcbFrom.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbFrom.AutoFilter = True
        mcbFrom.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim desc As New FilterDescriptor()
        desc.PropertyName = "fldDescription"
        desc.Operator = FilterOperator.Contains
        mcbFrom.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)

    End Sub

    Private Sub loadTo()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllWarehouseCode")

        Dim dt2 As New DataTable
        dt2.Columns.Add("fldId", GetType(Integer))
        dt2.Columns.Add("fldCode", GetType(String))
        dt2.Columns.Add("fldDescription", GetType(String))
        dt2.Columns.Add("fldDateAdded", GetType(DateTime))
        dt2.Columns.Add("fldAddedBy", GetType(String))

        dt2.Rows.Add(0, DBNull.Value, "", "2016-01-01 00:01:01", "")

        dt.Merge(dt2, False)

        dt.DefaultView.Sort = "fldId ASC"

        Dim fldDescription As New GridViewTextBoxColumn("DESCRIPTION")
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 250
        mcbTo.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldCode"
        fldCode.IsVisible = False
        fldCode.Width = 100
        mcbTo.MultiColumnComboBoxElement.Columns.Add(fldCode)

        mcbTo.DataSource = dt
        mcbTo.ValueMember = "fldCode"
        mcbTo.DisplayMember = "fldDescription"
        mcbTo.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbTo.AutoFilter = True
        mcbTo.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim desc As New FilterDescriptor()
        desc.PropertyName = "fldDescription"
        desc.Operator = FilterOperator.Contains
        mcbTo.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)

    End Sub

    Private Sub rbBarcode_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbBarcode.ToggleStateChanged

        If rbBarcode.IsChecked Then
            txtBarcode.Enabled = True

            lblPartNo.Enabled = False
            lblQty.Enabled = False
            mcbItemCode.Enabled = False
            seQty.Enabled = False
            btnAddToList.Enabled = False

            txtBarcode.Focus()

        Else
            txtBarcode.Enabled = False

            lblPartNo.Enabled = True
            lblQty.Enabled = True
            mcbItemCode.Enabled = True
            seQty.Enabled = True
            btnAddToList.Enabled = True

            mcbItemCode.Select()
        End If

    End Sub

    Private Sub loadItemMaster()

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldCompanyPartNo As New GridViewTextBoxColumn("Part No.")
        fldCompanyPartNo.FieldName = "fldItemCode"
        fldCompanyPartNo.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldCategory As New GridViewTextBoxColumn("Category")
        fldCategory.FieldName = "fldCategory"
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCategory)

        mcbItemCode.DataSource = dtProduct
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

    End Sub

    Private partNo As String
    Private partName As String
    Private qty As String
    Private kanbanID As String

    Private Sub txtBarcode_KeyDown(sender As Object, e As KeyEventArgs) Handles txtBarcode.KeyDown

        If e.KeyCode = Keys.Enter Then

            If txtBarcode.Text.Substring(0, 4) <> "WKBN" Then

                RadMessageBox.Show("Invalid kanban was scanned", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

                Exit Sub
            End If

            partNo = txtBarcode.Text.Substring(4, 20).TrimStart.TrimEnd
            qty = txtBarcode.Text.Substring(24, 10).TrimStart.TrimEnd
            kanbanID = txtBarcode.Text.Substring(34, 20).TrimStart.TrimEnd

            If checkExistingKanban(kanbanID) Then
                RadMessageBox.Show("This kanban is already in the list", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

                txtBarcode.Clear()

                Exit Sub
            End If

            addtoList()

        End If

    End Sub

    Private Sub addtoList()

        Dim check As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblItemMasterData WHERE fldItemCode = '" & partNo & "' LIMIT 1")

        If check Is Nothing Then
            RadMessageBox.Show("Item code " & partNo & " not found in item master data", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        Else
            partName = Convert.ToString(check.Item("fldPartName"))
        End If

        gvRequest.Rows.Add(partNo, partName, qty, kanbanID)

        txtBarcode.Clear()
        txtBarcode.Focus()

    End Sub

    Private Sub gvRequest_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvRequest.RowsChanged
        leCountRecRequest.Text = gvRequest.ChildRows.Count.ToString
    End Sub

    Private Function checkExistingKanban(ByVal kanbanID As String) As Boolean

        For Each row As GridViewRowInfo In gvRequest.Rows

            If Convert.ToString(row.Cells("fldKanbanId").Value) = kanbanID Then

                Return True

                Exit Function

            End If

        Next

        Return False

    End Function

    Private Sub btnAddToList_Click(sender As Object, e As EventArgs) Handles btnAddToList.Click

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select part no. propoerly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()

            Exit Sub
        End If

        If seQty.Value < 1 Then
            RadMessageBox.Show("Invalid Quantity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            seQty.Focus()

            Exit Sub
        End If

        partNo = Convert.ToString(mcbItemCode.SelectedValue)
        qty = seQty.Value
        kanbanID = String.Empty

        addtoList()

    End Sub

    Private Sub btnSubmitRequest_Click(sender As Object, e As EventArgs) Handles btnSubmitRequest.Click



    End Sub
End Class
