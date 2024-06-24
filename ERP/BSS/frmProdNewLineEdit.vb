Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents.Model.Drawing.Charts

Public Class frmProdNewLineEdit

    Private Sub frmProdNewLineEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        loadFrom()
        loadLine()
        loadTeamLeader()
        loadSubLeader()

        Slipknot.addParameter("parId", ProdOutputId)
        Dim dtEdit As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineEdit")

        dtpDate.Value = dtEdit.Rows(0).Item("fldDate")
        txtMaterialHandler.Text = dtEdit.Rows(0).Item("fldMaterialHandler")
        ddlSubLeader.Text = dtEdit.Rows(0).Item("fldSubLeader")
        ddlTeamLeader.Text = dtEdit.Rows(0).Item("fldTeamLeader")
        mcbWarehouse.Text = dtEdit.Rows(0).Item("fldDescription")
        mcbLine.Text = dtEdit.Rows(0).Item("fldLineName")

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

    Private Sub loadTeamLeader()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllBSSTL")


        Dim fldName As New GridViewTextBoxColumn("NAME")
        fldName.FieldName = "fldName"
        fldName.Width = 150
        ddlTeamLeader.MultiColumnComboBoxElement.Columns.Add(fldName)

        Dim fldEmpNo As New GridViewTextBoxColumn("EMP NO")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 100
        ddlTeamLeader.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        ddlTeamLeader.DataSource = dt
        ddlTeamLeader.ValueMember = "fldName"
        ddlTeamLeader.DisplayMember = "fldName"
        ddlTeamLeader.MultiColumnComboBoxElement.DropDownWidth = 280

        ddlTeamLeader.AutoFilter = True
        ddlTeamLeader.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim desc As New FilterDescriptor()
        desc.PropertyName = "fldName"
        desc.Operator = FilterOperator.Contains
        ddlTeamLeader.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)

    End Sub

    Private Sub loadSubLeader()

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllBSSSTL")


        Dim fldName As New GridViewTextBoxColumn("NAME")
        fldName.FieldName = "fldName"
        fldName.Width = 150
        ddlSubLeader.MultiColumnComboBoxElement.Columns.Add(fldName)

        Dim fldEmpNo As New GridViewTextBoxColumn("EMP NO")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 100
        ddlSubLeader.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        ddlSubLeader.DataSource = dt
        ddlSubLeader.ValueMember = "fldName"
        ddlSubLeader.DisplayMember = "fldName"
        ddlSubLeader.MultiColumnComboBoxElement.DropDownWidth = 280

        ddlSubLeader.AutoFilter = True
        ddlSubLeader.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim desc As New FilterDescriptor()
        desc.PropertyName = "fldName"
        desc.Operator = FilterOperator.Contains
        ddlSubLeader.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)


    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click


        If mcbWarehouse.Text = "" Then
            RadMessageBox.Show("Warehouse cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbWarehouse.Select()
            Exit Sub

        ElseIf mcbLine.Text = "" Then
            RadMessageBox.Show("Line cannot be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbLine.Select()
            Exit Sub

        ElseIf txtMaterialHandler.Text = "" Then
            RadMessageBox.Show("Material Handler be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtMaterialHandler.Select()
            Exit Sub

        Else

            Slipknot.addParameter("parDate", dtpDate.Value)
            Slipknot.addParameter("parLine", Convert.ToString(mcbLine.SelectedValue))
            Slipknot.addParameter("parShift", shift)
            Slipknot.addParameter("parFG", FgCode)
            Dim DuplicateChecker As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineDuplicateCheck")

            If Convert.ToInt32(DuplicateChecker.Rows(0).Item("CountChecker")) = 0 Then

                Slipknot.addParameter("parId", ProdOutputId)
                Slipknot.addParameter("parDate", dtpDate.Value)
                Slipknot.addParameter("parMatHandler", txtMaterialHandler.Text)
                Slipknot.addParameter("parSubLead", ddlSubLeader.Text)
                Slipknot.addParameter("parTeamLead", ddlTeamLeader.Text.ToUpper)
                Slipknot.addParameter("parLine", Convert.ToString(mcbLine.SelectedValue))
                Slipknot.addParameter("parWhCode", Convert.ToString(mcbWarehouse.SelectedValue))
                Slipknot.addParameter("parCode", "1")
                Slipknot.dbAED("SP_UpdateProdNewLine")

            Else

                RadMessageBox.SetThemeName("VisualStudio2012Dark")
                RadMessageBox.Show("The shift is already added", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

            End If

        End If

    End Sub
End Class
