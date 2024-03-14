Imports FEAPNS.DataAccess

Public Class FrmRptSalesReport
    Private Sub FrmRptSalesReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        Dim report As New Report(ReportServer.reportServerURI, ReportServer.reportServerUser, ReportServer.reportServerPwd, 10000)

        Me.rvSalesInvoice.ReportEngineConnection = report.Connection
        report.AddReportParameters("parYear", globalVariables.SalesReportYear)
        report.AddReportParameters("parMonth", globalVariables.SalesReportMonth)
        report.AddReportParameters("parCustomerCode", globalVariables.SalesReportCustCode)
        report.AddReportParameters("parCustomerName", globalVariables.SalesReportCustName)
        Me.rvSalesInvoice.ReportSource = report.GenerateReport("MIA/rptSalesReportPerCustomer")

        rvSalesInvoice.RefreshReport()

    End Sub
End Class
