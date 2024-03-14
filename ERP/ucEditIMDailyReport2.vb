Imports System.ComponentModel
Imports Telerik.Reporting
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Docking

Public Class ucEditIMDailyReport2

    Private dtManpower As DataTable
    Private dtDefects As DataTable
    Private dtMaterialScrap As DataTable
    Private dtDisposal As DataTable
    Private dtOthDetails As DataTable
    Private dtLotNo As DataTable
    Private dtComponentScrap As DataTable

    Private Sub ucTest_Load(sender As Object, e As EventArgs) Handles Me.Load
        Slipknot.changeThemeUC(Me)

        dtpDate.Format = DateTimePickerFormat.Custom
        dtpDate.CustomFormat = "MMM dd, yyyy"
        dtpDate.Value = Today

        loadItemCode()
        loadMachine()
        loadLines()

        readyGridManpower()
        readyGridDefects()
        readyGridMaterialScrap()
        readyGridDisposal()
        readyGridOthDetails()
        readyGridLotNo()

        loadRM1()
        loadRM2()
        loadRM3()

        loadheader()
        bwLoadManpower.RunWorkerAsync()

        'bwLoadDefects.RunWorkerAsync()

        bwLoadMaterialScrap.RunWorkerAsync()
        bwLoadDisposal.RunWorkerAsync()
        bwLoadOthDetails.RunWorkerAsync()
        bwLoadLotNo.RunWorkerAsync()

        getRMHeader()
    End Sub

    Private Sub readyGridManpower()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvManpower.Columns.Add(fldId)

        Dim fldMainId As New GridViewDecimalColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvManpower.Columns.Add(fldMainId)

        Dim fldShift As New GridViewComboBoxColumn("Shift")
        fldShift.FieldName = "fldShift"
        fldShift.Width = 120
        fldShift.DataSource = New [String]() {"1st Shift", "2nd Shift", "3rd Shift"}
        gvManpower.Columns.Add(fldShift)

        Dim emp As New GridViewTextBoxColumn("Name of Employee")
        emp.FieldName = "fldEmpNo"
        emp.Width = 300
        gvManpower.Columns.Add(emp)

        Dim fldStatus As New GridViewCheckBoxColumn("Status")
        fldStatus.FieldName = "fldStatus"
        fldStatus.Width = 90
        gvManpower.Columns.Add(fldStatus)

        Dim fldLTPStart As New GridViewTimeSpanColumn("From")
        fldLTPStart.FieldName = "fldLTPStart"
        fldLTPStart.Width = 90
        fldLTPStart.Format = "HH:mm"
        fldLTPStart.FormatString = "HH:mm"
        gvManpower.Columns.Add(fldLTPStart)

        Dim fldLTPEnd As New GridViewTimeSpanColumn("To")
        fldLTPEnd.FieldName = "fldLTPEnd"
        fldLTPEnd.Width = 90
        fldLTPEnd.Format = "HH:mm"
        fldLTPEnd.FormatString = "HH:mm"
        gvManpower.Columns.Add(fldLTPEnd)

        Dim fldOPRTime As New GridViewDecimalColumn("Operation Time")
        fldOPRTime.FieldName = "fldOPRTime"
        fldOPRTime.Width = 150
        fldOPRTime.ShowUpDownButtons = False
        fldOPRTime.ThousandsSeparator = True
        gvManpower.Columns.Add(fldOPRTime)
        gvManpower.Columns("fldOPRTime").FormatString = "{0:N2}"

        Dim fldInteruptTime As New GridViewDecimalColumn("Interruption Time")
        fldInteruptTime.FieldName = "fldInteruptTime"
        fldInteruptTime.Width = 150
        fldInteruptTime.ShowUpDownButtons = False
        fldInteruptTime.ThousandsSeparator = True
        gvManpower.Columns.Add(fldInteruptTime)
        gvManpower.Columns("fldInteruptTime").FormatString = "{0:N2}"

        Dim fldNoOfPersons As New GridViewDecimalColumn("No. of Persons")
        fldNoOfPersons.FieldName = "fldNoOfPersons"
        fldNoOfPersons.Width = 140
        fldNoOfPersons.ShowUpDownButtons = False
        fldNoOfPersons.ThousandsSeparator = True
        gvManpower.Columns.Add(fldNoOfPersons)
        gvManpower.Columns("fldNoOfPersons").FormatString = "{0:N2}"

        Dim fldGoodQty As New GridViewDecimalColumn("Good Qty")
        fldGoodQty.FieldName = "fldGoodQty"
        fldGoodQty.Width = 120
        fldGoodQty.ShowUpDownButtons = False
        fldGoodQty.ThousandsSeparator = True
        gvManpower.Columns.Add(fldGoodQty)
        gvManpower.Columns("fldGoodQty").FormatString = "{0:N2}"

        Dim fldAssyScrapQty As New GridViewDecimalColumn("Assembly Scrap")
        fldAssyScrapQty.FieldName = "fldAssyScrapQty"
        fldAssyScrapQty.Width = 120
        fldAssyScrapQty.ReadOnly = True
        fldAssyScrapQty.ShowUpDownButtons = False
        fldAssyScrapQty.ThousandsSeparator = True
        gvManpower.Columns.Add(fldAssyScrapQty)
        gvManpower.Columns("fldAssyScrapQty").FormatString = "{0:N2}"

        Dim fldSample1Qty As New GridViewDecimalColumn("Sample (QA/QC)")
        fldSample1Qty.FieldName = "fldSample1Qty"
        fldSample1Qty.Width = 130
        fldSample1Qty.ShowUpDownButtons = False
        fldSample1Qty.ThousandsSeparator = True
        gvManpower.Columns.Add(fldSample1Qty)
        gvManpower.Columns("fldSample1Qty").FormatString = "{0:N2}"

        Dim fldSample2Qty As New GridViewDecimalColumn("Sample (Eng)")
        fldSample2Qty.FieldName = "fldSample2Qty"
        fldSample2Qty.Width = 130
        fldSample2Qty.ShowUpDownButtons = False
        fldSample2Qty.ThousandsSeparator = True
        gvManpower.Columns.Add(fldSample2Qty)
        gvManpower.Columns("fldSample2Qty").FormatString = "{0:N2}"

        Dim cycleTime As New GridViewDecimalColumn("Cycle Time A*60/Output")
        cycleTime.FieldName = "cycleTime"
        cycleTime.Width = 150
        cycleTime.ReadOnly = True
        gvManpower.Columns.Add(cycleTime)
        gvManpower.Columns("cycleTime").FormatString = "{0:N2}"

        Dim fldDelete As New GridViewCommandColumn("")
        fldDelete.HeaderText = ""
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 80
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "Delete"
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        gvManpower.Columns.Add(fldDelete)

        gvManpower.AllowAddNewRow = False
        gvManpower.AllowDeleteRow = False
        gvManpower.EnableFiltering = True
        gvManpower.ShowFilteringRow = False
        gvManpower.ShowGroupPanel = False
        gvManpower.MultiSelect = False
        gvManpower.EnableSorting = False

        gvManpower.TableElement.RowHeight = 25
    End Sub

    Private Sub readyGridDefects()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvDefects.Columns.Add(fldId)

        Dim fldMainId As New GridViewDecimalColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvDefects.Columns.Add(fldMainId)

        Dim fldType As New GridViewDecimalColumn("Type")
        fldType.FieldName = "fldType"
        fldType.Width = 100
        fldType.IsVisible = False
        gvDefects.Columns.Add(fldType)

        Dim fldDefects As New GridViewComboBoxColumn("Defects")
        fldDefects.FieldName = "fldDefects"
        fldDefects.Width = 140
        fldDefects.DataSource = New [String]() {"EXCESS COPPER", "METAL CHIPS", "REDDISH TERMINAL", "DEFORMED TERMINAL", "SCRATCH", "DENT", "FOREIGN MATERIAL", "METAL SCRAPE", "INCOMPLETE PROCESS", "CHIP OFF COPPER", "DAMAGED TERMINAL", "EXPOSED COPPER"}
        gvDefects.Columns.Add(fldDefects)

        Dim fldShift1 As New GridViewDecimalColumn("1st Shift")
        fldShift1.FieldName = "fldShift1"
        fldShift1.Width = 80
        fldShift1.ShowUpDownButtons = False
        fldShift1.ThousandsSeparator = True
        gvDefects.Columns.Add(fldShift1)
        gvDefects.Columns("fldShift1").FormatString = "{0:N2}"

        Dim fldShift2 As New GridViewDecimalColumn("2nd Shift")
        fldShift2.FieldName = "fldShift2"
        fldShift2.Width = 80
        fldShift2.ShowUpDownButtons = False
        fldShift2.ThousandsSeparator = True
        gvDefects.Columns.Add(fldShift2)
        gvDefects.Columns("fldShift2").FormatString = "{0:N2}"

        Dim fldShift3 As New GridViewDecimalColumn("3rd Shift")
        fldShift3.FieldName = "fldShift3"
        fldShift3.Width = 80
        fldShift3.ShowUpDownButtons = False
        fldShift3.ThousandsSeparator = True
        gvDefects.Columns.Add(fldShift3)
        gvDefects.Columns("fldShift3").FormatString = "{0:N2}"

        Dim total As New GridViewDecimalColumn("Total")
        total.FieldName = "total"
        total.Width = 80
        total.ReadOnly = True
        total.ThousandsSeparator = True
        gvDefects.Columns.Add(total)
        gvDefects.Columns("total").FormatString = "{0:N2}"

        Dim fldDelete As New GridViewCommandColumn("")
        fldDelete.HeaderText = ""
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 80
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "Delete"
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        gvDefects.Columns.Add(fldDelete)

        gvDefects.AllowAddNewRow = False
        gvDefects.AllowDeleteRow = False
        gvDefects.EnableFiltering = True
        gvDefects.ShowFilteringRow = False
        gvDefects.ShowGroupPanel = False
        gvDefects.MultiSelect = False
        gvDefects.EnableSorting = False

        gvDefects.TableElement.RowHeight = 25


    End Sub

    Private Sub addDefectsSumRow()

        gvDefects.SummaryRowsBottom.Clear()

        'DECLARING 1ST SUMMARY ROW ITEMS
        Dim label1 As New GridViewSummaryItem("fldDefects", "D. Defective Qty. (pcs.)", GridAggregateFunction.Var)
        Dim shift1Sum1 As New GridViewSummaryItem("fldShift1", "{0:N2}", GridAggregateFunction.Sum)
        Dim shift2Sum1 As New GridViewSummaryItem("fldShift2", "{0:N2}", GridAggregateFunction.Sum)
        Dim shift3Sum1 As New GridViewSummaryItem("fldShift3", "{0:N2}", GridAggregateFunction.Sum)
        Dim totalSum1 As New GridViewSummaryItem("total", "{0:N2}", GridAggregateFunction.Sum)

        'DECLARING 2ND SUMMARY ROW ITEMS
        Dim label2 As New GridViewSummaryItem("fldDefects", "C. Total Production Output (Good Qty + Defective Qty)", GridAggregateFunction.Var)

        Dim shift1Sum2 As New GridViewSummaryItem()
        shift1Sum2.Name = "fldShift1"
        shift1Sum2.AggregateExpression = "Sum(fldShift1) + " & computeManpower1stShift()

        Dim shift2Sum2 As New GridViewSummaryItem
        shift2Sum2.Name = "fldShift2"
        shift2Sum2.AggregateExpression = "Sum(fldShift2) + " & computeManpower2ndShift()

        Dim shift3Sum2 As New GridViewSummaryItem
        shift3Sum2.Name = "fldShift3"
        shift3Sum2.AggregateExpression = "Sum(fldShift3) + " & computeManpower3rdShift()

        Dim totalSum2 As New GridViewSummaryItem
        totalSum2.Name = "total"
        totalSum2.AggregateExpression = "(Sum(fldShift1) + " & computeManpower1stShift() & ") " & " + (Sum(fldShift2) + " & computeManpower2ndShift() & ") " & " + (Sum(fldShift3) + " & computeManpower3rdShift() & ")"

        'DECLARING 3RD SUMMARY ROW ITEMS
        Dim label3 As New GridViewSummaryItem("fldDefects", "Defective PPM = ( D/C*1000000)", GridAggregateFunction.Var)

        Dim shift1Sum3 As New GridViewSummaryItem()
        shift1Sum3.Name = "fldShift1"
        shift1Sum3.FormatString = "{0:N2}"
        shift1Sum3.AggregateExpression = "Sum(fldShift1) / " & "(Sum(fldShift1) + " & computeManpower1stShift() & ") * 1000000"

        Dim shift2Sum3 As New GridViewSummaryItem()
        shift2Sum3.Name = "fldShift2"
        shift2Sum3.FormatString = "{0:N2}"
        shift2Sum3.AggregateExpression = "Sum(fldShift2) / " & "(Sum(fldShift2) + " & computeManpower2ndShift() & ") * 1000000"

        Dim shift3Sum3 As New GridViewSummaryItem()
        shift3Sum3.Name = "fldShift3"
        shift3Sum3.FormatString = "{0:N2}"
        shift3Sum3.AggregateExpression = "Sum(fldShift3) / " & "(Sum(fldShift3) + " & computeManpower3rdShift() & ") * 1000000"

        Dim totalSum3 As New GridViewSummaryItem
        totalSum3.Name = "total"
        totalSum3.FormatString = "{0:N2}"
        totalSum3.AggregateExpression = "Sum(total) / " & " ((Sum(fldShift1) + " & computeManpower1stShift() & ") " & " + (Sum(fldShift2) + " & computeManpower2ndShift() & ") " & " + (Sum(fldShift3) + " & computeManpower3rdShift() & ")) * 1000000"

        Dim summaryRowItem1 As New GridViewSummaryRowItem
        Dim summaryRowItem2 As New GridViewSummaryRowItem
        Dim summaryRowItem3 As New GridViewSummaryRowItem

        summaryRowItem1.Add(label1)
        summaryRowItem1.Add(shift1Sum1)
        summaryRowItem1.Add(shift2Sum1)
        summaryRowItem1.Add(shift3Sum1)
        summaryRowItem1.Add(totalSum1)

        summaryRowItem2.Add(label2)
        summaryRowItem2.Add(shift1Sum2)
        summaryRowItem2.Add(shift2Sum2)
        summaryRowItem2.Add(shift3Sum2)
        summaryRowItem2.Add(totalSum2)

        summaryRowItem3.Add(label3)
        summaryRowItem3.Add(shift1Sum3)
        summaryRowItem3.Add(shift2Sum3)
        summaryRowItem3.Add(shift3Sum3)
        summaryRowItem3.Add(totalSum3)

        gvDefects.SummaryRowsBottom.Add(summaryRowItem1)
        gvDefects.SummaryRowsBottom.Add(summaryRowItem2)
        gvDefects.SummaryRowsBottom.Add(summaryRowItem3)

    End Sub

    Private Sub readyGridMaterialScrap()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvMaterialScrap.Columns.Add(fldId)

        Dim fldMainId As New GridViewDecimalColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvMaterialScrap.Columns.Add(fldMainId)

        Dim fldItemName As New GridViewTextBoxColumn("Material Scrap Report (kg)")
        fldItemName.FieldName = "fldItemName"
        fldItemName.Width = 160
        gvMaterialScrap.Columns.Add(fldItemName)

        Dim fldShift1 As New GridViewDecimalColumn("1st Shift")
        fldShift1.FieldName = "fldShift1"
        fldShift1.Width = 100
        fldShift1.ShowUpDownButtons = False
        fldShift1.ThousandsSeparator = True
        gvMaterialScrap.Columns.Add(fldShift1)
        gvMaterialScrap.Columns("fldShift1").FormatString = "{0:N2}"

        Dim fldShift2 As New GridViewDecimalColumn("2nd Shift")
        fldShift2.FieldName = "fldShift2"
        fldShift2.Width = 100
        fldShift2.ShowUpDownButtons = False
        fldShift2.ThousandsSeparator = True
        gvMaterialScrap.Columns.Add(fldShift2)
        gvMaterialScrap.Columns("fldShift2").FormatString = "{0:N2}"

        Dim fldShift3 As New GridViewDecimalColumn("3rd Shift")
        fldShift3.FieldName = "fldShift3"
        fldShift3.Width = 100
        fldShift3.ShowUpDownButtons = False
        fldShift3.ThousandsSeparator = True
        gvMaterialScrap.Columns.Add(fldShift3)
        gvMaterialScrap.Columns("fldShift3").FormatString = "{0:N2}"

        Dim total As New GridViewDecimalColumn("Total")
        total.FieldName = "total"
        total.Width = 100
        total.ReadOnly = True
        total.ShowUpDownButtons = False
        total.ThousandsSeparator = True
        gvMaterialScrap.Columns.Add(total)
        gvMaterialScrap.Columns("total").FormatString = "{0:N2}"

        Dim fldDelete As New GridViewCommandColumn("")
        fldDelete.HeaderText = ""
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 80
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "Delete"
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        gvMaterialScrap.Columns.Add(fldDelete)

        gvMaterialScrap.AllowAddNewRow = False
        gvMaterialScrap.AllowDeleteRow = False
        gvMaterialScrap.EnableFiltering = True
        gvMaterialScrap.ShowFilteringRow = False
        gvMaterialScrap.ShowGroupPanel = False
        gvMaterialScrap.MultiSelect = False
        gvMaterialScrap.EnableSorting = False

        gvMaterialScrap.TableElement.RowHeight = 25

        Dim shift1Sum1 As New GridViewSummaryItem("fldShift1", "{0:N2}", GridAggregateFunction.Sum)
        Dim shift2Sum1 As New GridViewSummaryItem("fldShift2", "{0:N2}", GridAggregateFunction.Sum)
        Dim shift3Sum1 As New GridViewSummaryItem("fldShift3", "{0:N2}", GridAggregateFunction.Sum)
        Dim totalSum1 As New GridViewSummaryItem("total", "{0:N2}", GridAggregateFunction.Sum)

        Dim summaryRowItem1 As New GridViewSummaryRowItem

        summaryRowItem1.Add(shift1Sum1)
        summaryRowItem1.Add(shift2Sum1)
        summaryRowItem1.Add(shift3Sum1)
        summaryRowItem1.Add(totalSum1)

        gvMaterialScrap.SummaryRowsBottom.Add(summaryRowItem1)
    End Sub

    Private Sub readyGridDisposal()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvDisposal.Columns.Add(fldId)

        Dim fldMainId As New GridViewDecimalColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvDisposal.Columns.Add(fldMainId)

        Dim fldName1 As New GridViewTextBoxColumn("Item 1")
        fldName1.FieldName = "fldName1"
        fldName1.Width = 100
        gvDisposal.Columns.Add(fldName1)

        Dim fldName2 As New GridViewTextBoxColumn("Item 2")
        fldName2.FieldName = "fldName2"
        fldName2.Width = 100
        gvDisposal.Columns.Add(fldName2)

        Dim fldShift1 As New GridViewDecimalColumn("1st Shift")
        fldShift1.FieldName = "fldShift1"
        fldShift1.Width = 100
        fldShift1.ShowUpDownButtons = False
        fldShift1.ThousandsSeparator = True
        gvDisposal.Columns.Add(fldShift1)
        gvDisposal.Columns("fldShift1").FormatString = "{0:N2}"

        Dim fldShift2 As New GridViewDecimalColumn("2nd Shift")
        fldShift2.FieldName = "fldShift2"
        fldShift2.Width = 100
        fldShift2.ShowUpDownButtons = False
        fldShift2.ThousandsSeparator = True
        gvDisposal.Columns.Add(fldShift2)
        gvDisposal.Columns("fldShift2").FormatString = "{0:N2}"

        Dim fldShift3 As New GridViewDecimalColumn("3rd Shift")
        fldShift3.FieldName = "fldShift3"
        fldShift3.Width = 100
        fldShift3.ShowUpDownButtons = False
        fldShift3.ThousandsSeparator = True
        gvDisposal.Columns.Add(fldShift3)
        gvDisposal.Columns("fldShift3").FormatString = "{0:N2}"

        Dim total As New GridViewDecimalColumn("Total")
        total.FieldName = "total"
        total.Width = 100
        total.ReadOnly = True
        total.ShowUpDownButtons = False
        total.ThousandsSeparator = True
        gvDisposal.Columns.Add(total)
        gvDisposal.Columns("total").FormatString = "{0:N2}"

        Dim fldDelete As New GridViewCommandColumn("")
        fldDelete.HeaderText = ""
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 80
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "Delete"
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        gvDisposal.Columns.Add(fldDelete)

        gvDisposal.AllowAddNewRow = False
        gvDisposal.AllowDeleteRow = False
        gvDisposal.EnableFiltering = True
        gvDisposal.ShowFilteringRow = False
        gvDisposal.ShowGroupPanel = False
        gvDisposal.MultiSelect = False
        gvDisposal.EnableSorting = False

        gvDisposal.TableElement.RowHeight = 25

        Dim shift1Sum1 As New GridViewSummaryItem("fldShift1", "{0:N2}", GridAggregateFunction.Sum)
        Dim shift2Sum1 As New GridViewSummaryItem("fldShift2", "{0:N2}", GridAggregateFunction.Sum)
        Dim shift3Sum1 As New GridViewSummaryItem("fldShift3", "{0:N2}", GridAggregateFunction.Sum)
        Dim totalSum1 As New GridViewSummaryItem("total", "{0:N2}", GridAggregateFunction.Sum)

        Dim summaryRowItem1 As New GridViewSummaryRowItem

        summaryRowItem1.Add(shift1Sum1)
        summaryRowItem1.Add(shift2Sum1)
        summaryRowItem1.Add(shift3Sum1)
        summaryRowItem1.Add(totalSum1)

        gvDisposal.SummaryRowsBottom.Add(summaryRowItem1)

    End Sub
    Private Sub readyGridOthDetails()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvOthDetails.Columns.Add(fldId)

        Dim fldMainId As New GridViewDecimalColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvOthDetails.Columns.Add(fldMainId)

        Dim fldContent As New GridViewTextBoxColumn("Other Details")
        fldContent.FieldName = "fldContent"
        fldContent.Width = 400
        gvOthDetails.Columns.Add(fldContent)

        Dim fldDelete As New GridViewCommandColumn("")
        fldDelete.HeaderText = ""
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 80
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "Delete"
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        gvOthDetails.Columns.Add(fldDelete)

        gvOthDetails.AllowAddNewRow = False
        gvOthDetails.AllowDeleteRow = False
        gvOthDetails.EnableFiltering = True
        gvOthDetails.ShowFilteringRow = False
        gvOthDetails.ShowGroupPanel = False
        gvOthDetails.MultiSelect = False
        gvOthDetails.EnableSorting = False

        gvOthDetails.TableElement.RowHeight = 25
    End Sub

    Private Sub readyGridLotNo()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvRMLotNo.Columns.Add(fldId)

        Dim fldMainId As New GridViewDecimalColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvRMLotNo.Columns.Add(fldMainId)

        Dim fldShift As New GridViewComboBoxColumn("Shift")
        fldShift.FieldName = "fldShift"
        fldShift.Width = 120
        fldShift.DataSource = New [String]() {"1st Shift", "2nd Shift", "3rd Shift"}
        gvRMLotNo.Columns.Add(fldShift)

        Dim fldTimeStart As New GridViewTimeSpanColumn("From")
        fldTimeStart.FieldName = "fldTimeStart"
        fldTimeStart.Width = 90
        fldTimeStart.Format = "HH:mm"
        fldTimeStart.FormatString = "HH:mm"
        gvRMLotNo.Columns.Add(fldTimeStart)

        Dim fldTimeEnd As New GridViewTimeSpanColumn("To")
        fldTimeEnd.FieldName = "fldTimeEnd"
        fldTimeEnd.Width = 90
        fldTimeEnd.Format = "HH:mm"
        fldTimeEnd.FormatString = "HH:mm"
        gvRMLotNo.Columns.Add(fldTimeEnd)

        Dim fldDate As New GridViewDateTimeColumn("Date")
        fldDate.FieldName = "fldDate"
        fldDate.Width = 100
        fldDate.Format = DateTimePickerFormat.Custom
        fldDate.CustomFormat = "yyMMdd"
        gvRMLotNo.Columns.Add(fldDate)
        gvRMLotNo.Columns("fldDate").FormatString = "{0:yyMMdd}"

        Dim fldStartBoxNo As New GridViewTextBoxColumn("Box No.")
        fldStartBoxNo.FieldName = "fldStartBoxNo"
        fldStartBoxNo.Width = 130
        gvRMLotNo.Columns.Add(fldStartBoxNo)

        Dim fldEndBoxNo As New GridViewTextBoxColumn("Actual Quantity")
        fldEndBoxNo.FieldName = "fldEndBoxNo"
        fldEndBoxNo.Width = 130
        gvRMLotNo.Columns.Add(fldEndBoxNo)

        Dim fldItem1 As New GridViewTextBoxColumn("")
        fldItem1.HeaderText = String.Empty
        fldItem1.FieldName = "fldItem1"
        fldItem1.Width = 300
        gvRMLotNo.Columns.Add(fldItem1)

        Dim fldItem2 As New GridViewTextBoxColumn("")
        fldItem2.HeaderText = String.Empty
        fldItem2.FieldName = "fldItem2"
        fldItem2.Width = 300
        gvRMLotNo.Columns.Add(fldItem2)

        Dim fldItem3 As New GridViewTextBoxColumn("")
        fldItem3.HeaderText = String.Empty
        fldItem3.FieldName = "fldItem3"
        fldItem3.Width = 300
        gvRMLotNo.Columns.Add(fldItem3)

        Dim fldMaterialDefect As New GridViewDecimalColumn("Material Defect")
        fldMaterialDefect.FieldName = "fldMaterialDefect"
        fldMaterialDefect.Width = 120
        gvRMLotNo.Columns.Add(fldMaterialDefect)
        gvRMLotNo.Columns("fldMaterialDefect").FormatString = "{0:N2}"

        Dim fldAssyScrap As New GridViewDecimalColumn("Assembly Scrap")
        fldAssyScrap.FieldName = "fldAssyScrap"
        fldAssyScrap.Width = 120
        gvRMLotNo.Columns.Add(fldAssyScrap)
        gvRMLotNo.Columns("fldAssyScrap").FormatString = "{0:N2}"

        Dim fldSample1 As New GridViewDecimalColumn("QAQC Sample")
        fldSample1.FieldName = "fldSample1"
        fldSample1.Width = 100
        gvRMLotNo.Columns.Add(fldSample1)
        gvRMLotNo.Columns("fldSample1").FormatString = "{0:N2}"

        Dim fldSample2 As New GridViewDecimalColumn("Eng Sample")
        fldSample2.FieldName = "fldSample2"
        fldSample2.Width = 100
        gvRMLotNo.Columns.Add(fldSample2)
        gvRMLotNo.Columns("fldSample2").FormatString = "{0:N2}"

        Dim fldDelete As New GridViewCommandColumn("")
        fldDelete.HeaderText = ""
        fldDelete.FieldName = "fldDelete"
        fldDelete.Width = 80
        fldDelete.UseDefaultText = True
        fldDelete.DefaultText = "Delete"
        fldDelete.IsPinned = True
        fldDelete.PinPosition = PinnedColumnPosition.Right
        fldDelete.TextAlignment = ContentAlignment.MiddleCenter
        gvRMLotNo.Columns.Add(fldDelete)

        gvRMLotNo.AllowAddNewRow = False
        gvRMLotNo.AllowDeleteRow = False
        gvRMLotNo.EnableFiltering = True
        gvRMLotNo.ShowFilteringRow = False
        gvRMLotNo.ShowGroupPanel = False
        gvRMLotNo.MultiSelect = False
        gvRMLotNo.EnableSorting = False

        gvRMLotNo.TableElement.RowHeight = 25

    End Sub

    Private Sub miShowAllWindows_Click(sender As Object, e As EventArgs) Handles miShowAllWindows.Click
        'Dim windows As IEnumerable(Of DockWindow) = Me.RadDock1.GetWindows(Of DockWindow)()

        'For Each item In windows
        '    If item.DockState = DockState.Hidden Then
        '        Me.RadDock1.DisplayWindow(item)
        '    End If
        'Next

    End Sub

    Private Sub loadheader()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblDRH WHERE fldId = " & FrmDRIM.txtId.Text & " ")

        If row IsNot Nothing Then

            dtpDate.Value = Convert.ToDateTime(row.Item("fldDate"))
            mcbItemCode.SelectedValue = Convert.ToString(row.Item("fldItem"))
            txtLotNo.Text = Convert.ToString(row.Item("fldLot"))
            txtGroup.Text = Convert.ToString(row.Item("fldGroup"))
            mcbLine.SelectedValue = Convert.ToString(row.Item("fldLine"))
            mcbMachine.SelectedValue = Convert.ToString(row.Item("fldMachine"))
            txtTL1.Text = Convert.ToString(row.Item("fldTL1"))
            txtTL2.Text = Convert.ToString(row.Item("fldTL2"))
            txtTL3.Text = Convert.ToString(row.Item("fldTL3"))
            mcbRM1.SelectedValue = Convert.ToString(row.Item("fldRM1"))
            mcbRM2.SelectedValue = Convert.ToString(row.Item("fldRM2"))
            mcbRM3.SelectedValue = Convert.ToString(row.Item("fldRM3"))

        End If

    End Sub

    Private Sub loadItemCode()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldPartName FROM tblItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 90
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbItemCode.DataSource = dt
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldPartName"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim myFilter As New FilterDescriptor()
        myFilter.PropertyName = "fldPartName"
        myFilter.Operator = Telerik.WinControls.Data.FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(myFilter)

    End Sub

    Private Sub loadMachine()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldCode, fldMachineName FROM tblMachineList")

        Dim fldCode As New GridViewTextBoxColumn("Code")
        fldCode.FieldName = "fldCode"
        fldCode.Width = 90
        fldCode.IsVisible = False
        mcbMachine.MultiColumnComboBoxElement.Columns.Add(fldCode)

        Dim fldMachineName As New GridViewTextBoxColumn("Machine")
        fldMachineName.FieldName = "fldMachineName"
        fldMachineName.Width = 200
        mcbMachine.MultiColumnComboBoxElement.Columns.Add(fldMachineName)

        mcbMachine.DataSource = dt
        mcbMachine.ValueMember = "fldCode"
        mcbMachine.DisplayMember = "fldMachineName"
        mcbMachine.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbMachine.AutoFilter = True
        mcbMachine.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim machineFilter As New FilterDescriptor()
        machineFilter.PropertyName = "fldMachineName"
        machineFilter.Operator = Telerik.WinControls.Data.FilterOperator.Contains
        mcbMachine.EditorControl.MasterTemplate.FilterDescriptors.Add(machineFilter)

    End Sub

    Private Sub loadLines()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldCode, fldLineName FROM tblLines")

        Dim fldCode As New GridViewTextBoxColumn("Code")
        fldCode.FieldName = "fldCode"
        fldCode.Width = 90
        fldCode.IsVisible = False
        mcbLine.MultiColumnComboBoxElement.Columns.Add(fldCode)

        Dim fldLineName As New GridViewTextBoxColumn("Line Name")
        fldLineName.FieldName = "fldLineName"
        fldLineName.Width = 200
        mcbLine.MultiColumnComboBoxElement.Columns.Add(fldLineName)

        mcbLine.DataSource = dt
        mcbLine.ValueMember = "fldCode"
        mcbLine.DisplayMember = "fldLineName"
        mcbLine.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbLine.AutoFilter = True
        mcbLine.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim lineFilter As New FilterDescriptor()
        lineFilter.PropertyName = "fldLineName"
        lineFilter.Operator = Telerik.WinControls.Data.FilterOperator.Contains
        mcbLine.EditorControl.MasterTemplate.FilterDescriptors.Add(lineFilter)

    End Sub

    Private Sub loadRM1()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldPartName FROM tblItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 100
        mcbRM1.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 300
        mcbRM1.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbRM1.DataSource = dt
        mcbRM1.ValueMember = "fldItemCode"
        mcbRM1.DisplayMember = "fldPartName"
        mcbRM1.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbRM1.AutoFilter = True
        mcbRM1.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim myFilter As New FilterDescriptor()
        myFilter.PropertyName = "fldItemCode"
        myFilter.Operator = Telerik.WinControls.Data.FilterOperator.Contains
        mcbRM1.EditorControl.MasterTemplate.FilterDescriptors.Add(myFilter)

        mcbRM1.SelectedIndex = -1
    End Sub

    Private Sub loadRM2()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldPartName FROM tblItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 100
        mcbRM2.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 300
        mcbRM2.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbRM2.DataSource = dt
        mcbRM2.ValueMember = "fldItemCode"
        mcbRM2.DisplayMember = "fldPartName"
        mcbRM2.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbRM2.AutoFilter = True
        mcbRM2.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim myFilter As New FilterDescriptor()
        myFilter.PropertyName = "fldItemCode"
        myFilter.Operator = Telerik.WinControls.Data.FilterOperator.Contains
        mcbRM2.EditorControl.MasterTemplate.FilterDescriptors.Add(myFilter)

        mcbRM2.SelectedIndex = -1
    End Sub

    Private Sub loadRM3()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldPartName FROM tblItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 100
        mcbRM3.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 300
        mcbRM3.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbRM3.DataSource = dt
        mcbRM3.ValueMember = "fldItemCode"
        mcbRM3.DisplayMember = "fldPartName"
        mcbRM3.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbRM3.AutoFilter = True
        mcbRM3.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim myFilter As New FilterDescriptor()
        myFilter.PropertyName = "fldItemCode"
        myFilter.Operator = Telerik.WinControls.Data.FilterOperator.Contains
        mcbRM3.EditorControl.MasterTemplate.FilterDescriptors.Add(myFilter)

        mcbRM3.SelectedIndex = -1
    End Sub

    Private Sub btnAddA_Click(sender As Object, e As EventArgs) Handles btnAddA.Click

        'If KillSwitch.addDRManpowerAndLineEfficiency(ddShiftA.Text, txtEmployeeA.Text, chkStatusA.Checked, tpTimeFromA.Value, tpTimeToA.Value, seOperationTimeA.Value, seInterruptionTimeA.Value, seNoOfPersonsA.Value, seGoodQtyA.Value, seAssyScrapA.Value, seSample1A.Value, seSample2A.Value) Then
        '    If bwLoadManpower.IsBusy = False Then
        '        bwLoadManpower.RunWorkerAsync()
        '    End If
        'End If

    End Sub

    Private Sub bwLoadManpower_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadManpower.DoWork
        dtManpower = Slipknot.dbSelectManual("SELECT * FROM tblDRMLE WHERE fldMainId = '" & txtId.Text & "'")
    End Sub

    Private Sub bwLoadManpower_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadManpower.RunWorkerCompleted
        gvManpower.DataSource = dtManpower

        bwLoadDefects.RunWorkerAsync()
    End Sub

    Private Sub bwLoadDefects_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadDefects.DoWork
        dtDefects = Slipknot.dbSelectManual("SELECT * FROM tblDRDD WHERE fldMainId = '" & txtId.Text & "'")
    End Sub

    Private Sub bwLoadDefects_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadDefects.RunWorkerCompleted
        gvDefects.DataSource = dtDefects

        addDefectsSumRow()

        sumUpDefectsPerShift()
    End Sub

    Private Sub btnAddB_Click(sender As Object, e As EventArgs) Handles btnAddB.Click

        If KillSwitch.addDRDefects(txtId.Text, ddDefectsB.Text, se1stShiftB.Value, se2ndShiftB.Value, se3rdShiftB.Value) Then
            If bwLoadDefects.IsBusy = False Then
                bwLoadDefects.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub btnAddC_Click(sender As Object, e As EventArgs) Handles btnAddC.Click

        If KillSwitch.addDRMaterialScrap(txtId.Text, txtItemC.Text, se1stShiftC.Value, se2ndShiftC.Value, se3rdShiftC.Value) Then
            If bwLoadMaterialScrap.IsBusy = False Then
                bwLoadMaterialScrap.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub bwLoadHourlyProdStatus_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadMaterialScrap.DoWork
        dtMaterialScrap = Slipknot.dbSelectManual("SELECT * FROM tblDRMSR WHERE fldMainId = '" & txtId.Text & "'")
    End Sub

    Private Sub bwLoadHourlyProdStatus_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadMaterialScrap.RunWorkerCompleted
        gvMaterialScrap.DataSource = dtMaterialScrap
    End Sub

    Private Sub bwLoadOthDetails_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadOthDetails.DoWork
        dtOthDetails = Slipknot.dbSelectManual("SELECT * FROM tblDROD WHERE fldMainId = '" & txtId.Text & "'")
    End Sub

    Private Sub bwLoadOthDetails_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadOthDetails.RunWorkerCompleted
        gvOthDetails.DataSource = dtOthDetails
    End Sub

    Private Sub btnAddD_Click(sender As Object, e As EventArgs) Handles btnAddE.Click
        If KillSwitch.addDROthDetails(txtId.Text, txtOtherDetailsD.Text) Then
            If bwLoadOthDetails.IsBusy = False Then
                bwLoadOthDetails.RunWorkerAsync()
            End If
        End If
    End Sub

    Private Sub btnAddE_Click(sender As Object, e As EventArgs) Handles btnAddF.Click

        If KillSwitch.addDRLotNo2(txtId.Text, ddShiftE.Text, tpTimeFromE.Value, tpTimeToE.Value, txtStartBoxNoE.Text, txtEndBoxNoE.Text, seItem1E.Value, seItem2E.Value, seItem3E.Value, seMaterialDefectE.Value, seAssyScrapE.Value, seQAQCSampleE.Value, seEngSampleE.Value) Then
            If bwLoadLotNo.IsBusy = False Then
                bwLoadLotNo.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub bwLoadLotNo_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadLotNo.DoWork
        dtLotNo = Slipknot.dbSelectManual("SELECT 
                                           *
                                           FROM 
                                           tblDRRMLN WHERE fldMainId = '" & txtId.Text & "'")
    End Sub

    Private Sub bwLoadLotNo_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadLotNo.RunWorkerCompleted
        gvRMLotNo.DataSource = dtLotNo
    End Sub

    Private Sub gvManpower_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvManpower.CommandCellClick

        If RadMessageBox.Show("Are you sure you want to delete this row?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDRManpowerAndLineEfficiency(Convert.ToString(gvManpower.CurrentRow.Cells("fldId").Value)) Then
                If bwLoadManpower.IsBusy = False Then
                    bwLoadManpower.RunWorkerAsync()
                End If
            End If

        End If

    End Sub

    Private Sub gvDefects_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvDefects.CommandCellClick
        If RadMessageBox.Show("Are you sure you want to delete this row?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDRDefects(Convert.ToString(gvDefects.CurrentRow.Cells("fldId").Value)) Then
                If bwLoadDefects.IsBusy = False Then
                    bwLoadDefects.RunWorkerAsync()
                End If
            End If

        End If
    End Sub

    Private Sub gvHourlyMonitoring_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvMaterialScrap.CommandCellClick
        If RadMessageBox.Show("Are you sure you want to delete this row?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDRMaterialScrap(Convert.ToString(gvMaterialScrap.CurrentRow.Cells("fldId").Value)) Then
                If bwLoadMaterialScrap.IsBusy = False Then
                    bwLoadMaterialScrap.RunWorkerAsync()
                End If
            End If

        End If
    End Sub

    Private Sub gvOthDetails_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvOthDetails.CommandCellClick
        If RadMessageBox.Show("Are you sure you want to delete this row?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDROthDetails(Convert.ToString(gvOthDetails.CurrentRow.Cells("fldId").Value)) Then
                If bwLoadOthDetails.IsBusy = False Then
                    bwLoadOthDetails.RunWorkerAsync()
                End If
            End If

        End If
    End Sub

    Private Sub gvRMLotNo_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvRMLotNo.CommandCellClick
        If RadMessageBox.Show("Are you sure you want to delete this row?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDRLotNo(Convert.ToString(gvRMLotNo.CurrentRow.Cells("fldId").Value)) Then
                If bwLoadLotNo.IsBusy = False Then
                    bwLoadLotNo.RunWorkerAsync()
                End If
            End If

        End If
    End Sub

    Public Sub save()
        editHeader()
        editManpower()
        editDefects()
        editMaterialScrap()
        editDisposalSlip()
        editOtherDetails()
        editLotNo()
    End Sub

    Private Sub editHeader()

        If txtLotNo.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid lot number", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtLotNo.Focus()

            Exit Sub
        End If

        If txtGroup.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid group", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtGroup.Focus()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select item properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbItemCode.Select()

            Exit Sub
        End If

        If mcbMachine.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select machine properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbMachine.Select()

            Exit Sub
        End If

        If mcbLine.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select line properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbLine.Select()

            Exit Sub
        End If

        If txtTL1.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Team leader for shift 1", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtTL1.Focus()

            Exit Sub
        End If

        If txtTL2.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Team leader for shift 2", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtTL2.Focus()

            Exit Sub
        End If

        If txtTL3.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Team leader for shift 3", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtTL3.Focus()

            Exit Sub
        End If

        If mcbRM1.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid RM 1", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbRM1.Select()
            Exit Sub
        End If

        If mcbRM2.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid RM 2", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbRM2.Select()
            Exit Sub
        End If

        If mcbRM3.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid RM 3", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbRM3.Select()
            Exit Sub
        End If

        If KillSwitch.editDRHeader(txtId.Text, mcbItemCode.SelectedValue, dtpDate.Value, txtLotNo.Text, txtGroup.Text, Convert.ToString(mcbMachine.SelectedValue), Convert.ToString(mcbLine.SelectedValue), txtTL1.Text, txtTL2.Text, txtTL3.Text, Convert.ToString(mcbRM1.SelectedValue), Convert.ToString(mcbRM2.SelectedValue), Convert.ToString(mcbRM3.SelectedValue)) Then

            getRMHeader()

        End If

    End Sub

    Private Sub editManpower()

        Dim id As String
        Dim shift As String
        Dim emp As String
        Dim status As Boolean
        Dim timeStart As TimeSpan
        Dim timeEnd As TimeSpan
        Dim operationTime As Decimal
        Dim interruptTime As Decimal
        Dim noOfPersons As Decimal
        Dim goodQty As Decimal
        Dim scrapQty As Decimal
        Dim sample1 As Decimal
        Dim sample2 As Decimal

        For Each row As GridViewRowInfo In gvManpower.Rows

            id = Convert.ToString(row.Cells("fldId").Value)
            shift = Convert.ToString(row.Cells("fldShift").Value)
            emp = Convert.ToString(row.Cells("fldEmpNo").Value)
            status = Convert.ToBoolean(row.Cells("fldStatus").Value)
            timeStart = row.Cells("fldLTPStart").Value
            timeEnd = row.Cells("fldLTPEnd").Value
            operationTime = Convert.ToDecimal(row.Cells("fldOPRTime").Value)
            interruptTime = Convert.ToDecimal(row.Cells("fldInteruptTime").Value)
            noOfPersons = Convert.ToDecimal(row.Cells("fldNoOfPersons").Value)
            goodQty = Convert.ToDecimal(row.Cells("fldGoodQty").Value)
            scrapQty = Convert.ToDecimal(row.Cells("fldAssyScrapQty").Value)
            sample1 = Convert.ToDecimal(row.Cells("fldSample1Qty").Value)
            sample2 = Convert.ToDecimal(row.Cells("fldSample2Qty").Value)

            KillSwitch.editDRManpowerAndLineEfficiency(id, shift, emp, status, timeStart, timeEnd, operationTime, interruptTime, noOfPersons, goodQty, scrapQty, sample1, sample2)

        Next

    End Sub

    Private Sub editDefects()

        Dim id As String
        Dim defect As String
        Dim shift1 As Decimal
        Dim shift2 As Decimal
        Dim shift3 As Decimal

        For Each row As GridViewRowInfo In gvDefects.Rows

            id = Convert.ToString(row.Cells("fldId").Value)
            defect = Convert.ToString(row.Cells("fldDefects").Value)
            shift1 = Convert.ToDecimal(row.Cells("fldShift1").Value)
            shift2 = Convert.ToDecimal(row.Cells("fldShift2").Value)
            shift3 = Convert.ToDecimal(row.Cells("fldShift3").Value)

            KillSwitch.editDRDefects(id, defect, shift1, shift2, shift3)

        Next

    End Sub

    Private Sub editMaterialScrap()

        Dim id As String
        Dim item As String
        Dim shift1 As Decimal
        Dim shift2 As Decimal
        Dim shift3 As Decimal

        For Each row As GridViewRowInfo In gvMaterialScrap.Rows

            id = Convert.ToString(row.Cells("fldId").Value)
            item = Convert.ToString(row.Cells("fldItemName").Value)
            shift1 = Convert.ToDecimal(row.Cells("fldShift1").Value)
            shift2 = Convert.ToDecimal(row.Cells("fldShift2").Value)
            shift3 = Convert.ToDecimal(row.Cells("fldShift3").Value)

            KillSwitch.editDRMaterialScrap(id, item, shift1, shift2, shift3)

        Next

    End Sub

    Private Sub editDisposalSlip()

        Dim id As String
        Dim item1 As String
        Dim item2 As String
        Dim shift1 As Decimal
        Dim shift2 As Decimal
        Dim shift3 As Decimal

        For Each row As GridViewRowInfo In gvDisposal.Rows

            id = Convert.ToString(row.Cells("fldId").Value)
            item1 = Convert.ToString(row.Cells("fldName1").Value)
            item2 = Convert.ToString(row.Cells("fldName2").Value)
            shift1 = Convert.ToDecimal(row.Cells("fldShift1").Value)
            shift2 = Convert.ToDecimal(row.Cells("fldShift2").Value)
            shift3 = Convert.ToDecimal(row.Cells("fldShift3").Value)

            KillSwitch.editDRDisposal(id, item1, item2, shift1, shift2, shift3)

        Next

    End Sub

    Private Sub editOtherDetails()

        Dim id As String
        Dim otherDetails As String

        For Each row As GridViewRowInfo In gvOthDetails.Rows

            id = Convert.ToString(row.Cells("fldId").Value)
            otherDetails = Convert.ToString(row.Cells("fldContent").Value)

            KillSwitch.editDROthDetails(id, otherDetails)
        Next

    End Sub

    Private Sub editLotNo()

        Dim id As String
        Dim shift As String
        Dim timeStart As TimeSpan
        Dim timeEnd As TimeSpan
        Dim startBox As String
        Dim endBox As String
        Dim item1 As String
        Dim item2 As String
        Dim item3 As String
        Dim materialDefect As Decimal
        Dim assyScrap As Decimal
        Dim sample1 As Decimal
        Dim sample2 As Decimal

        For Each row As GridViewRowInfo In gvRMLotNo.Rows

            id = Convert.ToString(row.Cells("fldId").Value)
            shift = Convert.ToString(row.Cells("fldShift").Value)
            timeStart = row.Cells("fldTimeStart").Value
            timeEnd = row.Cells("fldTimeEnd").Value
            startBox = Convert.ToString(row.Cells("fldStartBoxNo").Value)
            endBox = Convert.ToString(row.Cells("fldEndBoxNo").Value)
            item1 = Convert.ToString(row.Cells("fldItem1").Value)
            item2 = Convert.ToString(row.Cells("fldItem2").Value)
            item3 = Convert.ToString(row.Cells("fldItem3").Value)
            materialDefect = Convert.ToDecimal(row.Cells("fldMaterialDefect").Value)
            assyScrap = Convert.ToDecimal(row.Cells("fldAssyScrap").Value)
            sample1 = Convert.ToDecimal(row.Cells("fldSample1").Value)
            sample2 = Convert.ToDecimal(row.Cells("fldSample2").Value)

            KillSwitch.editDRLotNo2(id, shift, timeStart, timeEnd, startBox, endBox, item1, item2, item3, materialDefect, assyScrap, sample1, sample2)

        Next

    End Sub

    Private Sub getRMHeader()

        Try
            gvRMLotNo.Columns("fldItem1").HeaderText = Convert.ToString(mcbRM1.SelectedValue) & " " & Convert.ToString(mcbRM1.EditorControl.CurrentRow.Cells("fldPartName").Value)
            gvRMLotNo.Columns("fldItem2").HeaderText = Convert.ToString(mcbRM2.SelectedValue) & " " & Convert.ToString(mcbRM2.EditorControl.CurrentRow.Cells("fldPartName").Value)
            gvRMLotNo.Columns("fldItem3").HeaderText = Convert.ToString(mcbRM3.SelectedValue) & " " & Convert.ToString(mcbRM3.EditorControl.CurrentRow.Cells("fldPartName").Value)

        Catch ex As Exception

        End Try

    End Sub

    Private Sub gvManpower_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvManpower.CellFormatting

        If e.CellElement.ColumnInfo.Name = "fldEmpNo" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.SkyBlue

        ElseIf e.CellElement.ColumnInfo.Name = "fldLTPStart" Or
            e.CellElement.ColumnInfo.Name = "fldLTPEnd" Or
            e.CellElement.ColumnInfo.Name = "fldOPRTime" Or
            e.CellElement.ColumnInfo.Name = "fldInteruptTime" Or
            e.CellElement.ColumnInfo.Name = "fldNoOfPersons" Or
            e.CellElement.ColumnInfo.Name = "fldGoodQty" Or
            e.CellElement.ColumnInfo.Name = "fldSample1Qty" Or
            e.CellElement.ColumnInfo.Name = "fldSample2Qty" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        ElseIf e.CellElement.ColumnInfo.Name = "fldAssyScrapQty" Or e.CellElement.ColumnInfo.Name = "cycleTime" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.Orange

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

        Try
            e.CellElement.RowInfo.Cells("cycleTime").Value = Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldOPRTime").Value) * 60 / Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldGoodQty").Value)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub gvDefects_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvDefects.CellFormatting

        If e.CellElement.ColumnInfo.Name = "fldDefects" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.SkyBlue

        ElseIf e.CellElement.ColumnInfo.Name = "fldShift1" Or
            e.CellElement.ColumnInfo.Name = "fldShift2" Or
            e.CellElement.ColumnInfo.Name = "fldShift3" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        ElseIf e.CellElement.ColumnInfo.Name = "total" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.Orange

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

        Try
            e.CellElement.RowInfo.Cells("total").Value = Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift1").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift2").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift3").Value)
        Catch ex As Exception

        End Try


    End Sub

    Private Sub gvMaterialScrap_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvMaterialScrap.CellFormatting

        If e.CellElement.ColumnInfo.Name = "fldShift1" Or e.CellElement.ColumnInfo.Name = "fldShift2" Or e.CellElement.ColumnInfo.Name = "fldShift3" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        ElseIf e.CellElement.ColumnInfo.Name = "total" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.Orange

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

        Try
            e.CellElement.RowInfo.Cells("total").Value = Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift1").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift2").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift3").Value)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub gvOthDetails_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvOthDetails.CellFormatting

        If e.CellElement.ColumnInfo.Name = "fldContent" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

    End Sub

    Private Sub gvRMLotNo_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvRMLotNo.CellFormatting

        If e.CellElement.ColumnInfo.Name = "fldShift" Then

            If e.CellElement.Value = "1st Shift" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.Yellow
            ElseIf e.CellElement.Value = "2nd Shift" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.LightYellow
            Else
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.GreenYellow
            End If

        ElseIf e.CellElement.ColumnInfo.Name = "fldStartBoxNo" Or e.CellElement.ColumnInfo.Name = "fldEndBoxNo" Or e.CellElement.ColumnInfo.Name = "fldItem1" Or e.CellElement.ColumnInfo.Name = "fldItem2" Or e.CellElement.ColumnInfo.Name = "fldItem3" Or e.CellElement.ColumnInfo.Name = "fldMaterialDefect" Or e.CellElement.ColumnInfo.Name = "fldAssyScrap" Or e.CellElement.ColumnInfo.Name = "fldSample1" Or e.CellElement.ColumnInfo.Name = "fldSample2" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        ElseIf e.CellElement.ColumnInfo.Name = "fldDate" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.Orange

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

        Try
            e.CellElement.RowInfo.Cells("fldDate").Value = dtpDate.Value
        Catch ex As Exception

        End Try

    End Sub

    Private Sub gvDefects_ViewCellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvDefects.ViewCellFormatting
        Dim font_Renamed As Font = New Font(e.CellElement.Font, FontStyle.Bold)

        If TypeOf e.CellElement Is GridSummaryCellElement Then
            e.CellElement.DrawBorder = True
            e.CellElement.BorderBoxStyle = BorderBoxStyle.FourBorders
            e.CellElement.BorderLeftWidth = 0
            e.CellElement.BorderRightWidth = 0
            e.CellElement.BorderBottomWidth = 0
            e.CellElement.BorderTopWidth = 3
            e.CellElement.BorderTopColor = Color.Black
            e.CellElement.TextAlignment = ContentAlignment.MiddleCenter

            e.CellElement.ForeColor = Color.Green
            e.CellElement.Font = font_Renamed
        End If
    End Sub

    Private Function computeManpower1stShift() As Decimal

        computeManpower1stShift = 0

        Try
            For Each row As GridViewRowInfo In gvManpower.Rows

                If Convert.ToString(row.Cells("fldShift").Value) = "1st Shift" Then
                    computeManpower1stShift = computeManpower1stShift + Convert.ToDecimal(row.Cells("fldGoodQty").Value)
                End If

            Next
        Catch ex As Exception

        End Try

        Return computeManpower1stShift
    End Function

    Private Function computeManpower2ndShift() As Decimal

        computeManpower2ndShift = 0

        Try
            For Each row As GridViewRowInfo In gvManpower.Rows

                If Convert.ToString(row.Cells("fldShift").Value) = "2nd Shift" Then
                    computeManpower2ndShift = computeManpower2ndShift + Convert.ToDecimal(row.Cells("fldGoodQty").Value)
                End If

            Next
        Catch ex As Exception

        End Try

        Return computeManpower2ndShift
    End Function

    Private Function computeManpower3rdShift() As Decimal

        computeManpower3rdShift = 0

        Try
            For Each row As GridViewRowInfo In gvManpower.Rows

                If Convert.ToString(row.Cells("fldShift").Value) = "3rd Shift" Then
                    computeManpower3rdShift = computeManpower3rdShift + Convert.ToDecimal(row.Cells("fldGoodQty").Value)
                End If

            Next
        Catch ex As Exception

        End Try

        Return computeManpower3rdShift
    End Function

    Private Sub sumUpDefectsPerShift()

        Dim shift1Defects As Decimal = 0
        Dim shift2Defects As Decimal = 0
        Dim shift3Defects As Decimal = 0

        For Each row As GridViewRowInfo In gvDefects.Rows
            shift1Defects = shift1Defects + Convert.ToDecimal(row.Cells("fldShift1").Value)
            shift2Defects = shift2Defects + Convert.ToDecimal(row.Cells("fldShift2").Value)
            shift3Defects = shift3Defects + Convert.ToDecimal(row.Cells("fldShift3").Value)
        Next

        For Each row As GridViewRowInfo In gvManpower.Rows
            If Convert.ToString(row.Cells("fldShift").Value) = "1st Shift" Then
                row.Cells("fldAssyScrapQty").Value = shift1Defects
            End If

            If Convert.ToString(row.Cells("fldShift").Value) = "2nd Shift" Then
                row.Cells("fldAssyScrapQty").Value = shift2Defects
            End If

            If Convert.ToString(row.Cells("fldShift").Value) = "3rd Shift" Then
                row.Cells("fldAssyScrapQty").Value = shift3Defects
            End If
        Next

    End Sub

    Private Sub gvDefects_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvDefects.CellEndEdit
        addDefectsSumRow()

        sumUpDefectsPerShift()
    End Sub

    Private Sub gvManpower_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvManpower.CellEndEdit
        addDefectsSumRow()
    End Sub

    Private Sub gvHourlyMonitoring_PrintCellPaint(sender As Object, e As PrintCellPaintEventArgs) Handles gvMaterialScrap.PrintCellPaint
        If e.Row.Index >= 0 Then
            Dim cell As GridViewCellInfo = Me.gvMaterialScrap.Rows(e.Row.Index).Cells(e.Column.Index)

            If cell.Style.BorderTopColor = Color.Transparent Then
                e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left + 1, e.CellRect.Top), New Point(e.CellRect.Right - 1, e.CellRect.Top))
            End If
            If cell.Style.BorderLeftColor = Color.Transparent Then
                e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left, e.CellRect.Top), New Point(e.CellRect.Left - 1, e.CellRect.Bottom))
            End If
            If cell.Style.ForeColor = Color.Transparent Then
                Dim r As New Rectangle(e.CellRect.X + 1, e.CellRect.Y + 1, e.CellRect.Width - 2, e.CellRect.Height - 2)
                e.Graphics.FillRectangle(Brushes.White, r)
            End If
        End If
    End Sub

    Private Sub gvComponentScrap_CellFormatting(sender As Object, e As CellFormattingEventArgs)

        If e.CellElement.ColumnInfo.Name = "fldShift" Then

            If e.CellElement.Value = "1st Shift" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.Yellow
            ElseIf e.CellElement.Value = "2nd Shift" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.LightYellow
            Else
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.GreenYellow
            End If

        ElseIf e.CellElement.ColumnInfo.Name = "fldItem1" Or e.CellElement.ColumnInfo.Name = "fldItem2" Or e.CellElement.ColumnInfo.Name = "fldItem3" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

    End Sub

    Private Sub bwLoadDisposal_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadDisposal.DoWork
        dtDisposal = Slipknot.dbSelectManual("SELECT * FROM tblDRDS WHERE fldMainId = '" & txtId.Text & "'")
    End Sub

    Private Sub bwLoadDisposal_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadDisposal.RunWorkerCompleted
        gvDisposal.DataSource = dtDisposal
    End Sub

    Private Sub gvDisposal_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvDisposal.CellFormatting

        If e.CellElement.ColumnInfo.Name = "fldShift1" Or e.CellElement.ColumnInfo.Name = "fldShift2" Or e.CellElement.ColumnInfo.Name = "fldShift3" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.LimeGreen

        ElseIf e.CellElement.ColumnInfo.Name = "total" Then

            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.Orange

        Else
            e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        End If

        Try
            e.CellElement.RowInfo.Cells("total").Value = Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift1").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift2").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldShift3").Value)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnAddD_Click_1(sender As Object, e As EventArgs) Handles btnAddD.Click

        If KillSwitch.addDRDisposalSlip(txtId.Text, txtName1D.Text, txtName2D.Text, se1stShiftD.Value, se2ndShiftD.Value, se3rdShiftD.Value) Then
            If bwLoadDisposal.IsBusy = False Then
                bwLoadDisposal.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub gvDisposal_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvDisposal.CommandCellClick
        If RadMessageBox.Show("Are you sure you want to delete this row?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            If KillSwitch.deleteDRDisposalSlip(Convert.ToString(gvDisposal.CurrentRow.Cells("fldId").Value)) Then
                If bwLoadDisposal.IsBusy = False Then
                    bwLoadDisposal.RunWorkerAsync()
                End If
            End If

        End If
    End Sub

    Private Sub gvMaterialScrap_ViewCellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvMaterialScrap.ViewCellFormatting
        Dim font_Renamed As Font = New Font(e.CellElement.Font, FontStyle.Bold)

        If TypeOf e.CellElement Is GridSummaryCellElement Then
            e.CellElement.DrawBorder = True
            e.CellElement.BorderBoxStyle = BorderBoxStyle.FourBorders
            e.CellElement.BorderLeftWidth = 0
            e.CellElement.BorderRightWidth = 0
            e.CellElement.BorderBottomWidth = 0
            e.CellElement.BorderTopWidth = 3
            e.CellElement.BorderTopColor = Color.Black
            e.CellElement.TextAlignment = ContentAlignment.MiddleCenter

            e.CellElement.ForeColor = Color.Green
            e.CellElement.Font = font_Renamed
        End If
    End Sub

    Private Sub gvDisposal_ViewCellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvDisposal.ViewCellFormatting
        Dim font_Renamed As Font = New Font(e.CellElement.Font, FontStyle.Bold)

        If TypeOf e.CellElement Is GridSummaryCellElement Then
            e.CellElement.DrawBorder = True
            e.CellElement.BorderBoxStyle = BorderBoxStyle.FourBorders
            e.CellElement.BorderLeftWidth = 0
            e.CellElement.BorderRightWidth = 0
            e.CellElement.BorderBottomWidth = 0
            e.CellElement.BorderTopWidth = 3
            e.CellElement.BorderTopColor = Color.Black
            e.CellElement.TextAlignment = ContentAlignment.MiddleCenter

            e.CellElement.ForeColor = Color.Green
            e.CellElement.Font = font_Renamed
        End If
    End Sub
End Class
