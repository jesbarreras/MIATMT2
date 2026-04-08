Public Class ucUrethane

    Dim currentRow As Integer

    Public tableSchema, tableSchema2 As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Private forStat, forStock As GetRgvData
    Private forOt As ForOverTime
    Private ForBSS As ForProdOutBSS
    Private forEnabler As InputEnabler
    Private forAutoStock As forAutoStock
    Private forEdit As EdiyHourly
    Dim tmtLine As String
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema()
        tableSchema2 = New TableSchema()


        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldTmtHourlyId", .Width = 35, .IsVisible = False, .isPinned = True},
            New TableColumn() With {.ColumnName = "SID", .FieldName = "fldSID", .Width = 130, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Box Number", .FieldName = "fldStockNum", .Width = 130, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Shift", .FieldName = "fldShift", .Width = 130, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Plan", .FieldName = "fldPlan", .Width = 50, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Actual", .FieldName = "fldActual", .Width = 50, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Deviation (+ / -)", .FieldName = "fldDeviation", .Width = 135, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Checked By: (TL)", .FieldName = "fldCheckedBy", .Width = 130, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Remarks", .FieldName = "fldRemarks", .Width = 220, .IsVisible = True, .IsReadOnly = True}
        })

        tableSchema2.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldId", .Width = 35, .IsVisible = False, .isPinned = True},
            New TableColumn() With {.ColumnName = "Stock Number", .FieldName = "fldStockNum", .Width = 130, .IsVisible = True, .IsReadOnly = True}
        })

        readyGrid()

        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo()
        forOt = New ForOverTime()
        ForBSS = New ForProdOutBSS
        forEnabler = New InputEnabler(rgvHourlyStat, txtActual, txtStockNumber, txtDefaultBarcode, ddlCheckedBy, btnAdd, cbddbEdit)
        forAutoStock = New forAutoStock(txtStockNumber, txtActual)

        ForBSS.ReloadTable("URETHANE", rgvHourlyStat, 0, "SP_SelectProdOutputHourlyStat")

        Slipknot.addParameter("parHourlyType", "URETHANE")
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

    Private Sub ucUrethane_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FrmProdNewLineBase.Text = "XRAY FORM"
        HourlyStatType = "URETHANE"

        rgvHourlyStat_Click(Me, Nothing)
        mcbTimeShift.Text = rgvHourlyStat.CurrentRow.Cells("fldShift").Value.ToString()
        hourlyIdUrethane = rgvHourlyStat.CurrentRow.Cells("fldTmtHourlyId").Value

        txtActual.Text = ""
        ddlCheckedBy.Text = ""
        txtBarcode.Text = ""
        txtActual.Select()
        tmtLine = globalVariables.tmtLine

    End Sub
    Private Sub rgvHourlyStat_Click(sender As Object, e As EventArgs) Handles rgvHourlyStat.Click
        HourlyStatType = "URETHANE"
        mcbTimeShift.Text = rgvHourlyStat.CurrentRow.Cells("fldShift").Value.ToString()
        hourlyIdUrethane = rgvHourlyStat.CurrentRow.Cells("fldTmtHourlyId").Value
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
    Private Sub btnEditHourlyStat_Click(sender As Object, e As EventArgs) Handles btnEditHourlyStat.Click
        forEdit = New EdiyHourly(rgvHourlyStat, rgvStock)

        HourlyStatType = "URETHANE"
        ProdEdit = "UrethaneHourlyEdit"
        labelChange = "Stock Number"

        forEdit.Edithourly()

        FrmProdOutputEdit.Text = "EDIT HOURLY DATA SECTION"
        FrmProdOutputEdit.ShowDialog(Me)

        ForBSS.ReloadTable("URETHANE", rgvHourlyStat, rgvHourlyStat.CurrentRow.Index, "SP_SelectProdOutputHourlyStat")
        rgvHourlyStat_Click(Me, Nothing)

    End Sub
    Private Sub btnDeleteLateOverTime_Click(sender As Object, e As EventArgs) Handles btnDeleteLateOT.Click
        HourlyStatType = "URETHANE"
        forOt.overTime("3", rgvHourlyStat.Rows.Count - 1, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "del", rlOvertimeCount)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub

    Private Sub btnDeleteEarlyOverTime_Click(sender As Object, e As EventArgs) Handles btnDeleteEarlyOT.Click
        HourlyStatType = "URETHANE"
        forOt.overTime("1", 0, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "del", rlOvertimeCount)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub

    Private Sub btnLotAdd_Click(sender As Object, e As EventArgs) Handles btnLotAdd.Click
        HourlyStatType = "URETHANE"
        FrmProdAllLotNo.ShowDialog(Me)
    End Sub

    Private Sub btnEarlyOvertime_Click(sender As Object, e As EventArgs) Handles btnEarlyOT.Click
        HourlyStatType = "URETHANE"
        forOt.overTime("1", 0, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "add", rlOvertimeCount)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub

    Private Sub btnLateOvertime_Click(sender As Object, e As EventArgs) Handles btnLateOT.Click
        HourlyStatType = "URETHANE"
        forOt.overTime("3", rgvHourlyStat.Rows.Count - 1, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "add", rlOvertimeCount)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub
    Private Sub btnSummary_Click(sender As Object, e As EventArgs) Handles btnSummary.Click
        HourlyStatType = "URETHANE"
        FrmProdSummary.ShowDialog(Me)
    End Sub

    Private Sub btnDefects2_Click(sender As Object, e As EventArgs) Handles btnDefects2.Click
        HourlyStatType = "URETHANE"
        FrmProdDefects.ShowDialog(Me)
    End Sub

    Private Sub btnPlan_Click(sender As Object, e As EventArgs) Handles btnPlan.Click
        HourlyStatType = "URETHANE"
        frmProdPlanTemplate.ShowDialog(Me)
        ForBSS.ReloadNewPlan(rgvHourlyStat)
    End Sub
    Private Sub btnOtherDetails_Click(sender As Object, e As EventArgs) Handles btnOtherDetails.Click
        HourlyStatType = "URETHANE"
        FrmProdLotOtherDetails.ShowDialog(Me)
    End Sub

    Private Sub btnRemarks2_Click(sender As Object, e As EventArgs) Handles btnRemarks2.Click
        HourlyStatType = "URETHANE"
        FrmProdProcessRemarks.ShowDialog(Me)
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click

        If tmtLine = "TMT003 Line 1" Or tmtLine = "TMT003 Line 2" Then
            globalVariables.reportType = "UrethaneOvenCuring"
        Else
            globalVariables.reportType = "Urethane Line 3"
        End If

        HourlyStatType = "URETHANE"
        hourlyType = "OVEN CURING"
        Dim frm As New FrmReport
        frm.Show()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        HourlyStatType = "URETHANE"
        ForBSS.addStat(txtActual, rgvHourlyStat, ddlCheckedBy.Text, "", txtBarcode.Text + txtDefaultBarcode.Text, txtStockNumber.Text)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub


    'Textbox and DropDown Keydown / Keypress
    Private Sub txtActual_KeyDown(sender As Object, e As KeyEventArgs) Handles txtActual.KeyDown, ddlCheckedBy.KeyDown, txtStockNumber.KeyDown, txtBarcode.KeyDown, txtDefaultBarcode.KeyDown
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

    End Sub
End Class
