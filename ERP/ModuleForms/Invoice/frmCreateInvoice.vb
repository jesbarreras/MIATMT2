Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmCreateInvoice

    Private inv As New ucCreateInvoice
    Private Sub FrmCreateInvoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        Me.Controls.Add(inv)
        Me.Dock = DockStyle.Fill
        inv.Dock = DockStyle.Fill

    End Sub

End Class
