Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmCreateInvoice

    Private inv
    Private Sub FrmCreateInvoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        If txtType.Text = 1 Then
            inv = New ucCreateInvoice
        Else
            inv = New ucCreateInvoiceTriangle
        End If

        Me.Controls.Add(inv)
        Me.Dock = DockStyle.Fill
        inv.Dock = DockStyle.Fill

    End Sub

End Class
