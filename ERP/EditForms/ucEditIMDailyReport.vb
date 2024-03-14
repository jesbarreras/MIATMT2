Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class ucEditIMDailyReport

    Private drag As Boolean
    Private mousex As Integer
    Private mousey As Integer
    Private Sub ucEditIMDailyReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeThemeUC(Me)

        'readyGridManpower()
        'readyGridDefects()
        'readyGridHourlyMonitoring()
        'readyGridOthDetails()
        'readyGridLotNo()
    End Sub

    'Private Sub readyGridManpower()

    '    Dim fldId As New GridViewDecimalColumn("ID")
    '    fldId.FieldName = "fldId"
    '    fldId.IsVisible = False
    '    gvManpower.Columns.Add(fldId)

    '    Dim fldMainId As New GridViewDecimalColumn("Main ID")
    '    fldMainId.FieldName = "fldMainId"
    '    fldMainId.IsVisible = False
    '    gvManpower.Columns.Add(fldMainId)

    '    Dim fldShift As New GridViewTextBoxColumn("Shift")
    '    fldShift.FieldName = "fldShift"
    '    fldShift.Width = 120
    '    gvManpower.Columns.Add(fldShift)

    '    Dim emp As New GridViewTextBoxColumn("Name of Employee")
    '    emp.FieldName = "emp"
    '    emp.Width = 300
    '    gvManpower.Columns.Add(emp)

    '    Dim fldStatus As New GridViewCheckBoxColumn("Status")
    '    fldStatus.FieldName = "fldStatus"
    '    fldStatus.Width = 90
    '    gvManpower.Columns.Add(fldStatus)

    '    Dim fldLTPStart As New GridViewTimeSpanColumn("From")
    '    fldLTPStart.FieldName = "fldLTPStart"
    '    fldLTPStart.Width = 90
    '    gvManpower.Columns.Add(fldLTPStart)

    '    Dim fldLTPEnd As New GridViewTimeSpanColumn("To")
    '    fldLTPEnd.FieldName = "fldLTPEnd"
    '    fldLTPEnd.Width = 90
    '    gvManpower.Columns.Add(fldLTPEnd)

    '    Dim fldOPRTime As New GridViewDecimalColumn("Operation Time")
    '    fldOPRTime.FieldName = "fldOPRTime"
    '    fldOPRTime.Width = 150
    '    gvManpower.Columns.Add(fldOPRTime)

    '    Dim fldInteruptTime As New GridViewDecimalColumn("Interruption Time")
    '    fldInteruptTime.FieldName = "fldInteruptTime"
    '    fldInteruptTime.Width = 150
    '    gvManpower.Columns.Add(fldInteruptTime)

    '    Dim fldNoOfPersons As New GridViewDecimalColumn("No. of Persons")
    '    fldNoOfPersons.FieldName = "fldNoOfPersons"
    '    fldNoOfPersons.Width = 140
    '    gvManpower.Columns.Add(fldNoOfPersons)

    '    Dim fldGoodQty As New GridViewDecimalColumn("Good Qty")
    '    fldGoodQty.FieldName = "fldGoodQty"
    '    fldGoodQty.Width = 120
    '    gvManpower.Columns.Add(fldGoodQty)

    '    Dim fldAssyScrapQty As New GridViewDecimalColumn("Assembly Scrap")
    '    fldAssyScrapQty.FieldName = "fldAssyScrapQty"
    '    fldAssyScrapQty.Width = 120
    '    gvManpower.Columns.Add(fldAssyScrapQty)

    '    Dim fldSample1Qty As New GridViewDecimalColumn("Sample (QA/QC)")
    '    fldSample1Qty.FieldName = "fldSample1Qty"
    '    fldSample1Qty.Width = 130
    '    gvManpower.Columns.Add(fldSample1Qty)

    '    Dim fldSample2Qty As New GridViewDecimalColumn("Sample (Eng)")
    '    fldSample2Qty.FieldName = "fldSample2Qty"
    '    fldSample2Qty.Width = 130
    '    gvManpower.Columns.Add(fldSample2Qty)

    '    gvManpower.ReadOnly = True
    '    gvManpower.AllowAddNewRow = False
    '    gvManpower.AllowDeleteRow = False
    '    gvManpower.EnableFiltering = True
    '    gvManpower.ShowFilteringRow = False
    '    gvManpower.ShowGroupPanel = False
    '    gvManpower.MultiSelect = False
    '    gvManpower.EnableSorting = False

    '    gvManpower.TableElement.RowHeight = 25
    'End Sub

    'Private Sub readyGridDefects()

    '    Dim fldId As New GridViewDecimalColumn("ID")
    '    fldId.FieldName = "fldId"
    '    fldId.IsVisible = False
    '    gvDefects.Columns.Add(fldId)

    '    Dim fldMainId As New GridViewDecimalColumn("Main ID")
    '    fldMainId.FieldName = "fldMainId"
    '    fldMainId.IsVisible = False
    '    gvDefects.Columns.Add(fldMainId)

    '    Dim fldType As New GridViewDecimalColumn("Type")
    '    fldType.FieldName = "fldType"
    '    fldType.Width = 100
    '    gvDefects.Columns.Add(fldType)

    '    Dim fldDefects As New GridViewTextBoxColumn("Defects")
    '    fldDefects.FieldName = "fldDefects"
    '    fldDefects.Width = 140
    '    gvDefects.Columns.Add(fldDefects)

    '    Dim fldShift1 As New GridViewDecimalColumn("1st Shift")
    '    fldShift1.FieldName = "fldShift1"
    '    fldShift1.Width = 80
    '    gvDefects.Columns.Add(fldShift1)

    '    Dim fldShift2 As New GridViewDecimalColumn("2nd Shift")
    '    fldShift2.FieldName = "fldShift2"
    '    fldShift2.Width = 80
    '    gvDefects.Columns.Add(fldShift2)

    '    Dim fldShift3 As New GridViewDecimalColumn("3rd Shift")
    '    fldShift3.FieldName = "fldShift3"
    '    fldShift3.Width = 80
    '    gvDefects.Columns.Add(fldShift3)

    '    gvDefects.ReadOnly = True
    '    gvDefects.AllowAddNewRow = False
    '    gvDefects.AllowDeleteRow = False
    '    gvDefects.EnableFiltering = True
    '    gvDefects.ShowFilteringRow = False
    '    gvDefects.ShowGroupPanel = False
    '    gvDefects.MultiSelect = False
    '    gvDefects.EnableSorting = False

    '    gvDefects.TableElement.RowHeight = 25

    'End Sub

    'Private Sub readyGridHourlyMonitoring()

    '    Dim fldId As New GridViewDecimalColumn("ID")
    '    fldId.FieldName = "fldId"
    '    fldId.IsVisible = False
    '    gvHourlyMonitoring.Columns.Add(fldId)

    '    Dim fldMainId As New GridViewDecimalColumn("Main ID")
    '    fldMainId.FieldName = "fldMainId"
    '    fldMainId.IsVisible = False
    '    gvHourlyMonitoring.Columns.Add(fldMainId)

    '    Dim fldShift As New GridViewTextBoxColumn("Shift")
    '    fldShift.FieldName = "fldShift"
    '    fldShift.Width = 100
    '    gvHourlyMonitoring.Columns.Add(fldShift)

    '    Dim fldTimeStart As New GridViewTimeSpanColumn("From")
    '    fldTimeStart.FieldName = "fldTimeStart"
    '    fldTimeStart.Width = 90
    '    gvHourlyMonitoring.Columns.Add(fldTimeStart)

    '    Dim fldTimeEnd As New GridViewTimeSpanColumn("To")
    '    fldTimeEnd.FieldName = "fldTimeEnd"
    '    fldTimeEnd.Width = 90
    '    gvHourlyMonitoring.Columns.Add(fldTimeEnd)

    '    Dim fldPlan As New GridViewDecimalColumn("Plan")
    '    fldPlan.FieldName = "fldPlan"
    '    fldPlan.Width = 80
    '    gvHourlyMonitoring.Columns.Add(fldPlan)

    '    Dim fldActual As New GridViewDecimalColumn("Actual")
    '    fldActual.FieldName = "fldActual"
    '    fldActual.Width = 80
    '    gvHourlyMonitoring.Columns.Add(fldActual)

    '    Dim fldDeviation As New GridViewDecimalColumn("Deviation")
    '    fldDeviation.FieldName = "fldDeviation"
    '    fldDeviation.Width = 80
    '    gvHourlyMonitoring.Columns.Add(fldDeviation)

    '    Dim checkedBy As New GridViewTextBoxColumn("Checked By")
    '    checkedBy.FieldName = "checkedBy"
    '    checkedBy.Width = 100
    '    gvHourlyMonitoring.Columns.Add(checkedBy)

    '    gvHourlyMonitoring.ReadOnly = True
    '    gvHourlyMonitoring.AllowAddNewRow = False
    '    gvHourlyMonitoring.AllowDeleteRow = False
    '    gvHourlyMonitoring.EnableFiltering = True
    '    gvHourlyMonitoring.ShowFilteringRow = False
    '    gvHourlyMonitoring.ShowGroupPanel = False
    '    gvHourlyMonitoring.MultiSelect = False
    '    gvHourlyMonitoring.EnableSorting = False

    '    gvHourlyMonitoring.TableElement.RowHeight = 25
    'End Sub

    'Private Sub readyGridOthDetails()

    '    Dim fldId As New GridViewDecimalColumn("ID")
    '    fldId.FieldName = "fldId"
    '    fldId.IsVisible = False
    '    gvOthDetails.Columns.Add(fldId)

    '    Dim fldMainId As New GridViewDecimalColumn("Main ID")
    '    fldMainId.FieldName = "fldMainId"
    '    fldMainId.IsVisible = False
    '    gvOthDetails.Columns.Add(fldMainId)

    '    Dim fldContent As New GridViewTextBoxColumn("Other Details")
    '    fldContent.FieldName = "fldContent"
    '    fldContent.Width = 400
    '    gvOthDetails.Columns.Add(fldContent)

    '    gvOthDetails.ReadOnly = True
    '    gvOthDetails.AllowAddNewRow = False
    '    gvOthDetails.AllowDeleteRow = False
    '    gvOthDetails.EnableFiltering = True
    '    gvOthDetails.ShowFilteringRow = False
    '    gvOthDetails.ShowGroupPanel = False
    '    gvOthDetails.MultiSelect = False
    '    gvOthDetails.EnableSorting = False

    '    gvOthDetails.TableElement.RowHeight = 25
    'End Sub

    'Private Sub readyGridLotNo()

    '    Dim fldId As New GridViewDecimalColumn("ID")
    '    fldId.FieldName = "fldId"
    '    fldId.IsVisible = False
    '    gvRMLotNo.Columns.Add(fldId)

    '    Dim fldMainId As New GridViewDecimalColumn("Main ID")
    '    fldMainId.FieldName = "fldMainId"
    '    fldMainId.IsVisible = False
    '    gvRMLotNo.Columns.Add(fldMainId)

    '    Dim fldShift As New GridViewTextBoxColumn("Shift")
    '    fldShift.FieldName = "fldShift"
    '    fldShift.Width = 120
    '    gvRMLotNo.Columns.Add(fldShift)

    '    Dim fldDate As New GridViewDateTimeColumn("Date")
    '    fldDate.FieldName = "fldDate"
    '    fldDate.Width = 100
    '    fldDate.Format = DateTimePickerFormat.Custom
    '    fldDate.CustomFormat = "MMM dd, yyyy"
    '    gvRMLotNo.Columns.Add(fldDate)
    '    gvRMLotNo.Columns("fldDate").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldStartBoxNo As New GridViewTextBoxColumn("Start Box No.")
    '    fldStartBoxNo.FieldName = "fldStartBoxNo"
    '    fldStartBoxNo.Width = 130
    '    gvRMLotNo.Columns.Add(fldStartBoxNo)

    '    Dim fldEndBoxNo As New GridViewTextBoxColumn("End Box No.")
    '    fldEndBoxNo.FieldName = "fldEndBoxNo"
    '    fldEndBoxNo.Width = 130
    '    gvRMLotNo.Columns.Add(fldEndBoxNo)

    '    Dim fldItem1 As New GridViewTextBoxColumn("")
    '    fldItem1.HeaderText = String.Empty
    '    fldItem1.FieldName = "fldItem1"
    '    fldItem1.Width = 300
    '    gvRMLotNo.Columns.Add(fldItem1)

    '    Dim fldItem2 As New GridViewTextBoxColumn("")
    '    fldItem2.HeaderText = String.Empty
    '    fldItem2.FieldName = "fldItem2"
    '    fldItem2.Width = 300
    '    gvRMLotNo.Columns.Add(fldItem2)

    '    Dim fldItem3 As New GridViewTextBoxColumn("")
    '    fldItem3.HeaderText = String.Empty
    '    fldItem3.FieldName = "fldItem3"
    '    fldItem3.Width = 300
    '    gvRMLotNo.Columns.Add(fldItem3)

    '    gvRMLotNo.ReadOnly = True
    '    gvRMLotNo.AllowAddNewRow = False
    '    gvRMLotNo.AllowDeleteRow = False
    '    gvRMLotNo.EnableFiltering = True
    '    gvRMLotNo.ShowFilteringRow = False
    '    gvRMLotNo.ShowGroupPanel = False
    '    gvRMLotNo.MultiSelect = False
    '    gvRMLotNo.EnableSorting = False

    '    gvRMLotNo.TableElement.RowHeight = 25

    'End Sub

    Private Sub btnAddManpower_Click(sender As Object, e As EventArgs)

        Dim mousePosition As Point
        mousePosition = Cursor.Position

        XpointMain = mousePosition.X
        YpointMain = mousePosition.Y

        frmDRAddManpower.Show(Me)

    End Sub

    Private Sub btnAddDefect_Click(sender As Object, e As EventArgs)

        Dim mousePosition As Point
        mousePosition = Cursor.Position

        XpointMain = mousePosition.X
        YpointMain = mousePosition.Y

        frmDRaddDefects.Show(Me)

    End Sub

    Private Sub btnAddMaterial_Click(sender As Object, e As EventArgs) Handles btnAddMaterial.Click

        Dim mousePosition As Point
        mousePosition = Cursor.Position

        XpointMain = mousePosition.X
        YpointMain = mousePosition.Y

        FrmDRaddMonitoring.Show(Me)

    End Sub

    Private Sub btnAddOtherDetails_Click(sender As Object, e As EventArgs)
        Dim mousePosition As Point
        mousePosition = Cursor.Position

        XpointMain = mousePosition.X
        YpointMain = mousePosition.Y

        FrmDRAddOthDetails.Show(Me)
    End Sub

    Private Sub btnAddRWLot_Click(sender As Object, e As EventArgs) Handles btnAddRWLot.Click
        Dim mousePosition As Point
        mousePosition = Cursor.Position

        XpointMain = mousePosition.X
        YpointMain = mousePosition.Y

        FrmDRAddRmLot.Show(Me)
    End Sub

    Private Sub btnAddHeader_Click(sender As Object, e As EventArgs) Handles btnAddHeader.Click
        Dim mousePosition As Point
        mousePosition = Cursor.Position

        XpointMain = mousePosition.X
        YpointMain = mousePosition.Y

        FrmDRAddLotHeader.Show(Me)
    End Sub

    Public Sub addLotHeader()
        'gvRMLotNo.Columns.Clear()

    End Sub

End Class


