Imports System
Imports System.Data
Imports Telerik.Reporting
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmReport
    Private uriReportSource = New Telerik.Reporting.UriReportSource
    Private Sub FrmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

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

            Dim reportServerURI As String = Nothing
            Dim reportServerUser As String = Nothing
            Dim reportServerPwd As String = Nothing

            Dim settings As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblSettings")

            If settings IsNot Nothing Then
                reportServerURI = Convert.ToString(settings.Item("fldReportServerHost"))
                reportServerUser = Convert.ToString(settings.Item("fldReportServerUser"))
                reportServerPwd = Convert.ToString(settings.Item("fldReportServerPwd"))
            End If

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



            End Select

            ReportViewer1.ViewMode = Telerik.ReportViewer.WinForms.ViewMode.PrintPreview

            myReportParam.ForEach(Function(p) uriReportSource.Parameters.Add(p))

            ReportViewer1.ReportSource = uriReportSource

            ReportViewer1.ZoomPercent = 100

            ReportViewer1.RefreshReport()

            myReportParam.Clear()

        End If

    End Sub

End Class

