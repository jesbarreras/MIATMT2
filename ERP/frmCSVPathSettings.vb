Imports System.ComponentModel
Imports System.IO
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class frmCSVPathSettings

    Private fileToCopy As String
    Private Sub FrmAddPalletNumbering_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        beSourcePath.Value = My.Settings.setCSVSourcePath
        beCopyPath.Value = My.Settings.setOldCSVPath
        seThreshold.Value = My.Settings.setMaxBoxPerPallet

    End Sub

    Function checkPathIfExists(ByVal path As String) As Boolean

        Dim result As Boolean = True

        If (Not System.IO.Directory.Exists(path)) Then
            result = False
        End If

        Return result
    End Function

    Private Sub btnSaveSettings_Click(sender As Object, e As EventArgs) Handles btnSaveSettings.Click
        Dim path1Ok As Boolean = False
        Dim path2Ok As Boolean = False

        If checkPathIfExists(beSourcePath.Value) Then
            path1Ok = True
        End If

        If checkPathIfExists(beCopyPath.Value) Then
            path2Ok = True
        End If

        If path1Ok = False Then
            RadMessageBox.Show("Source CSV path doesn't exists", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            beSourcePath.Value = My.Settings.setCSVSourcePath
            Exit Sub
        End If

        If path2Ok = False Then
            RadMessageBox.Show("Where to copy path doesn't exists", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            beCopyPath.Value = My.Settings.setOldCSVPath
            Exit Sub
        End If

        My.Settings.setCSVSourcePath = beSourcePath.Value
        My.Settings.setOldCSVPath = beCopyPath.Value
        My.Settings.setMaxBoxPerPallet = seThreshold.Value

        My.Settings.Save()

        RadMessageBox.Show("Settings saved!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)

    End Sub

End Class
