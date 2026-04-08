Imports System.Globalization
'Imports FEAPNS.DataAccess

Public Class FrmProdSummary

    'Dim ConnectionHRMS As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")

    Dim goodQtyValue As Integer = 0
    Dim totalOptTime As Integer = 0
    Dim startup As Integer = 0
    Dim planDowntime As Integer = 0
    Dim unplanDowntime As Integer = 0
    Dim numOfPerson As Double = 0
    Dim cycleTime As Double = 0

    'Dim myQuery As String = "Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC"
    Private tableSchema As TableSchema
    Private forBSS As ForProdOutBSS
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        TableSchema = New TableSchema()
        TableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldSummaryId", .Width = 35, .IsVisible = True, .isPinned = False},
            New TableColumn() With {.ColumnName = "Assembly", .FieldName = "fldProcessName", .Width = 300, .IsVisible = True, .IsReadOnly = True}
        })

        readyGrid()
        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo
        forBSS = New ForProdOutBSS


        'Dim dtPerson As DataTable = ConnectionHRMS.MyQuery(myQuery) Changed to
        Dim dtPerson As DataTable = Slipknot.dbSelect("SP_TrialSelectOperators")
        'Dim dtPerson2 As DataTable = ConnectionHRMS.MyQuery(myQuery) Changed to
        Dim dtPerson2 As DataTable = Slipknot.dbSelect("SP_TrialSelectOperators")


        employeeLeader.LoadMultiColumnComboBox(cmbOperator, dtPerson, "fldName", "fldEmpNo", 350, True, "NAME", "ID")
        employeeLeader.LoadMultiColumnComboBox(cmbOperator2, dtPerson2, "fldName", "fldEmpNo", 350, True, "NAME", "ID")

        forBSS.loaddll(ddlTLStat, 1)
        forBSS.loaddll(ddlOptStat, 1)
        forBSS.loaddll(ddlOptStat2, 1)

    End Sub

    Private Sub readyGrid()
        Dim summaryGridViewManager As New GridViewManager(rgvSummary, tableSchema)
        summaryGridViewManager.ConfigureGridView()
    End Sub

    Private Sub FrmProdSummary_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        rtpTimeFrom.Culture = New CultureInfo("en-gb")
        rtpTimeTo.Culture = New CultureInfo("en-gb")

        loadSummary()
        timeCalcuation()
        txtForNumber()
        txtForNumber()
        rgvSummary_Click(Me, Nothing)
        'rtpTimeFrom_TextChanged(Me, Nothing)
        'rtpTimeFrom_TextChanged(Me, Nothing)
        rtpTimeFrom_ValueChanged(Me, Nothing)
        ddlTLStat.Select()

    End Sub


    Private Sub loadSummary()

        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourly", HourlyStatType)
        rgvSummary.DataSource = Slipknot.dbSelect("SP_SelectProdSummaryProcessName")

    End Sub

    'Private Sub rtpTimeFrom_TextChanged(sender As Object, e As EventArgs) Handles rtpTimeFrom.TextChanged
    '    'Dim D1 As DateTime = rtpTimeFrom.Value
    '    'Dim D2 As DateTime = rtpTimeTo.Value
    '    'Dim ts As TimeSpan = D2 - D1
    '    'Dim result As Integer = ts.TotalMinutes

    '    'txtOptTime.Text = result
    '    timeCalcuation()
    'End Sub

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

    Private Sub txtNumPerson_TextChanged(sender As Object, e As EventArgs) Handles txtNumPerson.TextChanged
        If txtNumPerson.Text <> "" Then
            numOfPerson = txtNumPerson.Text
            txtForNumber()
        End If
    End Sub

    Private Sub txtStartup_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStartup.KeyPress, txtPlanDowntime.KeyPress, txtUnplanDowntime.KeyPress
        If Asc(e.KeyChar) <> 8 AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtNumPerson_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtNumPerson.KeyPress
        Dim DecimalSeparator As String = Application.CurrentCulture.NumberFormat.NumberDecimalSeparator
        e.Handled = Not (Char.IsDigit(e.KeyChar) Or Asc(e.KeyChar) = 8 Or (e.KeyChar = DecimalSeparator And sender.Text.IndexOf(DecimalSeparator) = -1))
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs)

        ddlTLStat.Text = ""
        ddlOptStat.Text = ""
        cmbOperator.Text = ""
        txtStartup.Text = ""
        txtPlanDowntime.Text = ""
        txtUnplanDowntime.Text = ""
        txtNumPerson.Text = ""

        ddlTLStat.Select()
    End Sub
    Private Sub txtCycleTime_TextChanged(sender As Object, e As EventArgs) Handles txtCycleTime.TextChanged, txtNumPerson.TextChanged, txtUnplanDowntime.TextChanged, txtGoodQty.TextChanged
        txtForNumber()
    End Sub

    Private Sub txtStartup_TextChanged(sender As Object, e As EventArgs) Handles txtStartup.TextChanged, txtGoodQty.TextChanged
        If txtAssyScrap.Text <> "" AndAlso txtPlanDowntime.Text <> "" AndAlso txtUnplanDowntime.Text <> "" Then
            txtForNumber()
        End If
    End Sub

    Private Sub txtPlanDowntime_TextChanged(sender As Object, e As EventArgs) Handles txtPlanDowntime.TextChanged, txtGoodQty.TextChanged
        If txtAssyScrap.Text <> "" AndAlso txtPlanDowntime.Text <> "" AndAlso txtUnplanDowntime.Text <> "" Then
            txtForNumber()
        End If
    End Sub

    Private Sub txtOptTime_TextChanged(sender As Object, e As EventArgs) Handles txtOptTime.TextChanged, txtGoodQty.TextChanged
        If Convert.ToInt32(txtOptTime.Text) <> 0 AndAlso txtAssyScrap.Text <> "" AndAlso txtPlanDowntime.Text <> "" AndAlso txtUnplanDowntime.Text <> "" Then
            txtForNumber()
        End If
    End Sub

    Private Sub lblProcessName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtOptTime.KeyDown, MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

        If e.KeyCode = Keys.Enter Then
            btnSaveSummary_Click(Me, Nothing)
        End If
    End Sub

    Private Sub btnSaveSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        Dim parameters As (name As String, value As Object)() = {
            ("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value),
            ("parTLStat", ddlTLStat.Text),
            ("parOperator", cmbOperator.Text),
            ("parOptStat", ddlOptStat.Text),
            ("parOperator2", cmbOperator2.Text),
            ("parOptStat2", ddlOptStat2.Text),
            ("parTimeFrom", rtpTimeFrom.Value),
            ("parTimeTo", rtpTimeTo.Value),
            ("parOptTime", txtOptTime.Text),
            ("parStartUp", txtStartup.Text),
            ("parGoodQty", txtGoodQty.Text),
            ("parPlannedDownTime", txtPlanDowntime.Text),
            ("parUnPlannedDownTime", If(txtUnplanDowntime.Text, 0)),
            ("parNumOfPersons", If(txtNumPerson.Text, 0)),
            ("parCycleTime", txtCycleTime.Text),
            ("parManSeconds", txtManSec.Text),
            ("parScrap", txtAssyScrap.Text),
            ("parEScrap", txtES.Text)
        }

        For Each param In parameters
            Slipknot.addParameter(param.name, param.value)
        Next

        Slipknot.dbAED("SP_UpdateProdSummary")
        forMessage.GetSuccessMsg("Save")
        globalVariables.lastDateEdited = DateTime.Now()
    End Sub


    Private Sub All_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUnplanDowntime.KeyDown, txtStartup.KeyDown, txtPlanDowntime.KeyDown, txtNumPerson.KeyDown, rtpTimeTo.KeyDown, rtpTimeFrom.KeyDown, rgvSummary.KeyDown, ddlTLStat.KeyDown, ddlOptStat.KeyDown, cmbOperator.KeyDown, cmbOperator2.KeyDown, btnSummary.KeyDown, txtES.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
    Private Function GetValueOrDefault(dataRow As DataRow, columnName As String, defaultValue As Object) As Object
        Return If(Not IsDBNull(dataRow.Item(columnName)), dataRow.Item(columnName), defaultValue)
    End Function

    Private Sub rgvSummary_Click(sender As Object, e As EventArgs) Handles rgvSummary.Click

        Slipknot.addParameter("parSummaryId", rgvSummary.CurrentRow.Cells("fldSummaryId").Value)
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyStatType", HourlyStatType)
        Dim summary As DataTable = Slipknot.dbSelect("SP_SelectProdSummaryData")
        Dim summaryDataRow As DataRow = summary.Rows(0)
        txtTeamLeader.Text = GetValueOrDefault(summaryDataRow, "fldTeamLeader", "")
        ddlTLStat.Text = GetValueOrDefault(summaryDataRow, "fldTLStat", "")
        cmbOperator.Text = GetValueOrDefault(summaryDataRow, "fldOperator", "")
        ddlOptStat.Text = GetValueOrDefault(summaryDataRow, "fldOptStat", "")
        cmbOperator2.Text = GetValueOrDefault(summaryDataRow, "fldOperator2", "")
        ddlOptStat2.Text = GetValueOrDefault(summaryDataRow, "fldOptStat2", "")
        txtGoodQty.Text = GetValueOrDefault(summaryDataRow, "fldGoodQty", 0)
        rtpTimeFrom.Value = GetValueOrDefault(summaryDataRow, "fldTimeFrom", DateTime.Now)
        rtpTimeTo.Value = GetValueOrDefault(summaryDataRow, "fldTimeTo", DateTime.Now)
        txtOptTime.Text = GetValueOrDefault(summaryDataRow, "fldOptTime", 0)
        txtNumPerson.Text = GetValueOrDefault(summaryDataRow, "fldNumOfPersons", 1.5)
        txtStartup.Text = GetValueOrDefault(summaryDataRow, "fldStartUp", 0)
        txtPlanDowntime.Text = GetValueOrDefault(summaryDataRow, "fldPlannedDownTime", 0)
        txtUnplanDowntime.Text = GetValueOrDefault(summaryDataRow, "fldUnPlannedDownTime", 0)
        txtCycleTime.Text = GetValueOrDefault(summaryDataRow, "fldCycleTime", 0)
        txtAssyScrap.Text = GetValueOrDefault(summaryDataRow, "fldScrap", 0)
        txtES.Text = GetValueOrDefault(summaryDataRow, "fldEScrap", "")

        txtForNumber()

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

        numOfPerson = If(Double.TryParse(txtNumPerson.Text, numOfPerson), numOfPerson, 0)
        txtManSec.Text = Math.Round(numOfPerson * Convert.ToDouble(txtCycleTime.Text), 2)
    End Sub

End Class
