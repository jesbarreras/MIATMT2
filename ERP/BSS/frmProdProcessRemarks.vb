Imports Telerik.WinControls.UI

Public Class FrmProdProcessRemarks

    Private tableSchema As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forMessage As MsgBoxInfo
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema()
        employeeLeader = New EmployeeLoader
        forMessage = New MsgBoxInfo
        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldRemarksId", .Width = 35, .IsVisible = False, .isPinned = True, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Action", .FieldName = "fldAction", .Width = 50, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.CommandColumn},
            New TableColumn() With {.ColumnName = "Row", .FieldName = "fldRowNum", .Width = 35, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Barcode", .FieldName = "fldBarcode", .Width = 150, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn},
            New TableColumn() With {.ColumnName = "Defects", .FieldName = "fldDefects", .Width = 150, .IsVisible = True, .IsReadOnly = False, .ColumnType = ColumnType.TextColumn}
        })


        readyGrid()
    End Sub

    Private Sub readyGrid()
        Dim remarksGridViewManager As New GridViewManager(rgvRemarks, tableSchema)
        remarksGridViewManager.ConfigureGridView()
    End Sub
    Private Sub FrmProdProcessRemarks_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtRemarks.Text = ""
        txtBarcode.Text = ""
        txtDefaultBarcode.Text = ""
        ddlDefect.Text = ""
        txtBeginning.Text = 0
        txtEnd.Text = 0


        Slipknot.addParameter("parID", ProdOutputId)
        Slipknot.addParameter("parHourlyStatType", HourlyStatType)
        Dim BeginEnd As DataTable = Slipknot.dbSelect("SP_SelectProdRemarksBeginEnd")

        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Dim dtRemarks As DataTable = Slipknot.dbSelect("SP_SelectProdRemarks")


        txtIdRemarks.Text = dtRemarks.Rows(0).Item("fldRemarksId")
        txtRemarks.Text = dtRemarks.Rows(0).Item("fldRemarks")
        txtBeginning.Text = BeginEnd.Rows(0).Item("fldBegin")
        txtEnd.Text = BeginEnd.Rows(0).Item("fldEnd")

        loadDefectList()
        loadRemarksProcess()
        txtBarcode.Select()

    End Sub

    Private Sub loadDefectList()

        Dim defect As DataTable = Slipknot.dbSelect("SP_Prod_SelectDefectRemarksName")
        employeeLeader.LoadDropDown(ddlDefect, defect, "fldDefect", "fldDefect")

    End Sub

    Private Sub loadRemarksProcess()

        Slipknot.addParameter("parID", ProdOutputId)
        Slipknot.addParameter("parHourlyStatType", HourlyStatType)
        rgvRemarks.DataSource = Slipknot.dbSelect("SP_SelectProdRemarksProcess")

    End Sub

    Private Sub btnRemarks_Click(sender As Object, e As EventArgs) Handles btnRemarks.Click


        If txtBarcode.Text <> "" And ddlDefect.Text <> "" And txtDefaultBarcode.Text <> "" Then

            Slipknot.addParameter("parID", ProdOutputId)
            Slipknot.addParameter("parHourlyStatType", HourlyStatType)
            Slipknot.addParameter("parBarcode", txtBarcode.Text + txtDefaultBarcode.Text)
            Slipknot.addParameter("parDefects", ddlDefect.Text.ToUpper)
            Slipknot.dbAED("SP_InsertProdSummaryProcess")

            loadRemarksProcess()
            loadDefectList()

            txtBarcode.Text = ""
            ddlDefect.Text = ""


        Else
            forMessage.GetErrorMsg("Please fill the information needed")
        End If


        txtBarcode.Select()


    End Sub

    Private Sub rgvRemarks_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles rgvRemarks.CellFormatting

        e.CellElement.RowInfo.Cells("fldAction").Value = " X "

    End Sub

    Private Sub rgvRemarks_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles rgvRemarks.CommandCellClick

        If forMessage.GetConfirmMsg("delete the remarks") = DialogResult.Yes Then
            Slipknot.addParameter("parRemarksId", rgvRemarks.CurrentRow.Cells("fldRemarksId").Value)
            Slipknot.dbAED("SP_DeleteProdRemarksProcess")
        End If

        loadRemarksProcess()
        loadDefectList()

    End Sub

    Private Sub rgvRemarks_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles rgvRemarks.CellEndEdit

        If rgvRemarks.CurrentRow.Cells("fldBarcode").Value <> "" Or rgvRemarks.CurrentRow.Cells("fldDefects").Value <> "" Then

            Slipknot.addParameter("parRemarksId", rgvRemarks.CurrentRow.Cells("fldRemarksId").Value)
            Slipknot.addParameter("parBarcode", rgvRemarks.CurrentRow.Cells("fldBarcode").Value)
            Slipknot.addParameter("parDefects", rgvRemarks.CurrentRow.Cells("fldDefects").Value)
            Slipknot.dbAED("SP_UpdateProdRemarksProcess")

        End If

        loadRemarksProcess()
        loadDefectList()

    End Sub

    Private Sub txtBeginning_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBeginning.KeyPress, txtEnd.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub txtBeginning_TextChanged(sender As Object, e As EventArgs) Handles txtBeginning.TextChanged

        If txtBeginning.Text <> "" And txtEnd.Text <> "" Then

            Slipknot.addParameter("parRemarksId", txtIdRemarks.Text)
            Slipknot.addParameter("parBegin", txtBeginning.Text)
            Slipknot.addParameter("parEnd", txtEnd.Text)
            Slipknot.dbAED("SP_UpdateProdRemarksBeginEnd")


        End If
    End Sub

    Private Sub txtDefaultBarcode_KeyDown_1(sender As Object, e As KeyEventArgs) Handles txtIdRemarks.KeyDown, txtEnd.KeyDown, txtDefaultBarcode.KeyDown, txtBeginning.KeyDown, txtBarcode.KeyDown, rgvRemarks.KeyDown, ddlDefect.KeyDown, btnRemarks.KeyDown, txtRemarks.KeyDown, btnSubmitComment.KeyDown, MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub


    Private Sub txtRemarks_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtRemarks.KeyPress
        If e.KeyChar = ControlChars.Cr Then
            txtRemarks.AppendText(Environment.NewLine)
            e.Handled = True
        End If
    End Sub

    Private Sub btnSubmitComment_Click(sender As Object, e As EventArgs) Handles btnSubmitComment.Click

        If txtBeginning.Text <> "" And txtEnd.Text <> "" Then

            Slipknot.addParameter("parRemarksId", txtIdRemarks.Text)
            Slipknot.addParameter("parRemarks", txtRemarks.Text)
            Slipknot.addParameter("parBegin", txtBeginning.Text)
            Slipknot.addParameter("parEnd", txtEnd.Text)
            Slipknot.dbAED("SP_UpdateProdRemarksBeginEnd")

            forMessage.GetSuccessMsg("Comment added")

        End If
    End Sub
End Class
