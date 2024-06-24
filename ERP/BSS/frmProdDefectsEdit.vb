Public Class frmProdDefectsEdit

    Private forBSS As ForProdOutBSS
    Private employeeLeader As EmployeeLoader
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        employeeLeader = New EmployeeLoader()
        forBSS = New ForProdOutBSS


        Dim defect As DataTable = Slipknot.dbSelect("SP_Prod_SelectDefectName")
        employeeLeader.LoadDropDown(ddlDefect, defect, "fldDefect", "fldDefect")
        forBSS.loaddll(ddl4M, 0)
    End Sub
    Private Sub frmProdDefectsEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim dtProcess2 As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineGoodQtyLink")
        employeeLeader.LoadMultiColumnComboBox(mcbDefectsGoodQty, dtProcess2, "fldProcessName", "fldSummaryId", 350, True, "NAME", "ID")


        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim dtProcess As DataTable = Slipknot.dbSelect("SP_SelectProdNewLineDefectList")
        employeeLeader.LoadMultiColumnComboBox(mcbDefectType, dtProcess, "fldDefectName", "fldColumnId", 350, True, "NAME", "CODE")

        mcbDefectType.Text = defectType
        ddlDefect.Text = defectName
        ddl4M.Text = fourM
        txtQuantity.Text = quantity
        mcbDefectsGoodQty.Text = linkTo

    End Sub
    Private Sub txtQuantity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQuantity.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub btnUpdateDefects_Click(sender As Object, e As EventArgs) Handles btnUpdateDefects.Click

        If txtQuantity.Text <> "" Then
            If txtQuantity.Text <> "0" Then
                Slipknot.addParameter("parId", FrmProdDefects.rgvDefects.CurrentRow.Cells("fldDefectId").Value)
                Slipknot.addParameter("parSummaryId", mcbDefectsGoodQty.SelectedValue)
                Slipknot.addParameter("parDefect", ddlDefect.Text.ToUpper)
                Slipknot.addParameter("parType", mcbDefectType.SelectedValue)
                Slipknot.addParameter("par4M", ddl4M.Text)
                Slipknot.addParameter("parQty", txtQuantity.Text)
                Slipknot.dbAED("SP_UpdateProdDefects")
                Me.Close()
            End If
        End If
    End Sub

    Private Sub mcbDefectType_KeyDown(sender As Object, e As KeyEventArgs) Handles txtQuantity.KeyDown, mcbDefectType.KeyDown, ddlDefect.KeyDown, ddl4M.KeyDown, btnUpdateDefects.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

End Class
