Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class frmImportJournalEntry
    Private Sub frmImportJournalEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldStatColumn As New GridViewTextBoxColumn("Status")
        fldStatColumn.FieldName = "Status"
        fldStatColumn.Width = 60
        fldStatColumn.TextAlignment = ContentAlignment.MiddleCenter
        fldStatColumn.ReadOnly = True
        fldStatColumn.IsPinned = True
        fldStatColumn.PinPosition = PinnedColumnPosition.Left
        gvData.Columns.Add(fldStatColumn)

        Dim amountType As New GridViewTextBoxColumn("Type of Amount for Allocation")
        amountType.FieldName = "amountType"
        amountType.Width = 300
        gvData.Columns.Add(amountType)

        Dim entryType As New GridViewTextBoxColumn("Type of Entry")
        entryType.FieldName = "entryType"
        entryType.Width = 150
        gvData.Columns.Add(entryType)

        Dim activity As New GridViewTextBoxColumn("Activity")
        activity.FieldName = "activity"
        activity.Width = 110
        gvData.Columns.Add(activity)

        Dim fldJournalEntry As New GridViewTextBoxColumn("Journal Entry")
        fldJournalEntry.FieldName = "journalEntry"
        fldJournalEntry.Width = 150
        gvData.Columns.Add(fldJournalEntry)

        Dim fldDebitAccountCode As New GridViewTextBoxColumn("Debit Account Code")
        fldDebitAccountCode.FieldName = "debitAccountCode"
        fldDebitAccountCode.Width = 150
        gvData.Columns.Add(fldDebitAccountCode)

        'Dim debitAccountName As New GridViewTextBoxColumn("Debit Account Name")
        'debitAccountName.FieldName = "debitAccountName"
        'debitAccountName.Width = 200
        'gvData.Columns.Add(debitAccountName)

        Dim fldCreditAccountCode As New GridViewTextBoxColumn("Credit Account Code")
        fldCreditAccountCode.FieldName = "creditAccountCode"
        fldCreditAccountCode.Width = 150
        gvData.Columns.Add(fldCreditAccountCode)

        'Dim creditAccountName As New GridViewTextBoxColumn("Credit Account Name")
        'creditAccountName.FieldName = "creditAccountName"
        'creditAccountName.Width = 200
        'gvData.Columns.Add(creditAccountName)

        Dim amountTypeOk As New GridViewDecimalColumn("amountTypeOk")
        amountTypeOk.FieldName = "amountTypeOk"
        amountTypeOk.IsVisible = False
        gvData.Columns.Add(amountTypeOk)

        Dim entryTypeOk As New GridViewDecimalColumn("entryTypeOk")
        entryTypeOk.FieldName = "entryTypeOk"
        entryTypeOk.IsVisible = False
        gvData.Columns.Add(entryTypeOk)

        Dim activityOk As New GridViewDecimalColumn("activityOk")
        activityOk.FieldName = "activityOk"
        activityOk.IsVisible = False
        gvData.Columns.Add(activityOk)

        Dim debitAcctCodeOk As New GridViewCheckBoxColumn("debitAcctCodeOk")
        debitAcctCodeOk.FieldName = "debitAcctCodeOk"
        debitAcctCodeOk.IsVisible = False
        gvData.Columns.Add(debitAcctCodeOk)

        Dim creditAcctCodeOk As New GridViewCheckBoxColumn("creditAcctCodeOk")
        creditAcctCodeOk.FieldName = "creditAcctCodeOk"
        creditAcctCodeOk.IsVisible = False
        gvData.Columns.Add(creditAcctCodeOk)

        Dim fldWarningColumn As New GridViewTextBoxColumn("Warning")
        fldWarningColumn.FieldName = "fldWarning"
        fldWarningColumn.Width = 120
        fldWarningColumn.ReadOnly = True
        gvData.Columns.Add(fldWarningColumn)

        gvData.ReadOnly = True
        gvData.EnableSorting = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.AllowAddNewRow = False
        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = False
        gvData.EnableGrouping = False
        gvData.ShowGroupPanel = False
        gvData.AllowColumnReorder = False
        gvData.AllowRowReorder = False
        gvData.ShowRowHeaderColumn = False
        gvData.AllowAutoSizeColumns = True
        gvData.MultiSelect = True
        gvData.AllowDeleteRow = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub cbbPaste_Click(sender As Object, e As EventArgs) Handles cbbPaste.Click

        Try

            gvData.DataSource = Nothing

            Dim table As DataTable = Slipknot.getClipboard

            Dim joinResult As IEnumerable = (From T0 In table.AsEnumerable()
                                             Select New With
                                             {
                                               .amountType = T0.Item(0),
                                               .entryType = T0.Item(1),
                                               .activity = T0.Item(2),
                                               .journalEntry = T0.Item(3),
                                               .debitAccountCode = T0.Item(4),
                                               .creditAccountCode = T0.Item(5),
                                               .amountTypeOk = checkAmountType(.amountType),
                                               .entryTypeOk = checkEntryType(.entryType),
                                               .activityOk = checkActivity(.activity),
                                               .debitAcctCodeOk = checkGL(.debitAccountCode),
                                               .creditAcctCodeOk = checkGL(.creditAccountCode),
                                               .Status = checkNG(.amountTypeOk, .entryTypeOk, .activityOk, .debitAcctCodeOk, .creditAcctCodeOk)
                                             }).ToList

            gvData.DataSource = joinResult

            countError()

        Catch ex As Exception
            RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)
        End Try

    End Sub

    Function checkAmountType(ByVal amountType As String) As Integer

        checkAmountType = 0

        Dim check As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblAmount WHERE fldTypeOfAmount = '" & amountType & "' LIMIT 1")

        If check IsNot Nothing Then
            checkAmountType = Convert.ToInt32(check.Item("fldId"))
        End If

        Return checkAmountType
    End Function

    Function checkEntryType(ByVal entryType As String) As Integer

        checkEntryType = 0

        Dim check As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblEntry WHERE fldEntry = '" & entryType & "' LIMIT 1")

        If check IsNot Nothing Then
            checkEntryType = Convert.ToInt32(check.Item("fldId"))
        End If

        Return checkEntryType
    End Function

    Function checkActivity(ByVal activity As String) As Integer

        checkActivity = 0

        Dim check As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblActivity WHERE fldActivity = '" & activity & "' LIMIT 1")

        If check IsNot Nothing Then
            checkActivity = Convert.ToInt32(check.Item("fldId"))
        End If

        Return checkActivity
    End Function

    Function checkGL(ByVal code As String) As Boolean

        Dim check As DataRow = Slipknot.rowSelectManual("SELECT fldId FROM tblGLAccounts WHERE fldAccountCode = '" & code & "' LIMIT 1")

        If check IsNot Nothing Then
            Return True

            Exit Function
        End If

        Return False
    End Function

    Function getCustomerCode(ByVal customerName As String) As String

        getCustomerCode = String.Empty

        Dim getCode As DataRow = Slipknot.rowSelectManual("SELECT fldCustomerCode FROM tblCustomer WHERE fldCustomerName = '" & customerName & "' LIMIT 1")

        If getCode IsNot Nothing Then
            getCustomerCode = Convert.ToString(getCode.Item("fldCustomerCode"))
        End If

        Return getCustomerCode
    End Function

    Function getCategory(ByVal itemCode As String) As String

        getCategory = String.Empty

        Dim getCode As DataRow = Slipknot.rowSelectManual("SELECT fldCategory FROM tblItemMasterData WHERE fldItemCode = '" & itemCode & "' LIMIT 1")

        If getCode IsNot Nothing Then
            getCategory = Convert.ToString(getCode.Item("fldCategory"))
        End If

        Return getCategory
    End Function

    Function checkNG(ByVal itemCodeOk As Boolean, ByVal customerCode As String) As String

        If itemCodeOk = False Or customerCode = String.Empty Then
            Return "NG"

            Exit Function
        End If

        Return String.Empty

    End Function

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbDeleteSelected_Click(sender As Object, e As EventArgs) Handles cbbDeleteSelected.Click
        If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
            Me.gvData.SelectedRows.CopyTo(rows, 0)

            For i As Integer = 0 To rows.Length - 1
                Me.gvData.Rows.Remove(rows(i))
            Next

            countError()
        End If
    End Sub

    Private Sub cbbClearList_Click(sender As Object, e As EventArgs) Handles cbbClearList.Click
        If RadMessageBox.Show("Are you sure you want to clear the list?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            gvData.DataSource = Nothing

            countError()
        End If
    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvData.CellFormatting

        If (e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "OK") Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.LimeGreen
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        ElseIf e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "NG" Then
            e.CellElement.DrawFill = True
            e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
            e.CellElement.BackColor = Color.Red
            e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
        Else
            e.CellElement.DrawFill = False
            e.CellElement.BackColor = Color.White

            If Convert.ToInt32(e.CellElement.RowInfo.Cells("amountTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("entryTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("activityOk").Value) = 0 And Convert.ToBoolean(e.CellElement.RowInfo.Cells("debitAcctCodeOk").Value) = False And Convert.ToBoolean(e.CellElement.RowInfo.Cells("creditAcctCodeOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Type of amount, type of entry, activity, debit account code and credit account code not found in masterlist"
            ElseIf Convert.ToInt32(e.CellElement.RowInfo.Cells("amountTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("entryTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("activityOk").Value) = 0 And Convert.ToBoolean(e.CellElement.RowInfo.Cells("debitAcctCodeOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Type of amount, type of entry, activity and debit account code not found in masterlist"
            ElseIf Convert.ToInt32(e.CellElement.RowInfo.Cells("amountTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("entryTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("activityOk").Value) = 0 Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Type of amount, type of entry and activity not found in masterlist"
            ElseIf Convert.ToInt32(e.CellElement.RowInfo.Cells("amountTypeOk").Value) = 0 And Convert.ToInt32(e.CellElement.RowInfo.Cells("entryTypeOk").Value) = 0 Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Type of amount and type of entry not found in masterlist"
            ElseIf Convert.ToInt32(e.CellElement.RowInfo.Cells("amountTypeOk").Value) = 0 Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Type of amount not found in masterlist"
            ElseIf Convert.ToInt32(e.CellElement.RowInfo.Cells("entryTypeOk").Value) = 0 Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Type of entry not found in masterlist"
            ElseIf Convert.ToInt32(e.CellElement.RowInfo.Cells("activityOk").Value) = 0 Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Activity not found in masterlist"
            ElseIf Convert.ToBoolean(e.CellElement.RowInfo.Cells("debitAcctCodeOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Debit account code not found in masterlist"
            ElseIf Convert.ToBoolean(e.CellElement.RowInfo.Cells("creditAcctCodeOk").Value) = False Then
                e.CellElement.RowInfo.Cells("fldWarning").Value = "Credit account code not found in masterlist"
            Else
                If Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "OK" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = String.Empty Then
                    e.CellElement.RowInfo.Cells("fldWarning").Value = String.Empty
                End If
            End If

        End If

    End Sub

    Private lineNo As Integer
    Private lineStat As String
    Private Sub bwSave_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwSave.DoWork
        aedType = 1

        Dim amountType As Integer
        Dim entryType As Integer
        Dim activity As Integer
        Dim journalEntry As string
        Dim debitAcctCode As String
        Dim creditAcctCode As String

        For counter As Integer = 0 To gvData.Rows.Count

            errorMessage = Nothing

            If Convert.ToString(gvData.Rows(counter).Cells("Status").Value) <> "NG" Then

                amountType = Convert.ToInt32(gvData.Rows(counter).Cells("amountTypeOk").Value)
                entryType = Convert.ToInt32(gvData.Rows(counter).Cells("entryTypeOk").Value)
                activity = Convert.ToInt32(gvData.Rows(counter).Cells("activityOk").Value)
                journalEntry = Convert.ToString(gvData.Rows(counter).Cells("journalEntry").Value)
                debitAcctCode = Convert.ToString(gvData.Rows(counter).Cells("debitAccountCode").Value)
                creditAcctCode = Convert.ToString(gvData.Rows(counter).Cells("creditAccountCode").Value)

                If KillSwitch.addJournalEntry(amountType, entryType, activity, journalEntry, debitAcctCode, creditAcctCode) Then
                    lineStat = "OK"
                Else
                    lineStat = "NG"
                End If

            Else
                lineStat = "NG"
            End If

            Dim percent As Double = counter / gvData.Rows.Count * 100
            lineNo = counter
            RadProgressBarElement1.Text = "Saving..."
            bwSave.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(50)

        Next

    End Sub

    Private Sub bwSave_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwSave.ProgressChanged
        gvData.CurrentRow = gvData.Rows(lineNo)
        gvData.CurrentRow.Cells(0).Value = lineStat
        gvData.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"

        countError()
    End Sub

    Function checkNG(ByVal amountType As Integer, ByVal entryType As Integer, ByVal activity As Integer, ByVal debitAccountCode As Boolean, ByVal creditAccountCode As Boolean) As String

        If amountType = 0 Or entryType = 0 Or activity = 0 Or debitAccountCode = False Or creditAccountCode = False Then
            Return "NG"

            Exit Function
        End If

        Return String.Empty

    End Function

    Private Sub countError()

        lblError.Text = String.Empty

        Dim err As Integer = 0

        For Each row As GridViewRowInfo In gvData.Rows
            If Convert.ToString(row.Cells("STATUS").Value) = "NG" Then
                err = err + 1
            End If
        Next

        If err > 0 Then
            lblError.Text = "There are " & err & " error(s) in grid, fixing is recommended before you proceed"
        End If

    End Sub

    Private Sub cbbStartImport_Click(sender As Object, e As EventArgs) Handles cbbStartImport.Click
        If bwSave.IsBusy = False Then
            If RadMessageBox.Show("Are you sure want to upload the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                bwSave.RunWorkerAsync()
            End If
        End If
    End Sub
End Class
