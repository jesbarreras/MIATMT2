Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmEditProductionOutput

    Private Sub FrmEditProductionOutput_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        loadFrom()
        loadLine()
        loadShift()
        loadItemCode()
        loadOutputCategory()
    End Sub

    Private Sub loadRecord()

        Slipknot.addParameter("parId", txtId.Text)

        Dim data As DataTable = Slipknot.dbSelect("SP_SelectProductionOutputById")

        If data.Rows.Count > 0 Then

            mcbWarehouse.SelectedValue = Convert.ToString(data.Rows(0).Item("fldLocation"))
            mcbLine.SelectedValue = Convert.ToString(data.Rows(0).Item("fldLineNo"))
            mcbShift.SelectedValue = Convert.ToString(data.Rows(0).Item("fldShift"))
            mcbItemCode.SelectedValue = Convert.ToString(data.Rows(0).Item("fldPartNo"))
            mcbOutputCategory.SelectedValue = Convert.ToString(data.Rows(0).Item("fldOutputCategory"))
            seOutputQty.Value = Convert.ToDecimal(data.Rows(0).Item("fldQty"))
            txtRemarks.Text = Convert.ToString(data.Rows(0).Item("fldUpdateRemarks"))

        End If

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
        mcbWarehouse.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldCode"
        fldCode.IsVisible = False
        fldCode.Width = 100
        mcbWarehouse.MultiColumnComboBoxElement.Columns.Add(fldCode)

        mcbWarehouse.DataSource = dt
        mcbWarehouse.ValueMember = "fldCode"
        mcbWarehouse.DisplayMember = "fldDescription"
        mcbWarehouse.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbWarehouse.AutoFilter = True
        mcbWarehouse.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim desc As New FilterDescriptor()
        desc.PropertyName = "fldDescription"
        desc.Operator = FilterOperator.Contains
        mcbWarehouse.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)

    End Sub

    Private Sub loadLine()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllLines")

        Dim dt2 As New DataTable
        dt2.Columns.Add("fldId", GetType(Integer))
        dt2.Columns.Add("fldCode", GetType(String))
        dt2.Columns.Add("fldLineName", GetType(String))
        dt2.Columns.Add("fldDateAdded", GetType(DateTime))
        dt2.Columns.Add("fldAddedBy", GetType(String))

        dt2.Rows.Add(0, DBNull.Value, "", "2016-01-01 00:01:01", "")

        dt.Merge(dt2, False)

        dt.DefaultView.Sort = "fldId ASC"

        Dim fldLineName As New GridViewTextBoxColumn("LINE NAME")
        fldLineName.FieldName = "fldLineName"
        fldLineName.Width = 150
        mcbLine.MultiColumnComboBoxElement.Columns.Add(fldLineName)

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldCode"
        fldCode.Width = 100
        mcbLine.MultiColumnComboBoxElement.Columns.Add(fldCode)

        mcbLine.DataSource = dt
        mcbLine.ValueMember = "fldCode"
        mcbLine.DisplayMember = "fldLineName"
        mcbLine.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbLine.AutoFilter = True
        mcbLine.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim name As New FilterDescriptor()
        name.PropertyName = "fldLineName"
        name.Operator = FilterOperator.Contains
        mcbLine.EditorControl.MasterTemplate.FilterDescriptors.Add(name)

    End Sub

    Private Sub loadShift()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllShifts")

        Dim dt2 As New DataTable
        dt2.Columns.Add("fldId", GetType(Integer))
        dt2.Columns.Add("fldCode", GetType(String))
        dt2.Columns.Add("fldShiftName", GetType(String))
        dt2.Columns.Add("fldDateAdded", GetType(DateTime))
        dt2.Columns.Add("fldAddedBy", GetType(String))

        dt2.Rows.Add(0, DBNull.Value, "", "2016-01-01 00:01:01", "")

        dt.Merge(dt2, False)

        dt.DefaultView.Sort = "fldId ASC"

        Dim fldShiftName As New GridViewTextBoxColumn("SHIFT")
        fldShiftName.FieldName = "fldShiftName"
        fldShiftName.Width = 150
        mcbShift.MultiColumnComboBoxElement.Columns.Add(fldShiftName)

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldCode"
        fldCode.IsVisible = False
        fldCode.Width = 100
        mcbShift.MultiColumnComboBoxElement.Columns.Add(fldCode)

        mcbShift.DataSource = dt
        mcbShift.ValueMember = "fldCode"
        mcbShift.DisplayMember = "fldShiftName"
        mcbShift.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbShift.AutoFilter = True
        mcbShift.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim desc As New FilterDescriptor()
        desc.PropertyName = "fldShiftName"
        desc.Operator = FilterOperator.Contains
        mcbShift.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)

    End Sub

    Private Sub loadItemCode()

        Dim dtItemCode As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 70
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 150
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbItemCode.DataSource = dtItemCode
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

    End Sub

    Private Sub loadOutputCategory()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllOutputType")

        Dim dt2 As New DataTable
        dt2.Columns.Add("fldId", GetType(Integer))
        dt2.Columns.Add("fldOutputCode", GetType(String))
        dt2.Columns.Add("fldOutputName", GetType(String))
        dt2.Columns.Add("fldDateAdded", GetType(DateTime))
        dt2.Columns.Add("fldAddedBy", GetType(String))

        dt2.Rows.Add(0, DBNull.Value, "", "2016-01-01 00:01:01", "")

        dt.Merge(dt2, False)

        dt.DefaultView.Sort = "fldId ASC"

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldOutputCode"
        fldCode.IsVisible = False
        mcbOutputCategory.MultiColumnComboBoxElement.Columns.Add(fldCode)

        Dim fldOutputName As New GridViewTextBoxColumn("OUTPUT TYPE")
        fldOutputName.FieldName = "fldOutputName"
        fldOutputName.Width = 220
        mcbOutputCategory.MultiColumnComboBoxElement.Columns.Add(fldOutputName)

        mcbOutputCategory.DataSource = dt
        mcbOutputCategory.ValueMember = "fldOutputCode"
        mcbOutputCategory.DisplayMember = "fldOutputName"
        mcbOutputCategory.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbOutputCategory.AutoFilter = True
        mcbOutputCategory.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim output As New FilterDescriptor()
        output.PropertyName = "fldOutputName"
        output.Operator = FilterOperator.Contains
        mcbOutputCategory.EditorControl.MasterTemplate.FilterDescriptors.Add(output)

    End Sub

    Private Sub FrmEditProductionOutput_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        loadRecord()
    End Sub

    Private Sub btnContinue_Click(sender As Object, e As EventArgs) Handles btnContinue.Click

        If BulletForMyValentine.isRW("fldModProductionOutput") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbWarehouse.SelectedValue Is Nothing Then
            RadMessageBox.Show("Warehouse cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbWarehouse.Select()
            Exit Sub
        End If

        If mcbLine.SelectedValue Is Nothing Then
            RadMessageBox.Show("Line cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbLine.Select()
            Exit Sub
        End If

        If mcbShift.SelectedValue Is Nothing Then
            RadMessageBox.Show("Shift cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbShift.Select()
            Exit Sub
        End If

        If mcbItemCode.SelectedValue Is Nothing Then
            RadMessageBox.Show("Item code cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If mcbOutputCategory.SelectedValue Is Nothing Then
            RadMessageBox.Show("Output type cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbOutputCategory.Select()
            Exit Sub
        End If

        If seOutputQty.Value = 0 Then
            RadMessageBox.Show("Invalid output quantity", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            seOutputQty.Focus()
            Exit Sub
        End If

        If txtRemarks.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Remarks cannot be null", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtRemarks.Focus()
            Exit Sub
        End If

        If KillSwitch.editProdOutput(txtId.Text, mcbItemCode.SelectedValue, mcbLine.SelectedValue, mcbWarehouse.SelectedValue, mcbShift.SelectedValue, mcbOutputCategory.SelectedValue, seOutputQty.Value, txtRemarks.Text) Then
            RadMessageBox.Show("Updated Successfully!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
        End If

        'Slipknot.addParameter("_id", txtId.Text)
        'Slipknot.addParameter("partNo", mcbItemCode.SelectedValue)
        'Slipknot.addParameter("shift", mcbShift.SelectedValue)
        'Slipknot.addParameter("outputCategory", mcbOutputCategory.SelectedValue)
        'Slipknot.addParameter("qty", seOutputQty.Value)
        'Slipknot.addParameter("lastUpdateBy", currentUser.Item("fldUsername"))
        'Slipknot.addParameter("lastUpdate", Now)
        'Slipknot.addParameter("updateRemarks", txtRemarks.Text.TrimStart.TrimEnd)

        'If Slipknot.dbAED("SP_P_UpdateProductionOutputTemp") Then
        '    RadMessageBox.Show("Updated Successfully!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
        'End If

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub

End Class




