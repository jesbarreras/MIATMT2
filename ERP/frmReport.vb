Imports System
Imports System.Data
Imports Telerik.Reporting
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports FEAPNS.DataAccess
Public Class FrmReport
    Private uriReportSource = New Telerik.Reporting.UriReportSource

    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Dim Catherine As New DB("192.168.191.12", "dbReportServer", "feap", "45|iF$")
    Dim DTReportCred As DataTable = Catherine.MyQuery("SELECT * FROM tblConfig")
    Private Sub FrmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        Dim reportServerURI As String = Nothing
        Dim reportServerUser As String = Nothing
        Dim reportServerPwd As String = Nothing

        Dim settings As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblSettings")

        If settings IsNot Nothing Then
            reportServerURI = Convert.ToString(settings.Item("fldReportServerHost"))
            reportServerUser = Convert.ToString(settings.Item("fldReportServerUser"))
            reportServerPwd = Convert.ToString(settings.Item("fldReportServerPwd"))
        End If

        Dim dailyReport As New FEAPNS.DataAccess.Report(reportServerURI, reportServerUser, reportServerPwd, 10000)

        If reportType = 100 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Resin Info Label"
            instanceReportSource.ReportDocument = New MIA.rptResinInfoLabel

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 101 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Resin Material Withdrawal Kanban"
            instanceReportSource.ReportDocument = New MIA.rptResinMatWithdrawKanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 102 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "IM Machine Label"
            instanceReportSource.ReportDocument = New MIA.rptIMMachineLabel

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 103 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "IM Vertical Processing Kanban"
            instanceReportSource.ReportDocument = New MIA.rptIMVerticalProcessingkanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 104 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "BSS Assy Processing Kanban"
            instanceReportSource.ReportDocument = New MIA.rptBSSAssyProcessingkanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 105 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "IM Horizontal Processing Kanban"
            instanceReportSource.ReportDocument = New MIA.rptIMHorizontalProcessingkanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 106 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "FFC Lot Control"
            instanceReportSource.ReportDocument = New MIA.rptLot2

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 107 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "FFC Lot Control"
            instanceReportSource.ReportDocument = New MIA.rptLotExport

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = 108 Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "FFC Lot Control"
            instanceReportSource.ReportDocument = New MIA.rptLot3

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()


        Else

            ReportViewer1.ReportEngineConnection = New Telerik.ReportViewer.Common.ReportServerConnectionInfo(reportServerURI, reportServerUser, reportServerPwd, 10000).ConnectionString

            Select Case reportType
                Case 0
                    Me.Text = "BOM REPORT"
                    uriReportSource.Uri = "MIA/rptBOM"
                Case 1
                    Me.Text = "KANBAN LABEL"
                    uriReportSource.Uri = "MIA/rptWithdrawalKanban"
                Case 2
                    Me.Text = "KANBAN LABEL"
                    uriReportSource.Uri = "MIA/rptIMMachineIssuanceKanban"
                Case 3
                    Me.Text = "CUSTOMER DEMAND REPORT"
                    uriReportSource.Uri = "MIA/rptCustomerDemandPerPartName"
                Case 4
                    Me.Text = "CUSTOMER DEMAND REPORT"
                    uriReportSource.Uri = "MIA/rptCustomerDemandPerModel"
                Case 5
                    Me.Text = "CUSTOMER DEMAND REPORT"
                    uriReportSource.Uri = "MIA/rptCustomerDemandPerExportMoldParts"
                Case 6
                    Me.Text = "MODEL CAPACITY PREVIEW"
                    uriReportSource.Uri = "MIA/rptModelCapacityPreview3"
                Case 7
                    Me.Text = "LINE GROUP PREVIEW"
                    uriReportSource.Uri = "MIA/rptLineGroupPreview"
                Case 8
                    Me.Text = "CTOA PREVIEW"
                    uriReportSource.Uri = "MIA/rptCTOAPreview"
                Case 9
                    Me.Text = "ON-HAND STOCK DAILY REPORT MONITORING"
                    uriReportSource.Uri = "MIA/rptProdInvSummary"
                Case 10
                    Me.Text = "KANBAN LABEL"
                    uriReportSource.Uri = "MIA/rptFGKanban"
                Case 11
                    Me.Text = "COST TABLE"
                    uriReportSource.Uri = "MIA/rptCostTable"
                Case 12
                    Me.Text = "Check Voucher / Bank Transfer"
                    uriReportSource.Uri = "MIA/rptCVBT3"
                Case 13
                    Me.Text = "Check"
                    uriReportSource.Uri = "MIA/rptCVCheque"
                Case 14
                    Me.Text = "Check Voucher Summary"
                    uriReportSource.Uri = "MIA/rptCVSummary"
                Case 15
                    Me.Text = "Bank Transfer Summary"
                    uriReportSource.Uri = "MIA/rptBTSummary"
                Case 16
                    Me.Text = "Daily Report"
                    uriReportSource.Uri = "MIA/rptIMDailyReport1"
                Case 17
                    Me.Text = "Daily Report"
                    uriReportSource.Uri = "MIA/rptIMDailyReport2"
                Case 18
                    Me.Text = "Price Report"
                    uriReportSource.Uri = "MIA/rbSalesRepComputation"
                Case 19
                    Me.Text = "Price Report"
                    uriReportSource.Uri = "MIA/rptPriceRep4"
                    'Case 100
                    '    Me.Text = "Resin Info Label"
                    '    uriReportSource.Uri = "MIA/rptResinInfoLabel"
                    'Case 101
                    '    Me.Text = "Resin Material Withdrawal Kanban"
                    '    uriReportSource.Uri = "MIA/rptResinMatWithdrawKanban"
                    'Case 102
                    '    Me.Text = "IM Machine Label"
                    '    uriReportSource.Uri = "MIA/rptIMMachineLabel"
                    'Case 103
                    '    Me.Text = "IM Vertical Processing Kanban"
                    '    uriReportSource.Uri = "MIA/rptIMVerticalProcessingKanban"

                Case Else

                    If globalVariables.SRCReportType = "Daily Report Shift" Then

                        If globalVariables.SRCReportSeparate = "STANDARD" Then

                            Dim ModelName As DataTable = Maria.MyQuery("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                            If ModelName.Rows.Count >= 1 Then

                                Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                dailyReport.AddReportParameters("parID", globalVariables.DailyRepID)
                                dailyReport.AddReportParameters("parModel", ModelName.Rows(0).Item("fldModelName").ToString)
                                Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyReport")
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                                ReportViewer1.RefreshReport()

                            Else
                                RadMessageBox.Show("Model does not exist.")
                            End If

                        ElseIf globalVariables.SRCReportSeparate = "MANPOWER" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyManpower")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "HOURLY" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyHourlyZwei")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "ASSY LINE EFF." Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyAssyEffZwei")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "SRC ASSY" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCAssyZwei")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "DEFECTS" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCDefectZwei")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "OTHERS" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCOthersZwei")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "LOTNO" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCLotNoZwei")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        ElseIf globalVariables.SRCReportSeparate = "ALL (WORK BOOK)" Then

                            Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                            dailyReport.AddReportParameters("parID", "," & globalVariables.DailyRepID)
                            dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                            dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptBookSRCDaily")
                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                            ReportViewer1.RefreshReport()

                        End If

                    ElseIf globalVariables.SRCReportType = "Daily Report Date" Then

                        If globalVariables.SRCReportSeparate = "STANDARD" Then

                            Dim ModelName As DataTable = Maria.MyQuery("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                            If ModelName.Rows.Count >= 1 Then

                                Dim parID1 As String = ""
                                Dim parID2 As String = ""
                                Dim parID3 As String = ""
                                Dim parIDD As String = ""
                                Dim parIDN As String = ""

                                Maria.AddMySqlParameters("parID", globalVariables.DailyRepID)
                                Dim DTAllID As DataTable = Maria.SPSelect("SP_SRCDailyReport_SelectIDByID")

                                parID1 = DTAllID.Rows(0).Item("fld1st").ToString
                                parID2 = DTAllID.Rows(0).Item("fld2nd").ToString
                                parID3 = DTAllID.Rows(0).Item("fld3rd").ToString
                                parIDD = DTAllID.Rows(0).Item("fldDay").ToString
                                parIDN = DTAllID.Rows(0).Item("fldNight").ToString

                                Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                dailyReport.AddReportParameters("parID1", parID1)
                                dailyReport.AddReportParameters("parID2", parID2)
                                dailyReport.AddReportParameters("parID3", parID3)
                                dailyReport.AddReportParameters("parIDD", parIDD)
                                dailyReport.AddReportParameters("parIDN", parIDN)
                                dailyReport.AddReportParameters("parModel", ModelName.Rows(0).Item("fldModelName").ToString)
                                Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptBookSRCAssyDailyReport")
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                                ReportViewer1.RefreshReport()
                            Else
                                RadMessageBox.Show("Model does not exist.")
                            End If

                        Else
                            Dim ModelName As DataTable = Maria.MyQuery("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                            If ModelName.Rows.Count >= 1 Then

                                If globalVariables.SRCReportSeparate = "MANPOWER" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyManpower")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "HOURLY" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyHourlyZwei")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "ASSY LINE EFF." Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailyAssyEffZwei")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "SRC ASSY" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCAssyZwei")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "DEFECTS" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCDefectZwei")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "OTHERS" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCOthersZwei")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "LOTNO" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDailySRCLotNoZwei")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                ElseIf globalVariables.SRCReportSeparate = "ALL (WORK BOOK)" Then

                                    Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                                    dailyReport.AddReportParameters("parID", GetIDArray)
                                    dailyReport.AddReportParameters("parModel", globalVariables.DailyReportModelZwei)
                                    dailyReport.AddReportParameters("parDate", globalVariables.DailyReportDateZwei)
                                    Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptBookSRCDaily")
                                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive
                                    ReportViewer1.RefreshReport()

                                End If

                            End If

                        End If

                    ElseIf globalVariables.SRCReportType = "Down Time" Then

                        Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                        dailyReport.AddReportParameters("parID", globalVariables.AssyDownTimeID)
                        Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptSRCDowntimeReport")

                        ReportViewer1.RefreshReport()

                    ElseIf globalVariables.SRCReportType = "Welding Daily Report" Then

                        Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                        dailyReport.AddReportParameters("parID", globalVariables.parDRID)
                        dailyReport.AddReportParameters("parType", globalVariables.parType)
                        dailyReport.AddReportParameters("parGroup", globalVariables.parGroup)
                        dailyReport.AddReportParameters("parModel", globalVariables.parModel)
                        dailyReport.AddReportParameters("parLine", globalVariables.parLine)
                        dailyReport.AddReportParameters("parDate", globalVariables.parDate)
                        dailyReport.AddReportParameters("parLotNo", globalVariables.parLotNo)
                        dailyReport.AddReportParameters("parShift", globalVariables.parShift)
                        dailyReport.AddReportParameters("parTeamLeader", globalVariables.parTeamLeader)
                        dailyReport.AddReportParameters("parPartName1", globalVariables.parPartName1)
                        dailyReport.AddReportParameters("parPartName2", globalVariables.parPartName2)
                        dailyReport.AddReportParameters("parWeldingNo1", globalVariables.parWeldingNo1)
                        dailyReport.AddReportParameters("parWeldingNo2", globalVariables.parWeldingNo2)
                        dailyReport.AddReportParameters("parLot1", globalVariables.parLot1)
                        dailyReport.AddReportParameters("parLot2", globalVariables.parLot2)
                        dailyReport.AddReportParameters("parLot3", globalVariables.parLot3)
                        dailyReport.AddReportParameters("parLot4", globalVariables.parLot4)
                        dailyReport.AddReportParameters("parLot5", globalVariables.parLot5)
                        dailyReport.AddReportParameters("parGoodQty1", globalVariables.parGoodQty1)
                        dailyReport.AddReportParameters("parGoodQty2", globalVariables.parGoodQty2)

                        If globalVariables.parType = "PW" Then
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptPWDailyReport")
                        ElseIf globalVariables.parType = "FW" Then
                            Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptFWDailyReport")
                        End If

                        ReportViewer1.RefreshReport()

                    ElseIf globalVariables.SRCReportType = "Auto Taping" Then


                        Me.ReportViewer1.ReportEngineConnection = dailyReport.Connection
                        dailyReport.AddReportParameters("parDRID", Mio.ReportATDrid)
                        dailyReport.AddReportParameters("parNo1", Mio.ReportATNo1)
                        dailyReport.AddReportParameters("parNo2", Mio.ReportATNo2)
                        dailyReport.AddReportParameters("parModel", Mio.ReportATModel)
                        dailyReport.AddReportParameters("parShift", Mio.ReportATShift)
                        dailyReport.AddReportParameters("parDate", Mio.ReportATDate)
                        dailyReport.AddReportParameters("Lot1", Mio.ReportATLot1)
                        dailyReport.AddReportParameters("Lot2", Mio.ReportATLot2)
                        dailyReport.AddReportParameters("Lot3", Mio.ReportATLot3)
                        dailyReport.AddReportParameters("Lot4", Mio.ReportATLot4)
                        dailyReport.AddReportParameters("Lot5", Mio.ReportATLot5)

                        Me.ReportViewer1.ReportSource = dailyReport.GenerateReport("MIA/rptAutoTapingDailyReport")

                        ReportViewer1.RefreshReport()

                    End If

            End Select

            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            myReportParam.ForEach(Function(p) uriReportSource.Parameters.Add(p))

            ReportViewer1.ReportSource = uriReportSource

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

            myReportParam.Clear()

        End If

    End Sub

    Private Function GetIDArray() As String

        Dim ReturnVal As String = Nothing

        Dim parID1 As String = ""
        Dim parID2 As String = ""
        Dim parID3 As String = ""
        Dim parIDD As String = ""
        Dim parIDN As String = ""

        Maria.AddMySqlParameters("parID", globalVariables.DailyRepID)
        Dim DTAllID As DataTable = Maria.SPSelect("SP_SRCDailyReport_SelectIDByID")

        parID1 = DTAllID.Rows(0).Item("fld1st").ToString
        parID2 = DTAllID.Rows(0).Item("fld2nd").ToString
        parID3 = DTAllID.Rows(0).Item("fld3rd").ToString
        parIDD = DTAllID.Rows(0).Item("fldDay").ToString
        parIDN = DTAllID.Rows(0).Item("fldNight").ToString

        If IsDBNull(parID1) Or parID1 = Nothing Then

        Else
            ReturnVal = ReturnVal & "," & parID1
        End If

        If IsDBNull(parID2) Or parID2 = Nothing Then

        Else
            ReturnVal = ReturnVal & "," & parID2
        End If

        If IsDBNull(parID3) Or parID3 = Nothing Then

        Else
            ReturnVal = ReturnVal & "," & parID3
        End If

        If IsDBNull(parIDD) Or parIDD = Nothing Then

        Else
            ReturnVal = ReturnVal & "," & parIDD
        End If

        If IsDBNull(parIDN) Or parIDN = Nothing Then

        Else
            ReturnVal = ReturnVal & "," & parIDN
        End If

        Return ReturnVal

    End Function

End Class

