
Public Class FrmProdOutputPass
    Dim Employee As DataTable
    Dim emp As DataRow
    Dim Confirmation = ""
    Dim forMessage As MsgBoxInfo

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        forMessage = New MsgBoxInfo()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        Slipknot.addParameter("parEmpNo", AndonGlobal.EmpNo)
        Slipknot.addParameter("parEmpNoHash", txtPassPermission.Text)
        Employee = Slipknot.dbSelectEmp_SP("SP_Andon_CheckVerifyEmp")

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
