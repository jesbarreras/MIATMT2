Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmProdDailyReportTemplate
    Private Sub FrmProdDailyReportTemplate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadItemMasterForitemCode()
        loadItemMaster()
        loadItemMaster2()
        loadDLL()
        loadProcess()
        loadProcessComPerProcess()
        readyGridsummary()
        readyGridColumn()
        loadData()

        mcbItemCode.Text = ""
        mcbPartNameFront.Text = ""
        mcbPartName.Text = ""
        mcbProcess.Text = ""
        txtFGNo.Text = ""
        txtFG.Text = ""
        mcbAssemblyProcessName.Text = ""
    End Sub

    Private Sub readyGridsummary()

        gvForSummary.Columns.Clear()

        Dim fldProcessId As New GridViewTextBoxColumn("ID")
        fldProcessId.FieldName = "fldProcessId"
        fldProcessId.IsVisible = False
        fldProcessId.ReadOnly = True
        fldProcessId.Width = 40
        gvForSummary.Columns.Add(fldProcessId)

        Dim fldtype As New GridViewTextBoxColumn("Main Process")
        fldtype.FieldName = "fldtype"
        fldtype.IsVisible = True
        fldtype.ReadOnly = True
        fldtype.Width = 150
        gvForSummary.Columns.Add(fldtype)

        Dim fldFG As New GridViewTextBoxColumn("FG")
        fldFG.FieldName = "fldFG"
        fldFG.IsVisible = True
        fldFG.ReadOnly = True
        fldFG.Width = 50
        gvForSummary.Columns.Add(fldFG)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.IsVisible = True
        fldPartName.ReadOnly = True
        fldPartName.Width = 250
        gvForSummary.Columns.Add(fldPartName)

        Dim fldWhip As New GridViewTextBoxColumn("Item Code")
        fldWhip.FieldName = "fldWhip"
        fldWhip.IsVisible = True
        fldWhip.ReadOnly = True
        fldWhip.Width = 80
        gvForSummary.Columns.Add(fldWhip)

        Dim fldProcessName As New GridViewTextBoxColumn("Process Mode")
        fldProcessName.FieldName = "fldProcessName"
        fldProcessName.IsVisible = True
        fldProcessName.ReadOnly = True
        fldProcessName.Width = 350
        gvForSummary.Columns.Add(fldProcessName)

        Dim fldHourlyStatType As New GridViewTextBoxColumn("Hourly Type")
        fldHourlyStatType.FieldName = "fldHourlyStatType"
        fldHourlyStatType.IsVisible = True
        fldHourlyStatType.ReadOnly = True
        fldHourlyStatType.Width = 120
        gvForSummary.Columns.Add(fldHourlyStatType)

    End Sub

    Private Sub readyGridColumn()

        gvForColumn.Columns.Clear()

        Dim fldCheck As New GridViewCheckBoxColumn("Check")
        fldCheck.FieldName = "Check"
        fldCheck.IsVisible = True
        fldCheck.ReadOnly = False
        fldCheck.Width = 40
        gvForColumn.Columns.Add(fldCheck)

        Dim fldColumnId As New GridViewTextBoxColumn("ID")
        fldColumnId.FieldName = "fldColumnId"
        fldColumnId.IsVisible = False
        fldColumnId.ReadOnly = True
        fldColumnId.Width = 40
        gvForColumn.Columns.Add(fldColumnId)

        Dim fldFG As New GridViewTextBoxColumn("FG")
        fldFG.FieldName = "fldFG"
        fldFG.IsVisible = True
        fldFG.ReadOnly = True
        fldFG.Width = 80
        gvForColumn.Columns.Add(fldFG)

        Dim fldHourlyType As New GridViewTextBoxColumn("Hourly Type")
        fldHourlyType.FieldName = "fldHourlyType"
        fldHourlyType.IsVisible = True
        fldHourlyType.ReadOnly = True
        fldHourlyType.Width = 150
        gvForColumn.Columns.Add(fldHourlyType)

        Dim fldColumnName As New GridViewTextBoxColumn("Column Name")
        fldColumnName.FieldName = "fldColumnName"
        fldColumnName.IsVisible = True
        fldColumnName.ReadOnly = True
        fldColumnName.Width = 350
        gvForColumn.Columns.Add(fldColumnName)

        Dim fldWPRM As New GridViewTextBoxColumn("RM / WP")
        fldWPRM.FieldName = "fldWPRM"
        fldWPRM.IsVisible = True
        fldWPRM.ReadOnly = True
        fldWPRM.Width = 250
        gvForColumn.Columns.Add(fldWPRM)

        Dim fldSort As New GridViewTextBoxColumn("Sort")
        fldSort.FieldName = "fldSort"
        fldSort.IsVisible = True
        fldSort.ReadOnly = True
        fldSort.Width = 80
        gvForColumn.Columns.Add(fldSort)
    End Sub

    Private Sub loadData()

        gvForSummary.DataSource = Slipknot.dbSelectManual("SELECT * FROM dbMIA.tblProdOutputNewLineProcessName")
        gvForColumn.DataSource = Slipknot.dbSelectManual("SELECT * FROM dbMIA.tblProdOutputNewLineColumn WHERE Not isnull(fldSort) ORDER BY fldFG, fldHourlyType, fldFG ASC")

    End Sub

    Private Sub loadDLL()

        ddlHourly.Items.Clear()

        Dim type As String() = New String() {"", "PCB", "URETHANE", "OVEN CURING", "XRAY", "MIDDLE", "POST"}
        ddlHourly.Items.AddRange(type)

    End Sub

    Private Sub loadItemMasterForitemCode()

        mcbItemCode.Columns.Clear()

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE") With {
            .FieldName = "fldItemCode",
            .Width = 160
        }
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME") With {
            .FieldName = "fldPartName",
            .Width = 200
        }
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbItemCode.DataSource = dtProduct
        mcbItemCode.ValueMember = "fldPartName"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

    End Sub

    Private Sub loadItemMaster2()

        mcbPartNameFront.Columns.Clear()

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim dtProdLinq = (From x In dtProduct.AsEnumerable() Where x.Field(Of String)("fldItemCode").Contains("FG") Select x).ToList()

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbPartNameFront.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 160
        mcbPartNameFront.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        mcbPartNameFront.DataSource = dtProdLinq.CopyToDataTable()
        mcbPartNameFront.ValueMember = "fldItemCode"
        mcbPartNameFront.DisplayMember = "fldPartName"
        mcbPartNameFront.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbPartNameFront.AutoFilter = True
        mcbPartNameFront.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim PartName As New FilterDescriptor()
        PartName.PropertyName = "fldPartName"
        PartName.Operator = FilterOperator.Contains
        mcbPartNameFront.EditorControl.FilterDescriptors.Add(PartName)

    End Sub

    Private Sub loadItemMaster()

        mcbPartName.Columns.Clear()

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim dtProdLinq = (From x In dtProduct.AsEnumerable() Where x.Field(Of String)("fldItemCode").Contains("FG") Select x).ToList()

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbPartName.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 160
        mcbPartName.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        mcbPartName.DataSource = dtProdLinq.CopyToDataTable()
        mcbPartName.ValueMember = "fldItemCode"
        mcbPartName.DisplayMember = "fldPartName"
        mcbPartName.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbPartName.AutoFilter = True
        mcbPartName.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim PartName As New FilterDescriptor()
        PartName.PropertyName = "fldPartName"
        PartName.Operator = FilterOperator.Contains
        mcbPartName.EditorControl.FilterDescriptors.Add(PartName)

    End Sub

    Private Sub loadProcess()

        mcbProcess.Columns.Clear()

        Dim dtProcess As DataTable = Slipknot.dbSelect("SP_SelectAllProcess")

        Dim fldProcessCode As New GridViewTextBoxColumn("CODE") With {
            .FieldName = "fldCode",
            .Width = 70
        }
        mcbProcess.MultiColumnComboBoxElement.Columns.Add(fldProcessCode)

        Dim fldProcessName As New GridViewTextBoxColumn("PROCESS NAME") With {
            .FieldName = "fldProcessName",
            .Width = 250
        }
        mcbProcess.MultiColumnComboBoxElement.Columns.Add(fldProcessName)

        mcbProcess.DataSource = dtProcess
        mcbProcess.ValueMember = "fldCode"
        mcbProcess.DisplayMember = "fldProcessName"
        mcbProcess.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbProcess.AutoFilter = True
        mcbProcess.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim code As New FilterDescriptor("fldCode", FilterOperator.Contains, "")
        Dim name As New FilterDescriptor("fldProcessName", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(code)
        compositeFilter.FilterDescriptors.Add(name)
        compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        Me.mcbProcess.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Private Sub loadProcessComPerProcess()

        mcbAssemblyProcessName.Columns.Clear()

        Dim dtProcess As DataTable = Slipknot.dbSelect("SP_SelectAllPComponentList")

        Dim fldProcessCode As New GridViewTextBoxColumn("Code") With {
            .FieldName = "fldCode",
            .Width = 70
        }
        mcbAssemblyProcessName.MultiColumnComboBoxElement.Columns.Add(fldProcessCode)

        Dim processName As New GridViewTextBoxColumn("Process Name") With {
            .FieldName = "fldName",
            .Width = 250
        }
        mcbAssemblyProcessName.MultiColumnComboBoxElement.Columns.Add(processName)

        mcbAssemblyProcessName.DataSource = dtProcess
        mcbAssemblyProcessName.ValueMember = "fldCode"
        mcbAssemblyProcessName.DisplayMember = "fldName"
        mcbAssemblyProcessName.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbAssemblyProcessName.AutoFilter = True
        mcbAssemblyProcessName.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim code As New FilterDescriptor("fldCode", FilterOperator.Contains, "")
        Dim name As New FilterDescriptor("fldName", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(code)
        compositeFilter.FilterDescriptors.Add(name)
        compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        Me.mcbAssemblyProcessName.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Private Sub btnAddProcess_Click(sender As Object, e As EventArgs) Handles btnAddProcess.Click
        Slipknot.addParameter("parType", mcbProcess.Text)
        Slipknot.addParameter("parFG", txtFGNo.Text)
        Slipknot.addParameter("parPartName", mcbPartNameFront.Text)
        Slipknot.addParameter("parWhip", mcbItemCode.Text)
        Slipknot.addParameter("parProcessName", mcbAssemblyProcessName.Text)
        Slipknot.addParameter("parHourlyType", ddlHourlyType.Text)
        Slipknot.dbAED("SP_InsertProdNewLineSummaryColumn")



    End Sub

    Private Sub btnAddNew_Click(sender As Object, e As EventArgs) Handles btnAddNew.Click
        FrmProdOutputNewLineForAddLotRow.ShowDialog(Me)
        loadData()

    End Sub

    Private Sub mcbPartNameFront_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPartNameFront.SelectedIndexChanged
        txtFGNo.Text = mcbPartNameFront.SelectedValue
    End Sub

    Private Sub mcbPartName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPartName.SelectedIndexChanged
        txtFG.Text = mcbPartName.SelectedValue
    End Sub

    Private Sub btnAddColumn_Click(sender As Object, e As EventArgs) Handles btnAddColumn.Click

        If IsDBNull(txtFGNo.Text) Then

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("Please input the type of report", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

        ElseIf IsDBNull(txtColumnName.Text) Then

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("Please input the column name", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

        ElseIf IsDBNull(txtWip.Text) Then

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("Please input the wip", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

        ElseIf IsDBNull(ddlHourly.Text) Then

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("Please input the hourly type", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)
        Else

            Slipknot.addParameter("parFG", txtFG.Text)
            Slipknot.addParameter("parHourlyType", ddlHourly.Text)
            Slipknot.addParameter("parColumnName", txtColumnName.Text)
            Slipknot.addParameter("parWPRM", txtWip.Text)
            Slipknot.dbAED("SP_InsertProdNewLot")

        End If




    End Sub


End Class
