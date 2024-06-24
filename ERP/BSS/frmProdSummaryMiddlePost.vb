Public Class FrmProdSummaryMiddlePost
    Private Sub FrmProdSummaryMiddlePost_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        Dim Summary = New UcProdSummaryMiddle()
        rpSummary.Controls.Add(Summary)
        Summary.Dock = DockStyle.Fill

    End Sub

End Class
