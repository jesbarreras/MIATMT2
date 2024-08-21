Imports System
Imports System.Data
Imports System.Runtime.InteropServices
Imports Telerik.Reporting
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class FrmReport
    Private uriReportSource = New Telerik.Reporting.UriReportSource

    Private parDateFrom As Date
    Private parDateTo As Date

    Private year As Integer
    Private month As Integer

    Private Sub FrmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        SetProcessDpiAwareness(_Process_DPI_Awareness.Process_DPI_Unaware)

        Dim reportServerURI As String = Nothing
        Dim reportServerUser As String = Nothing
        Dim reportServerPwd As String = Nothing

        Dim settings As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblSettings")

        If settings IsNot Nothing Then
            reportServerURI = Convert.ToString(settings.Item("fldReportServerHost"))
            reportServerUser = Convert.ToString(settings.Item("fldReportServerUser"))
            reportServerPwd = Convert.ToString(settings.Item("fldReportServerPwd"))
        End If

        If reportType = "100" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Resin Info Label"
            instanceReportSource.ReportDocument = New MIA.rptResinInfoLabel

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "101" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Resin Material Withdrawal Kanban"
            instanceReportSource.ReportDocument = New MIA.rptResinMatWithdrawKanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "102" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "IM Machine Label"
            instanceReportSource.ReportDocument = New MIA.rptIMMachineLabel

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "103" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "IM Vertical Processing Kanban"
            instanceReportSource.ReportDocument = New MIA.rptIMVerticalProcessingkanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "104" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "BSS Assy Processing Kanban"
            instanceReportSource.ReportDocument = New MIA.rptBSSAssyProcessingkanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "105" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "IM Horizontal Processing Kanban"
            instanceReportSource.ReportDocument = New MIA.rptIMHorizontalProcessingkanban

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "106" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "FFC Lot Control"
            instanceReportSource.ReportDocument = New MIA.rptLot2

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "107" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "FFC Lot Control"
            instanceReportSource.ReportDocument = New MIA.rptLotExport

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "108" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "FFC Lot Control"
            instanceReportSource.ReportDocument = New MIA.rptLot3

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "109" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Purchase Order"

            instanceReportSource.Parameters.Add("parPONo", publicText)
            instanceReportSource.ReportDocument = New MIA.rptPO_MIA

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "110" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Packing List"

            instanceReportSource.Parameters.Add("parHeaderId", publicText)
            instanceReportSource.ReportDocument = New MIA.rptPLOthers_MIA

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "111" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Packing List"

            instanceReportSource.Parameters.Add("parHeaderId", publicText)
            instanceReportSource.ReportDocument = New MIA.rptPLFASDetailed_MIA

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "112" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Packing List"

            instanceReportSource.Parameters.Add("parHeaderId", publicText)
            instanceReportSource.ReportDocument = New MIA.rptPLFASSummary_MIA_Rev2

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "113" Then

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            Me.Text = "Packing List"

            instanceReportSource.Parameters.Add("parHeaderId", publicText)
            instanceReportSource.ReportDocument = New MIA.rptPLFASGrandTotal_MIA

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "114" Then

            Me.Text = "DR and Invoice"

            Dim DR As New InstanceReportSource
            DR.Parameters.Add("parID", publicText)
            DR.ReportDocument = New MIA.rptDeliveryReceipt_Ver2

            Dim INV As New InstanceReportSource
            INV.Parameters.Add("parID", publicText)
            INV.Parameters.Add("parClassification", publicText2)
            INV.ReportDocument = New MIA.rptSalesInvoice_ver3

            Dim rpb = New ReportBook()
            rpb.ReportSources.Add(DR)
            rpb.ReportSources.Add(INV)

            ReportViewer1.ReportSource = rpb
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "115" Then

            Me.Text = "Invoice"

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource

            instanceReportSource.Parameters.Add("parID", publicText)
            instanceReportSource.Parameters.Add("parClassification", publicText2)
            instanceReportSource.ReportDocument = New MIA.rptSalesInvoice_ver3

            ReportViewer1.ReportSource = instanceReportSource
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "116" Then

            Me.Text = "Invoice (Triangular Trade)"

            Dim InvTitle As New InstanceReportSource
            InvTitle.Parameters.Add("parInvoiceNo", publicText)
            InvTitle.ReportDocument = New MIA.rptFASInvoiceTitle_MIA

            Dim InvDetails As New InstanceReportSource
            InvDetails.Parameters.Add("parInvoiceNo", publicText)
            InvDetails.ReportDocument = New MIA.rptFASInvoiceDetails_MIA

            Dim plTitle As New InstanceReportSource
            plTitle.Parameters.Add("parInvoiceNo", publicText)
            plTitle.ReportDocument = New MIA.rptFASPLTitle_MIA

            Dim plDetails As New InstanceReportSource
            plDetails.Parameters.Add("parInvoiceNo", publicText)
            plDetails.ReportDocument = New MIA.rptFASPLDetails_MIA

            Dim rpb = New ReportBook()
            rpb.ReportSources.Add(InvTitle)
            rpb.ReportSources.Add(InvDetails)
            rpb.ReportSources.Add(plTitle)
            rpb.ReportSources.Add(plDetails)

            ReportViewer1.ReportSource = rpb
            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

        ElseIf reportType = "117" Then

            Me.Text = "IM LCS"

            Dim instanceReportSource As New Telerik.Reporting.InstanceReportSource
            instanceReportSource.Parameters.Add("parId", publicText)
            instanceReportSource.ReportDocument = New MIA.rptIMLCS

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

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 1
                    Me.Text = "KANBAN LABEL"
                    uriReportSource.Uri = "MIA/rptWithdrawalKanban"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 2
                    Me.Text = "KANBAN LABEL"
                    uriReportSource.Uri = "MIA/rptIMMachineIssuanceKanban"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 3
                    Me.Text = "CUSTOMER DEMAND REPORT"
                    uriReportSource.Uri = "MIA/rptCustomerDemandPerPartName"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 4
                    Me.Text = "CUSTOMER DEMAND REPORT"
                    uriReportSource.Uri = "MIA/rptCustomerDemandPerModel"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 5
                    Me.Text = "CUSTOMER DEMAND REPORT"
                    uriReportSource.Uri = "MIA/rptCustomerDemandPerExportMoldParts"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 6
                    Me.Text = "MODEL CAPACITY PREVIEW"
                    uriReportSource.Uri = "MIA/rptModelCapacityPreview3"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 7
                    Me.Text = "LINE GROUP PREVIEW"
                    uriReportSource.Uri = "MIA/rptLineGroupPreview"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 8
                    Me.Text = "CTOA PREVIEW"
                    uriReportSource.Uri = "MIA/rptCTOAPreview"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 9
                    Me.Text = "ON-HAND STOCK DAILY REPORT MONITORING"
                    uriReportSource.Uri = "MIA/rptProdInvSummary"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 10
                    Me.Text = "KANBAN LABEL"
                    uriReportSource.Uri = "MIA/rptFGKanban"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 11
                    Me.Text = "COST TABLE"
                    uriReportSource.Uri = "MIA/rptCostTable"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 12
                    Me.Text = "Check Voucher / Bank Transfer"
                    uriReportSource.Uri = "MIA/rptCVBT3"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 13
                    Me.Text = "Check"
                    uriReportSource.Uri = "MIA/rptCVCheque"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 14
                    Me.Text = "Check Voucher Summary"
                    uriReportSource.Uri = "MIA/rptCVSummary"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 15
                    Me.Text = "Bank Transfer Summary"
                    uriReportSource.Uri = "MIA/rptBTSummary"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 16
                    Me.Text = "Daily Report"
                    uriReportSource.Uri = "MIA/rptIMDailyReport1"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 17
                    Me.Text = "Daily Report"
                    uriReportSource.Uri = "MIA/rptIMDailyReport2"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 18
                    Me.Text = "Price Report"
                    uriReportSource.Uri = "MIA/rbSalesRepComputation"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                Case 19
                    Me.Text = "Price Report"
                    uriReportSource.Uri = "MIA/rptPriceRep4"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "Daily Report Shift"

                    If globalVariables.SRCReportSeparate = "STANDARD" Then

                        Dim ModelName As DataTable = Slipknot.dbSelectManual("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                        If ModelName.Rows.Count >= 1 Then

                            Slipknot.addReportParameter("parID", globalVariables.DailyRepID)
                            Slipknot.addReportParameter("parModel", ModelName.Rows(0).Item("fldModelName").ToString)
                            uriReportSource.Uri = "MIA/rptSRCDailyReport"

                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                        Else
                            RadMessageBox.Show("Model does not exist.")
                        End If

                    ElseIf globalVariables.SRCReportSeparate = "MANPOWER" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailyManpower"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    ElseIf globalVariables.SRCReportSeparate = "HOURLY" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailyHourlyZwei"
                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive


                    ElseIf globalVariables.SRCReportSeparate = "ASSY LINE EFF." Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailyAssyEffZwei"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    ElseIf globalVariables.SRCReportSeparate = "SRC ASSY" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailySRCAssyZwei"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    ElseIf globalVariables.SRCReportSeparate = "DEFECTS" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailySRCDefectZwei"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    ElseIf globalVariables.SRCReportSeparate = "OTHERS" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailySRCOthersZwei"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    ElseIf globalVariables.SRCReportSeparate = "LOTNO" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptSRCDailySRCLotNoZwei"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    ElseIf globalVariables.SRCReportSeparate = "ALL (WORK BOOK)" Then

                        Slipknot.addReportParameter("parID", "," & globalVariables.DailyRepID)
                        Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                        Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                        uriReportSource.Uri = "MIA/rptBookSRCDaily"

                        ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                    End If

                Case "Daily Report Date"

                    If globalVariables.SRCReportSeparate = "STANDARD" Then

                        Dim ModelName As DataTable = Slipknot.dbSelectManual("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                        If ModelName.Rows.Count >= 1 Then

                            Dim parID1 As String = ""
                            Dim parID2 As String = ""
                            Dim parID3 As String = ""
                            Dim parIDD As String = ""
                            Dim parIDN As String = ""

                            Slipknot.addParameter("parID", globalVariables.DailyRepID)
                            Dim DTAllID As DataTable = Slipknot.dbSelect("SP_SRCDailyReport_SelectIDByID")

                            parID1 = DTAllID.Rows(0).Item("fld1st").ToString
                            parID2 = DTAllID.Rows(0).Item("fld2nd").ToString
                            parID3 = DTAllID.Rows(0).Item("fld3rd").ToString
                            parIDD = DTAllID.Rows(0).Item("fldDay").ToString
                            parIDN = DTAllID.Rows(0).Item("fldNight").ToString

                            Slipknot.addReportParameter("parID1", parID1)
                            Slipknot.addReportParameter("parID2", parID2)
                            Slipknot.addReportParameter("parID3", parID3)
                            Slipknot.addReportParameter("parIDD", parIDD)
                            Slipknot.addReportParameter("parIDN", parIDN)
                            Slipknot.addReportParameter("parModel", ModelName.Rows(0).Item("fldModelName").ToString)
                            uriReportSource.Uri = "MIA/rptBookSRCAssyDailyReport"

                            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                        Else
                            RadMessageBox.Show("Model does not exist.")
                        End If

                    Else
                        Dim ModelName As DataTable = Slipknot.dbSelectManual("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                        If ModelName.Rows.Count >= 1 Then

                            If globalVariables.SRCReportSeparate = "MANPOWER" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailyManpower"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "HOURLY" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailyHourlyZwei"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "ASSY LINE EFF." Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailyAssyEffZwei"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "SRC ASSY" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailySRCAssyZwei"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "DEFECTS" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailySRCDefectZwei"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "OTHERS" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailySRCOthersZwei"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "LOTNO" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptSRCDailySRCLotNoZwei"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            ElseIf globalVariables.SRCReportSeparate = "ALL (WORK BOOK)" Then

                                Slipknot.addReportParameter("parID", GetIDArray)
                                Slipknot.addReportParameter("parModel", globalVariables.DailyReportModelZwei)
                                Slipknot.addReportParameter("parDate", globalVariables.DailyReportDateZwei)
                                uriReportSource.Uri = "MIA/rptBookSRCDaily"
                                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.Interactive

                            End If

                        End If

                    End If

                Case "Down Time"

                    Slipknot.addReportParameter("parID", globalVariables.AssyDownTimeID)
                    uriReportSource.Uri = "MIA/rptSRCDowntimeReport"

                Case "Welding Daily Report"

                    Slipknot.addReportParameter("parID", globalVariables.parDRID)
                    Slipknot.addReportParameter("parType", globalVariables.parType)
                    Slipknot.addReportParameter("parGroup", globalVariables.parGroup)
                    Slipknot.addReportParameter("parModel", globalVariables.parModel)
                    Slipknot.addReportParameter("parLine", globalVariables.parLine)
                    Slipknot.addReportParameter("parDate", globalVariables.parDate)
                    Slipknot.addReportParameter("parLotNo", globalVariables.parLotNo)
                    Slipknot.addReportParameter("parShift", globalVariables.parShift)
                    Slipknot.addReportParameter("parTeamLeader", globalVariables.parTeamLeader)
                    Slipknot.addReportParameter("parPartName1", globalVariables.parPartName1)
                    Slipknot.addReportParameter("parPartName2", globalVariables.parPartName2)
                    Slipknot.addReportParameter("parWeldingNo1", globalVariables.parWeldingNo1)
                    Slipknot.addReportParameter("parWeldingNo2", globalVariables.parWeldingNo2)
                    Slipknot.addReportParameter("parLot1", globalVariables.parLot1)
                    Slipknot.addReportParameter("parLot2", globalVariables.parLot2)
                    Slipknot.addReportParameter("parLot3", globalVariables.parLot3)
                    Slipknot.addReportParameter("parLot4", globalVariables.parLot4)
                    Slipknot.addReportParameter("parLot5", globalVariables.parLot5)
                    Slipknot.addReportParameter("parGoodQty1", globalVariables.parGoodQty1)
                    Slipknot.addReportParameter("parGoodQty2", globalVariables.parGoodQty2)

                    If globalVariables.parType = "PW" Then
                        uriReportSource.Uri = "MIA/rptPWDailyReport"
                    ElseIf globalVariables.parType = "FW" Then
                        uriReportSource.Uri = "MIA/rptFWDailyReport"
                    End If

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "Auto Taping"

                    Slipknot.addReportParameter("parDRID", Mio.ReportATDrid)
                    Slipknot.addReportParameter("parNo1", Mio.ReportATNo1)
                    Slipknot.addReportParameter("parNo2", Mio.ReportATNo2)
                    Slipknot.addReportParameter("parModel", Mio.ReportATModel)
                    Slipknot.addReportParameter("parShift", Mio.ReportATShift)
                    Slipknot.addReportParameter("parDate", Mio.ReportATDate)
                    Slipknot.addReportParameter("Lot1", Mio.ReportATLot1)
                    Slipknot.addReportParameter("Lot2", Mio.ReportATLot2)
                    Slipknot.addReportParameter("Lot3", Mio.ReportATLot3)
                    Slipknot.addReportParameter("Lot4", Mio.ReportATLot4)
                    Slipknot.addReportParameter("Lot5", Mio.ReportATLot5)

                    uriReportSource.Uri = "MIA/rptAutoTapingDailyReport"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                'Case "INVOICE"

                '    Me.ReportViewer1.RefreshReport()
                '    Me.ReportViewer1.ClearHistory()

                '    Slipknot.addReportParameter("parID", publicText)

                '    If SetInvoiceClassification(publicText) = "EXPORT" Then
                '        uriReportSource.Uri = "MIA/rptSalesInvoice"
                '    ElseIf SetInvoiceClassification(publicText) = "LOCAL" Then
                '        uriReportSource.Uri = "MIA/rptBookInvoiceLocal"
                '    Else
                '        RadMessageBox.Show(Me, "No Invoice Classification", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                '    End If

                '    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "INVOICE-LOCAL"

                    Me.ReportViewer1.RefreshReport()
                    Me.ReportViewer1.ClearHistory()

                    Slipknot.addReportParameter("parID", publicText)
                    uriReportSource.Uri = "MIA/rptBookInvoiceLocal"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "INVOICE-EXPORT"

                    Me.ReportViewer1.RefreshReport()
                    Me.ReportViewer1.ClearHistory()

                    Slipknot.addReportParameter("parID", publicText)
                    uriReportSource.Uri = "MIA/rptSalesInvoice"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "INVOICE-SUMMARY"

                    Me.ReportViewer1.RefreshReport()
                    Me.ReportViewer1.ClearHistory()

                    Slipknot.addReportParameter("parDateFrom", Me.parDateFrom)
                    Slipknot.addReportParameter("parDateTo", Me.parDateTo)

                    uriReportSource.Uri = "MIA/rptSalesInvoiceSummary"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "SALES-REPORT"

                    Slipknot.addReportParameter("parYear", globalVariables.SalesReportYear)
                    Slipknot.addReportParameter("parMonth", globalVariables.SalesReportMonth)
                    Slipknot.addReportParameter("parCustomerCode", globalVariables.SalesReportCustCode)
                    Slipknot.addReportParameter("parCustomerName", globalVariables.SalesReportCustName)
                    uriReportSource.Uri = "MIA/rptSalesReportPerCustomer"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                Case "CAPACITY-TEST"

                    Slipknot.addReportParameter("parYear", Me.year)
                    Slipknot.addReportParameter("parMonth", Me.month)
                    uriReportSource.Uri = "MIA/rptModelCapacityTest3"

                    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

                    'temp - report server
                    'Case "PO_MIA"

                    '    uriReportSource.Uri = "MIA/rptPO_MIA"
                    '    ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            End Select

            If reportType = "PCB" Then

                Slipknot.addReportParameter("parID", ProdOutputId)
                Slipknot.addReportParameter("parHourlyType", HourlyStatType)
                uriReportSource.Uri = "MIA/rptProdNewLinePCB"
                Me.Text = "PCB PREPERATION REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()


            End If

            If reportType = "Daily Report" Then
                Dim ModelName As DataTable = Slipknot.dbSelectManual("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

                If ModelName.Rows.Count >= 1 Then
                    Slipknot.addReportParameter("parID", globalVariables.DailyRepID)
                    Slipknot.addReportParameter("parModel", ModelName.Rows(0).Item("fldModelName").ToString)
                    uriReportSource.Uri = "MIA/rptSRCDailyReport"

                    ReportViewer1.RefreshReport()
                Else
                    RadMessageBox.Show("Model does not exist.")
                End If

            ElseIf reportType = "Down Time" Then
                Slipknot.addReportParameter("parID", globalVariables.AssyDownTimeID)
                uriReportSource.Uri = "MIA/PCBSRCDowntimeReport"


                ReportViewer1.RefreshReport()



            ElseIf reportType = "PCB" Then

                Slipknot.addReportParameter("parID", ProdOutputId)
                Slipknot.addReportParameter("parHourlyType", HourlyStatType)
                uriReportSource.Uri = "MIA/rptProdNewLinePCB"
                Me.Text = "PCB PREPERATION REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()

            ElseIf reportType = "UrethaneOvenCuring" Then

                Slipknot.addReportParameter("parID", ProdOutputId)
                Slipknot.addReportParameter("parHourlyType", HourlyStatType)
                uriReportSource.Uri = "MIA/rptProdNewLineUrethaneOvenNew"
                Me.Text = "URETHANE/OVEN CURING REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()

            ElseIf reportType = "Urethane Line 3" Then

                Slipknot.addReportParameter("parID", ProdOutputId)
                Slipknot.addReportParameter("parHourlyType", HourlyStatType)
                uriReportSource.Uri = "MIA/rptProdNewLineUrethaneLine3"
                Me.Text = "URETHANE REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()

            ElseIf reportType = "MiddlePost" Then

                Slipknot.addReportParameter("parID", ProdOutputId)
                Slipknot.addReportParameter("parHourlyType", HourlyStatType)
                uriReportSource.Uri = "MIA/rptProdNewLineMiddlePostNewWithLine3"
                Me.Text = "MIDDLE PROCESS/POST PROCESS REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()

            ElseIf reportType = "XRAY" Then

                Slipknot.addReportParameter("parID", ProdOutputId)
                Slipknot.addReportParameter("parHourlyType", HourlyStatType)
                uriReportSource.Uri = "MIA/rptProdNewLineXRay"
                Me.Text = "XRAY REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()

            ElseIf reportType = "MorningReportBSS" Then

                Slipknot.addReportParameter("parDefectIDs", idReports)
                Slipknot.addReportParameter("parFg", flditemCode)
                Slipknot.addReportParameter("parDate", formattedDate)
                Slipknot.addReportParameter("parLine", line)
                uriReportSource.Uri = "MIA/rptBSSDailyMorningReport2"
                Me.Text = "BSS MORNING REPORT"

                ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview
                ReportViewer1.RefreshReport()
            End If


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

        Slipknot.addParameter("parID", globalVariables.DailyRepID)
        Dim DTAllID As DataTable = Slipknot.dbSelect("SP_SRCDailyReport_SelectIDByID")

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

    Private Function SetInvoiceClassification(invoiceID As String) As String

        Slipknot.addParameter("parInvoiceID", invoiceID)
        Slipknot.addParameter("parClassification", String.Empty)
        Return Slipknot.SPOutput_MIA("SP_P_GetInvoiceClassificationByID", "parClassification")("parClassification").ToString

    End Function

    Public Overloads Sub Show(argDateFrom As Date, argDateTo As Date)

        Me.parDateFrom = argDateFrom
        Me.parDateTo = argDateTo
        Me.Show()

    End Sub

    Public Overloads Sub Show(year As Integer, month As Integer)

        Me.year = year
        Me.month = month
        Me.Show()

    End Sub

    <DllImport("shcore.dll")>
    Shared Function SetProcessDpiAwareness(ByVal value As _Process_DPI_Awareness) As Integer
    End Function

    Public Enum _Process_DPI_Awareness
        Process_DPI_Unaware = 0
        Process_System_DPI_Aware = 1
        Process_Per_Monitor_DPI_Aware = 2
    End Enum
End Class

