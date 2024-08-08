Imports Telerik.WinControls
Imports Telerik.WinControls.UI



Partial Class FrmTest
    Private Sub FrmTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        readyGrid()

        gvData.Rows.Add(1, "Mike", "Toshiba portage", "Sony")
        gvData.Rows.Add(2, "Mike", "Asus", "Sony")
        gvData.Rows.Add(3, "Nancy", "Toshiba portage", "Asus")
        gvData.Rows.Add(4, "Nancy", "Sony", "Asus", "Toshiba portage")
        gvData.Rows.Add(5, "Rosa", "Asus", "Sony")
        gvData.Rows.Add(6, "Rosa", "Hp", "Sony")
        gvData.Rows.Add(7, "Robert", "Lenovo", "Sony")
        gvData.Rows.Add(8, "Robin", "Sony", "")
        gvData.Rows.Add(9, "Jason", "IBM", "")
        gvData.Rows.Add(10, "Jason", "Asus", "Lenovo")

    End Sub

    Private Sub readyGrid()

        Dim id As New GridViewDecimalColumn("Id")
        id.FieldName = "id"
        id.Width = 100
        gvData.Columns.Add(id)

        Dim name As New GridViewTextBoxColumn("Name")
        name.FieldName = "name"
        name.Width = 100
        gvData.Columns.Add(name)

        Dim firstOwnedItem As New GridViewTextBoxColumn("FirstOwnedItem")
        firstOwnedItem.FieldName = "firstOwnedItem"
        firstOwnedItem.Width = 150
        gvData.Columns.Add(firstOwnedItem)

        Dim secondOwnedItem As New GridViewTextBoxColumn("SecondOwnedItem")
        secondOwnedItem.FieldName = "secondOwnedItem"
        secondOwnedItem.Width = 150
        gvData.Columns.Add(secondOwnedItem)

        gvData.ReadOnly = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False

    End Sub

    'Private Sub MergeHorizontally(radGridView As RadGridView, startColumnIndex As Integer, endColumnIndex As Integer)
    '    For Each item As GridViewRowInfo In radGridView.Rows
    '        For i As Integer = startColumnIndex To endColumnIndex - 1
    '            Dim firstCell As GridViewCellInfo = item.Cells(i)
    '            Dim secondCell As GridViewCellInfo = item.Cells(i + 1)

    '            Dim firstCellText As String = (If(firstCell IsNot Nothing AndAlso firstCell.Value IsNot Nothing, firstCell.Value.ToString(), String.Em
    '        Dim secondCellText As String = (If(secondCell IsNot Nothing AndAlso secondCell.Value IsNot Nothing, secondCell.Value.ToString(), Strin

    '        setCellBorders(firstCell, Color.FromArgb(209, 225, 245))
    '            setCellBorders(secondCell, Color.FromArgb(209, 225, 245))

    '            If firstCellText = secondCellText Then
    '                firstCell.Style.BorderRightColor = Color.Transparent
    '                secondCell.Style.BorderLeftColor = Color.Transparent
    '                secondCell.Style.ForeColor = Color.Transparent
    '            Else
    '                secondCell.Style.ForeColor = Color.Black
    '            End If
    '        Next
    '    Next
    'End Sub

    'Private Sub MergeVertically(radGridView As RadGridView, columnIndexes As Integer())
    '    Dim Prev As GridViewRowInfo = Nothing
    '    For Each item As GridViewRowInfo In radGridView.Rows
    '        If Prev IsNot Nothing Then
    '            Dim firstCellText As String = String.Empty
    '            Dim secondCellText As String = String.Empty

    '            For Each i As Integer In columnIndexes
    '                Dim firstCell As GridViewCellInfo = Prev.Cells(i)
    '                Dim secondCell As GridViewCellInfo = item.Cells(i)

    '                firstCellText = (If(firstCell IsNot Nothing AndAlso firstCell.Value IsNot Nothing, firstCell.Value.ToString(), String.Empty))
    '                secondCellText = (If(secondCell IsNot Nothing AndAlso secondCell.Value IsNot Nothing, secondCell.Value.ToString(), String.Empty))

    '                setCellBorders(firstCell, Color.FromArgb(209, 225, 245))
    '                setCellBorders(secondCell, Color.FromArgb(209, 225, 245))



    '                If firstCellText = secondCellText Then
    '                    firstCell.Style.BorderBottomColor = Color.Transparent
    '                    secondCell.Style.BorderTopColor = Color.Transparent
    '                    secondCell.Style.ForeColor = Color.Transparent
    '                Else
    '                    secondCell.Style.ForeColor = Color.Black
    '                    Prev = item
    '                    Exit For
    '                End If
    '            Next
    '        Else
    '            Prev = item
    '        End If
    '    Next
    'End Sub

    Private Sub radGridView1_PrintCellPaint(sender As Object, e As PrintCellPaintEventArgs)
        If e.Row.Index >= 0 Then
            Dim cell As GridViewCellInfo = Me.gvData.Rows(e.Row.Index).Cells(e.Column.Index)

            If cell.Style.BorderTopColor = Color.Transparent Then
                e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left + 1, e.CellRect.Top), New Point(e.CellRect.Right - 1, e.CellRect.Top))
            End If
            If cell.Style.BorderLeftColor = Color.Transparent Then
                e.Graphics.DrawLine(Pens.White, New Point(e.CellRect.Left, e.CellRect.Top), New Point(e.CellRect.Left - 1, e.CellRect.Bottom))
            End If
            If cell.Style.ForeColor = Color.Transparent Then
                Dim r As New Rectangle(e.CellRect.X + 1, e.CellRect.Y + 1, e.CellRect.Width - 2, e.CellRect.Height - 2)
                e.Graphics.FillRectangle(Brushes.White, r)
            End If
        End If
    End Sub


End Class


