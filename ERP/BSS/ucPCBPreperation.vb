Public Class ucPCBPreperation
    Dim btnClicked = "NotAdd"
    Dim Reload = "NotReload"
    Dim rowIndex As Integer
    Dim dataRowCheck As DataTable
    Dim getValue As DataTable
    Dim con As Boolean
    Dim overtimeType As String

    Dim LotCount, MagazineCount, HourlyCount As Integer
    Dim currentMagazineId As Integer = 0


    Public tableSchema, tableSchema2 As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Private forStat, forStock As GetRgvData
    Private forOt As ForOverTime
    Private ForBSS As ForProdOutBSS
    Private forEnabler As InputEnabler
    Private forAutoStock As forAutoStock

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()
        tableSchema = New TableSchema()
        tableSchema2 = New TableSchema()
        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldTmtHourlyId", .Width = 35, .IsVisible = False, .isPinned = True},
            New TableColumn() With {.ColumnName = "SID", .FieldName = "fldSID", .Width = 130, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Box Number", .FieldName = "fldMagNum", .Width = 130, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Shift", .FieldName = "fldShift", .Width = 130, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Plan", .FieldName = "fldPlan", .Width = 50, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Actual", .FieldName = "fldActual", .Width = 50, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Deviation (+ / -)", .FieldName = "fldDeviation", .Width = 135, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Checked By: (TL)", .FieldName = "fldCheckedBy", .Width = 130, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Remarks", .FieldName = "fldRemarks", .Width = 220, .IsVisible = True, .IsReadOnly = True}
        })

        tableSchema2.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldMNumId", .Width = 35, .IsVisible = False, .isPinned = True},
            New TableColumn() With {.ColumnName = "Magazine Number", .FieldName = "fldMagNum", .Width = 130, .IsVisible = True, .IsReadOnly = True}
        })

        readyGrid()

        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo()
        forOt = New ForOverTime()
        ForBSS = New ForProdOutBSS
        forEnabler = New InputEnabler(rgvHourlyStat, txtActual, txtMagazine, ddlRemarks, ddlCheckedBy, btnAdd, cbddbEdit)
        forAutoStock = New forAutoStock(txtMagazine, txtActual)

        ForBSS.ReloadTable("PCB", rgvHourlyStat, 0, "SP_SelectProdOutputHourlyStat")
        'Dim dt As New DataTable
        'dt = Slipknot.dbSelect("SP_SelectProdOutputHourlyStat")
        'rgvHourlyStat.DataSource = dt
        'ForBSS.countOverTime(rlOvertimeCount)

        Slipknot.addParameter("parHourlyType", "PCB")
        Slipknot.addParameter("parType", "CheckBy")
        Dim CheckedBy As DataTable = Slipknot.dbSelect("SP_SelectProdOutputLoadDropDown")

        Slipknot.addParameter("parHourlyType", "PCB")
        Slipknot.addParameter("parType", "Remarks")
        Dim Remarks As DataTable = Slipknot.dbSelect("SP_SelectProdOutputLoadDropDown")

        employeeLeader.LoadDropDown(ddlCheckedBy, CheckedBy, "fldCheckedBy", "fldCheckedBy")
        employeeLeader.LoadDropDown(ddlRemarks, Remarks, "fldRemarks", "fldRemarks")



    End Sub

    Private Sub readyGrid()
        Dim hourlyGridViewManager As New GridViewManager(rgvHourlyStat, tableSchema)
        hourlyGridViewManager.ConfigureGridView()

        Dim magazineGridViewManager As New GridViewManager(rgvMagazine, tableSchema2)
        magazineGridViewManager.ConfigureGridView()
    End Sub

    Private Sub ucPCBPreperation_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        FrmProdNewLineBase.Text = "PCB PREPERATION FORM"
        HourlyStatType = "PCB"

        LoadMagazine()

        rgvHourlyStat_Click(Me, Nothing)

        txtActual.Text = ""
        ddlCheckedBy.Text = ""
        ddlRemarks.Text = ""
        txtActual.Select()

    End Sub

    Private Sub LoadMagazine()
        Slipknot.addParameter("parID", rgvHourlyStat.CurrentRow.Cells("fldTmtHourlyId").Value)
        rgvMagazine.DataSource = Slipknot.dbSelect("SP_SelectHourlyMagazine")
    End Sub
    Private Sub rgvHourlyStat_Click(sender As Object, e As EventArgs) Handles rgvHourlyStat.Click
        HourlyStatType = "PCB"
        mcbTimeShift.Text = rgvHourlyStat.CurrentRow.Cells("fldShift").Value.ToString()
        hourlyIdPCB = rgvHourlyStat.CurrentRow.Cells("fldTmtHourlyId").Value

        If forEnabler IsNot Nothing Then
            forEnabler.EnableInputs()
        End If

        forAutoStock.GetPreviousActual(rgvHourlyStat, "fldMagNum")

        LoadMagazine()

        txtActual.Text = ""
        txtActual.Select()

    End Sub

    'All the menu click function

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        rgvHourlyStat_Click(Me, Nothing)
    End Sub
    Private Sub btnEditHourlyStat_Click(sender As Object, e As EventArgs) Handles btnEditHourlyStat.Click

        forStat = New GetRgvData(rgvHourlyStat)
        forStock = New GetRgvData(rgvMagazine)
        Dim row As Integer = rgvHourlyStat.CurrentRow.Index - 1

        HourlyStatType = "PCB"
        ProdEdit = "PCBHourlyEdit"

        shiftId = forStat.getRgvRow("fldSID")
        shift2 = forStat.getRgvRow("fldShift")
        actuall = forStat.getRgvRow("fldActual")
        previousAct = If(row < 0, 0, rgvHourlyStat.Rows(row).Cells("fldActual").Value)
        checkby2 = forStat.getRgvRow("fldCheckedBy")
        remarks = forStat.getRgvRow("fldRemarks")
        hourlyId = forStat.getRgvRow("fldTmtHourlyId")
        PreviousStocks = forStock.getRgvRow("fldMagNum")
        StockId = forStock.getRgvRow("fldMNumId")


        FrmProdOutputEdit.Text = "EDIT HOURLY DATA SECTION"
        FrmProdOutputEdit.ShowDialog(Me)

        ForBSS.ReloadTable("PCB", rgvHourlyStat, rgvHourlyStat.CurrentRow.Index, "SP_SelectProdOutputHourlyStat")

        rgvHourlyStat_Click(Me, Nothing)

    End Sub

    Private Sub btnDeleteLateOverTime_Click(sender As Object, e As EventArgs) Handles btnDeleteLateOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "PCB"
        forOt.overTime("3", rgvHourlyStat.Rows.Count - 1, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "del", rlOvertimeCount)
        LoadMagazine()

    End Sub

    Private Sub btnDeleteEarlyOverTime_Click(sender As Object, e As EventArgs) Handles btnDeleteEarlyOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "PCB"
        forOt.overTime("1", 0, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "del", rlOvertimeCount)
        LoadMagazine()

    End Sub

    Private Sub btnEarlyOvertime_Click(sender As Object, e As EventArgs) Handles btnEarlyOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "PCB"
        forOt.overTime("1", 0, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "add", rlOvertimeCount)

    End Sub

    Private Sub btnLateOvertime_Click(sender As Object, e As EventArgs) Handles btnLateOT.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        HourlyStatType = "PCB"
        forOt.overTime("3", rgvHourlyStat.Rows.Count - 1, rgvHourlyStat.CurrentRow.Index, rgvHourlyStat, "add", rlOvertimeCount)

    End Sub

    Private Sub btnSumarry_Click(sender As Object, e As EventArgs) Handles btnSumarry.Click
        HourlyStatType = "PCB"
        FrmProdSummary.ShowDialog(Me)
    End Sub

    Private Sub btnDefects_Click(sender As Object, e As EventArgs) Handles btnDefects.Click
        HourlyStatType = "PCB"
        FrmProdDefects.ShowDialog(Me)
    End Sub

    Private Sub btnRemarks_Click(sender As Object, e As EventArgs) Handles btnRemarks.Click
        HourlyStatType = "PCB"
        FrmProdProcessRemarks.ShowDialog(Me)
    End Sub

    Private Sub btnLotDetails_Click(sender As Object, e As EventArgs) Handles btnLotDetails.Click
        HourlyStatType = "PCB"
        FrmProdLotOtherDetails.ShowDialog(Me)
    End Sub

    Private Sub btnPlanTemplate_Click(sender As Object, e As EventArgs) Handles btnPlanTemplate.Click
        HourlyStatType = "PCB"
        frmProdPlanTemplate.ShowDialog(Me)
        ForBSS.ReloadNewPlan(rgvHourlyStat)
    End Sub

    Private Sub btnView_Click(sender As Object, e As EventArgs) Handles btnView.Click

        globalVariables.reportType = "PCB"
        HourlyStatType = "PCB"
        Dim frm As New FrmReport
        frm.Show()

    End Sub

    Private Sub btnAddLot_Click(sender As Object, e As EventArgs) Handles btnAddLot.Click
        HourlyStatType = "PCB"
        FrmProdAllLotNo.ShowDialog(Me)
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        HourlyStatType = "PCB"
        ForBSS.addStat(txtActual, rgvHourlyStat, ddlCheckedBy.Text, "", ddlRemarks.Text, txtMagazine.Text)
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    End Sub

    'Textbox and DropDown Keydown / Keypress
    Private Sub txtActual_KeyDown(sender As Object, e As KeyEventArgs) Handles txtActual.KeyDown, ddlCheckedBy.KeyDown, txtMagazine.KeyDown, ddlRemarks.KeyDown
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
        HourlyStatType = "PCB"
        forAutoStock.txtactualChanged(e, rgvHourlyStat.CurrentRow.Cells("fldSID").Value, "fldMagNum", "main")
    End Sub


End Class
