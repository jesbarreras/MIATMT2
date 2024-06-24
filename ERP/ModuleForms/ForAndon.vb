Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class ForAndon
    Public Property Header As String
    Public Property GridView As RadGridView
    Public Property CurrentRowData As String
    Public Property CurrentHeader As String
    Public Property CurRow As String
    Public Property EnterPassEmployeeNo As String



    Public Sub New(rgv As RadGridView)
        Me.GridView = rgv
        SetHeaderFromCurrentColumn()
    End Sub

    Public Function getRow(ByVal currentRow As String) As String
        CurrentRowData = GridView.CurrentRow.Cells(currentRow).Value
        If IsDBNull(CurrentRowData) Then
            Return ""
        Else
            Return CurrentRowData
        End If
    End Function

    Public Function getRowBol(ByVal currentRow As String) As Boolean
        If IsDBNull(GridView.CurrentRow.Cells(currentRow).Value) Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Function GetVerified(ByVal currentRow As String) As Boolean
        If getRow(currentRow) <> "VERIFIED" Then
            Return True
        Else
            Return False
        End If
    End Function

    Public Sub SetHeaderFromCurrentColumn()
        If GridView.CurrentColumn IsNot Nothing Then
            Header = GridView.CurrentColumn.HeaderText
        Else
            Header = ""
        End If
    End Sub

End Class

Public Class CheckingNull
    Public Function CheckRow(ByVal datarow As DataRow, ByVal currentRow As String) As String
        If IsDBNull(datarow.Item(currentRow)) Then
            Return ""
        Else
            Return datarow.Item(currentRow)
        End If
    End Function

    Public Function Checkdata(ByVal rgv As RadGridView, ByVal currentRow As String) As String
        If IsDBNull(rgv.CurrentRow.Cells(currentRow).Value) Then
            Return ""
        Else
            Return rgv.CurrentRow.Cells(currentRow).Value
        End If
    End Function

    Public Function CheckRow2(ByVal datarow As DataRow, ByVal currentRow As String) As Boolean
        If IsDBNull(datarow.Item(currentRow)) Then
            Return True

        ElseIf Not IsDBNull(dataRow.Item(currentRow)) And dataRow.Item(currentRow) <> "1" Then
            Return True
        Else
            Return False
        End If
    End Function


End Class

Public Class EmployeeLoader

    Private Sub ConfigureGridColumn(ByVal mcb As RadMultiColumnComboBox, ByVal columnName As String, ByVal fieldName As String,
                                    ByVal width As Integer, ByVal isVisible As Boolean)
        Dim column As New GridViewTextBoxColumn(columnName)
        column.FieldName = fieldName
        column.Width = width
        column.IsVisible = isVisible
        mcb.MultiColumnComboBoxElement.Columns.Add(column)
    End Sub

    Public Sub LoadMultiColumnComboBox(ByVal mcb As RadMultiColumnComboBox, ByVal dataSource As Object,
                                   ByVal displayMember As String, ByVal valueMember As String, ByVal dropDownWidth As Integer,
                                   ByVal isVisible As Boolean, ByVal displayName As String, ByVal valueName As String)
        mcb.MultiColumnComboBoxElement.Columns.Clear()

        ' Configure the grid columns based on the desired display and value members
        ConfigureGridColumn(mcb, displayName, displayMember, 200, True)
        ConfigureGridColumn(mcb, valueName, valueMember, 80, isVisible)

        mcb.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcb.DataSource = dataSource

        mcb.AutoFilter = True
        mcb.ValueMember = valueMember

        Dim compositeFilter As New CompositeFilterDescriptor() ' Create a new instance for each combo box
        Dim displayFilter As New FilterDescriptor(displayMember, FilterOperator.Contains, "")
        Dim valueFilter As New FilterDescriptor(valueMember, FilterOperator.Contains, "")

        compositeFilter.FilterDescriptors.Add(displayFilter)
        compositeFilter.FilterDescriptors.Add(valueFilter)
        'compositeFilter.LogicalOperator = FilterLogicalOperator.Or
        'mcb.EditorControl.FilterDescriptors.Add(compositeFilter)

        mcb.MultiColumnComboBoxElement.DropDownWidth = dropDownWidth
        mcb.Text = ""
    End Sub


    Public Sub LoadDropDown(ByVal ddl As RadDropDownList, ByVal dataSource As DataTable, ByVal displayMember As String, ByVal valueMember As String)
        ddl.DataSource = dataSource
        ddl.DisplayMember = displayMember
        ddl.ValueMember = valueMember
        ddl.AutoCompleteDataSource = dataSource
        ddl.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddl.AutoCompleteDisplayMember = displayMember
        ddl.AutoCompleteValueMember = valueMember
        ddl.Text = ""
    End Sub
