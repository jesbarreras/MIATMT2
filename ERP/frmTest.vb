Imports Telerik.Pivot.Core
Imports Telerik.QuickStart.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.Examples.WinControls.DataSources.NorthwindDataSetTableAdapters
Imports Telerik.Examples.WinControls.DataSources
Imports Telerik.Pivot.Core.Aggregates
Imports Telerik.WinControls
Imports System.Data.SqlClient
Imports Microsoft.AnalysisServices.AdomdClient

Partial Class FrmTest

    'Inherits Form
    'Private connectionString As String = "Server=(local);Database=Retail_POS_System;Trusted_Connection=True;"
    'Private sqlConnection As SqlConnection
    'Private sqlCommand As SqlCommand
    'Private sqlDataReader As SqlDataReader
    'Private sqlDataAdapter As SqlDataAdapter
    'Private ds As DataSet

    'Public Sub New()

    '    ' This call is required by the designer.
    '    InitializeComponent()

    '    ' Add any initialization after the InitializeComponent() call.

    '    Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
    '        .PropertyName = "fldCategory",
    '        .GroupComparer = New GroupNameComparer()
    '    })
    '    Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
    '        .PropertyName = "fldItemCode",
    '        .GroupComparer = New GroupNameComparer()
    '    })
    '    'Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
    '    '    .PropertyName = "Quantity",
    '    '    .GroupComparer = New GroupNameComparer()
    '    '})

    '    'Me.RadPivotGrid1.ColumnGroupDescriptions.Add(New PropertyGroupDescription() With {
    '    '    .PropertyName = "Quantity",
    '    '    .GroupComparer = New GroupNameComparer()
    '    '})

    '    'sqlConnection = New SqlConnection(connectionString)
    '    'sqlConnection.Open()
    '    'sqlCommand = New SqlCommand("Select * From PivotTable", sqlConnection)
    '    'sqlDataReader = sqlCommand.ExecuteReader(CommandBehavior.CloseConnection)

    '    'If sqlDataReader.HasRows Then
    '    '    ds = New DataSet()
    '    '    sqlDataReader.Close()
    '    '    sqlDataAdapter = New SqlDataAdapter(sqlCommand)
    '    '    sqlDataAdapter.Fill(ds)

    '    '    Dim table As DataTable = ds.Tables(0)
    '    'End If

    '    'sqlConnection.Close()

    '    Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode FROM tblItemMasterData")

    '    Me.RadPivotGrid1.DataSource = dt

    'End Sub

    Private Sub FrmTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
        '    .PropertyName = "fldParentCode",
        '    .GroupComparer = New GroupNameComparer()
        '})
        'Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
        '    .PropertyName = "fldChildCode",
        '    .GroupComparer = New GroupNameComparer()
        '})

        'Me.RadPivotGrid1.ColumnGroupDescriptions.Add(New PropertyGroupDescription() With {.PropertyName = "fldParentCode", .GroupComparer = New GrandTotalComparer()})

        'Me.RadPivotGrid1.AggregateDescriptions.Add(New PropertyAggregateDescription() With {.PropertyName = "fldId", .AggregateFunction = AggregateFunctions.Sum})
        'Me.RadPivotGrid1.AggregateDescriptions.Add(New PropertyAggregateDescription() With {.PropertyName = "fldUsage", .AggregateFunction = AggregateFunctions.Sum})

        'Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblBOMMaster")

        'Me.RadPivotGrid1.AggregatesPosition = PivotAxis.Columns
        'RadPivotGrid1.DataSource = dt

        '//

        'Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
        '    .PropertyName = "fldItemCode",
        '    .CustomName = "Item Code",
        '    .SortOrder = Telerik.Pivot.Core.SortOrder.Ascending,
        '    .GroupComparer = New GroupNameComparer()
        '})

        'Me.RadPivotGrid1.ColumnGroupDescriptions.Add(New DateTimeGroupDescription() With {
        '    .PropertyName = "fldDate",
        '    .[Step] = DateTimeStep.Year,
        '    .GroupComparer = New GroupNameComparer(),
        '    .AutoShowSubTotals = False
        '})

        'Me.RadPivotGrid1.ColumnGroupDescriptions.Add(New DateTimeGroupDescription() With {
        '    .PropertyName = "fldDate",
        '    .[Step] = DateTimeStep.Month,
        '    .GroupComparer = New GroupNameComparer(),
        '    .AutoShowSubTotals = False
        '})

        'Me.RadPivotGrid1.AggregateDescriptions.Add(New PropertyAggregateDescription() With {.PropertyName = "fldValue", .AggregateFunction = AggregateFunctions.Sum})

        'Me.RadPivotGrid1.FilterDescriptions.Add(New PropertyFilterDescription() With {.PropertyName = "fldValue", .CustomName = "Value"})

        'Me.RadPivotGrid1.RowGroupDescriptions.Add(New PropertyGroupDescription() With {
        '    .PropertyName = "fldDate",
        '    .CustomName = "fldDate",
        '    .SortOrder = Telerik.Pivot.Core.SortOrder.Ascending,
        '    .GroupComparer = New GroupNameComparer()
        '})


        'Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldDate, fldValue FROM tblPPDSETA WHERE fldParId = 681007 order by fldItemCode, fldDate")

        'Me.RadPivotGrid1.AggregatesPosition = PivotAxis.Columns
        'RadPivotGrid1.DataSource = dt

        '//

        test()
    End Sub

    Private Sub test()

        Dim itemCode As New DataGridViewTextBoxColumn
        itemCode.HeaderText = "Item Code"
        itemCode.DataPropertyName = "fldItemCode"
        DataGridView1.Columns.Add(itemCode)

        Dim value As New DataGridViewTextBoxColumn
        value.HeaderText = "Value"
        value.DataPropertyName = "fldValue"
        DataGridView1.Columns.Add(value)


        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldDate, fldValue FROM tblPPDSETA WHERE fldParId = 681007 order by fldItemCode, fldDate")


        DataGridView1.DataSource = dt
    End Sub

    Function IsTheSameCellValue(column As Integer, row As Integer) As Boolean
        Dim cell1 As DataGridViewCell = DataGridView1(column, row)
        Dim cell2 As DataGridViewCell = DataGridView1(column, row - 1)

        If cell1.Value Is Nothing OrElse cell2.Value Is Nothing Then
            Return False
        End If

        Return cell1.Value.ToString() = cell2.Value.ToString()
    End Function

    Private Sub RadGridView1_PrintCellPaint(sender As Object, e As PrintCellPaintEventArgs) Handles RadGridView1.PrintCellPaint

        If e.Row.Index >= 0 Then
            Dim cell As GridViewCellInfo = Me.RadGridView1.Rows(e.Row.Index).Cells(e.Column.Index)

            If cell.Style.BorderTopColor = Color.Transparent Then
                e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left + 0, e.CellRect.Top), New Point(e.CellRect.Right - 0, e.CellRect.Top))
            End If
            If cell.Style.BorderLeftColor = Color.Transparent Then
                e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left, e.CellRect.Top), New Point(e.CellRect.Left - 0, e.CellRect.Bottom))
            End If
            If cell.Style.ForeColor = Color.Transparent Then
                Dim r As New Rectangle(e.CellRect.X + 0, e.CellRect.Y + 0, e.CellRect.Width - 1, e.CellRect.Height - 1)
                e.Graphics.FillRectangle(Brushes.White, r)
            End If
        End If

    End Sub

    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DataGridView1.CellPainting

        If e.RowIndex < 1 OrElse e.ColumnIndex < 0 Then
            Return
        End If

        If IsTheSameCellValue(e.ColumnIndex, e.RowIndex) Then
            e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None
        Else
            e.AdvancedBorderStyle.Top = DataGridView1.AdvancedCellBorderStyle.Top
        End If

    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting

        If e.RowIndex = 0 Then
            Return
        End If

        If IsTheSameCellValue(e.ColumnIndex, e.RowIndex) Then
            e.Value = ""
            e.FormattingApplied = True
        End If

    End Sub
End Class


