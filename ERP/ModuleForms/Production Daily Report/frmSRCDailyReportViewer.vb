Imports FEAPNS.DataAccess
Imports Telerik.WinControls

Public Class FrmSRCDailyReportViewer
    Dim report As New Report("http://feap-chronos:83", "reportViewer", "WebSlinger15", 10000)
    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Private Sub FrmSRCDailyReportViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        If globalVariables.SRCReportType = "Daily Report" Then
            Dim ModelName As DataTable = Maria.MyQuery("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

            If ModelName.Rows.Count >= 1 Then
                Me.ReportViewer1.ReportEngineConnection = Me.report.Connection
                Me.report.AddReportParameters("parID", globalVariables.DailyRepID)
                Me.report.AddReportParameters("parModel", ModelName.Rows(0).Item("fldModelName").ToString)
                Me.ReportViewer1.ReportSource = report.GenerateReport("MIA/rptSRCDailyReport")

                ReportViewer1.RefreshReport()
            Else
                RadMessageBox.Show("Model does not exist.")
            End If
        ElseIf globalVariables.SRCReportType = "Down Time" Then

            Me.ReportViewer1.ReportEngineConnection = Me.report.Connection
            Me.report.AddReportParameters("parID", globalVariables.AssyDownTimeID)
            Me.ReportViewer1.ReportSource = report.GenerateReport("MIA/rptSRCDowntimeReport")

            ReportViewer1.RefreshReport()
        End If



    End Sub

End Class
