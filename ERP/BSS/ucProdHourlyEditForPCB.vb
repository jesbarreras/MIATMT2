Public Class ucProdHourlyEditForPCB

    Private employeeLeader As EmployeeLoader
    Private forAutoStock As forAutoStock
    Private ForBSS As ForProdOutBSS
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        employeeLeader = New EmployeeLoader()
        forAutoStock = New forAutoStock(txtMagazineNum, txtActual)
        ForBSS = New ForProdOutBSS

        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Slipknot.addParameter("parType", "CheckBy")
        Dim CheckedBy As DataTable = Slipknot.dbSelect("SP_SelectProdOutputLoadDropDown")

        employeeLeader.LoadDropDown(ddlCheckedBy, CheckedBy, "fldCheckedBy", "fldCheckedBy")
    End Sub
    Private Sub ucProdHourlyEditForPCB_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        btnSubmit.Text = "UPDATE HOURLY DATA"
        mcbTime.Text = shift2
        txtActual.Text = actuall
        ddlCheckedBy.Text = checkby2
        txtMagazineNum.Text = PreviousStocks
        txtRemarks.Text = remarks
        txtActual.Select()

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        ForBSS.HourlyEdit(txtActual, ddlCheckedBy, txtRemarks, "", txtMagazineNum)
        FrmProdOutputEdit.Close()
    End Sub

    Private Sub txtActual_TextChanged(sender As Object, e As EventArgs) Handles txtActual.TextChanged
        'forAutoStock.txtactualChanged(e, shiftId, "fldMagNum", "edit")
    End Sub

    Private Sub txtActual_KeyDown(sender As Object, e As KeyEventArgs) Handles txtActual.KeyDown, ddlCheckedBy.KeyDown, txtMagazineNum.KeyDown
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
