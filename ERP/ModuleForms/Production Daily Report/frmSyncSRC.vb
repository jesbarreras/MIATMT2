'Imports FEAPNS.DataAccess

Public Class FrmSyncSRC_vb
    'Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Dim CurrStatus As String = "^w^/"
    Dim PlannedDT As Integer
    Dim UnplannedDT As Integer
    Private Sub FrmSyncSRC_vb_Load(sender As Object, e As EventArgs) Handles MyBase.Load



    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Dim DTDailyReport As DataTable = Zeta.SelectDailyReportSync(globalVariables.SRCSyncModel, globalVariables.SRCSyncDate, globalVariables.SRCSyncLine, globalVariables.SRCSyncShift)

        Dim SyncID As Integer = DTDailyReport.Rows(0).Item("fldID")

        Dim DTManpower As DataTable = Zeta.SelectSRCSyncManPower(SyncID)
        Dim ManpowerCounter = 0

        Slipknot.dbAED_SQL(" SET SQL_SAFE_UPDATES = 0; Delete from tblDailyReportSRCManpower where fldDRID=" & globalVariables.SRCSyncID & ";SET SQL_SAFE_UPDATES = 1;")

        While ManpowerCounter <= DTManpower.Rows.Count - 1

            Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
            Slipknot.addParameter("parProcName", DTManpower.Rows(ManpowerCounter).Item("fldProcessName").ToString)
            Slipknot.addParameter("parEmp", DTManpower.Rows(ManpowerCounter).Item("fldEmployee").ToString)
            Slipknot.addParameter("parQualified", DTManpower.Rows(ManpowerCounter).Item("fldQualify"))
            Slipknot.addParameter("parTrans", DTManpower.Rows(ManpowerCounter).Item("fldTransfer"))
            Slipknot.addParameter("parTrain", DTManpower.Rows(ManpowerCounter).Item("fldTrainee"))
            Slipknot.addParameter("parUser", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRC_InsertManpowerData")

            Threading.Thread.Sleep(60)
            Dim RowCount As Integer = DTManpower.Rows.Count - 1
            CurrStatus = "Saving Manpower"
            Dim percent As Double = (ManpowerCounter / RowCount * 100)
            BackgroundWorker1.ReportProgress(Convert.ToInt32(percent))
            ManpowerCounter = ManpowerCounter + 1

        End While

        Slipknot.dbAED_SQL("SET SQL_SAFE_UPDATES = 0; Delete from tblDailyReportSRCHourlyQuality where fldDRID=" & globalVariables.SRCSyncID & "; SET SQL_SAFE_UPDATES = 1;")
        Dim DTHourly As DataTable = Zeta.SelectSRCSyncHourly(SyncID)
        Dim HourlyCounter = 0
        While HourlyCounter <= DTHourly.Rows.Count - 1

            Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
            Slipknot.addParameter("parTime", DTHourly.Rows(HourlyCounter).Item("fldTime").ToString)
            Slipknot.addParameter("parCableG", DTHourly.Rows(HourlyCounter).Item("fldCableG"))
            Slipknot.addParameter("parStatorG", DTHourly.Rows(HourlyCounter).Item("fldStatorG"))
            Slipknot.addParameter("parFinalProdCheck", DTHourly.Rows(HourlyCounter).Item("fldFinalProdCheck"))
            Slipknot.addParameter("parRotator", DTHourly.Rows(HourlyCounter).Item("fldRotator"))
            Slipknot.addParameter("parStator", DTHourly.Rows(HourlyCounter).Item("fldStator"))
            Slipknot.addParameter("parSubStator", DTHourly.Rows(HourlyCounter).Item("fldSubStator"))
            Slipknot.addParameter("parSleeve", DTHourly.Rows(HourlyCounter).Item("fldSleeve"))
            Slipknot.addParameter("parBarcode", DTHourly.Rows(HourlyCounter).Item("fldBarcode").ToString)
            Slipknot.addParameter("parPlan", DTHourly.Rows(HourlyCounter).Item("fldPlan"))
            Slipknot.addParameter("parActual", DTHourly.Rows(HourlyCounter).Item("fldActual"))
            Slipknot.addParameter("parDeviation", DTHourly.Rows(HourlyCounter).Item("fldDeviation"))
            Slipknot.addParameter("parElectrical", DTHourly.Rows(HourlyCounter).Item("fldElectrical"))
            Slipknot.addParameter("parFunction", DTHourly.Rows(HourlyCounter).Item("fldFunction"))
            Slipknot.addParameter("parFinal", DTHourly.Rows(HourlyCounter).Item("fldFinal"))
            Slipknot.addParameter("parUser", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRC_InsertHourlyQuality")

            Threading.Thread.Sleep(60)
            Dim RowCount As Integer = DTHourly.Rows.Count - 1
            CurrStatus = "Saving Hourly"
            Dim percent As Double = (HourlyCounter / RowCount * 100)
            BackgroundWorker1.ReportProgress(Convert.ToInt32(percent))
            HourlyCounter = HourlyCounter + 1
        End While

        Dim ShiftConv As String = ""

        If globalVariables.SRCSyncShift = "6AM-2PM(1st Shift)" Then
            ShiftConv = "1st Shift"
        ElseIf globalVariables.SRCSyncShift = "6AM-6PM" Then
            ShiftConv = "Day Shift"
        ElseIf globalVariables.SRCSyncShift = "2PM-10PM(2nd Shift)" Then
            ShiftConv = "2nd Shift"
        ElseIf globalVariables.SRCSyncShift = "6PM-6AM" Then
            ShiftConv = "Night Shift"
        ElseIf globalVariables.SRCSyncShift = "10PM-6AM(3rd Shift)" Then
            ShiftConv = "3rd Shift"
        End If

        Slipknot.addParameter("parModel", globalVariables.SRCSyncModel)
        Slipknot.addParameter("parShift", ShiftConv)
        Slipknot.addParameter("parDate", globalVariables.SRCSyncDate)
        Slipknot.addParameter("parPlan", 1)
        Slipknot.addParameter("parType", "ASSY")
        Dim DTDownTimeCheckPlan As DataTable = Slipknot.dbSelect("SP_SRCDownTime_SelectByDailyReport")
        If DTDownTimeCheckPlan.Rows.Count >= 1 Then
            If IsDBNull(DTDownTimeCheckPlan.Rows(0).Item("TotalDT")) Then
                PlannedDT = 0
            Else
                PlannedDT = Convert.ToInt32(DTDownTimeCheckPlan.Rows(0).Item("TotalDT"))
            End If
        Else
            PlannedDT = 0
        End If


        Slipknot.addParameter("parModel", globalVariables.SRCSyncModel)
        Slipknot.addParameter("parShift", ShiftConv)
        Slipknot.addParameter("parDate", globalVariables.SRCSyncDate)
        Slipknot.addParameter("parPlan", 0)
        Slipknot.addParameter("parType", "ASSY")
        Dim DTDownTimeCheckUnplan As DataTable = Slipknot.dbSelect("SP_SRCDownTime_SelectByDailyReport2")
        If DTDownTimeCheckUnplan.Rows.Count >= 1 Then
            If IsDBNull(DTDownTimeCheckUnplan.Rows(0).Item("TotalDT")) Then
                UnplannedDT = 0
            Else
                UnplannedDT = Convert.ToInt32(DTDownTimeCheckUnplan.Rows(0).Item("TotalDT"))
            End If
        Else
            UnplannedDT = 0
        End If

        Slipknot.dbAED_SQL("SET SQL_SAFE_UPDATES = 0; Delete from tblDailyReportAssyLineEff where fldDRID=" & globalVariables.SRCSyncID & "; SET SQL_SAFE_UPDATES = 1;")
        Dim DTAssyLineEff As DataTable = Zeta.SelectSRCSyncAssyLineEff(SyncID)
        Dim AssyLineEffCounter = 0
        If DTAssyLineEff.Rows.Count <= 1 Then

            Dim sum As Decimal = 0

            For Each row As DataRow In DTAssyLineEff.Rows

                Dim fldGoodQty As Integer = row.Item("fldGoodQty")
                sum = sum + fldGoodQty
            Next

            Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
            Slipknot.addParameter("parTimePartition", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldTimePartition").ToString)
            Slipknot.addParameter("parOpTime", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldOpTime"))
            Slipknot.addParameter("parHotto", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldHotto"))
            Slipknot.addParameter("parPlanDownTime", PlannedDT)
            Slipknot.addParameter("parUnPlanDownTime", UnplannedDT)
            Slipknot.addParameter("parCycleTime", ComputeCycleTime(DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldHotto"), PlannedDT, UnplannedDT, DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldOpTime"), sum))
            Slipknot.addParameter("parCustomer", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldCustomer").ToString)
            Slipknot.addParameter("parFGNo", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldFGNo").ToString)
            Slipknot.addParameter("parModel", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldModel").ToString)
            Slipknot.addParameter("parModelCode", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldModelCode").ToString)
            Slipknot.addParameter("parLotNo", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldLotNo").ToString)
            Slipknot.addParameter("parGoodQty", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldGoodQty"))
            Slipknot.addParameter("parReplacement", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldReplacement"))
            Slipknot.addParameter("parAssyScrap", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldAssyScrap"))
            Slipknot.addParameter("parSample", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldSample"))
            Slipknot.addParameter("parUser", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRC_InsertAssyLineEff")
            Threading.Thread.Sleep(60)
            CurrStatus = "Saving Assy Line Eff"
            BackgroundWorker1.ReportProgress(Convert.ToInt32(100))
        Else
            While AssyLineEffCounter <= DTAssyLineEff.Rows.Count - 1
                Dim sum As Decimal = 0

                For Each row As DataRow In DTAssyLineEff.Rows

                    Dim fldGoodQty As Integer = row.Item("fldGoodQty")
                    sum = sum + fldGoodQty
                Next

                Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
                Slipknot.addParameter("parTimePartition", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldTimePartition").ToString)
                Slipknot.addParameter("parOpTime", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldOpTime"))
                Slipknot.addParameter("parHotto", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldHotto"))
                Slipknot.addParameter("parPlanDownTime", PlannedDT)
                Slipknot.addParameter("parUnPlanDownTime", UnplannedDT)
                Slipknot.addParameter("parCycleTime", ComputeCycleTime(DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldHotto"), PlannedDT, UnplannedDT, DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldOpTime"), sum))
                Slipknot.addParameter("parCustomer", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldCustomer").ToString)
                Slipknot.addParameter("parFGNo", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldFGNo").ToString)
                Slipknot.addParameter("parModel", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldModel").ToString)
                Slipknot.addParameter("parModelCode", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldModelCode").ToString)
                Slipknot.addParameter("parLotNo", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldLotNo").ToString)
                Slipknot.addParameter("parGoodQty", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldGoodQty"))
                Slipknot.addParameter("parReplacement", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldReplacement"))
                Slipknot.addParameter("parAssyScrap", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldAssyScrap"))
                Slipknot.addParameter("parSample", DTAssyLineEff.Rows(AssyLineEffCounter).Item("fldSample"))
                Slipknot.addParameter("parUser", globalVariables.currentUser(1))
                Slipknot.dbAED("SP_SRC_InsertAssyLineEff")
                Threading.Thread.Sleep(60)
                CurrStatus = "Saving Assy Line Eff"
                BackgroundWorker1.ReportProgress(Convert.ToInt32(100))
                AssyLineEffCounter = AssyLineEffCounter + 1
            End While
        End If


        Slipknot.dbAED_SQL("SET SQL_SAFE_UPDATES = 0; Delete from tblDailyReportSRCAssy where fldDRID=" & globalVariables.SRCSyncID & "; SET SQL_SAFE_UPDATES = 1;")
        Dim DTAssy As DataTable = Zeta.SelectSRCSyncAssy(SyncID)
        Dim AssyCounter = 0
        While AssyCounter <= DTAssy.Rows.Count - 1

            Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
            Slipknot.addParameter("parPartNo", DTAssy.Rows(AssyCounter).Item("fldPartNo").ToString)
            Slipknot.addParameter("parPartName", DTAssy.Rows(AssyCounter).Item("fldPartName").ToString)
            Slipknot.addParameter("parLotNo", DTAssy.Rows(AssyCounter).Item("fldLotNo").ToString)
            Slipknot.addParameter("parScrapQty", DTAssy.Rows(AssyCounter).Item("fldScrapQty").ToString)
            Slipknot.addParameter("parPurgeQty", DTAssy.Rows(AssyCounter).Item("fldPurgeQty").ToString)
            Slipknot.addParameter("parQASample", DTAssy.Rows(AssyCounter).Item("fldQASample").ToString)
            Slipknot.addParameter("parEngSample", DTAssy.Rows(AssyCounter).Item("fldEngSample").ToString)
            Slipknot.addParameter("parAddedBy", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRC_InsertSRCAssy")

            Threading.Thread.Sleep(60)
            Dim RowCount As Integer = DTAssy.Rows.Count - 1
            CurrStatus = "Saving SRC Assy"
            Dim percent As Double = (AssyCounter / RowCount * 100)
            BackgroundWorker1.ReportProgress(Convert.ToInt32(percent))
            AssyCounter = AssyCounter + 1

        End While

        Slipknot.dbAED_SQL("SET SQL_SAFE_UPDATES = 0; Delete From tblDailyReportSRCInProcDefect where fldDRID=" & globalVariables.SRCSyncID & "; SET SQL_SAFE_UPDATES = 1;")
        Dim DTDefects As DataTable = Zeta.SelectSRCSyncDefects(SyncID)
        Dim DefectsCounter = 0
        While DefectsCounter <= DTDefects.Rows.Count - 1

            Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
            Slipknot.addParameter("parDefCode", DTDefects.Rows(DefectsCounter).Item("fldDefCode").ToString)
            Slipknot.addParameter("parPartName", DTDefects.Rows(DefectsCounter).Item("fldPartName").ToString)
            Slipknot.addParameter("parMan", DTDefects.Rows(DefectsCounter).Item("fldMan"))
            Slipknot.addParameter("parMachine", DTDefects.Rows(DefectsCounter).Item("fldMachine"))
            Slipknot.addParameter("parIM", DTDefects.Rows(DefectsCounter).Item("fldIM"))
            Slipknot.addParameter("parFFC", DTDefects.Rows(DefectsCounter).Item("fldFFC"))
            Slipknot.addParameter("parSubAssy", DTDefects.Rows(DefectsCounter).Item("fldSubAssy"))
            Slipknot.addParameter("parRM", DTDefects.Rows(DefectsCounter).Item("fldRM"))
            Slipknot.addParameter("parCateg", DTDefects.Rows(DefectsCounter).Item("fldCateg").ToString)
            Slipknot.addParameter("parAddedBy", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRC_InsertSRCInProcDefect")

            Threading.Thread.Sleep(60)
            Dim RowCount As Integer = DTDefects.Rows.Count - 1
            CurrStatus = "Saving Defects"
            Dim percent As Double = (DefectsCounter / RowCount * 100)
            BackgroundWorker1.ReportProgress(Convert.ToInt32(percent))
            DefectsCounter = DefectsCounter + 1

        End While


        Slipknot.dbAED_SQL("SET SQL_SAFE_UPDATES = 0; Delete From tblDailyReportSRCOtherDetails where fldDRID=" & globalVariables.SRCSyncID & "; SET SQL_SAFE_UPDATES = 1;")
        Dim DTOthers As DataTable = Zeta.SelectSRCSyncOther(SyncID)

        Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
        Slipknot.addParameter("parMoldParts", DTOthers.Rows(0).Item("fldMoldParts").ToString)
        Slipknot.addParameter("parInitProd", DTOthers.Rows(0).Item("fldInitProd").ToString)
        Slipknot.addParameter("parOthers", DTOthers.Rows(0).Item("fldOthers").ToString)
        Slipknot.addParameter("parAddedBy", globalVariables.currentUser(1))
        Slipknot.dbAED("SP_SRCDailyReport_InsertOtherDetails")

        Threading.Thread.Sleep(60)
        CurrStatus = "Saving Others"
        BackgroundWorker1.ReportProgress(Convert.ToInt32(100))


        Slipknot.dbAED_SQL("SET SQL_SAFE_UPDATES = 0; DELETE FROM tblDailyReportSRCRMWIP where fldDRID=" & globalVariables.SRCSyncID & ";SET SQL_SAFE_UPDATES = 1;")
        Dim DTLotNo As DataTable = Zeta.SelectSRCSyncLotNo(SyncID)
        Dim LotNoCounter = 0
        While LotNoCounter <= DTLotNo.Rows.Count - 1

            Slipknot.addParameter("parDRID", globalVariables.SRCSyncID)
            Slipknot.addParameter("parTime", DTLotNo.Rows(LotNoCounter).Item("fldTime").ToString)
            Slipknot.addParameter("parBoxNo", DTLotNo.Rows(LotNoCounter).Item("fldBoxNo").ToString)
            Slipknot.addParameter("parPartName", DTLotNo.Rows(LotNoCounter).Item("fldPartName").ToString)
            Slipknot.addParameter("parLotNo", DTLotNo.Rows(LotNoCounter).Item("fldLotNo").ToString)
            Slipknot.addParameter("parCavNo", DTLotNo.Rows(LotNoCounter).Item("fldCavNo").ToString)
            Slipknot.addParameter("parAddedBy", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRCDailyReport_InsertRMWIP")

            Threading.Thread.Sleep(60)
            Dim RowCount As Integer = DTLotNo.Rows.Count - 1
            CurrStatus = "Saving Lot No."
            Dim percent As Double = (LotNoCounter / RowCount * 100)
            BackgroundWorker1.ReportProgress(Convert.ToInt32(percent))
            LotNoCounter = LotNoCounter + 1

        End While
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged

        pbUpload.Text = CurrStatus
        pbUpload.Value1 = e.ProgressPercentage

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        MessageBox.Show("Done!")
        Me.Close()
    End Sub

    Private Sub FrmSyncSRC_vb_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        MessageBox.Show(Zeta.SelectDailyReportCount)
        Dim DTDailyReport As DataTable = Zeta.SelectDailyReportSync(globalVariables.SRCSyncModel, globalVariables.SRCSyncDate, globalVariables.SRCSyncLine, globalVariables.SRCSyncShift)

        If DTDailyReport.Rows.Count <= 0 Then
            MessageBox.Show("No Available Daily Report")
            Me.Close()
        Else

            Dim SyncID As Integer = DTDailyReport.Rows(0).Item("fldID")
            Dim DTManpower As DataTable = Zeta.SelectSRCSyncManPower(SyncID)
            Dim DTHourly As DataTable = Zeta.SelectSRCSyncHourly(SyncID)
            Dim DTAssy As DataTable = Zeta.SelectSRCSyncAssy(SyncID)
            Dim DTDefects As DataTable = Zeta.SelectSRCSyncDefects(SyncID)
            Dim DTOthers As DataTable = Zeta.SelectSRCSyncOther(SyncID)
            Dim DTLotNo As DataTable = Zeta.SelectSRCSyncLotNo(SyncID)

            Dim ErrorMSG As String = "No Data: "
            Dim AllowUpload As Integer = True

            If DTManpower.Rows.Count <= 0 Then
                ErrorMSG = ErrorMSG & "Manpower"
                AllowUpload = False
            End If
            If DTHourly.Rows.Count <= 0 Then
                ErrorMSG = ErrorMSG & "Hourly"
                AllowUpload = False
            End If
            If DTAssy.Rows.Count <= 0 Then
                ErrorMSG = ErrorMSG & "SRC Assy"
                AllowUpload = False
            End If
            If DTDefects.Rows.Count <= 0 Then
                ErrorMSG = ErrorMSG & "Defects"
                AllowUpload = False
            End If
            If DTOthers.Rows.Count <= 0 Then
                ErrorMSG = ErrorMSG & "Others"
                AllowUpload = False
            End If
            If DTLotNo.Rows.Count <= 0 Then
                ErrorMSG = ErrorMSG & "Lot No"
                AllowUpload = False
            End If

            If AllowUpload = False Then
                MessageBox.Show(ErrorMSG)
                Me.Close()
            Else
                BackgroundWorker1.RunWorkerAsync()
            End If

        End If

    End Sub

    Private Function ComputeCycleTime(Hotto As Integer, PlanDT As Integer, UnplanDT As Integer, OpTime As Integer, GoodQty As Integer) As Double

        Dim HottoVal As Integer = Hotto
        Dim PlanedDTVal As Integer = PlanDT
        Dim UnplanedDTVal As Integer = UnplanDT
        Dim OPTimeVal As Integer = OpTime

        Dim sum As Decimal = GoodQty

        Dim CycleTime As Decimal = ((OPTimeVal - (HottoVal + PlanedDTVal + UnplanedDTVal)) * 60) / sum

        Return Math.Round(CycleTime, 2)

    End Function
End Class
