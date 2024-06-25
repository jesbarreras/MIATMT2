'Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmSalesInvoiceReportSelector
    'Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    'Private myDB As New DB(My.Settings.setServerHost, My.Settings.setDBName, My.Settings.setDBUID, My.Settings.setDBPWD)

    Private Sub FrmSalesInvoiceReportSelector_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ddCustomer.DataSource = Slipknot.dbSelectManual("SELECT * FROM tblCustomer")
        ddCustomer.DisplayMember = "fldCustomerName"
        ddCustomer.ValueMember = "fldCustomerCode"

        ddMonth.SelectedIndex = Month(DateTime.Now)
        ddYear.Text = Year(DateTime.Now)

        Slipknot.changeTheme(Me)

        dtDateFrom.Value = New Date(Now.Year, 1, 1)
        dtDateTo.Value = New Date(Now.Year, 12, 31)

    End Sub

    Private Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        reportType = "INVOICE-SUMMARY"

        Dim parDateFrom As Date = dtDateFrom.Value
        Dim parDateTo As Date = dtDateTo.Value

        Dim frm As New FrmReport
        frm.Show(parDateFrom, parDateTo)

        'Dim report As New FrmRptSalesInvoiceSummary
        'Dim parDateFrom As Date = dtDateFrom.Value
        'Dim parDateTo As Date = dtDateTo.Value
        'report.Show(parDateFrom, parDateTo)

    End Sub

    Private Sub btnGenerateSales_Click(sender As Object, e As EventArgs) Handles btnGenerateSales.Click

        reportType = "SALES-REPORT"

        globalVariables.SalesReportMonth = ddMonth.SelectedIndex
        globalVariables.SalesReportYear = ddYear.Text
        globalVariables.SalesReportCustCode = ddCustomer.SelectedValue
        globalVariables.SalesReportCustName = ddCustomer.Text

        Dim frm As New FrmReport
        frm.Show()
    End Sub
End Class
