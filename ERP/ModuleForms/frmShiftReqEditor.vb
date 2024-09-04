Imports System.ComponentModel
Imports System.Windows.Media.Animation
Imports Telerik.Charting
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Imports CellFormattingEventArgs = Telerik.WinControls.UI.CellFormattingEventArgs

Public Class frmShiftReqEditor

    Private tempTable As New DataTable
    Private Sub FrmShiftRequirements_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Slipknot.changeTheme(Me)

        readyGrid()

        loadData()
    End Sub

    Private Sub readyGrid()

        Dim view As New ColumnGroupsViewDefinition()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvReq.Columns.Add(fldId)

        Dim fldLine As New GridViewDecimalColumn("Line")
        fldLine.FieldName = "fldLine"
        fldLine.Width = 90
        fldLine.TextAlignment = ContentAlignment.MiddleCenter
        fldLine.ReadOnly = True
        fldLine.ReadOnly = True
        gvReq.Columns.Add(fldLine)

        Dim model As New GridViewTextBoxColumn("Model")
        model.FieldName = "fldModel"
        model.ReadOnly = True
        model.Width = 200
        gvReq.Columns.Add(model)

        Dim dateStart As Date = dtpFrom.Value
        Dim groupNo As Integer = 1

        Do While dateStart <= dtpTo.Value

            Dim fldRecId As New GridViewTextBoxColumn("REC ID")
            fldRecId.FieldName = "fldRecId" & groupNo
            fldRecId.Width = 80
            fldRecId.ReadOnly = True
            fldRecId.IsVisible = False
            gvReq.Columns.Add(fldRecId)

            Dim fldWorkingHrs As New GridViewDecimalColumn("Working Hrs")
            fldWorkingHrs.FieldName = "fldWorkingHrs" & groupNo
            fldWorkingHrs.Width = 110
            fldWorkingHrs.ShowUpDownButtons = False
            fldWorkingHrs.DecimalPlaces = 3
            gvReq.Columns.Add(fldWorkingHrs)
            gvReq.Columns("fldWorkingHrs" & groupNo).FormatString = "{0:N3}"

            Dim fldCT As New GridViewDecimalColumn("C.T")
            fldCT.FieldName = "fldCT" & groupNo
            fldCT.Width = 80
            fldCT.ShowUpDownButtons = False
            gvReq.Columns.Add(fldCT)
            gvReq.Columns("fldCT" & groupNo).FormatString = "{0:N2}"

            Dim fldOA As New GridViewDecimalColumn("O.A (%)")
            fldOA.FieldName = "fldOA" & groupNo
            fldOA.Width = 80
            fldOA.ShowUpDownButtons = False
            gvReq.Columns.Add(fldOA)
            gvReq.Columns("fldOA" & groupNo).FormatString = "{0:N2}"

            Dim fldHour1 As New GridViewDecimalColumn("@ 1 hr")
            fldHour1.FieldName = "fldHour1" & groupNo
            fldHour1.Width = 80
            fldHour1.ShowUpDownButtons = False
            fldHour1.DecimalPlaces = 2
            gvReq.Columns.Add(fldHour1)
            gvReq.Columns("fldHour1" & groupNo).FormatString = "{0:N0}"

            Dim fldHour2 As New GridViewDecimalColumn("@7.083")
            fldHour2.FieldName = "fldHour2" & groupNo
            fldHour2.Width = 80
            fldHour2.ShowUpDownButtons = False
            fldHour2.DecimalPlaces = 0
            gvReq.Columns.Add(fldHour2)
            gvReq.Columns("fldHour2" & groupNo).FormatString = "{0:N0}"

            Dim inventory As New GridViewDecimalColumn("Inventory")
            inventory.FieldName = "fldInventory" & groupNo
            inventory.Width = 80
            inventory.ShowUpDownButtons = False
            inventory.DecimalPlaces = 0
            gvReq.Columns.Add(inventory)
            gvReq.Columns("fldInventory" & groupNo).FormatString = "{0:N0}"

            Dim backLog As New GridViewDecimalColumn("Backlog")
            backLog.FieldName = "fldBackLog" & groupNo
            backLog.Width = 80
            backLog.ShowUpDownButtons = False
            backLog.DecimalPlaces = 0
            gvReq.Columns.Add(backLog)
            gvReq.Columns("fldBackLog" & groupNo).FormatString = "{0:N0}"

            Dim fldDemand As New GridViewDecimalColumn("Demand")
            fldDemand.FieldName = "fldDemand" & groupNo
            fldDemand.Width = 80
            fldDemand.ShowUpDownButtons = False
            fldDemand.ReadOnly = False
            fldDemand.DecimalPlaces = 0
            gvReq.Columns.Add(fldDemand)
            gvReq.Columns("fldDemand" & groupNo).FormatString = "{0:N0}"

            Dim fldProdPlan As New GridViewDecimalColumn("Prod Plan")
            fldProdPlan.FieldName = "fldProdPlan" & groupNo
            fldProdPlan.Width = 80
            fldProdPlan.ReadOnly = True
            fldProdPlan.ShowUpDownButtons = False
            fldProdPlan.DecimalPlaces = 0
            gvReq.Columns.Add(fldProdPlan)
            gvReq.Columns("fldProdPlan" & groupNo).FormatString = "{0:N0}"

            Dim fldEqNoOfDays As New GridViewDecimalColumn("Equivalent no. of days")
            fldEqNoOfDays.FieldName = "fldEqNoOfDays" & groupNo
            fldEqNoOfDays.Width = 120
            fldEqNoOfDays.ShowUpDownButtons = False
            fldEqNoOfDays.DecimalPlaces = 0
            gvReq.Columns.Add(fldEqNoOfDays)
            gvReq.Columns("fldEqNoOfDays" & groupNo).FormatString = "{0:N0}"

            Dim fldEndingStock As New GridViewDecimalColumn("Ending Stock")
            fldEndingStock.FieldName = "fldEndingStock" & groupNo
            fldEndingStock.Width = 120
            fldEndingStock.ShowUpDownButtons = False
            fldEndingStock.DecimalPlaces = 0
            gvReq.Columns.Add(fldEndingStock)
            gvReq.Columns("fldEndingStock" & groupNo).FormatString = "{0:N0}"

            Dim fldTargetEndingInventory As New GridViewDecimalColumn("Target Ending Inventory")
            fldTargetEndingInventory.FieldName = "fldTargetEndingInventory" & groupNo
            fldTargetEndingInventory.Width = 150
            fldTargetEndingInventory.ShowUpDownButtons = False
            fldTargetEndingInventory.DecimalPlaces = 0
            gvReq.Columns.Add(fldTargetEndingInventory)
            gvReq.Columns("fldTargetEndingInventory" & groupNo).FormatString = "{0:N0}"

            Dim fldDailyTarget As New GridViewDecimalColumn("Daily Target")
            fldDailyTarget.FieldName = "fldDailyTarget" & groupNo
            fldDailyTarget.Width = 100
            fldDailyTarget.ShowUpDownButtons = False
            fldDailyTarget.DecimalPlaces = 0
            gvReq.Columns.Add(fldDailyTarget)
            gvReq.Columns("fldDailyTarget" & groupNo).FormatString = "{0:N0}"

            Dim fldActualGroup As New GridViewDecimalColumn("Actual Group")
            fldActualGroup.FieldName = "fldActualGroup" & groupNo
            fldActualGroup.Width = 100
            fldActualGroup.ShowUpDownButtons = False
            fldActualGroup.DecimalPlaces = 0
            gvReq.Columns.Add(fldActualGroup)
            gvReq.Columns("fldActualGroup" & groupNo).FormatString = "{0:N10}"

            Dim fldReqGroup As New GridViewDecimalColumn("Req'd Group")
            fldReqGroup.FieldName = "fldReqGroup" & groupNo
            fldReqGroup.Width = 100
            fldReqGroup.ShowUpDownButtons = False
            fldReqGroup.DecimalPlaces = 2
            gvReq.Columns.Add(fldReqGroup)
            gvReq.Columns("fldReqGroup" & groupNo).FormatString = "{0:N2}"

            Dim fldAdjustedGroup As New GridViewDecimalColumn("Adjusted Group")
            fldAdjustedGroup.FieldName = "fldAdjustedGroup" & groupNo
            fldAdjustedGroup.Width = 100
            fldAdjustedGroup.ShowUpDownButtons = False
            fldAdjustedGroup.DecimalPlaces = 0
            gvReq.Columns.Add(fldAdjustedGroup)
            gvReq.Columns("fldAdjustedGroup" & groupNo).FormatString = "{0:N0}"

            Dim fldShortage As New GridViewDecimalColumn("Shortage/Excess")
            fldShortage.FieldName = "fldShortage" & groupNo
            fldShortage.Width = 100
            fldShortage.ShowUpDownButtons = False
            fldShortage.DecimalPlaces = 0
            gvReq.Columns.Add(fldShortage)
            gvReq.Columns("fldShortage" & groupNo).FormatString = "{0:N0}"

            Dim fldReqWorkingDays As New GridViewDecimalColumn("Req'd Working Days")
            fldReqWorkingDays.FieldName = "fldReqWorkingDays" & groupNo
            fldReqWorkingDays.Width = 120
            fldReqWorkingDays.ShowUpDownButtons = False
            fldReqWorkingDays.DecimalPlaces = 0
            gvReq.Columns.Add(fldReqWorkingDays)
            gvReq.Columns("fldReqWorkingDays" & groupNo).FormatString = "{0:N0}"

            Dim safety As New GridViewDecimalColumn("Safety")
            safety.FieldName = "safety" & groupNo
            safety.Width = 120
            safety.ShowUpDownButtons = False
            safety.DecimalPlaces = 0
            gvReq.Columns.Add(safety)
            gvReq.Columns("safety" & groupNo).FormatString = "{0:N0}"

            Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
            fldRemarks.FieldName = "fldRemarks" & groupNo
            fldRemarks.Width = 120
            gvReq.Columns.Add(fldRemarks)
            gvReq.Columns("fldRemarks" & groupNo).FormatString = "{0:N0}"

            dateStart = dateStart.AddMonths(1)
            groupNo = groupNo + 1

        Loop

        gvReq.AllowAddNewRow = False
        gvReq.AllowDeleteRow = False
        gvReq.ShowFilteringRow = False
        gvReq.EnableFiltering = False
        gvReq.ShowGroupPanel = False
        gvReq.EnableGrouping = True

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(0).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldId")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldLine")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldModel")

        dateStart = dtpFrom.Value
        groupNo = 1

        Do While dateStart <= dtpTo.Value

            Dim normal As Integer
            Dim co As Integer
            Dim special As Integer
            Dim sunday As Integer

            Dim dr As DataRow = Slipknot.rowSelectManual("SELECT fldNormal, fldCo, fldSpecial, fldSunday FROM tblCalendarDaysCount WHERE DATE_FORMAT(fldMonthYear, '%b, %Y') = '" & dateStart.ToString("MMM, yyyy") & "'")

            If dr IsNot Nothing Then

                normal = Convert.ToInt32(dr.Item("fldNormal"))
                co = Convert.ToInt32(dr.Item("fldCo"))
                special = Convert.ToInt32(dr.Item("fldSpecial"))
                sunday = Convert.ToInt32(dr.Item("fldSunday"))

            End If

            Dim daysCountText As String = " (Normal Working Days = " & normal & ", Company Holidays = " & co & ", Special Holidays = " & special & ", Sundays = " & sunday & ")"

            view.ColumnGroups.Add(New GridViewColumnGroup(dateStart.ToString("MMMM yyyy") & daysCountText))
            view.ColumnGroups(groupNo).Rows.Add(New GridViewColumnGroupRow())

            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldRecId" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldWorkingHrs" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldCT" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldOA" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldHour1" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldHour2" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldInventory" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldBackLog" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldDemand" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldProdPlan" & groupNo)

            'If groupNo = 1 Then
            '    view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldEqNoOfDays" & groupNo)
            '    view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldEndingStock" & groupNo)
            '    view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldTargetEndingInventory" & groupNo)
            '    view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldDailyTarget" & groupNo)
            'End If

            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldEqNoOfDays" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldEndingStock" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldTargetEndingInventory" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldDailyTarget" & groupNo)

            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldActualGroup" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldReqGroup" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldAdjustedGroup" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldShortage" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("fldReqWorkingDays" & groupNo)
            view.ColumnGroups(groupNo).Rows(0).ColumnNames.Add("safety" & groupNo)

            dateStart = dateStart.AddMonths(1)
            groupNo = groupNo + 1

        Loop

        gvReq.ViewDefinition = view

    End Sub

    Private Sub loadData()

        tempTable.Columns.Add("fldId")
        tempTable.Columns.Add("fldLine", GetType(String))
        tempTable.Columns.Add("fldModel", GetType(String))

        Dim dateStart As Date = dtpFrom.Value
        Dim groupNo As Integer = 1

        Do While dateStart <= dtpTo.Value

            tempTable.Columns.Add("fldRecId" & groupNo, GetType(String))
            tempTable.Columns.Add("fldWorkingHrs" & groupNo, GetType(Decimal))
            tempTable.Columns.Add("fldCT" & groupNo, GetType(Decimal))
            tempTable.Columns.Add("fldOA" & groupNo, GetType(Decimal))
            tempTable.Columns.Add("fldHour1" & groupNo, GetType(Decimal))
            tempTable.Columns.Add("fldHour2" & groupNo, GetType(Decimal))
            tempTable.Columns.Add("fldInventory" & groupNo)
            tempTable.Columns.Add("fldBackLog" & groupNo)
            tempTable.Columns.Add("fldDemand" & groupNo, GetType(Decimal))
            tempTable.Columns.Add("fldProdPlan" & groupNo)
            tempTable.Columns.Add("fldEqNoOfDays" & groupNo)
            tempTable.Columns.Add("fldEndingStock" & groupNo)
            tempTable.Columns.Add("fldTargetEndingInventory" & groupNo)
            tempTable.Columns.Add("fldDailyTarget" & groupNo)
            tempTable.Columns.Add("fldActualGroup" & groupNo)
            tempTable.Columns.Add("fldReqGroup" & groupNo)
            tempTable.Columns.Add("fldAdjustedGroup" & groupNo)
            tempTable.Columns.Add("fldShortage" & groupNo)
            tempTable.Columns.Add("fldReqWorkingDays" & groupNo)
            tempTable.Columns.Add("safety" & groupNo)
            tempTable.Columns.Add("fldRemarks" & groupNo)

            dateStart = dateStart.AddMonths(1)
            groupNo = groupNo + 1

        Loop

        Dim dataArray() As String

        ReDim Preserve dataArray(21 * (groupNo - 1) + 1)

        Dim rowH As DataRow = Slipknot.rowSelectManual("SELECT fldDate FROM tblShiftReqDataH WHERE fldMainId = '" & txtId.Text & "'")

        Dim sqlGroupNo As Integer

        Dim line As String = String.Empty
        Dim model As String
        Dim fldRecId As String = Nothing
        Dim fldInvQty As Decimal
        Dim fldBacklog As Decimal
        Dim fldWorkingHrs As Decimal
        Dim fldCT As Decimal
        Dim fldOA As Decimal
        Dim hour1 As Decimal
        Dim hour2 As Decimal
        Dim models() As String
        Dim prodPlan As String = Nothing
        Dim CapacityPerDay As Double = 0
        Dim EndingStock As Double = 0
        Dim TargetEnding As Double = 0
        Dim EQNoOfDays As Double = 0
        Dim dailyTarget As Double = 0
        Dim actualGroup As Decimal = 0
        Dim reqDGroup As Decimal = 0
        Dim adjustedGroup As Decimal = 0
        Dim shortage As Decimal = 0
        Dim fldReqWorkingDays As Decimal
        Dim recDate As Date

        If rowH IsNot Nothing Then

            Dim dt1 As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblShiftReqDataD GROUP BY fldInitHID")

            For Each row As DataRow In dt1.Rows

                Dim dtAll As DataTable = Slipknot.dbSelectManual("SELECT 
                                                                  T1.fldId,
                                                                  T1.fldLine,
                                                                  T1.fldWorkingHrs,
                                                                  T1.fldGroupNo,
                                                                  T0.fldId AS fldRecId,
                                                                  T0.fldInitHID,
                                                                  T0.fldCT,
                                                                  T0.fldOA,
                                                                  T0.fldHour1,
                                                                  T0.fldHour2,
                                                                  T0.fldDate,
                                                                  T0.fldInvQty,
                                                                  T0.fldBacklog,                                                                  
                                                                  T0.fldReqWorkingDays,
                                                                  T0.fldDemand,
                                                                  T0.fldProdPlan,
                                                                  T0.fldEqNoOfDays,
                                                                  T0.fldEndingStock,
                                                                  T0.fldTargetEnding,
                                                                  T0.fldDailyTarget,
                                                                  T0.fldActualGroup,
                                                                  T0.fldReqDGroup,
                                                                  T0.fldAdjustedGroup,
                                                                  T0.fldShortage,
                                                                  T0.fldSafety,
                                                                  (SELECT GROUP_CONCAT(tblModelList.fldModelName SEPARATOR '/') FROM tblShiftReqDataM LEFT JOIN tblModelList ON tblShiftReqDataM.fldModelCode = tblModelList.fldCode WHERE tblShiftReqDataM.fldMainId = T0.fldInitHID AND tblShiftReqDataM.fldDate = T0.fldDate) AS model,
                                                                  (SELECT GROUP_CONCAT(tblModelList.fldCode SEPARATOR '/') FROM tblShiftReqDataM LEFT JOIN tblModelList ON tblShiftReqDataM.fldModelCode = tblModelList.fldCode WHERE tblShiftReqDataM.fldMainId = T0.fldInitHID AND tblShiftReqDataM.fldDate = T0.fldDate) AS modelCode,
                                                                  (3600 / T0.fldCT * (1 * (T0.fldOA / 100))) AS hour1,
                                                                  (SELECT hour1) * (SELECT fldWorkingHrs FROM tblShiftReqDataH WHERE fldId = T0.fldMainId) AS hour2
                                                                  FROM tblShiftReqDataD T0
                                                                  LEFT JOIN tblShiftReqDataH T1 ON T0.fldMainId = T1.fldInitHID AND T0.fldDate = T1.fldDate
                                                                  WHERE T0.fldInitHID = '" & row.Item("fldInitHID") & "'")


                For i As Integer = 0 To dtAll.Rows.Count - 1

                    sqlGroupNo = Convert.ToInt32(dtAll.Rows(i).Item("fldGroupNo"))
                    line = Convert.ToString(dtAll.Rows(i).Item("fldLine"))
                    model = Convert.ToString(dtAll.Rows(i).Item("model"))
                    fldRecId = Convert.ToString(dtAll.Rows(i).Item("fldRecId"))
                    fldInvQty = Convert.ToDecimal(dtAll.Rows(i).Item("fldInvQty"))
                    fldBacklog = Convert.ToDecimal(dtAll.Rows(i).Item("fldBacklog"))
                    prodPlan = Convert.ToDecimal(dtAll.Rows(i).Item("fldProdPlan"))
                    EQNoOfDays = Convert.ToDecimal(dtAll.Rows(i).Item("fldEqNoOfDays"))
                    EndingStock = Convert.ToDecimal(dtAll.Rows(i).Item("fldEndingStock"))
                    TargetEnding = Convert.ToDecimal(dtAll.Rows(i).Item("fldTargetEnding"))
                    dailyTarget = Convert.ToDecimal(dtAll.Rows(i).Item("fldDailyTarget"))
                    actualGroup = Convert.ToDecimal(dtAll.Rows(i).Item("fldActualGroup"))
                    reqDGroup = Convert.ToDecimal(dtAll.Rows(i).Item("fldReqDGroup"))
                    adjustedGroup = Convert.ToDecimal(dtAll.Rows(i).Item("fldAdjustedGroup"))
                    shortage = Convert.ToDecimal(dtAll.Rows(i).Item("fldShortage"))
                    fldWorkingHrs = Convert.ToDecimal(dtAll.Rows(i).Item("fldWorkingHrs"))
                    fldCT = Convert.ToDecimal(dtAll.Rows(i).Item("fldCT"))
                    fldOA = Convert.ToDecimal(dtAll.Rows(i).Item("fldOA"))
                    hour1 = Convert.ToDecimal(dtAll.Rows(i).Item("fldHour1"))
                    hour2 = Convert.ToDecimal(dtAll.Rows(i).Item("fldHour2"))
                    models = Convert.ToString(dtAll.Rows(i).Item("modelCode")).Split("/"c)
                    fldReqWorkingDays = Convert.ToDecimal(dtAll.Rows(i).Item("fldReqWorkingDays"))
                    recDate = Convert.ToDateTime(dtAll.Rows(i).Item("fldDate"))

                    Dim demandPerModel As String = 0
                    Dim safetyPerWeek As String = 0

                    Dim checkIfSaved As DataRow = Slipknot.rowSelectManual("SELECT fldSaved FROM tblShiftRecDates WHERE fldId = '" & txtId.Text & "'")

                    If checkIfSaved IsNot Nothing Then

                        If Convert.ToBoolean(checkIfSaved.Item("fldSaved")) Then
                            demandPerModel = Convert.ToString(dtAll.Rows(i).Item("fldDemand"))
                            safetyPerWeek = Convert.ToString(dtAll.Rows(i).Item("fldSafety"))
                        Else

                            If isDemandValueExists(model) = False Then

                                For Each s As String In models

                                    Dim idArrays As String = String.Empty

                                    Dim dtDemandGroups As DataTable = Slipknot.dbSelectManual("SELECT fldItemId FROM tblDemandGroupItems WHERE fldMainId = '" & txtSourceId.Text & "'")

                                    For Each rowGroups As DataRow In dtDemandGroups.Rows

                                        idArrays = idArrays & "," & Convert.ToString(rowGroups.Item("fldItemId"))

                                    Next

                                    Dim drDemandPerModel As DataRow = Slipknot.rowSelectManual("SELECT 
                                                                                                SUM(T0.fldValue) AS sumValue 
                                                                                                FROM tblPPDSETDFEAP T0 
                                                                                                LEFT JOIN tblItemPerModel T1 ON T0.fldItemCode = T1.fldItemCode
                                                                                                WHERE FIND_IN_SET(T0.fldParId, '" & idArrays & "') AND T1.fldModel = '" & s & "' AND DATE_FORMAT(T0.fldDate, '%b-%Y') = '" & recDate.ToString("MMM-yyyy") & "' ")

                                    Slipknot.addParameter("parIdArrays", idArrays)
                                    Slipknot.addParameter("parModel", s)
                                    Slipknot.addParameter("parDateYear", recDate.AddMonths(1).ToString("MMM-yyyy"))

                                    Dim drSafety As DataTable = Slipknot.dbSelect("SP_SelectSafetyStock")

                                    If Convert.ToString(drDemandPerModel.Item("sumValue")) <> "" Then
                                        demandPerModel = Convert.ToDecimal(demandPerModel) + Convert.ToDecimal(drDemandPerModel.Item("sumValue"))
                                    End If

                                    If Convert.ToString(drSafety(0).Item("sumValue")) <> "" Then
                                        safetyPerWeek = Convert.ToDecimal(safetyPerWeek) + Convert.ToDecimal(drSafety(0).Item("sumValue"))
                                    End If

                                    'If Convert.ToString(drSafety.Item("sumValue")) <> "" Then
                                    '    safetyPerWeek = Convert.ToDecimal(safetyPerWeek) + Convert.ToDecimal(drSafety.Item("sumValue"))
                                    'End If

                                Next

                                'If demandPerModel = 0 Then
                                '    demandPerModel = Nothing
                                'End If

                            End If

                        End If

                    End If

                    'Try

                    '    'hour1 = 3600 / Convert.ToDecimal(dtAll.Rows(i).Item("fldCT")) * ((1 * (Convert.ToDecimal(dtAll.Rows(i).Item("fldOA")) / 100)))
                    '    'hour2 = hour1 * fldWorkingHrs

                    '    'prodPlan = safetyPerWeek + demandPerModel + fldBacklog - fldInvQty

                    '    'EndingStock = fldInvQty + fldBacklog - demandPerModel + prodPlan

                    '    'EQNoOfDays = EndingStock / (demandPerModel / fldReqWorkingDays)

                    'Catch ex As Exception

                    'End Try

                    Try

                        'If prodPlan = String.Empty Then
                        '    prodPlan = 0
                        'End If

                        dataArray(0) = dtAll.Rows(i).Item("fldId")
                        dataArray(1) = line
                        dataArray(2) = model

                        If sqlGroupNo = 0 Then
                            dataArray(3) = fldRecId
                            dataArray(4) = fldWorkingHrs
                            dataArray(5) = fldCT
                            dataArray(6) = fldOA
                            dataArray(7) = hour1
                            dataArray(8) = hour2
                            dataArray(9) = fldInvQty
                            dataArray(10) = fldBacklog
                            dataArray(11) = demandPerModel
                            dataArray(12) = prodPlan
                            dataArray(13) = EQNoOfDays
                            dataArray(14) = EndingStock
                            dataArray(15) = TargetEnding
                            dataArray(16) = dailyTarget
                            dataArray(17) = actualGroup
                            dataArray(18) = reqDGroup
                            dataArray(19) = adjustedGroup
                            dataArray(20) = shortage
                            dataArray(21) = fldReqWorkingDays
                            dataArray(22) = safetyPerWeek
                        End If

                        If sqlGroupNo = 1 Then
                            dataArray(24) = fldRecId
                            dataArray(25) = fldWorkingHrs
                            dataArray(26) = fldCT
                            dataArray(27) = fldOA
                            dataArray(28) = hour1
                            dataArray(29) = hour2
                            dataArray(30) = fldInvQty
                            dataArray(31) = fldBacklog
                            dataArray(32) = demandPerModel
                            dataArray(33) = prodPlan
                            dataArray(34) = EQNoOfDays
                            dataArray(35) = EndingStock
                            dataArray(36) = TargetEnding
                            dataArray(37) = dailyTarget
                            dataArray(38) = actualGroup
                            dataArray(39) = reqDGroup
                            dataArray(40) = adjustedGroup
                            dataArray(41) = shortage
                            dataArray(42) = fldReqWorkingDays
                            dataArray(43) = safetyPerWeek
                        End If

                        If sqlGroupNo = 2 Then
                            dataArray(45) = fldRecId
                            dataArray(46) = fldWorkingHrs
                            dataArray(47) = fldCT
                            dataArray(48) = fldOA
                            dataArray(49) = hour1
                            dataArray(50) = hour2
                            dataArray(51) = fldInvQty
                            dataArray(52) = fldBacklog
                            dataArray(53) = demandPerModel
                            dataArray(54) = prodPlan
                            dataArray(55) = EQNoOfDays
                            dataArray(56) = EndingStock
                            dataArray(57) = TargetEnding
                            dataArray(58) = dailyTarget
                            dataArray(59) = actualGroup
                            dataArray(60) = reqDGroup
                            dataArray(61) = adjustedGroup
                            dataArray(62) = shortage
                            dataArray(63) = fldReqWorkingDays
                            dataArray(64) = safetyPerWeek
                        End If

                        If sqlGroupNo = 3 Then
                            dataArray(66) = fldRecId
                            dataArray(67) = fldWorkingHrs
                            dataArray(68) = fldCT
                            dataArray(69) = fldOA
                            dataArray(70) = hour1
                            dataArray(71) = hour2
                            dataArray(72) = fldInvQty
                            dataArray(73) = fldBacklog
                            dataArray(74) = demandPerModel
                            dataArray(75) = prodPlan
                            dataArray(76) = EQNoOfDays
                            dataArray(77) = EndingStock
                            dataArray(78) = TargetEnding
                            dataArray(79) = dailyTarget
                            dataArray(80) = actualGroup
                            dataArray(81) = reqDGroup
                            dataArray(82) = adjustedGroup
                            dataArray(83) = shortage
                            dataArray(84) = fldReqWorkingDays
                            dataArray(85) = safetyPerWeek
                        End If

                        If sqlGroupNo = 4 Then
                            dataArray(87) = fldRecId
                            dataArray(88) = fldWorkingHrs
                            dataArray(89) = fldCT
                            dataArray(90) = fldOA
                            dataArray(91) = hour1
                            dataArray(92) = hour2
                            dataArray(93) = fldInvQty
                            dataArray(94) = fldBacklog
                            dataArray(95) = demandPerModel
                            dataArray(96) = prodPlan
                            dataArray(101) = actualGroup
                            dataArray(102) = reqDGroup
                            dataArray(103) = adjustedGroup
                            dataArray(104) = shortage
                            dataArray(105) = fldReqWorkingDays
                            dataArray(106) = safetyPerWeek
                        End If

                        If sqlGroupNo = 5 Then
                            dataArray(108) = fldRecId
                            dataArray(109) = fldWorkingHrs
                            dataArray(110) = fldCT
                            dataArray(111) = fldOA
                            dataArray(112) = hour1
                            dataArray(113) = hour2
                            dataArray(114) = fldInvQty
                            dataArray(115) = fldBacklog
                            dataArray(116) = demandPerModel
                            dataArray(117) = prodPlan
                            dataArray(118) = EQNoOfDays
                            dataArray(119) = EndingStock
                            dataArray(120) = TargetEnding
                            dataArray(121) = dailyTarget
                            dataArray(122) = actualGroup
                            dataArray(123) = reqDGroup
                            dataArray(124) = adjustedGroup
                            dataArray(125) = shortage
                            dataArray(126) = fldReqWorkingDays
                            dataArray(127) = safetyPerWeek
                        End If

                        If sqlGroupNo = 6 Then
                            dataArray(129) = fldRecId
                            dataArray(130) = fldWorkingHrs
                            dataArray(131) = fldCT
                            dataArray(132) = fldOA
                            dataArray(133) = hour1
                            dataArray(134) = hour2
                            dataArray(135) = fldInvQty
                            dataArray(136) = fldBacklog
                            dataArray(137) = demandPerModel
                            dataArray(138) = prodPlan
                            dataArray(139) = EQNoOfDays
                            dataArray(140) = EndingStock
                            dataArray(141) = TargetEnding
                            dataArray(142) = dailyTarget
                            dataArray(143) = actualGroup
                            dataArray(144) = reqDGroup
                            dataArray(145) = adjustedGroup
                            dataArray(146) = shortage
                            dataArray(147) = fldReqWorkingDays
                            dataArray(148) = safetyPerWeek
                        End If

                        If sqlGroupNo = 7 Then
                            dataArray(150) = fldRecId
                            dataArray(151) = fldWorkingHrs
                            dataArray(152) = fldCT
                            dataArray(153) = fldOA
                            dataArray(154) = hour1
                            dataArray(155) = hour2
                            dataArray(156) = fldInvQty
                            dataArray(157) = fldBacklog
                            dataArray(158) = demandPerModel
                            dataArray(159) = prodPlan
                            dataArray(160) = EQNoOfDays
                            dataArray(161) = EndingStock
                            dataArray(162) = TargetEnding
                            dataArray(163) = dailyTarget
                            dataArray(164) = actualGroup
                            dataArray(165) = reqDGroup
                            dataArray(166) = adjustedGroup
                            dataArray(167) = shortage
                            dataArray(168) = fldReqWorkingDays
                            dataArray(169) = safetyPerWeek
                        End If

                        If sqlGroupNo = 8 Then
                            dataArray(171) = fldRecId
                            dataArray(172) = fldWorkingHrs
                            dataArray(173) = fldCT
                            dataArray(174) = fldOA
                            dataArray(175) = hour1
                            dataArray(176) = hour2
                            dataArray(177) = fldInvQty
                            dataArray(178) = fldBacklog
                            dataArray(179) = demandPerModel
                            dataArray(180) = prodPlan
                            dataArray(181) = EQNoOfDays
                            dataArray(182) = EndingStock
                            dataArray(183) = TargetEnding
                            dataArray(184) = dailyTarget
                            dataArray(185) = actualGroup
                            dataArray(186) = reqDGroup
                            dataArray(187) = adjustedGroup
                            dataArray(188) = shortage
                            dataArray(189) = fldReqWorkingDays
                            dataArray(190) = safetyPerWeek
                        End If

                        If sqlGroupNo = 9 Then
                            dataArray(192) = fldRecId
                            dataArray(193) = fldWorkingHrs
                            dataArray(194) = fldCT
                            dataArray(195) = fldOA
                            dataArray(196) = hour1
                            dataArray(197) = hour2
                            dataArray(198) = fldInvQty
                            dataArray(199) = fldBacklog
                            dataArray(200) = demandPerModel
                            dataArray(201) = prodPlan
                            dataArray(202) = EQNoOfDays
                            dataArray(203) = EndingStock
                            dataArray(204) = TargetEnding
                            dataArray(205) = dailyTarget
                            dataArray(206) = actualGroup
                            dataArray(207) = reqDGroup
                            dataArray(208) = adjustedGroup
                            dataArray(209) = shortage
                            dataArray(210) = fldReqWorkingDays
                            dataArray(211) = safetyPerWeek
                        End If

                        If sqlGroupNo = 10 Then
                            dataArray(213) = fldRecId
                            dataArray(214) = fldWorkingHrs
                            dataArray(215) = fldCT
                            dataArray(216) = fldOA
                            dataArray(217) = hour1
                            dataArray(218) = hour2
                            dataArray(219) = fldInvQty
                            dataArray(220) = fldBacklog
                            dataArray(221) = demandPerModel
                            dataArray(222) = prodPlan
                            dataArray(223) = EQNoOfDays
                            dataArray(224) = EndingStock
                            dataArray(225) = TargetEnding
                            dataArray(226) = dailyTarget
                            dataArray(227) = actualGroup
                            dataArray(228) = reqDGroup
                            dataArray(229) = adjustedGroup
                            dataArray(230) = shortage
                            dataArray(231) = fldReqWorkingDays
                            dataArray(232) = safetyPerWeek
                        End If

                        If sqlGroupNo = 11 Then
                            dataArray(234) = fldRecId
                            dataArray(235) = fldWorkingHrs
                            dataArray(236) = fldCT
                            dataArray(237) = fldOA
                            dataArray(238) = hour1
                            dataArray(239) = hour2
                            dataArray(240) = fldInvQty
                            dataArray(241) = fldBacklog
                            dataArray(242) = demandPerModel
                            dataArray(243) = prodPlan
                            dataArray(244) = EQNoOfDays
                            dataArray(245) = EndingStock
                            dataArray(246) = TargetEnding
                            dataArray(247) = dailyTarget
                            dataArray(248) = actualGroup
                            dataArray(249) = reqDGroup
                            dataArray(250) = adjustedGroup
                            dataArray(251) = shortage
                            dataArray(252) = fldReqWorkingDays
                            dataArray(253) = safetyPerWeek
                        End If

                    Catch ex As Exception

                    End Try

                Next

                tempTable.Rows.Add(dataArray)

            Next

        End If

        gvReq.DataSource = tempTable

    End Sub

    Private Function isDemandValueExists(ByVal model As String) As Boolean

        For Each row As DataRow In tempTable.Rows

            If model = Convert.ToString(row.Item("fldModel")) And Convert.ToString(row.Item("fldDemand1")) <> String.Empty Then

                Return True

                Exit Function
            End If

        Next

        Return False

    End Function

    Private Sub cbbExportData_Click(sender As Object, e As EventArgs) Handles cbbExportData.Click

        If gvReq.ChildRows.Count > 0 Then

            ' Assuming radGridView1 is your RadGridView instance
            Dim spreadExporter As New GridViewSpreadExport(gvReq)
            spreadExporter.ExportVisualSettings = My.Settings.setExportVisualSettings
            Dim exportRenderer As New SpreadExportRenderer()

            ' Create SaveFileDialog
            Dim saveFileDialog As New SaveFileDialog()
            saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx"
            saveFileDialog.Title = "Save As"
            saveFileDialog.FileName = saveFileDialog.FileName

            ' Show SaveFileDialog and export if the user selects a file
            If saveFileDialog.ShowDialog() = DialogResult.OK Then
                ' Set the chosen file path
                Dim filePath As String = saveFileDialog.FileName

                ' Run the export with the chosen file path
                spreadExporter.FileExportMode = FileExportMode.CreateOrOverrideFile
                spreadExporter.RunExport(filePath, exportRenderer)

                RadMessageBox.Show("Export Completed", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)

            End If

        End If

        'If gvReq.ChildRows.Count > 0 Then

        '    Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.gvReq)
        '    spreadStreamExport.ExportVisualSettings = True
        '    spreadStreamExport.ExportViewDefinition = True
        '    spreadStreamExport.HiddenColumnOption = HiddenOption.DoNotExport
        '    spreadStreamExport.HiddenRowOption = HiddenOption.DoNotExport

        '    SaveFileDialog1.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
        '    SaveFileDialog1.FilterIndex = 1
        '    SaveFileDialog1.RestoreDirectory = True

        '    If SaveFileDialog1.ShowDialog = DialogResult.OK Then
        '        AddHandler spreadStreamExport.AsyncExportProgressChanged, AddressOf SpreadStreamExport_AsyncExportProgressChanged
        '        AddHandler spreadStreamExport.AsyncExportCompleted, AddressOf SpreadStreamExport_AsyncExportCompleted
        '        spreadStreamExport.RunExportAsync(SaveFileDialog1.FileName, New SpreadStreamExportRenderer())
        '    End If

        'End If

    End Sub

    'Private Sub SpreadStreamExport_AsyncExportCompleted(ByVal sender As Object, ByVal e As AsyncCompletedEventArgs)
    '    RadMessageBox.Show("Export Completed", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
    'End Sub

    'Private Sub SpreadStreamExport_AsyncExportProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
    '    RadProgressBarElement1.Text = e.ProgressPercentage & "%"
    '    RadProgressBarElement1.Value1 = e.ProgressPercentage
    'End Sub

    Private Sub gvReq_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvReq.RowsChanged
        leCountRec.Text = gvReq.ChildRows.Count.ToString
    End Sub

    Private Sub gvReq_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvReq.CellEndEdit

        Dim dateStart As Date = dtpFrom.Value
        Dim groupNo As Integer = 1

        'Try

        Dim srcLine As String = String.Empty
        Dim hour2 As Decimal = 0
        Dim actualGroup As Integer = 0
        Dim demandQty As Decimal = 0
        Dim backlogQty As Decimal = 0
        Dim inventoryQty As Decimal = 0
        Dim demandNextMonthQty As Decimal = 0
        Dim normalDaysQty As Decimal = 0
        Dim safetyQty As Decimal = 0
        Dim WorkingHrsPerGroup As Decimal = 0
        Dim OA As Decimal = 0
        Dim CT As Decimal = 0

        Dim CapacityPerDay As Decimal = 0
        Dim ProdPlan As Decimal = 0
        Dim EndingStock As Decimal = 0
        Dim ReqWorkingDays As Decimal = 0
        Dim EQNoOfDays As Decimal = 0
        Dim TargetEndInv As Decimal = 0
        Dim DailyTarget As Decimal = 0
        Dim ReqdGroup As Double = 0

        Do While dateStart <= dtpTo.Value

            srcLine = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldLine").Value)
            hour2 = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldHour2" & groupNo).Value)
            demandQty = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldDemand" & groupNo).Value)
            backlogQty = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldBackLog" & groupNo).Value)
            inventoryQty = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldInventory" & groupNo).Value)

            Try
                demandNextMonthQty = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldDemand" & groupNo + 1).Value)
            Catch ex As Exception

            End Try

            safetyQty = Convert.ToDecimal(gvReq.CurrentRow.Cells("safety" & groupNo).Value)

            Dim dr As DataRow = Slipknot.rowSelectManual("SELECT fldNormal FROM tblCalendarDaysCount WHERE DATE_FORMAT(fldMonthYear, '%b, %Y') = '" & dateStart.ToString("MMM, yyyy") & "'")

            If dr IsNot Nothing Then
                normalDaysQty = Convert.ToInt32(dr.Item("fldNormal"))
            End If

            ProdPlan = safetyQty + demandQty + backlogQty - inventoryQty

            If ProdPlan < 0 Then
                ProdPlan = 0
            End If

            EndingStock = inventoryQty + backlogQty - demandQty + ProdPlan

            gvReq.CurrentRow.Cells("fldProdPlan" & groupNo).Value = Math.Truncate(ProdPlan)
            gvReq.CurrentRow.Cells("fldEndingStock" & groupNo).Value = Math.Truncate(EndingStock)

            Try

                If gvReq.CurrentColumn.FieldName <> "fldInventory1" Then
                    gvReq.CurrentRow.Cells("fldInventory" & groupNo).Value = gvReq.CurrentRow.Cells("fldEndingStock" & groupNo - 1).Value
                End If

            Catch ex As Exception

            End Try

            Try
                actualGroup = Convert.ToInt32(gvReq.CurrentRow.Cells("fldActualGroup" & groupNo).Value)
            Catch ex As Exception

            End Try

            CapacityPerDay = hour2 * actualGroup

            If CapacityPerDay <> 0 Then
                ReqWorkingDays = ProdPlan / CapacityPerDay
            End If

            If demandNextMonthQty <> 0 Then
                EQNoOfDays = EndingStock / (demandNextMonthQty / 20)
            End If

            TargetEndInv = (demandQty / 20) * 3

            If normalDaysQty <> 0 Then
                DailyTarget = demandQty / normalDaysQty
            End If

            gvReq.CurrentRow.Cells("fldReqWorkingDays" & groupNo).Value = Math.Truncate(ReqWorkingDays)
            gvReq.CurrentRow.Cells("fldEqNoOfDays" & groupNo).Value = Math.Truncate(EQNoOfDays)
            gvReq.CurrentRow.Cells("fldTargetEndingInventory" & groupNo).Value = Math.Truncate(TargetEndInv)
            gvReq.CurrentRow.Cells("fldDailyTarget" & groupNo).Value = Math.Truncate(DailyTarget)

            Try
                WorkingHrsPerGroup = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldWorkingHrs" & groupNo).Value)
            Catch ex As Exception

            End Try

            Try
                OA = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldOA" & groupNo).Value)
            Catch ex As Exception

            End Try

            Try
                CT = Convert.ToDecimal(gvReq.CurrentRow.Cells("fldCT" & groupNo).Value)
            Catch ex As Exception

            End Try

            If normalDaysQty <> 0 And WorkingHrsPerGroup <> 0 And OA <> 0 And CT <> 0 Then

                Dim totalProdPlan = getTotalProdPlan(srcLine, groupNo)

                'MsgBox(totalProdPlan & " / " & normalDaysQty & " / (" & WorkingHrsPerGroup & " * 3600 * " & OA & " / " & CT & ")")

                ReqdGroup = totalProdPlan / normalDaysQty / (WorkingHrsPerGroup * 3600 * OA / CT)

            End If

            gvReq.CurrentRow.Cells("fldReqGroup" & groupNo).Value = Math.Round(ReqdGroup, 2, MidpointRounding.AwayFromZero)

            dateStart = dateStart.AddMonths(1)
            groupNo = groupNo + 1

        Loop

        'Catch ex As Exception

        'End Try

    End Sub

    Private Function getTotalProdPlan(ByVal line As String, ByVal groupNo As Integer) As Decimal

        getTotalProdPlan = 0

        For Each row As GridViewRowInfo In gvReq.Rows

            If Convert.ToString(row.Cells("fldLine").Value) = line Then
                getTotalProdPlan = getTotalProdPlan + Convert.ToDecimal(row.Cells("fldProdPlan" & groupNo).Value)
            End If

        Next

        Return getTotalProdPlan

    End Function

    Private Sub cbbSave_Click(sender As Object, e As EventArgs) Handles cbbSave.Click

        If BulletForMyValentine.isRW("fldModProductionPlanning") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If KillSwitch.updateShiftDatesSaved(txtId.Text) Then

            Dim dateStart As Date = dtpFrom.Value
            Dim groupNo As Integer = 1

            Dim fldRecId As String = Nothing
            Dim fldWorkingHrs As Decimal = 0
            Dim fldCT As Decimal = 0
            Dim fldOA As Decimal = 0
            Dim fldHour1 As Decimal = 0
            Dim fldHour2 As Decimal = 0
            Dim fldInvQty As Decimal = 0
            Dim fldBacklog As Decimal = 0
            Dim fldDemand As Decimal = 0
            Dim fldProdPlan As Decimal = 0
            Dim fldEqNoOfDays As Decimal = 0
            Dim fldEndingStock As Decimal = 0
            Dim fldTargetEnding As Decimal = 0
            Dim fldDailyTarget As Decimal = 0
            Dim fldActualGroup As Decimal = 0
            Dim fldReqDGroup As Decimal = 0
            Dim fldAdjustedGroup As Decimal = 0
            Dim fldShortage As Decimal = 0
            Dim fldReqWorkingDays As Decimal = 0
            Dim safety As Decimal = 0

            Do While dateStart <= dtpTo.Value

                For Each row As GridViewRowInfo In gvReq.Rows

                    fldRecId = Convert.ToString(row.Cells("fldRecId" & groupNo).Value)
                    fldWorkingHrs = Convert.ToDecimal(row.Cells("fldWorkingHrs" & groupNo).Value)
                    fldCT = Convert.ToDecimal(row.Cells("fldCT" & groupNo).Value)
                    fldOA = Convert.ToDecimal(row.Cells("fldOA" & groupNo).Value)
                    fldHour1 = Convert.ToDecimal(row.Cells("fldHour1" & groupNo).Value)
                    fldHour2 = Convert.ToDecimal(row.Cells("fldHour2" & groupNo).Value)
                    fldInvQty = Convert.ToDecimal(row.Cells("fldInventory" & groupNo).Value)
                    fldBacklog = Convert.ToDecimal(row.Cells("fldBackLog" & groupNo).Value)
                    fldDemand = Convert.ToDecimal(row.Cells("fldDemand" & groupNo).Value)
                    fldProdPlan = Convert.ToDecimal(row.Cells("fldProdPlan" & groupNo).Value)
                    fldEqNoOfDays = Convert.ToDecimal(row.Cells("fldEqNoOfDays" & groupNo).Value)
                    fldEndingStock = Convert.ToDecimal(row.Cells("fldEndingStock" & groupNo).Value)
                    fldTargetEnding = Convert.ToDecimal(row.Cells("fldTargetEndingInventory" & groupNo).Value)
                    fldDailyTarget = Convert.ToDecimal(row.Cells("fldDailyTarget" & groupNo).Value)
                    fldActualGroup = Convert.ToDecimal(row.Cells("fldActualGroup" & groupNo).Value)
                    fldReqDGroup = Convert.ToDecimal(row.Cells("fldReqGroup" & groupNo).Value)
                    fldAdjustedGroup = Convert.ToDecimal(row.Cells("fldAdjustedGroup" & groupNo).Value)
                    fldShortage = Convert.ToDecimal(row.Cells("fldShortage" & groupNo).Value)
                    fldReqWorkingDays = Convert.ToDecimal(row.Cells("fldReqWorkingDays" & groupNo).Value)
                    safety = Convert.ToDecimal(row.Cells("safety" & groupNo).Value)

                    KillSwitch.updateShiftReqDataD(fldRecId, fldCT, fldOA, fldHour1, fldHour2, fldInvQty, fldBacklog, fldDemand, fldProdPlan, fldEqNoOfDays, fldEndingStock, fldTargetEnding, fldDailyTarget, fldActualGroup, fldReqDGroup, fldAdjustedGroup, fldShortage, fldReqWorkingDays, safety)

                    'KillSwitch.updateShiftReqDataD(fldRecId, fldInvQty, fldBacklog, fldDemand, fldReqWorkingDays, safety)

                Next

                dateStart = dateStart.AddMonths(1)
                groupNo = groupNo + 1

            Loop

        End If

    End Sub

    'Private Sub RadGridView1_CellFormatting(ByVal sender As Object, ByVal e As Telerik.WinControls.UI.CellFormattingEventArgs)
    '    e.CellElement.ResetValue(LightVisualElement.DrawBorderProperty, Telerik.WinControls.ValueResetFlags.Local)
    '    e.CellElement.ResetValue(LightVisualElement.DrawTextProperty, Telerik.WinControls.ValueResetFlags.Local)

    '    If e.Column.Name = "fldLine" Then
    '        HideBorders(e, gvReq)
    '    End If
    'End Sub

    'Private Sub HideBorders(ByVal e As CellFormattingEventArgs, ByVal grid As RadGridView)
    '    Dim themeName As String = grid.ElementTree.ThemeName

    '    If themeName = "Desert" Then
    '        Return
    '    End If

    '    Dim isSpecialTheme As Boolean = (themeName = "VisualStudio2012Dark") OrElse (themeName = "VisualStudio2012Light") OrElse (themeName = "Windows8")
    '    Dim index As Integer = e.Row.ViewInfo.ChildRows.IndexOf(e.Row)

    '    If index < 0 Then
    '        Return
    '    End If

    '    Dim shouldDrawText As Boolean = True

    '    If index - 1 >= 0 Then
    '        shouldDrawText = (grid.ChildRows(index).Cells(e.ColumnIndex).Value & "") <> (grid.ChildRows(index - 1).Cells(e.ColumnIndex).Value & "")
    '        e.CellElement.DrawText = shouldDrawText
    '        e.CellElement.DrawBorder = shouldDrawText
    '    End If

    '    If index + 1 < grid.ChildRows.Count Then
    '        Dim shouldRemoveBorder As Boolean = (grid.ChildRows(index).Cells(e.ColumnIndex).Value & "") = (grid.ChildRows(index + 1).Cells(e.ColumnIndex).Value & "")

    '        If Not isSpecialTheme Then
    '            e.CellElement.DrawBorder = Not shouldRemoveBorder AndAlso shouldDrawText
    '        End If

    '        e.CellElement.RowElement.DrawBorder = Not shouldRemoveBorder
    '    End If
    'End Sub

    'Private Sub gvReq_PrintCellPaint(sender As Object, e As PrintCellPaintEventArgs) Handles gvReq.PrintCellPaint
    '    If e.Row.Index >= 0 Then
    '        Dim cell As GridViewCellInfo = Me.gvReq.Rows(e.Row.Index).Cells(e.Column.Index)

    '        If cell.Style.BorderTopColor = Color.Transparent Then
    '            e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left + 1, e.CellRect.Top), New Point(e.CellRect.Right - 1, e.CellRect.Top))
    '        End If
    '        If cell.Style.BorderLeftColor = Color.Transparent Then
    '            e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left, e.CellRect.Top), New Point(e.CellRect.Left - 1, e.CellRect.Bottom))
    '        End If
    '        If cell.Style.ForeColor = Color.Transparent Then
    '            Dim r As New Rectangle(e.CellRect.X + 1, e.CellRect.Y + 1, e.CellRect.Width - 2, e.CellRect.Height - 2)
    '            e.Graphics.FillRectangle(Brushes.White, r)
    '        End If
    '    End If
    'End Sub

End Class
