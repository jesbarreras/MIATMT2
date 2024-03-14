Imports FEAPNS.DataAccess
Imports Telerik.Documents
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Fixed.Model.ColorSpaces
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Imports Telerik.WinControls.Export
Imports CellFormattingEventArgs = Telerik.WinControls.UI.CellFormattingEventArgs
Imports Telerik.Windows.Documents.Model.Drawing.Theming
Imports Org.BouncyCastle.Asn1.X509.Qualified
Imports System.Windows.For
Imports Telerik.WinControls.SyntaxEditor.UI

Public Class FrmProdOutputPass
    Dim Employee As DataTable
    Dim emp As DataRow
    Dim ConnectionHRMS As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim Confirmation = ""
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Employee = ConnectionHRMS.MyQuery("call SP_Login('" + txtUserPermission.Text + "', '" + txtPassPermission.Text + "')")
        If Employee.Rows(0).Item("countme").ToString = "1" Then

            If globalVariables.HeaderName = "LINE VERIFY" Then

                If FrmAndonReport.GetCurrentRowValue("fldLineLeaderEmpNo") = Employee.Rows(0).Item("fldEmpNo").ToString Then
                    FrmAndonReport.UpdateStatus(globalVariables.HeaderName)
                ElseIf IsDBNull(FrmAndonReport.GetCurrentRowValue("fldLineLeaderEmpNo")) Then
                    ErrorVerify()
                End If

            ElseIf globalVariables.HeaderName = "QC VERIFY" Then

                If FrmAndonReport.rgvAndonReport.CurrentRow.Cells("fldQCEmpNo").Value = Employee.Rows(0).Item("fldEmpNo").ToString Then

                    FrmAndonReport.UpdateStatus(globalVariables.HeaderName)
                ElseIf IsDBNull(FrmAndonReport.GetCurrentRowValue("fldQCEmpNo")) Then
                    ErrorVerify()
                End If

            ElseIf globalVariables.HeaderName = "After LL VERIFY" Then

                If FrmAndonReport.GetCurrentRowValue("fldVerifyLLEmpNo") = Employee.Rows(0).Item("fldEmpNo").ToString Then
                    FrmAndonReport.UpdateStatus(globalVariables.HeaderName)
                ElseIf IsDBNull(FrmAndonReport.GetCurrentRowValue("fldVerifyLLEmpNo")) Then
                    ErrorVerify()
                End If

            ElseIf globalVariables.HeaderName = "After QC VERIFY" Then
                If FrmAndonReport.GetCurrentRowValue("fldVerifyQCEmpNo") = Employee.Rows(0).Item("fldEmpNo").ToString Then
                    FrmAndonReport.UpdateStatus(globalVariables.HeaderName)

                ElseIf IsDBNull(FrmAndonReport.GetCurrentRowValue("fldVerifyQCEmpNo")) Then
                    ErrorVerify()

                End If

            End If

        ElseIf Employee.Rows(0).Item("countme").ToString = "0" Then

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("Incorrect Password, Please try again", "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)
            txtPassPermission.Text = ""
            txtPassPermission.Select()

        End If

    End Sub
    Private Sub ErrorVerify()
        RadMessageBox.SetThemeName("VisualStudio2012Dark")
        RadMessageBox.Show("Please fill who will verify!", "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)
        Me.Close()
    End Sub

    Private Sub FrmProdOutputPass_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtUserPermission.Text = EnterPassEmployeeNo
    End Sub
End Class
