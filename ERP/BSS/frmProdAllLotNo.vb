Public Class FrmProdAllLotNo

    Private tableSchema, tableSchema2 As TableSchema
    Private forData, fordata2 As GetRgvData

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        tableSchema = New TableSchema
        tableSchema2 = New TableSchema

        tableSchema.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldId", .Width = 40, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Time", .FieldName = "fldTime", .Width = 150, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "StockName", .FieldName = "fldStockNum", .Width = 150, .IsVisible = True, .IsReadOnly = True}
        })

        tableSchema2.Columns.AddRange({
            New TableColumn() With {.ColumnName = "ID", .FieldName = "fldLtId", .Width = 40, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "RM/WP", .FieldName = "fldWPRM", .Width = 150, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "COLUMN ID", .FieldName = "fldColumnId", .Width = 40, .IsVisible = False, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Column Name", .FieldName = "fldColumnName", .Width = 250, .IsVisible = True, .IsReadOnly = True},
            New TableColumn() With {.ColumnName = "Lot No", .FieldName = "fldLot", .Width = 250, .IsVisible = True, .IsReadOnly = False}
        })

        readyGrid()

    End Sub

    Private Sub readyGrid()
        Dim dataGridViewManager As New GridViewManager(gvData, tableSchema)
        dataGridViewManager.ConfigureGridView()

        Dim rmGridViewManager As New GridViewManager(gvRm, tableSchema2)
        rmGridViewManager.ConfigureGridView()
    End Sub
    Private Sub FrmProdAllLotNo_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.addParameter("parID", ProdOutputId)
        Slipknot.addParameter("parHourlyType", HourlyStatType)
        gvData.DataSource = Slipknot.dbSelect("SP_SelectProdNewLineTimeStock")

        forData = New GetRgvData(gvData)
        fordata2 = New GetRgvData(gvRm)

        gvData_Click(Me, Nothing)

        'For i As Integer = 0 To gvData.Rows.Count - 1

        '    If Not IsDBNull(gvData.Rows(i).Cells("fldId").Value) Then

        '        For j As Integer = 0 To gvRm.Rows.Count - 1

        '            Slipknot.addParameter("parColumnId", gvRm.Rows(j).Cells("fldColumnId").Value)
        '            Slipknot.addParameter("parStockId", gvData.Rows(i).Cells("fldId").Value)
        '            Slipknot.addParameter("parLot", "")
        '            Slipknot.dbAED("SP_InsertProdNewLineLot")

        '        Next
        '    End If
        'Next

        gvData.Select()
    End Sub

    Private Sub gvData_Click(sender As Object, e As EventArgs) Handles gvData.Click

        If forData.getRgvRow("fldId") = "" Then

            gvRm.ReadOnly = True
            Slipknot.addParameter("parStockId", 0)
            Slipknot.addParameter("parId", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            gvRm.DataSource = Slipknot.dbSelect("SP_SelectProdNewLineLot")

        Else
            gvRm.ReadOnly = False
            Slipknot.addParameter("parStockId", forData.getRgvRow("fldId"))
            Slipknot.addParameter("parId", ProdOutputId)
            Slipknot.addParameter("parHourlyType", HourlyStatType)
            gvRm.DataSource = Slipknot.dbSelect("SP_SelectProdNewLineLot")



        End If
    End Sub
    Private Sub gvRm_CellEndEdit(sender As Object, e As Telerik.WinControls.UI.GridViewCellEventArgs) Handles gvRm.CellEndEdit

        Slipknot.addParameter("parColumnId", fordata2.getRgvRow("fldColumnId"))
        Slipknot.addParameter("parStockId", forData.getRgvRow("fldId"))
        Slipknot.addParameter("parLot", fordata2.getRgvRow("fldLot"))
        Slipknot.dbAED("SP_UpdateProdNewLineLot")

    End Sub
    Private Sub btnDuplicate_Click(sender As Object, e As EventArgs) Handles btnDuplicate.Click
        CopyLotId = forData.getRgvRow("fldId")
        FrmProdOutPutNewLineForLotCopy.ShowDialog(Me)
        gvData.Select()
    End Sub

    Private Sub gvData_KeyDown(sender As Object, e As KeyEventArgs) Handles gvRm.KeyDown, gvData.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub
End Class