End Class

Public Module AndonGlobal
    Public header As String
    Public EmpNo As String
    Public AndonId As String
End Module

Public Enum ColumnType
    TextColumn
    CommandColumn
End Enum

Public Class TableColumn
    Public Property ColumnName As String
    Public Property FieldName As String
    Public Property formatString As String
    Public Property Width As Integer
    Public Property IsVisible As Boolean
    Public Property isPinned As Boolean
    Public Property IsReadOnly As Boolean
    Public Property HeaderTextAlignment As ContentAlignment
    Public Property TextAlignment As ContentAlignment
    Public Property ColumnType As ColumnType '


End Class


Public Class TableSchema
    Public Property Columns As List(Of TableColumn)

    Public Sub New()
        Columns = New List(Of TableColumn)()
    End Sub
End Class

Public Class GridViewManager
    Private ReadOnly grid As RadGridView
    Private ReadOnly tableSchema As TableSchema

    Public Sub New(grid As RadGridView, tableSchema As TableSchema)
        Me.grid = grid
        Me.tableSchema = tableSchema
    End Sub

    Public Sub ConfigureGridView()
        For Each column In tableSchema.Columns
            Dim radColumn As GridViewColumn = CreateColumn(column)
            grid.Columns.Add(radColumn)
        Next
    End Sub

    Private Function CreateColumn(column As TableColumn) As GridViewColumn
        Dim radColumn As GridViewColumn
        If column.ColumnType = ColumnType.TextColumn Then
            Dim textColumn As New GridViewTextBoxColumn()
            radColumn = textColumn
            textColumn.FormatString = If(Not IsDBNull(column.formatString), column.formatString, Nothing)
        ElseIf column.ColumnType = ColumnType.CommandColumn Then
            Dim commandColumn As New GridViewCommandColumn()
            radColumn = commandColumn
        Else
            ' Handle other column types if needed
            radColumn = New GridViewTextBoxColumn()
        End If

        radColumn.HeaderText = column.ColumnName
        radColumn.FieldName = column.FieldName
        radColumn.Width = column.Width
        radColumn.IsVisible = column.IsVisible
        radColumn.ReadOnly = column.IsReadOnly
        radColumn.TextAlignment = ContentAlignment.MiddleCenter
        radColumn.IsPinned = If(Not IsDBNull(column.isPinned), column.isPinned, False)

        Return radColumn
    End Function
End Class


