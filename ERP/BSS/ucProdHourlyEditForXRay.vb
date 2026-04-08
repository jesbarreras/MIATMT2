Public Class ucProdHourlyEditForXRay

    Private employeeLeader As EmployeeLoader
    Private forAutoStock As forAutoStock
    Private ForBSS As ForProdOutBSS
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()


        employeeLeader = New EmployeeLoader()
        forAutoStock = New forAutoStock(txtStockNumber, txtActual)
        ForBSS = New ForProdOutBSS

        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Slipknot.addParameter("parType", "CheckBy")
        Dim CheckedBy As DataTable = Slipknot.dbSelect("SP_SelectProdOutputLoadDropDown")

        employeeLeader.LoadDropDown(ddlCheckedBy, CheckedBy, "fldCheckedBy", "fldCheckedBy")

    End Sub
    Private Sub ucProdHourlyEditForXRay_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnSubmit.Text = "UPDATE HOURLY DATA"
        mcbTime.Text = shift2
        txtActual.Text = actuall
        ddlCheckedBy.Text = checkby2
        txtStockNumber.Text = CurrentStock
        txtBarcode.Text = barcode
        txtRemarks.Text = remarks
        txtActual.Select()

        'PreviousStocks = CurrentStock
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        globalVariables.lastDateEdited = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        ForBSS.HourlyEdit(txtActual, ddlCheckedBy, txtRemarks, txtBarcode.Text, txtStockNumber)
        FrmProdOutputEdit.Close()
    End Sub

    Private Sub txtActual_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtActual.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub txtActual_KeyDown(sender As Object, e As KeyEventArgs) Handles txtActual.KeyDown, txtStockNumber.KeyDown, ddlCheckedBy.KeyDown, txtBarcode.KeyDown, txtRemarks.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnSubmit_Click(e, Nothing)
        End If

        If e.KeyCode = Keys.Escape Then
            FrmProdOutputEdit.Close()
        End If
    End Sub

    Private Sub txtActual_TextChanged(sender As Object, e As EventArgs) Handles txtActual.TextChanged

        HourlyStatType = "XRAY"
        'forAutoStock.GetPreviousActual(rgvHourlyStat, "fldStockNum") //get the actual and stock 
        If txtActual.Text.Length >= 0 AndAlso txtActual.Text.Length <= 4 Then
            Dim actualValue As Integer
            If Integer.TryParse(txtActual.Text, actualValue) Then
                Dim calculator As New BoxNumberCalculator()
                txtStockNumber.Text = calculator.CalculateBoxNumbers(actualValue, 72)
            Else
                txtStockNumber.Text = ""
            End If
        End If
    End Sub


End Class
