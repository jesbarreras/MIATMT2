Public Class FrmEditLineTimePart
    Private Sub FrmEditLineTimePart_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)
    End Sub

    Private Sub btnDone_Click(sender As Object, e As EventArgs) Handles btnDone.Click
        globalVariables.DailyRepEditTimePart = spnFrom.Value & ":00-" & spnTo.Value & ":00"
        globalVariables.DailyRepNewOPTime = tbOpTime.Text
        Me.Close()
    End Sub

    Private Sub spnFrom_ValueChanged(sender As Object, e As EventArgs) Handles spnFrom.ValueChanged

        Compute()

    End Sub

    Private Sub spnTo_ValueChanged(sender As Object, e As EventArgs) Handles spnTo.ValueChanged

        Compute()

    End Sub

    Private Sub Compute()

        If spnFrom.Value > spnTo.Value Then

            Dim extend As Integer = 24 + spnTo.Value

            tbOpTime.Text = (extend - spnFrom.Value) * 60

        Else
            tbOpTime.Text = (spnTo.Value - spnFrom.Value) * 60
        End If



    End Sub

End Class
