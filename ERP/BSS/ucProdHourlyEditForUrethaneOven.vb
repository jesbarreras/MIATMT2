Public Class ucProdHourlyEditForUrethaneOven

    Private ForBSS As ForProdOutBSS
    Private employeeLeader As EmployeeLoader
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ForBSS = New ForProdOutBSS
        employeeLeader = New EmployeeLoader()

        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Slipknot.addParameter("parType", "CheckBy")
        Dim CheckedBy As DataTable = Slipknot.dbSelect("SP_SelectProdOutputLoadDropDown")

        employeeLeader.LoadDropDown(ddlCheckedBy, CheckedBy, "fldCheckedBy", "fldCheckedBy")

    End Sub
    Private Sub ucProdHourlyEditForUrethane_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblForChanging.Text = labelChange
        btnSubmit.Text = "UPDATE HOURLY DATA"

        mcbTime.Text = shift2
        txtActual.Text = actuall
        ddlCheckedBy.Text = checkby2
        txtStockNumber.Text = CurrentStock
        txtRemarks.Text = remarks
        txtActual.Select()


    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        ForBSS.HourlyEdit(txtActual, ddlCheckedBy, txtRemarks, "", txtStockNumber)
        FrmProdOutputEdit.Close()
    End Sub

    Private Sub ddlCheckedBy_KeyDown(sender As Object, e As KeyEventArgs) Handles ddlCheckedBy.KeyDown, txtStockNumber.KeyDown, txtRemarks.KeyDown, txtActual.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSubmit_Click(e, Nothing)
        End If

        If e.KeyCode = Keys.Escape Then
            FrmProdOutputEdit.Close()
        End If
    End Sub

    Private Sub txtActual_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtActual.KeyPress

        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub
End Class
