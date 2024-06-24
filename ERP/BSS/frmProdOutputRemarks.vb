Imports Telerik.WinControls

Public Class FrmProdOutputRemarks
    Private Sub FrmProdOutputRemarks_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim dtRemarks As DataTable = Slipknot.dbSelect("SP_SelectProdRemarks")


        txtIdRemarks.Text = dtRemarks.Rows(0).Item("fldRemarksId")
        txtRemarks.Text = dtRemarks.Rows(0).Item("fldRemarks")

        txtRemarks.Select()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Slipknot.addParameter("parRemarksId", txtIdRemarks.Text)
        Slipknot.addParameter("parRemarks", txtRemarks.Text)
        Slipknot.dbSelect("SP_UpdateProdRemarks")

        RadMessageBox.SetThemeName("VisualStudio2012Dark")
        RadMessageBox.Show("The remarks added successfully!", "SUCCESS!", MessageBoxButtons.OK, RadMessageIcon.Info)

        Me.Close()

    End Sub

    Private Sub txtRemarks_KeyDown(sender As Object, e As KeyEventArgs) Handles txtRemarks.KeyDown, btnSubmit.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class
