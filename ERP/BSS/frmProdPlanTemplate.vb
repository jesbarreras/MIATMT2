Public Class frmProdPlanTemplate

    Private tableSchema As TableSchema
    Private planCount As DataTable
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema
        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "Time", .FieldName = "fldTimeShift", .Width = 150, .IsVisible = True, .IsReadOnly = True, .TextAlignment = ContentAlignment.MiddleCenter},
            New TableColumn() With {.ColumnName = "PLAN", .FieldName = "fldPlan", .Width = 150, .IsVisible = True, .IsReadOnly = False, .TextAlignment = ContentAlignment.MiddleCenter}
        })

        readyGrid()

    End Sub

    Private Sub readyGrid()
        Dim planGridViewManager As New GridViewManager(rgvPlan, tableSchema)
        planGridViewManager.ConfigureGridView()
    End Sub

    Private Sub frmProdPlanTemplate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReloadPlan()
    End Sub

    Private Sub ReloadPlan()

        planCount = Slipknot.dbSelect("SP_SelectPlanCount")
        'Dim getValue As Integer = Convert.ToInt32(planCount.Rows(0).Item("fldId"))

        Slipknot.addParameter("parId", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        Slipknot.addParameter("parLimit", planCount.Rows(0).Item("fldId"))
        rgvPlan.DataSource = Slipknot.dbSelect("SP_SelectProdPlan")

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        For i As Integer = 0 To rgvPlan.Rows.Count - 1
            Slipknot.addParameter("parID", i + 1)
            Slipknot.addParameter("parValue", rgvPlan.Rows(i).Cells("fldPlan").Value)
            Slipknot.dbAED("SP_UpdateProdPlan")
        Next

        ReloadPlan()
        rgvPlan.Select()

    End Sub
    'SP_InsertPlan
    Private Sub rgvPlan_KeyDown(sender As Object, e As KeyEventArgs) Handles rgvPlan.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If

        If e.KeyCode = Keys.Enter Then
            btnSave_Click(Me, Nothing)
        End If
    End Sub
End Class
