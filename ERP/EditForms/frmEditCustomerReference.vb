'Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports System.ComponentModel
Imports System.Text.RegularExpressions

Public Class FrmEditCustomerReference

    'Private myDB As New DB(My.Settings.setServerHost, My.Settings.setDBName, My.Settings.setDBUID, My.Settings.setDBPWD)
    Private myData As DataTable

    Private id As Integer = 0

    Private Sub FrmEditCustomerReference_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        Slipknot.addParameter("id", id)
        Dim myData As DataTable = Slipknot.dbSelect("SP_P_GetCustomerReferencePerID")

        If myData.Rows.Count > 0 Then
            Dim DR As DataRow = myData.Rows(0)
            txtName.Text = DR.Item("fldName")
            txtAddress.Text = DR.Item("fldAddress")
            txtTelNo.Text = DR.Item("fldTelNo")
            txtFaxNo.Text = DR.Item("fldFaxNo")
            txtBusinessStyle.Text = DR.Item("fldBusinessStyle")
            txtCountryOrigin.Text = DR.Item("fldCountryOrigin")
            txtTIN.Text = DR.Item("fldTIN")
            txtContactPerson.Text = DR.Item("fldContactPerson")
            txtContactPosition.Text = DR.Item("fldContactPosition")
            drpClassification.SelectedIndex = drpClassification.FindStringExact(DR.Item("fldClassification"))
        End If

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        Dim result As DialogResult = RadMessageBox.Show(Me, "Are you sure to update record/s?", "Updating Records", MessageBoxButtons.YesNo, RadMessageIcon.Question, MessageBoxDefaultButton.Button2)
        If result = DialogResult.Yes Then
            Slipknot.addParameter("id", Me.id)
            Slipknot.addParameter("parAddress", Regex.Replace(Trim(Me.txtAddress.Text), "\s+", " "))
            Slipknot.addParameter("parTelNo", Regex.Replace(Trim(Me.txtTelNo.Text), "\s+", " "))
            Slipknot.addParameter("parFaxNo", Regex.Replace(Trim(Me.txtFaxNo.Text), "\s+", " "))
            Slipknot.addParameter("parBusinessStyle", Regex.Replace(Trim(Me.txtBusinessStyle.Text), "\s+", " "))
            Slipknot.addParameter("parCountryOrigin", Regex.Replace(Trim(Me.txtCountryOrigin.Text), "\s+", " "))
            Slipknot.addParameter("parTIN", Regex.Replace(Trim(Me.txtTIN.Text), "\s+", " "))
            Slipknot.addParameter("parContactPerson", Regex.Replace(Trim(Me.txtContactPerson.Text), "\s+", " "))
            Slipknot.addParameter("parContactPosition", Regex.Replace(Trim(Me.txtContactPosition.Text), "\s+", " "))
            Slipknot.addParameter("parClassification", Regex.Replace(Trim(Me.drpClassification.Text), "\s+", " "))
            Slipknot.addParameter("parAddedBy", Regex.Replace(Trim(currentUser.Item("fldUsername")), "\s+", " "))
            Slipknot.dbAED("SP_P_UpdateCustomerReference")
            Me.Close()

        End If

    End Sub

    Public Overloads Sub ShowDialog(_id As Integer)
        Me.id = _id
        Me.ShowDialog()
    End Sub

End Class
