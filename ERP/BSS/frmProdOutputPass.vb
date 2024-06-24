Imports FEAPNS.DataAccess

Public Class FrmProdOutputPass
    Dim Employee As DataTable
    Dim emp As DataRow
    Dim ConnectionHRMS As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim Confirmation = ""
    Dim forMessage As MsgBoxInfo

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        forMessage = New MsgBoxInfo()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Employee = ConnectionHRMS.MyQuery(String.Format("call SP_Andon_CheckVerifyEmp('{0}','{1}')", AndonGlobal.EmpNo, txtPassPermission.Text))
        If Employee.Rows(0).Item("countme").ToString = "1" Then

            addTimeVerify()
            Me.Close()

        ElseIf Employee.Rows(0).Item("countme").ToString = "0" Then

            forMessage.GetErrorMsg("Incorrect Password, Please try again")
            txtPassPermission.Text = ""
            txtPassPermission.Select()

        End If

    End Sub

    Private Sub addTimeVerify()

        Slipknot.addParameter("parID", AndonGlobal.EmpNo)
        Slipknot.addParameter("parUpdate", AndonGlobal.header)
        Slipknot.dbSelect("SP_UpdateAndonReportStatus")
    End Sub
End Class
