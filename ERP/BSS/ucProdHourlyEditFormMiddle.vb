Public Class ucProdHourlyEditFormMiddle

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
    Private Sub ucProdHourlyEditFormMiddle_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
    Private Sub ddlCheckedBy_KeyDown(sender As Object, e As KeyEventArgs) Handles ddlCheckedBy.KeyDown, txtStockNumber.KeyDown, txtActual.KeyDown, txtRemarks.KeyDown, btnSubmit.KeyDown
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
    Private Sub txtActual_TextChanged(sender As Object, e As EventArgs) Handles txtActual.TextChanged
        'forAutoStock.GetPreviousActual(rgvHourlyStat, "fldStockNum") //get the actual and stock 
        If txtActual.Text.Length >= 0 AndAlso txtActual.Text.Length <= 4 Then
            Dim actualValue As Integer
            If Integer.TryParse(txtActual.Text, actualValue) Then
                Dim calculator As New BoxNumberCalculator()
                txtStockNumber.Text = calculator.CalculateBoxNumbers(actualValue, If(HourlyStatType = "POST", 48, 72))
            Else
                txtStockNumber.Text = ""
            End If
        End If
    End Sub


End Class
