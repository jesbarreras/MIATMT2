Public Class ucPostProcess

    Dim rowIndex As Integer
    Dim con As Boolean

    Dim dtHourly, dtStock As DataTable
    Dim currentRow, curentRow1 As Integer
    Dim overtimeType As String

    Public tableSchema, tableSchema2 As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Private forStat, forStock As GetRgvData
    Private forOt As ForOverTime
    Private ForBSS As ForProdOutBSS
    Private forEnabler As InputEnabler
    Private forAutoStock As forAutoStock
    Private forEdit As EdiyHourly
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema()
        tableSchema2 = New TableSchema()

        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldTmtHourlyId", .Width = 35, .IsVisible = False, .isPinned = True},
            New TableColumn() With {.ColumnName = "SID", .FieldName = "fldSID", .Width = 130, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Box Number", .FieldName = "fldStockNum", .Width = 130, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Shift", .FieldName = "fldShift", .Width = 130, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Plan", .FieldName = "fldPlan", .Width = 50, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Actual", .FieldName = "fldActual", .Width = 50, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Deviation (+ / -)", .FieldName = "fldDeviation", .Width = 135, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Checked By: (TL)", .FieldName = "fldCheckedBy", .Width = 130, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Remarks", .FieldName = "fldRemarks", .Width = 220, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True}
        })

        tableSchema2.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldId", .Width = 35, .IsVisible = False, .isPinned = False},
            New TableColumn() With {.ColumnName = "Stock Number", .FieldName = "fldStockNum", .Width = 130, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True}
        })

        readyGrid()

        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo()
        forOt = New ForOverTime()
        ForBSS = New ForProdOutBSS
        forEnabler = New InputEnabler(rgvHourlyStat, txtActual, txtBoxNo, txtDefaultBarcode, ddlCheckedBy, btnAdd, btnEdit)
        forAutoStock = New forAutoStock(txtBoxNo, txtActual)

        ForBSS.ReloadTable("POST", rgvHourlyStat, 0, "SP_SelectProdOutputHourlyStat")

        Slipknot.addParameter("parHourlyType", "POST")
        Slipknot.addParameter("parType", "CheckBy")
        Dim CheckedBy As DataTable = Slipknot.dbSelect("SP_SelectProdOutputLoadDropDown")

        employeeLeader.LoadDropDown(ddlCheckedBy, CheckedBy, "fldCheckedBy", "fldCheckedBy")

    End Sub

    Private Sub readyGrid()
        Dim hourlyGridViewManager As New GridViewManager(rgvHourlyStat, tableSchema)
        hourlyGridViewManager.ConfigureGridView()

        Dim stockGridViewManager As New GridViewManager(rgvStock, tableSchema2)
        stockGridViewManager.ConfigureGridView()
    End Sub
    Private Sub ucPostProcess_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FrmProdNewLineBase.Text = "POST PROCESS FORM"
        HourlyStatType = "POST"

        rgvHourlyStat_Click(Me, Nothing)
        mcbTimeShift.Text = rgvHourlyStat.CurrentRow.Cells("fldShift").Value.ToString()
        hourlyIdMiddle = rgvHourlyStat.CurrentRow.Cells("fldTmtHourlyId").Value

        txtActual.Text = ""
        ddlCheckedBy.Text = ""
        txtDefaultBarcode.Text = ""
        txtActual.Select()
    End Sub
    Private Sub rgvHourlyStat_Click(sender As Object, e As EventArgs) Handles rgvHourlyStat.Click

        HourlyStatType = "POST"
        mcbTimeShift.Text = rgvHourlyStat.CurrentRow.Cells("fldShift").Value.ToString()
        hourlyIdPost = rgvHourlyStat.CurrentRow.Cells("fldTmtHourlyId").Value

        If forEnabler IsNot Nothing Then
            forEnabler.EnableInputs()
        End If

        ForBSS.LoadStock(rgvHourlyStat, rgvStock)
        forAutoStock.GetPreviousActual(rgvHourlyStat, "fldStockNum")
        txtActual.Select()
    End Sub
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        rgvHourlyStat_Click(Me, Nothing)
    End Sub
    Private Sub btnEditHourly_Click(sender As Object, e As EventArgs) Handles btnEditHourly.Click
        forEdit = New EdiyHourly(rgvHourlyStat, rgvStock)

        HourlyStatType = "POST"
        ProdEdit = "PostHourlyEdit"
        labelChange = "Box Number"

        forEdit.Edithourly()

        FrmProdOutputEdit.Text = "EDIT HOURLY DATA SECTION"
        FrmProdOutputEdit.ShowDialog(Me)

        ForBSS.ReloadTable("POST", rgvHourlyStat, rgvHourlyStat.CurrentRow.Index, "SP_SelectProdOutputHourlyStat")
        rgvHourlyStat_Click(Me, Nothing)
    End Sub

    Private Sub btnDeleteLateOverTime_Click(sender As Object, e As EventArgs) Handles btnDeleteLateOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "POST"
        forOt.overTime("3", rgvHourlyStat.Rows.Count - 1, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "del", rlOvertimeCount)
    End Sub

    Private Sub btnDeleteEarlyOverTime_Click(sender As Object, e As EventArgs) Handles btnDeleteEarlyOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "POST"
        forOt.overTime("1", 0, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "del", rlOvertimeCount)
    End Sub
    Private Sub btnLotAdd_Click(sender As Object, e As EventArgs) Handles btnLotAdd.Click
        HourlyStatType = "POST"
        FrmProdAllLotNo.ShowDialog(Me)
    End Sub

    Private Sub btnEarlyOvertime_Click(sender As Object, e As EventArgs) Handles btnEarlyOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "POST"
        forOt.overTime("1", 0, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "add", rlOvertimeCount)
    End Sub

    Private Sub btnLateOvertime_Click(sender As Object, e As EventArgs) Handles btnLateOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "POST"
        forOt.overTime("3", rgvHourlyStat.Rows.Count - 1, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "add", rlOvertimeCount)
    End Sub
    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        HourlyStatType = "POST"
        FrmProdSummaryMiddlePost.ShowDialog(Me)
    End Sub

    Private Sub btnDefects2_Click(sender As Object, e As EventArgs) Handles btnDefects2.Click
        HourlyStatType = "POST"
        FrmProdDefects.ShowDialog(Me)
    End Sub

    Private Sub btnPlan_Click(sender As Object, e As EventArgs) Handles btnPlan.Click
        HourlyStatType = "POST"
        frmProdPlanTemplate.ShowDialog(Me)
        ForBSS.ReloadNewPlan(rgvHourlyStat)
    End Sub

    Private Sub btnOtherDetails_Click(sender As Object, e As EventArgs) Handles btnOtherDetails.Click
        HourlyStatType = "POST"
        FrmProdLotOtherDetails.ShowDialog(Me)
    End Sub

    Private Sub btnRemarks2_Click(sender As Object, e As EventArgs) Handles btnRemarks2.Click
        HourlyStatType = "POST"
        FrmProdProcessRemarks.ShowDialog(Me)
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        globalVariables.reportType = "MiddlePost"
        HourlyStatType = "POST"
        Dim frm As New FrmReport
        frm.Show()
    End Sub
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        HourlyStatType = "POST"
        ForBSS.addStat(txtActual, rgvHourlyStat, ddlCheckedBy.Text, "", txtBarcode.Text + txtDefaultBarcode.Text, txtDefaultBoxNo.Text + txtBoxNo.Text.ToUpper)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub


    'Textbox and DropDown Keydown / Keypress
    Private Sub txtActual_KeyDown(sender As Object, e As KeyEventArgs) Handles txtActual.KeyDown, ddlCheckedBy.KeyDown, txtBoxNo.KeyDown, txtBarcode.KeyDown, txtDefaultBarcode.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnAdd_Click(Me, Nothing)
        End If
    End Sub
    Private Sub txtActual_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtActual.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub
    Private Sub txtActual_TextChanged(sender As Object, e As EventArgs) Handles txtActual.TextChanged
        HourlyStatType = "POST"
        forAutoStock.GetPreviousActual(rgvHourlyStat, "fldStockNum")

        If txtActual.Text.Length >= 0 AndAlso txtActual.Text.Length <= 4 Then
            Dim actualValue As Integer
            If Integer.TryParse(txtActual.Text, actualValue) Then
                Dim calculator As New BoxNumberCalculator()
                txtBoxNo.Text = calculator.CalculateBoxNumbers(actualValue, 48)
            Else
                txtBoxNo.Text = ""
            End If
        End If
    End Sub
End Class
