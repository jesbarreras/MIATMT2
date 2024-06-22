Public Class FrmSRCReportSelectorSeparate
    Private Sub btnGo_Click(sender As Object, e As EventArgs) Handles btnGo.Click
        globalVariables.SRCReportSeparate = ddType.Text
        FrmReport.Show()
    End Sub

End Class
