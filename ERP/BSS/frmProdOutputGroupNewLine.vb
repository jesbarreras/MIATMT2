Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmProdOutputGroupNewLine


    Private myData As DataTable
    Dim count = 0
    Public list As New List(Of String)()

    Private tableSchema As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Dim dtInsert As New DataTable
    Dim lastInsertId As Integer
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema()
        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldId", .Width = 35, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Title", .FieldName = "fldTitle", .Width = 220, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Line", .FieldName = "line", .Width = 120, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Date", .FieldName = "fldDate", .Width = 110, .IsVisible = True, .IsReadOnly = False, .formatString = "{0:MM/dd/yyyy}"},
            New TableColumn() With {.ColumnName = "Shift", .FieldName = "fldShift", .Width = 150, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Part Name", .FieldName = "fldPartName", .Width = 150, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Item Code", .FieldName = "fldItemCode", .Width = 150, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Sub Leader", .FieldName = "fldSubLeader", .Width = 160, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Team Leader", .FieldName = "fldTeamLeader", .Width = 160, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Warehouse", .FieldName = "whse", .Width = 150, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Date Added", .FieldName = "fldDateAdded", .Width = 150, .IsVisible = True, .IsReadOnly = True, .formatString = "{0:MM/dd/yyyy HH:mm}"},
            New TableColumn() With {.ColumnName = "Added By", .FieldName = "fldAddedBy", .Width = 100, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Last Updated Date", .FieldName = "fldLastEdittedDate", .Width = 170, .IsVisible = True, .IsReadOnly = True, .formatString = "{0:MM/dd/yyyy}"},
            New TableColumn() With {.ColumnName = "Last Update By", .FieldName = "fldLastUpdatedBy", .Width = 150, .IsVisible = True, .IsReadOnly = True}
        })

        readyGrid()

        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo

        Dim dt As DataTable = Slipknot.dbSelect("SP_SelectAllBSSTL")
        Dim dt2 As DataTable = Slipknot.dbSelect("SP_SelectAllBSSSTL")



        employeeLeader.LoadMultiColumnComboBox(ddlTeamLeader, dt, "fldName", "fldEmpNo", 350, True, "NAME", "EMP NO")
        employeeLeader.LoadMultiColumnComboBox(ddlSubLeader, dt2, "fldName", "fldEmpNo", 350, True, "NAME", "EMP NO")
    End Sub

    Private Sub readyGrid()
        Dim newLineGridViewManager As New GridViewManager(gvDataNewLine, tableSchema)
        newLineGridViewManager.ConfigureGridView()
    End Sub
    Private Sub frmProdOutputGroup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)
        dtpDate.Format = DateTimePickerFormat.Custom
        dtpDate.CustomFormat = "MMM dd, yyyy"
        dtpDate.Value = Today

        loadItemMaster()
        loadShift()
        loadFrom()
        loadLine()

        ReloadTable()

        cbPCB.Checked = True
        cbUrethane.Checked = True
        cbOvenCuring.Checked = True
        cbXray.Checked = True
        cbMiddle.Checked = True
        cbPost.Checked = True
    End Sub
    Private Sub miEnableFiltering_Click(sender As Object, e As EventArgs) Handles miEnableFiltering.Click
        If miEnableFiltering.IsChecked Then
            gvDataNewLine.ShowFilteringRow = True
        Else
            gvDataNewLine.ShowFilteringRow = False
        End If
    End Sub

    Private Sub miEnableGrouping_Click(sender As Object, e As EventArgs) Handles miEnableGrouping.Click
        If miEnableGrouping.IsChecked Then
            gvDataNewLine.ShowGroupPanel = True
        Else
            gvDataNewLine.ShowGroupPanel = False
        End If
    End Sub
    Private Sub loadItemMaster()

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectTmtMasterDatav2")
        'Dim dtProdLinq = (From x In dtProduct.AsEnumerable() Where x.Field(Of String)("fldItemCode").Contains("FG") Select x).ToList()

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbPartName.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 160
        mcbPartName.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        mcbPartName.DataSource = dtProduct
        mcbPartName.ValueMember = "fldItemCode"
        mcbPartName.DisplayMember = "fldPartName"
        mcbPartName.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbPartName.AutoFilter = True
        mcbPartName.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim PartName As New FilterDescriptor()
        PartName.PropertyName = "fldPartName"
        PartName.Operator = FilterOperator.Contains
        mcbPartName.EditorControl.MasterTemplate.FilterDescriptors.Add(PartName)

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

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        'Header

        If BulletForMyValentine.isRW("fldProdNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()
            Exit Sub
        ElseIf txtTitle.Text.TrimStart.TrimEnd = String.Empty Then
            forMessage.GetErrorMsg("Invalid title")
            txtTitle.Select()
            Exit Sub
        ElseIf mcbWarehouse.Text = "" Then
            forMessage.GetErrorMsg("Warehouse cannot be empty")
            mcbWarehouse.Select()
            Exit Sub
        ElseIf mcbLine.Text = "" Then
            forMessage.GetErrorMsg("Line cannot be empty")
            mcbLine.Select()
            Exit Sub
        ElseIf mcbShift.Text = "" Then
            forMessage.GetErrorMsg("Shift cannot be empty")
            mcbShift.Select()
            Exit Sub
        ElseIf txtMaterialHandler.Text = "" Then
            forMessage.GetErrorMsg("Material Handler be empty")
            txtMaterialHandler.Select()
            Exit Sub
        Else


            If CheckHourly() = "" Then
                forMessage.GetErrorMsg("Please check what kind of daily report is needed!")
            Else

                Slipknot.addParameter("parDate", dtpDate.Value)
                Slipknot.addParameter("parLine", Convert.ToString(mcbLine.SelectedValue))
                Slipknot.addParameter("parShift", Convert.ToString(mcbShift.Text))
                Slipknot.addParameter("parFG", txtItemCode.Text)
                Dim DuplicateChecker As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineDuplicateCheckv2")

                Dim countChecker As Integer = Convert.ToInt32(DuplicateChecker.Rows(0).Item("CountChecker"))

                If countChecker = 0 Then

                    Slipknot.addParameter("parTitle", txtTitle.Text)
                    Slipknot.addParameter("parDate", dtpDate.Value)
                    Slipknot.addParameter("parSubLeader", ddlSubLeader.Text)
                    Slipknot.addParameter("parTeamLeader", ddlTeamLeader.Text.ToUpper)
                    Slipknot.addParameter("parWhseCode", Convert.ToString(mcbWarehouse.SelectedValue))
                    Slipknot.addParameter("parLine", Convert.ToString(mcbLine.SelectedValue))
                    Slipknot.addParameter("parAddedBy", currentUser.Item("fldUsername"))
                    Slipknot.addParameter("parPartName", Convert.ToString(mcbPartName.Text))
                    Slipknot.addParameter("parItemCode", txtItemCode.Text)
                    Slipknot.addParameter("parShift", Convert.ToString(mcbShift.Text))
                    Slipknot.addParameter("parMaterialHandler", txtMaterialHandler.Text)
                    dtInsert = Slipknot.dbSelect("SP_InsertProdOutputGroupNewLinev2")
                    lastInsertId = Convert.ToInt32(dtInsert.Rows(0).Item("fldLastId"))



                    Slipknot.addParameter("parShift", mcbShift.Text)
                    Dim dtFldSID As DataTable = Slipknot.dbSelect("SP_SelectHoursId")


                    If cbPCB.Checked Then
                        list.Add("PCB")
                    End If

                    If cbUrethane.Checked Then
                        list.Add("URETHANE")
                    End If

                    If cbOvenCuring.Checked Then
                        list.Add("OVEN CURING")
                    End If

                    If cbXray.Checked Then
                        list.Add("XRAY")
                    End If

                    If cbMiddle.Checked Then
                        list.Add("MIDDLE")
                    End If

                    If cbPost.Checked Then
                        list.Add("POST")
                    End If

                    For Each hourly As String In list
                        For Each row As DataRow In dtFldSID.Rows
                            count += 1
                            Slipknot.addParameter("parshiftId", row.Item("fldSID"))
                            Slipknot.addParameter("parHourlyStatType", hourly)
                            Slipknot.addParameter("parPlanId", count)
                            Slipknot.addParameter("parId", lastInsertId)
                            Slipknot.dbAED("SP_InsertHourInProdNewLinev2")
                        Next
                        Slipknot.addParameter("parHourlyType", hourly)
                        Slipknot.addParameter("parID", lastInsertId)
                        Slipknot.dbAED("SP_InsertTotalDefectPerTypev2")
                        count = 0
                    Next

                    Slipknot.addParameter("parFG", txtItemCode.Text)
                    Dim dtProcess As DataTable = Slipknot.dbSelect("SP_SelectProdProcesses")

                    For i As Integer = 0 To dtProcess.Rows.Count - 1

                        Slipknot.addParameter("parHourlyStatType", dtProcess.Rows(i).Item("fldHourlyStatType"))
                        Slipknot.addParameter("parProccessId", dtProcess.Rows(i).Item("fldProcessId"))
                        Slipknot.addParameter("parForReport", dtProcess.Rows(i).Item("fldForReport"))
                        Slipknot.addParameter("parId", lastInsertId)
                        Slipknot.dbAED("SP_InsertProdNewLineSummaryv2")

                    Next

                    RadMessageBox.Show("Record Added Successfully", "SUCCESS", MessageBoxButtons.OK, RadMessageIcon.Info)
                    txtTitle.Clear()
                    ddlSubLeader.Text = ""
                    ddlTeamLeader.Text = ""
                    mcbWarehouse.Text = ""
                    mcbLine.Text = ""
                    mcbPartName.Text = ""
                    txtItemCode.Clear()
                    mcbShift.Text = ""
                    txtMaterialHandler.Text = ""

                ElseIf countChecker > 0 Then
                    forMessage.GetErrorMsg("The shift is already added")
                End If
            End If
        End If
        ReloadTable()
    End Sub

    Function CheckHourly()

        Dim hourly As String = ""

        If cbPCB.Checked = True Then
            hourly = hourly + "-PCB"

        End If

        If cbUrethane.Checked = True Then

            hourly = hourly + "-URETHANE"

        End If

        If cbOvenCuring.Checked = True Then

            hourly = hourly + "-OVEN CURING"

        End If

        If cbXray.Checked = True Then
            hourly = hourly + "-XRAY"

        End If

        If cbMiddle.Checked = True Then

            hourly = hourly + "-MIDDLE"

        End If

        If cbPost.Checked = True Then

            hourly = hourly + "-POST"


        End If
        Return hourly

    End Function

    Public Sub ReloadTable()
        gvDataNewLine.DataSource = Slipknot.dbSelect("SP_SelectProdOutputNewLine")
    End Sub

    Private Sub frmProdOutputGroup_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
        mcbPartName.SelectedIndex = -1
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs)
        leCountRec.Text = gvDataNewLine.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs)
        leCountRec.Text = gvDataNewLine.ChildRows.Count.ToString
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        'If bwLoadData.IsBusy = False Then
        '    bwLoadData.RunWorkerAsync()
        'End If
        ReloadTable()
    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDelete.DoWork

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvDataNewLine.SelectedRows.Count - 1) {}

        gvDataNewLine.SelectedRows.CopyTo(rows, 0)

        Dim id As String = Nothing
        Dim percent As Double

        For i As Integer = 0 To rows.Length - 1

            id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwDelete.ReportProgress(Convert.ToInt32(percent))
        Next

        KillSwitch.deleteProdOutputGroup(id)

    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    'Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

    '    If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
    '        Slapshock.NoAccessToFunctionMessage()

    '        Exit Sub
    '    End If
    '    ProdOutputId = gvDataNewLine.CurrentRow.Cells("fldId").Value
    '    Dim result As Integer = MessageBox.Show("Do you want to delete this record?", "Yes or No?", MessageBoxButtons.YesNo)

    '    If result = DialogResult.Yes Then
    '        'frmProdPass.ShowDialog()
    '        'ReloadTable()
    '        Slipknot.addParameter("parID", ProdOutputId)
    '        Slipknot.addParameter("parDate", DateAndTime.Now)
    '        Slipknot.addParameter("parMatHandler", "")
    '        Slipknot.addParameter("parSubLead", "")
    '        Slipknot.addParameter("parTeamLead", "")
    '        Slipknot.addParameter("parLine", "")
    '        Slipknot.addParameter("parWhCode", "")
    '        Slipknot.addParameter("parCode", "2")
    '        Slipknot.dbAED("SP_UpdateProdNewLine")
    '        RadMessageBox.Show("Record Deleted!", "INFO", MessageBoxButtons.OK, RadMessageIcon.Info)
    '    End If



    '    ReloadTable()
    'End Sub



    Private Sub mcbPartName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPartName.SelectedIndexChanged
        txtItemCode.Text = mcbPartName.SelectedValue
        txtTitle.Text = "DAILY REPORT FOR " + mcbPartName.Text + " POST PROCESS ASSEMBLY"
    End Sub

    Private Sub cbDailyReport_Click(sender As Object, e As EventArgs) Handles cbDailyReport.Click
        Dim drList As DataRow = Nothing

        Slipknot.addParameter("ID", Convert.ToString(gvDataNewLine.CurrentRow.Cells("fldId").Value))
        Dim DTIDList As DataTable = Slipknot.dbSelect("SP_SelectBSSPOSPIDbyID")
        drList = DTIDList.Rows(0)

        Slipknot.addReportParameter("POSPIDBeforeOven", Convert.ToString(drList.Item("POSPIDBeforeOven").ToString()))
        Slipknot.addReportParameter("POSPIDAfterOven", Convert.ToString(drList.Item("POSPIDAfterOven").ToString()))
        Slipknot.addReportParameter("POSPIDPCB", Convert.ToString(drList.Item("POSPIDPCB").ToString()))
        Slipknot.addReportParameter("POSPIDSolder", Convert.ToString(drList.Item("POSPIDSolder").ToString()))
        Slipknot.addReportParameter("POSPIDBSS", Convert.ToString(drList.Item("POSPIDBSS").ToString()))
        Slipknot.addReportParameter("MainID", Convert.ToString(gvDataNewLine.CurrentRow.Cells("fldId").Value))

        Dim frm As New FrmReport
        frm.Show()
    End Sub

    Private Sub cbTemplate_Click(sender As Object, e As EventArgs) Handles cbTemplate.Click

        FrmProdDailyReportTemplate.ShowDialog(Me)

    End Sub

    Private Sub cbProcessDefect_Click(sender As Object, e As EventArgs) Handles cbProcessDefect.Click

        If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmBSSProcessDefects) Then
            FrmBSSProcessDefects.Focus()
        Else
            FrmBSSProcessDefects.Show(Me)
        End If
    End Sub
    Private Sub cbDefectTemplate_Click(sender As Object, e As EventArgs) Handles cbDefectTemplate.Click

        If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmBSSTemplateAddDefect) Then
            FrmBSSTemplateAddDefect.Focus()
        Else
            FrmBSSTemplateAddDefect.Show(Me)
        End If
    End Sub

    Private Sub cbTeamLeader_Click(sender As Object, e As EventArgs) Handles cbTeamLeader.Click

        If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmBSSTL) Then
            FrmBSSTL.Focus()
        Else
            FrmBSSTL.Show(Me)
        End If
    End Sub

    Private Sub cddAddPCB_Click(sender As Object, e As EventArgs) Handles cddAddPCB.Click

        If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        shift = gvDataNewLine.CurrentRow.Cells("fldShift").Value
        ProdOutputId = gvDataNewLine.CurrentRow.Cells("fldId").Value
        globalVariables.tmtId = gvDataNewLine.CurrentRow.Cells("fldId").Value
        globalVariables.tmtLine = gvDataNewLine.CurrentRow.Cells("line").Value
        globalVariables.FgNo = gvDataNewLine.CurrentRow.Cells("fldItemCode").Value
        globalVariables.partName = gvDataNewLine.CurrentRow.Cells("fldPartName").Value
        line = gvDataNewLine.CurrentRow.Cells("line").Value
        FrmProdNewLineBase.ShowDialog(Me)


    End Sub

    Private Sub gvDataNewLine_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvDataNewLine.CellEndEdit
        Slipknot.addParameter("parID", Convert.ToString(gvDataNewLine.CurrentRow.Cells("fldId").Value))
        Slipknot.addParameter("parDate", gvDataNewLine.CurrentRow.Cells("fldDate").Value)
        Dim DTIDList As DataTable = Slipknot.dbSelect("SP_UpdateProdNewLine")
    End Sub

    Private Sub cbMorningReport_Click(sender As Object, e As EventArgs) Handles cbMorningReport.Click
        FrmProdOutputDailyMorningReport.ShowDialog(Me)
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        If BulletForMyValentine.isRW("fldModProductionOutputNewLine") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        ProdOutputId = gvDataNewLine.CurrentRow.Cells("fldId").Value
        shift = gvDataNewLine.CurrentRow.Cells("fldShift").Value
        FgCode = gvDataNewLine.CurrentRow.Cells("fldItemCode").Value
        frmProdNewLineEdit.ShowDialog()
    End Sub

End Class
