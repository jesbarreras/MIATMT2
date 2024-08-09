Imports Telerik.WinControls
Imports Telerik.WinControls.UI



Partial Class FrmTest
    Private Sub FrmTest_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        readyGrid()

        gvData.Rows.Add(1, "Mike", "Toshiba portage", "Sony")
        gvData.Rows.Add(2, "Mike", "Asus", "Sony")
        gvData.Rows.Add(3, "Nancy", "Asus", "Asus")
        gvData.Rows.Add(4, "Nancy", "Sony", "Asus", "Toshiba portage")
        gvData.Rows.Add(5, "Rosa", "Rosa", "Sony")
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

        gvData.MergeCellsMode = MergeCellsMode.Horizontal
        gvData.MergeCellsEditMode = MergeCellsEditMode.VisibleCells
        'gvData.ReadOnly = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False

    End Sub

    Private Sub gvData_CellMerging(sender As Object, e As GridViewCellMergingEventArgs) Handles gvData.CellMerging
        'If e.Cell1.ColumnInfo.FieldName = "secondOwnedItem" Then
        '    e.Handled = True
        '    'Get next cell And compare them by family name
        '    Dim familyNameValue1 = e.Cell1.RowInfo.Cells("name").Value
        '    Dim familyNameValue2 = e.Cell2.RowInfo.Cells("name").Value

        '    e.Result = Object.Equals(familyNameValue1, familyNameValue2)
        'End If
    End Sub
End Class