Public Class CellFormatter

    Public Shared green As Color = Color.FromArgb(51, 255, 51)
    Public Shared red As Color = Color.FromArgb(255, 102, 102)
    Public Shared Sub FormatCell(ByVal e As CellFormattingEventArgs)

        Select Case e.CellElement.ColumnInfo.FieldName
            Case "fldLineLeaderVerify"
                FormatVerifyCell(e, "VERIFY", red)
                FormatVerifyCell(e, "VERIFIED", green)
            Case "fldQCVerify"
                FormatVerifyCell(e, "VERIFY", red)
                FormatVerifyCell(e, "VERIFIED", green)
            Case "fldAfterVerifyLL"
                FormatVerifyCell(e, "VERIFY", red)
                FormatVerifyCell(e, "VERIFIED", green)
            Case "fldAfterVerifyQC"
                FormatVerifyCell(e, "VERIFY", red)
                FormatVerifyCell(e, "VERIFIED", green)
            Case "fldStatus"
                FormatStatusCell(e, "CLOSE", red)
                FormatStatusCell(e, "OPEN", green)
            Case "fldMethod"
                FormatCheckCell(e, "X", red)
                FormatCheckCell(e, "✓", green)
                FormatBoldCell(e)
            Case "fldMaterial"
                FormatCheckCell(e, "X", red)
                FormatCheckCell(e, "✓", green)
                FormatBoldCell(e)
            Case "fldMachine"
                FormatCheckCell(e, "X", red)
                FormatCheckCell(e, "✓", green)
                FormatBoldCell(e)
            Case "fldMan"
                FormatCheckCell(e, "X", red)
                FormatCheckCell(e, "✓", green)
                FormatBoldCell(e)
            Case Else
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.White
        End Select
    End Sub

    Private Shared Sub FormatVerifyCell(ByVal e As CellFormattingEventArgs, ByVal verifyValue As String, ByVal verifyColor As Color)
        If e.CellElement.RowInfo.Cells(e.CellElement.ColumnInfo.FieldName).Value.ToString() = verifyValue Then
            Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
            element.CommandButton.ButtonFillElement.BackColor = verifyColor
            element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
        End If
    End Sub

    Private Shared Sub FormatStatusCell(ByVal e As CellFormattingEventArgs, ByVal statusValue As String, ByVal statusColor As Color)
        If e.CellElement.RowInfo.Cells(e.CellElement.ColumnInfo.FieldName).Value.ToString() = statusValue Then
            e.CellElement.DrawFill = True
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = statusColor
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
        End If
    End Sub

    Private Shared Sub FormatCheckCell(ByVal e As CellFormattingEventArgs, ByVal checkValue As String, ByVal checkColor As Color)
        If e.CellElement.RowInfo.Cells(e.CellElement.ColumnInfo.FieldName).Value.ToString() = checkValue Then
            e.CellElement.DrawFill = True
            e.CellElement.ForeColor = checkColor
        End If
    End Sub

    Private Shared Sub FormatBoldCell(ByVal e As CellFormattingEventArgs)
        e.CellElement.Font = New System.Drawing.Font("Verdana", 10.0F, FontStyle.Bold)
    End Sub
End Class

Public Class ReportGenerator
    Public Shared Sub GenerateReport(item As String, modelType As String, machineNo As String)
        Slipknot.addReportParameter("parItem", item)
        Slipknot.addReportParameter("parModelType", modelType)
        Slipknot.addReportParameter("parMachineNo", machineNo)
        Slipknot.addReportParameter("parFrom", DateTime.Now().ToString("yyyy-MM-dd"))
        Slipknot.addReportParameter("parTo", DateTime.Now().ToString("yyyy-MM-dd"))
        reportType = 18
        Dim frm As New FrmReport
        frm.Show()
    End Sub
End Class

Public Class MsgBoxInfo

    Public Function GetSplitMessage(ByVal splitMsg As String) As DialogResult
        Return RadMessageBox.Show(String.Format("Please Enter {0}. It cannot be blank!", splitMsg),
                                  "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Function

    Public Function GetErrorMsg(ByVal splitMsg As String) As DialogResult
        Return RadMessageBox.Show(splitMsg, "WARNING", MessageBoxButtons.OK, RadMessageIcon.Error)
    End Function

    Public Function GetConfirmMsg(ByVal splitMsg As String) As DialogResult
        Return RadMessageBox.Show(String.Format("Are you sure you want to {0}?", splitMsg),
                                  "CONFORMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question)
    End Function

    Public Function GetSuccessMsg(ByVal splitMsg As String) As DialogResult
        Return RadMessageBox.Show(String.Format("{0} Successfully!", splitMsg),
                                  "SUCCESS", MessageBoxButtons.YesNo, RadMessageIcon.Question)
    End Function

End Class





