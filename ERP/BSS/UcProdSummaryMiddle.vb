Imports System.Globalization
'Imports FEAPNS.DataAccess
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class UcProdSummaryMiddle

    'Dim ConnectionHRMS As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    'Dim myQuery As String = "Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC"

    Dim goodQtyValue As Integer = 0
    Dim totalOptTime As Integer = 0
    Dim startup As Integer = 0
    Dim planDowntime As Integer = 0
    Dim unplanDowntime As Integer = 0
    Dim numOfPerson As Double = 0
    Dim cycleTime As Double = 0

    Private tableSchema, tableSchema2, tableSchema3 As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Private forBSS As ForProdOutBSS
    Private CompositeFilter As New CompositeFilterDescriptor
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema()
        tableSchema2 = New TableSchema()
        tableSchema3 = New TableSchema()
        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldSummaryId", .Width = 35, .IsVisible = True, .isPinned = False},
            New TableColumn() With {.ColumnName = "Assembly", .FieldName = "fldProcessName", .Width = 300, .IsVisible = True, .IsReadOnly = True}
        })

        tableSchema2.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldCusId", .Width = 35, .IsVisible = False, .isPinned = False},
            New TableColumn() With {.ColumnName = "Action", .FieldName = "fldAction", .Width = 50, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.CommandColumn},
            New TableColumn() With {.ColumnName = "Customer", .FieldName = "fldCustomer", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "FG", .FieldName = "fldFG", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Model Name", .FieldName = "fldModel", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Code", .FieldName = "fldCode", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Lot No.", .FieldName = "fldLot", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Good Qty", .FieldName = "fldGoodQty", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Scrap", .FieldName = "fldScrap", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Kanban", .FieldName = "fldKanban", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Replacement", .FieldName = "fldReplacement", .Width = 100, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn}
        })

        tableSchema3.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldSummaryId", .Width = 35, .IsVisible = False, .isPinned = False},
            New TableColumn() With {.ColumnName = "OP TIME", .FieldName = "fldOpTime", .Width = 50, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.CommandColumn},
            New TableColumn() With {.ColumnName = "HOTTO", .FieldName = "fldStartUp", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "PLANNED DOWNTIME", .FieldName = "fldPlannedDowntime", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "UNPLANNED DOWNTIME", .FieldName = "fldUnplannedDowntime", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "NO. OF PERSONS", .FieldName = "fldNumOfPersons", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "CYCLE TIME", .FieldName = "fldCycleTime", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "MAN SECONDS", .FieldName = "fldManSeconds", .Width = 150, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn}})

        readyGrid()
        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo
        CompositeFilter = New CompositeFilterDescriptor()
        forBSS = New ForProdOutBSS

        'Dim dtPerson As DataTable = ConnectionHRMS.MyQuery(myQuery)
        'Dim dtPerson2 As DataTable = ConnectionHRMS.MyQuery(myQuery)
        Dim dtPerson As DataTable = Slipknot.dbSelect("SP_TrialSelectOperators")
        Dim dtPerson2 As DataTable = Slipknot.dbSelect("SP_TrialSelectOperators")
        Dim dtFg As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode FROM tblItemMasterData WHERE fldCategory != 'WP' AND fldCategory != 'RM'")
        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_SelectAllCustomers")

        employeeLeader.LoadMultiColumnComboBox(mcbPIC, dtPerson, "fldName", "fldEmpNo", 350, True, "NAME", "ID")
        employeeLeader.LoadMultiColumnComboBox(mcbPIC2, dtPerson2, "fldName", "fldEmpNo", 350, True, "NAME", "ID")

        'employeeLeader.LoadMultiColumnComboBox(mcbPIC, dtPerson, "fldName", "fldEmpNo", 350, True, "NAME", "ID")
        'employeeLeader.LoadMultiColumnComboBox(mcbPIC2, dtPerson2, "fldName", "fldEmpNo", 350, True, "NAME", "ID")
        employeeLeader.LoadMultiColumnComboBox(mcbFGNo, dtFg, "fldItemCode", "fldItemCode", 350, False, "ITEM", "ITEM")
        employeeLeader.LoadMultiColumnComboBox(mcbCustomer, dtCustomer, "fldCustomerName", "fldCustomerCode", 350, False, "CUSTOMER NAME", "CODE")

        forBSS.loaddll(ddlStat, 1)
        forBSS.loaddll(ddlStat2, 1)

    End Sub

    Private Sub readyGrid()
        Dim summaryGridViewManager As New GridViewManager(rgvSummary, tableSchema)
        summaryGridViewManager.ConfigureGridView()

        Dim customerGridViewManager As New GridViewManager(rgvCustomer, tableSchema2)
        customerGridViewManager.ConfigureGridView()
    End Sub

    Private Sub UcProdSummaryMiddle_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        rtpTimeFrom.Culture = New CultureInfo("en-gb")
        rtpTimeTo.Culture = New CultureInfo("en-gb")
        loadSummary()
        rgvSummary_Click(Me, Nothing)
        timeCalcuation()

        mcbCustomer.Text = ""
        mcbPIC.Select()
    End Sub

    Private Sub loadSummary()
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourly", HourlyStatType)
        rgvSummary.DataSource = Slipknot.dbSelect("SP_SelectProdSummaryProcessName")
    End Sub

    Private Sub rtpTimeFrom_ValueChanged(sender As Object, e As EventArgs) Handles rtpTimeFrom.ValueChanged, rtpTimeTo.ValueChanged
        timeCalcuation()
    End Sub

    Private Sub timeCalcuation()
        Dim timeFrom As DateTime = rtpTimeFrom.Value
        Dim timeTo As DateTime = rtpTimeTo.Value

        If timeTo < timeFrom Then
            timeTo = timeTo.AddDays(1)
        End If

        Dim timeDifference As TimeSpan = timeTo - timeFrom
        txtOptTime.Text = Convert.ToInt32(timeDifference.TotalMinutes)
    End Sub
    Private Function GetValueOrDefault(dataRow As DataRow, columnName As String, defaultValue As Object) As Object
        Return If(Not IsDBNull(dataRow.Item(columnName)), dataRow.Item(columnName), defaultValue)
    End Function
    Private Sub rgvSummary_Click(sender As Object, e As EventArgs) Handles rgvSummary.Click
        Slipknot.addParameter("parId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
        rgvCustomer.DataSource = Slipknot.dbSelect("SP_SelectProdNewLineCustomerSummary")

        Slipknot.addParameter("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyStatType", HourlyStatType)
        Dim summary As DataTable = Slipknot.dbSelect("SP_SelectProdSummaryData")
        Dim summaryDataRow As DataRow = summary.Rows(0)
        If rgvSummary.SelectedRows(0).Cells("fldProcessName").Value = "Calibration Tester, Function Tester, Terminal Alightment Inspection, Laser Marking, Visual Inspection & Packaging" Then
            mcbFGNo.Text = globalVariables.FgNo
            txtModelName.Text = globalVariables.partName
        Else
            mcbFGNo.Text = ""
            txtModelName.Text = ""
        End If


        txtGoodQty.Text = GetValueOrDefault(summaryDataRow, "fldGoodQty", 0)
        mcbPIC.Text = GetValueOrDefault(summaryDataRow, "fldOperator", "")
        ddlStat.Text = GetValueOrDefault(summaryDataRow, "fldOptStat", "")
        mcbPIC2.Text = GetValueOrDefault(summaryDataRow, "fldOperator2", "")
        ddlStat2.Text = GetValueOrDefault(summaryDataRow, "fldOptStat2", "")
        rtpTimeFrom.Value = GetValueOrDefault(summaryDataRow, "fldTimeFrom", DateTime.Now)
        txtOptTime.Text = GetValueOrDefault(summaryDataRow, "fldOptTime", 0)
        rtpTimeTo.Value = GetValueOrDefault(summaryDataRow, "fldTimeTo", DateTime.Now)
        txtNumPerson.Text = GetValueOrDefault(summaryDataRow, "fldNumOfPersons", 1.5)
        txtStartup.Text = GetValueOrDefault(summaryDataRow, "fldStartUp", 0)
        txtPlanDowntime.Text = GetValueOrDefault(summaryDataRow, "fldPlannedDownTime", 0)
        txtUnplanDowntime.Text = GetValueOrDefault(summaryDataRow, "fldUnPlannedDownTime", 0)
        txtCycleTime.Text = GetValueOrDefault(summaryDataRow, "fldCycleTime", 0)
        txtScrap.Text = GetValueOrDefault(summaryDataRow, "fldScrap", "")
        txtKanbanComment.Text = GetValueOrDefault(summaryDataRow, "fldKanbanComment", "")
        txtReplaceComment.Text = GetValueOrDefault(summaryDataRow, "fldReplaceComment", "")

        mcbPIC.Select()
        rtpTimeFrom_ValueChanged(Me, Nothing)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If txtCusGoodQty.Text <> "" Or IsNumeric(txtCusGoodQty.Text) Then
            globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            Slipknot.addParameter("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
            Slipknot.addParameter("parCustomer", mcbCustomer.Text.ToUpper)
            Slipknot.addParameter("parFG", mcbFGNo.Text.ToUpper)
            Slipknot.addParameter("parModelName", txtModelName.Text.ToUpper)
            Slipknot.addParameter("parModelCode", txtModelCode.Text.ToUpper)
            Slipknot.addParameter("parLotNum", txtLot.Text)
            Slipknot.addParameter("parGoodQty", txtCusGoodQty.Text)
            Slipknot.addParameter("parKanbanComment", txtKanbanComment.Text.ToUpper)
            Slipknot.addParameter("parReplaceComment", txtReplaceComment.Text.ToUpper)
            Slipknot.addParameter("parSCrap", txtScrap.Text.ToUpper)
            Slipknot.dbAED("SP_InsertProdCustomer")

            updateCustomerGoodQty()
            rgvSummary_Click(Me, Nothing)

            Slipknot.addParameter("parId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
            rgvCustomer.DataSource = Slipknot.dbSelect("SP_SelectProdNewLineCustomerSummary")

            mcbCustomer.Text = ""
            mcbFGNo.Text = ""
            txtModelName.Text = ""
            txtModelCode.Text = ""
            txtLot.Text = ""
            txtCusGoodQty.Text = ""
            mcbCustomer.Select()

        Else
            forMessage.GetErrorMsg("Good Qty cannot be empty. Please input Good Qty!")
        End If
    End Sub


    Private Sub rgvCustomer_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles rgvCustomer.CellEndEdit
        Slipknot.addParameter("parCusId", rgvCustomer.CurrentRow.Cells("fldCusId").Value)
        Slipknot.addParameter("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
        Slipknot.addParameter("parCustomer", rgvCustomer.CurrentRow.Cells("fldCustomer").Value)
        Slipknot.addParameter("parFG", rgvCustomer.CurrentRow.Cells("fldFG").Value)
        Slipknot.addParameter("parModelName", rgvCustomer.CurrentRow.Cells("fldModel").Value)
        Slipknot.addParameter("parModelCode", rgvCustomer.CurrentRow.Cells("fldCode").Value)
        Slipknot.addParameter("parLotNum", rgvCustomer.CurrentRow.Cells("fldLot").Value)
        Slipknot.addParameter("parGoodQty", rgvCustomer.CurrentRow.Cells("fldGoodQty").Value)
        Slipknot.addParameter("parReplacement", rgvCustomer.CurrentRow.Cells("fldReplacement").Value)
        Slipknot.addParameter("parKanban", rgvCustomer.CurrentRow.Cells("fldKanban").Value)
        Slipknot.addParameter("parScrap", rgvCustomer.CurrentRow.Cells("fldScrap").Value)
        Slipknot.dbAED("SP_UpdateProdCustomer")

        rgvSummary_Click(Me, Nothing)
    End Sub

    Private Sub updateCustomerGoodQty()
        Slipknot.addParameter("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
        Slipknot.dbAED("SP_UpdateProdCustomerGoodQty")
    End Sub

    Private Sub rgvCustomer_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles rgvCustomer.CommandCellClick
        If forMessage.GetConfirmMsg("delete this customer") = DialogResult.Yes Then
            Slipknot.addParameter("parCusId", rgvCustomer.CurrentRow.Cells("fldCusId").Value)
            Slipknot.dbAED("SP_DeleteProdCustomer")

        End If

        updateCustomerGoodQty()
        rgvSummary_Click(Me, Nothing)
    End Sub

    Public Sub UpdateSummary()

        Slipknot.addParameter("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parGoodQty", txtGoodQty.Text)
        Slipknot.addParameter("parHourlyStatType", HourlyStatType)
        Slipknot.addParameter("parOperator", mcbPIC.Text.ToUpper)
        Slipknot.addParameter("parOptStat", ddlStat.Text)
        Slipknot.addParameter("parOperator2", mcbPIC2.Text.ToUpper)
        Slipknot.addParameter("parOptStat2", ddlStat2.Text)
        Slipknot.addParameter("parTimeFrom", rtpTimeFrom.Value)
        Slipknot.addParameter("parTimeTo", rtpTimeTo.Value)
        Slipknot.addParameter("parOptTime", txtOptTime.Text)
        Slipknot.addParameter("parStartUp", txtStartup.Text)
        Slipknot.addParameter("parPlannedDownTime", txtPlanDowntime.Text)
        Slipknot.addParameter("parUnPlannedDownTime", txtUnplanDowntime.Text)
        Slipknot.addParameter("parNumOfPersons", txtNumPerson.Text)
        Slipknot.addParameter("parCycleTime", txtCycleTime.Text)
        Slipknot.dbAED("SP_UpdateProdSummaryData")
        For i As Integer = 0 To rgvSummary.Rows.Count - 1

            Slipknot.addParameter("parSummaryId", rgvSummary.Rows(i).Cells("fldSummaryId").Value)
            Slipknot.addParameter("parTimeFrom", rtpTimeFrom.Value)
            Slipknot.addParameter("parTimeTo", rtpTimeTo.Value)
            Slipknot.addParameter("parOptTime", txtOptTime.Text)
            Slipknot.addParameter("parStartUp", txtStartup.Text)
            Slipknot.addParameter("parPlannedDownTime", txtPlanDowntime.Text)
            Slipknot.addParameter("parUnPlannedDownTime", txtUnplanDowntime.Text)
            Slipknot.addParameter("parCycleTime", txtCycleTime.Text)
            Slipknot.dbAED("SP_UpdateProdSummaryData2")

        Next
        forMessage.GetSuccessMsg("Update")
    End Sub

    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Dim numericTextBoxes() As RadTextBox = {txtGoodQty, txtOptTime, txtStartup, txtPlanDowntime, txtUnplanDowntime, txtNumPerson}

        For Each textBox As RadTextBox In numericTextBoxes
            If String.IsNullOrEmpty(textBox.Text) Then
                textBox.Text = "0"
            End If
        Next

        UpdateSummary()
    End Sub

    Private Sub txtNumPerson_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNumPerson.KeyPress, txtCycleTime.KeyPress
        Dim DecimalSeparator As String = Application.CurrentCulture.NumberFormat.NumberDecimalSeparator
        e.Handled = Not (Char.IsDigit(e.KeyChar) Or Asc(e.KeyChar) = 8 Or (e.KeyChar = DecimalSeparator And sender.Text.IndexOf(DecimalSeparator) = -1))
    End Sub

    Private Sub All_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUnplanDowntime.KeyDown, txtStartup.KeyDown, txtReplaceComment.KeyDown, txtPlanDowntime.KeyDown, txtOptTime.KeyDown, txtNumPerson.KeyDown, txtKanbanComment.KeyDown, txtGoodQty.KeyDown, txtCycleTime.KeyDown, rtpTimeTo.KeyDown, rtpTimeFrom.KeyDown, RadLabel11.KeyDown, mcbPIC.KeyDown, ddlStat.KeyDown, rgvSummary.KeyDown, txtScrap.KeyDown, txtReplaceComment.KeyDown, txtKanbanComment.KeyDown
        If e.KeyCode = Keys.Escape Then
            FrmProdSummaryMiddlePost.Close()
        End If

        If e.KeyCode = Keys.Enter Then
            btnSummary_Click(Me, Nothing)
        End If
    End Sub

    Private Sub OnlyNum_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtUnplanDowntime.KeyPress, txtStartup.KeyPress, txtPlanDowntime.KeyPress, txtOptTime.KeyPress, txtGoodQty.KeyPress, txtCusGoodQty.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub CycleTime_Calculation(sender As Object, e As EventArgs) Handles txtCycleTime.TextChanged, txtStartup.TextChanged, txtPlanDowntime.TextChanged, txtUnplanDowntime.TextChanged, txtGoodQty.TextChanged, txtOptTime.TextChanged
        txtForNumber()
    End Sub

    Private Sub rtpTimeFrom_TextChanged(sender As Object, e As EventArgs) Handles rtpTimeFrom.TextChanged
        Dim D1 As DateTime = rtpTimeFrom.Value
        Dim D2 As DateTime = rtpTimeTo.Value
        Dim ts As TimeSpan = D2 - D1
        Dim result As Integer = ts.TotalMinutes

        txtOptTime.Text = result
    End Sub

    Private Sub rgvSummary_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles rgvSummary.CommandCellClick

    End Sub

    Private Sub txtForNumber()
        If Integer.TryParse(txtGoodQty.Text, goodQtyValue) AndAlso goodQtyValue <> 0 Then
            totalOptTime = If(Integer.TryParse(txtOptTime.Text, totalOptTime), totalOptTime, 0)
            startup = If(Integer.TryParse(txtStartup.Text, startup), startup, 0)
            planDowntime = If(Integer.TryParse(txtPlanDowntime.Text, planDowntime), planDowntime, 0)
            unplanDowntime = If(Integer.TryParse(txtUnplanDowntime.Text, unplanDowntime), unplanDowntime, 0)

            txtCycleTime.Text = Math.Round((totalOptTime - startup - planDowntime - unplanDowntime) * 60 / goodQtyValue, 2)
        Else
            txtCycleTime.Text = 0
        End If
    End Sub
End Class
