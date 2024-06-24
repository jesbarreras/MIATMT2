Imports Telerik.WinControls.Data

Public Class FrmProdDefects

    Private tableSchema, tableSchema2 As TableSchema
    Private employeeLeader As EmployeeLoader
    Private forBSS As ForProdOutBSS
    Private forMessage As MsgBoxInfo
    Private forChecking As CheckingNull
    Private compositeFilter As CompositeFilterDescriptor

    Private defect, dtGoodQty, dtProcess As DataTable
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema()
        tableSchema2 = New TableSchema()
        employeeLeader = New EmployeeLoader()
        forMessage = New MsgBoxInfo
        forBSS = New ForProdOutBSS
        compositeFilter = New CompositeFilterDescriptor()

        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldDefectId", .Width = 35, .IsVisible = False, .isPinned = True},
            New TableColumn() With {.ColumnName = "Defect Type", .FieldName = "fldDefectName", .Width = 220, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "In Process Defects", .FieldName = "fldProcessDefectName", .Width = 220, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Qty", .FieldName = "fldQty", .Width = 80, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Category", .FieldName = "fldDefect4M", .Width = 120, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "GoodQty", .FieldName = "LinkGoodQty", .Width = 200, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True}
        })

        tableSchema2.Columns.AddRange({
            New TableColumn() With {.ColumnName = "Defect Type", .FieldName = "fldDefectName", .Width = 200, .isPinned = True, .IsVisible = True, .TextAlignment = ContentAlignment.MiddleCenter},
            New TableColumn() With {.ColumnName = "Defect Total Quantity", .FieldName = "Quantity", .Width = 175, .IsVisible = True, .TextAlignment = ContentAlignment.MiddleCenter},
            New TableColumn() With {.ColumnName = "Total Production Output", .FieldName = "TotalQuantity", .Width = 175, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Defective PPM", .FieldName = "PPM", .Width = 175, .TextAlignment = ContentAlignment.MiddleCenter, .IsVisible = True, .IsReadOnly = True}
        })

        readyGrid()
        forBSS.loaddll(ddl4M, 0)
    End Sub

    Private Sub readyGrid()
        Dim defectGridViewManager As New GridViewManager(rgvDefects, tableSchema)
        defectGridViewManager.ConfigureGridView()

        Dim sumDefectGridViewManager As New GridViewManager(rgvSummaryDefects, tableSchema2)
        sumDefectGridViewManager.ConfigureGridView()
    End Sub

    Private Sub FrmProdDefects_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        defect = Slipknot.dbSelect("SP_Prod_SelectDefectName")

        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        dtGoodQty = Slipknot.dbSelect("SP_SelectProdNewLineGoodQtyLink")

        Slipknot.addParameter("parHourlyType", HourlyStatType)
        dtProcess = Slipknot.dbSelect("SP_SelectProdNewLineDefectList")

        employeeLeader.LoadMultiColumnComboBox(mcbDefectsGoodQty, dtGoodQty, "fldProcessName", "fldSummaryId", 350, True, "NAME", "ID")
        employeeLeader.LoadMultiColumnComboBox(mcbDefectType, dtProcess, "fldDefectName", "fldColumnId", 350, True, "NAME", "CODE")
        employeeLeader.LoadDropDown(ddlDefect, defect, "fldDefect", "fldDefect")

        ReloadTable()
        ButtonEnable()
        mcbDefectType.Text = ""
        ddlDefect.Text = ""
        mcbDefectType.Select()
    End Sub

    Private Sub ButtonEnable()
        If rgvDefects.Rows.Count <> 0 Then
            btnEditRecord.Enabled = True
            btnDelete.Enabled = True
        Else

            btnEditRecord.Enabled = False
            btnDelete.Enabled = False
        End If
    End Sub

    Public Sub ReloadTable()
        Slipknot.addParameter("parID", globalVariables.ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        rgvDefects.DataSource = Slipknot.dbSelect("SP_SelectProdDefects")

        Slipknot.addParameter("parID", globalVariables.ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        rgvSummaryDefects.DataSource = Slipknot.dbSelect("SP_SelectProdNewLineTotalDefects")
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If ddlDefect.Text <> "" And (txtQuantity.Text <> "0" Or txtQuantity.Text <> "") Then
            Slipknot.addParameter("parSummaryId", mcbDefectsGoodQty.SelectedValue)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            Slipknot.addParameter("parId", ProdOutputId)
            Slipknot.addParameter("parColumnId", mcbDefectType.SelectedValue)
            Slipknot.addParameter("parDefectName", ddlDefect.Text.ToUpper)
            Slipknot.addParameter("par4M", ddl4M.Text)
            Slipknot.addParameter("parQty", txtQuantity.Text)
            Slipknot.dbAED("SP_InsertProdDefects")

            ReloadTable()
            ButtonEnable()

            mcbDefectType.Text = ""
            ddlDefect.Text = ""
            ddl4M.Text = ""
            txtQuantity.Text = 0
            mcbDefectType.Select()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If forMessage.GetConfirmMsg("delete this defect") = DialogResult.Yes Then
            Slipknot.addParameter("parID", rgvDefects.CurrentRow.Cells("fldDefectId").Value)
            Slipknot.dbAED("SP_DeleteProdDefects")
            ReloadTable()

        End If

        mcbDefectType.Select()
    End Sub

    Private Sub btnRefreshs_Click(sender As Object, e As EventArgs)
        ReloadTable()
    End Sub

    Private Sub btnEditRecord_Click(sender As Object, e As EventArgs) Handles btnEditRecord.Click
        forChecking = New CheckingNull()

        defectType = forChecking.Checkdata(rgvDefects, "fldDefectName")
        fourM = forChecking.Checkdata(rgvDefects, "fldDefect4M")
        defectName = forChecking.Checkdata(rgvDefects, "fldProcessDefectName")
        quantity = forChecking.Checkdata(rgvDefects, "fldQty")
        linkTo = forChecking.Checkdata(rgvDefects, "LinkGoodQty")
        frmProdDefectsEdit.ShowDialog(Me)
        ReloadTable()
        mcbDefectType.Select()

    End Sub

    Private Sub txtQuantity_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtQuantity.KeyPress
        If Asc(e.KeyChar) <> 8 Then
            If Asc(e.KeyChar) < 48 Or Asc(e.KeyChar) > 57 Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub KeyDownEnter(sender As Object, e As KeyEventArgs) Handles mcbDefectType.KeyDown, ddlDefect.KeyDown, txtQuantity.KeyDown, ddl4M.KeyDown
        If e.KeyCode = Keys.Enter Then
            btnAdd_Click(Me, Nothing)
        End If

        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub rgvDefects_KeyDown(sender As Object, e As KeyEventArgs) Handles rgvDefects.KeyDown, rgvSummaryDefects.KeyDown, btnAdd.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

End Class
