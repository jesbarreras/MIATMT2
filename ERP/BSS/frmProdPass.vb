Public Class frmProdPass
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click


        If txtPassPermission.Text = "H3@dPh0n3" Then

            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parDate", DateAndTime.Now)
            Slipknot.addParameter("parMatHandler", "")
            Slipknot.addParameter("parSubLead", "")
            Slipknot.addParameter("parTeamLead", "")
            Slipknot.addParameter("parLine", "")
            Slipknot.addParameter("parWhCode", "")
            Slipknot.addParameter("parCode", "2")
            Slipknot.dbAED("SP_UpdateProdNewLine")

        End If
    End Sub
End Class
