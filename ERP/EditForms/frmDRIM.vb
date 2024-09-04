Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmDRIM

    Dim uc1 As New ucEditIMDailyReport1
    Dim uc2 As New ucEditIMDailyReport2
    Private Sub FrmDRIM_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If BulletForMyValentine.isRW("fldModDRIM") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If txtType.Text = "PREPROCESS" Then
            uc1.save()
        Else
            uc2.save()
        End If
    End Sub

    Private Sub FrmDRIM_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If (e.KeyCode = Keys.S AndAlso e.Control) Then
            If txtType.Text = "PREPROCESS" Then
                uc1.save()
            Else
                uc2.save()
            End If
        End If
    End Sub

    Private Sub FrmDRIM_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        If txtType.Text = "PREPROCESS" Then
            uc1.txtId.Text = txtId.Text

            uc1.Dock = DockStyle.Top
            RadPanel1.Controls.Add(uc1)
        Else
            uc2.txtId.Text = txtId.Text

            uc2.Dock = DockStyle.Top
            RadPanel1.Controls.Add(uc2)
        End If

    End Sub

End Class
