Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export

Public Class FrmJournalEntry

    Private myData As DataTable

    Private colIndex As Integer
    Private ID As String
    Private Sub FrmJournalEntry_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadDropDown()

        readyGrid()

    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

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
        fldJournalEntry.FieldName = "fldJournalEntry"
        fldJournalEntry.Width = 150
        gvData.Columns.Add(fldJournalEntry)

        Dim fldDebitAccountCode As New GridViewTextBoxColumn("Debit Account Code")
        fldDebitAccountCode.FieldName = "fldDebitAccountCode"
        fldDebitAccountCode.Width = 150
        gvData.Columns.Add(fldDebitAccountCode)

        Dim debitAccountName As New GridViewTextBoxColumn("Debit Account Name")
        debitAccountName.FieldName = "debitAccountName"
        debitAccountName.Width = 200
        gvData.Columns.Add(debitAccountName)

        Dim fldCreditAccountCode As New GridViewTextBoxColumn("Credit Account Code")
        fldCreditAccountCode.FieldName = "fldCreditAccountCode"
        fldCreditAccountCode.Width = 150
        gvData.Columns.Add(fldCreditAccountCode)

        Dim creditAccountName As New GridViewTextBoxColumn("Credit Account Name")
        creditAccountName.FieldName = "creditAccountName"
        creditAccountName.Width = 200
        gvData.Columns.Add(creditAccountName)

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy hh:mm tt"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy hh:mm tt}"
        gvData.Columns("fldDateAdded").ExcelExportType = DisplayFormatType.LongDateTime
        gvData.Columns("fldDateAdded").ExcelExportFormatString = "{0:MMM dd, yyyy hh:mm tt}"

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.Width = 100
        gvData.Columns.Add(fldAddedBy)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25
    End Sub

    Private Sub loadDropDown()

        'LOAD AMOUNT TYPE

        Dim dtAmountType As DataTable = Slipknot.dbSelectManual("SELECT fldId, fldTypeOfAmount FROM tblAmount")

        Dim fldIdAmount As New GridViewDecimalColumn("ID")
        fldIdAmount.FieldName = "fldId"
        fldIdAmount.IsVisible = False
        mcbTypeOfAmount.MultiColumnComboBoxElement.Columns.Add(fldIdAmount)

        Dim fldTypeOfAmount As New GridViewTextBoxColumn("Type of Amount")
        fldTypeOfAmount.FieldName = "fldTypeOfAmount"
        fldTypeOfAmount.Width = 150
        mcbTypeOfAmount.MultiColumnComboBoxElement.Columns.Add(fldTypeOfAmount)

        mcbTypeOfAmount.DataSource = dtAmountType
        mcbTypeOfAmount.ValueMember = "fldId"
        mcbTypeOfAmount.DisplayMember = "fldTypeOfAmount"
        mcbTypeOfAmount.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbTypeOfAmount.AutoFilter = True
        mcbTypeOfAmount.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterAmountType As New FilterDescriptor()
        filterAmountType.PropertyName = "fldTypeOfAmount"
        filterAmountType.Operator = FilterOperator.Contains
        mcbTypeOfAmount.EditorControl.MasterTemplate.FilterDescriptors.Add(filterAmountType)

        'LOAD ENTRY TYPE

        Dim dtEntryType As DataTable = Slipknot.dbSelectManual("SELECT fldId, fldEntry FROM tblEntry")

        Dim fldIdEntry As New GridViewDecimalColumn("ID")
        fldIdEntry.FieldName = "fldId"
        fldIdEntry.IsVisible = False
        mcbTypeOfEntry.MultiColumnComboBoxElement.Columns.Add(fldIdEntry)

        Dim fldEntry As New GridViewTextBoxColumn("Type of Entry")
        fldEntry.FieldName = "fldEntry"
        fldEntry.Width = 150
        mcbTypeOfEntry.MultiColumnComboBoxElement.Columns.Add(fldEntry)

        mcbTypeOfEntry.DataSource = dtEntryType
        mcbTypeOfEntry.ValueMember = "fldId"
        mcbTypeOfEntry.DisplayMember = "fldEntry"
        mcbTypeOfEntry.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbTypeOfEntry.AutoFilter = True
        mcbTypeOfEntry.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterEntryType As New FilterDescriptor()
        filterEntryType.PropertyName = "fldEntry"
        filterEntryType.Operator = FilterOperator.Contains
        mcbTypeOfEntry.EditorControl.MasterTemplate.FilterDescriptors.Add(filterEntryType)

        'LOAD ACTIVITY

        Dim dtActivity As DataTable = Slipknot.dbSelectManual("SELECT fldId, fldActivity FROM tblActivity")

        Dim fldIdActivity As New GridViewDecimalColumn("ID")
        fldIdActivity.FieldName = "fldId"
        fldIdActivity.IsVisible = False
        mcbActivity.MultiColumnComboBoxElement.Columns.Add(fldIdActivity)

        Dim fldActivity As New GridViewTextBoxColumn("Activity")
        fldActivity.FieldName = "fldActivity"
        fldActivity.Width = 150
        mcbActivity.MultiColumnComboBoxElement.Columns.Add(fldActivity)

        mcbActivity.DataSource = dtActivity
        mcbActivity.ValueMember = "fldId"
        mcbActivity.DisplayMember = "fldActivity"
        mcbActivity.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbActivity.AutoFilter = True
        mcbActivity.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterActivity As New FilterDescriptor()
        filterActivity.PropertyName = "fldActivity"
        filterActivity.Operator = FilterOperator.Contains
        mcbActivity.EditorControl.MasterTemplate.FilterDescriptors.Add(filterActivity)

        'LOAD DEBIT GL ACCOUNTS

        Dim dtGLdebit As DataTable = Slipknot.dbSelectManual("SELECT fldAccountCode, fldAccountTitle FROM tblGLAccounts")

        Dim fldDebitAccountCode As New GridViewTextBoxColumn("Account Code")
        fldDebitAccountCode.FieldName = "fldAccountCode"
        fldDebitAccountCode.Width = 150
        mcbDebitAccount.MultiColumnComboBoxElement.Columns.Add(fldDebitAccountCode)

        Dim fldDebitAccountTitle As New GridViewTextBoxColumn("Account Title")
        fldDebitAccountTitle.FieldName = "fldAccountTitle"
        fldDebitAccountTitle.Width = 150
        mcbDebitAccount.MultiColumnComboBoxElement.Columns.Add(fldDebitAccountTitle)

        mcbDebitAccount.DataSource = dtGLdebit
        mcbDebitAccount.ValueMember = "fldAccountCode"
        mcbDebitAccount.DisplayMember = "fldAccountTitle"
        mcbDebitAccount.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbDebitAccount.AutoFilter = True
        mcbDebitAccount.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim debitCode As New FilterDescriptor("fldAccountCode", FilterOperator.Contains, "")
        Dim debitTitle As New FilterDescriptor("fldAccountTitle", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(debitCode)
        compositeFilter.FilterDescriptors.Add(debitTitle)
        compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        Me.mcbDebitAccount.EditorControl.FilterDescriptors.Add(compositeFilter)

        'LOAD CREDIT GL ACCOUNTS

        Dim dtGLcredit As DataTable = Slipknot.dbSelectManual("SELECT fldAccountCode, fldAccountTitle FROM tblGLAccounts")

        Dim fldCreditAccountCode As New GridViewTextBoxColumn("Account Code")
        fldCreditAccountCode.FieldName = "fldAccountCode"
        fldCreditAccountCode.Width = 150
        mcbCreditAccount.MultiColumnComboBoxElement.Columns.Add(fldCreditAccountCode)

        Dim fldCreditAccountTitle As New GridViewTextBoxColumn("Account Title")
        fldCreditAccountTitle.FieldName = "fldAccountTitle"
        fldCreditAccountTitle.Width = 150
        mcbCreditAccount.MultiColumnComboBoxElement.Columns.Add(fldCreditAccountTitle)

        mcbCreditAccount.DataSource = dtGLcredit
        mcbCreditAccount.ValueMember = "fldAccountCode"
        mcbCreditAccount.DisplayMember = "fldAccountTitle"
        mcbCreditAccount.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbCreditAccount.AutoFilter = True
        mcbCreditAccount.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim compositeFilter2 As New CompositeFilterDescriptor()
        Dim debitCode2 As New FilterDescriptor("fldAccountCode", FilterOperator.Contains, "")
        Dim debitTitle2 As New FilterDescriptor("fldAccountTitle", FilterOperator.Contains, "")
        compositeFilter2.FilterDescriptors.Add(debitCode2)
        compositeFilter2.FilterDescriptors.Add(debitTitle2)
        compositeFilter2.LogicalOperator = FilterLogicalOperator.[Or]
        Me.mcbCreditAccount.EditorControl.FilterDescriptors.Add(compositeFilter2)
    End Sub

    Private Sub miEnableFiltering_Click(sender As Object, e As EventArgs) Handles miEnableFiltering.Click
        If miEnableFiltering.IsChecked Then
            gvData.ShowFilteringRow = True
        Else
            gvData.ShowFilteringRow = False
        End If
    End Sub

    Private Sub miEnableGrouping_Click(sender As Object, e As EventArgs) Handles miEnableGrouping.Click
        If miEnableGrouping.IsChecked Then
            gvData.ShowGroupPanel = True
        Else
            gvData.ShowGroupPanel = False
        End If
    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldId,
                                          T0.fldJournalEntry,
                                          T0.fldDebitAccountCode,
                                          T0.fldCreditAccountCode,
                                          T0.fldDateAdded,
                                          T0.fldAddedBy,
                                          (SELECT fldTypeOfAmount FROM tblAmount WHERE fldId = T0.fldAmountType) AS amountType,
                                          (SELECT fldEntry FROM tblEntry WHERE fldId = T0.fldEntryType) AS entryType,                                          
                                          (SELECT fldAccountTitle FROM tblGLAccounts WHERE fldAccountCode = T0.fldDebitAccountCode) AS debitAccountName,                                          
                                          (SELECT fldAccountTitle FROM tblGLAccounts WHERE fldAccountCode = T0.fldCreditAccountCode) AS creditAccountName
                                          FROM tblJE T0")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Slipknot.locateLastRow(gvData, ID, colIndex)
    End Sub

    Private Sub FrmJournalEntry_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        Slipknot.getCurrentRow(colIndex, ID, gvData)

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If BulletForMyValentine.isRW("fldMDJournalEntry") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbTypeOfAmount.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid type of amount", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbTypeOfAmount.Select()
            Exit Sub
        End If

        If mcbTypeOfEntry.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid type of entry", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbTypeOfEntry.Select()
            Exit Sub
        End If

        If mcbActivity.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid activity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbActivity.Select()
            Exit Sub
        End If

        If txtJournalEntry.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid journal entry", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtJournalEntry.Focus()
            Exit Sub
        End If

        If mcbDebitAccount.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid debit account", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbDebitAccount.Select()
            Exit Sub
        End If

        If mcbCreditAccount.SelectedIndex = -1 Then
            RadMessageBox.Show("Invalid credit account", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbCreditAccount.Select()
            Exit Sub
        End If

        If KillSwitch.addJournalEntry(Convert.ToInt32(mcbTypeOfAmount.SelectedValue), Convert.ToInt32(mcbTypeOfEntry.SelectedValue), Convert.ToInt32(mcbActivity.SelectedValue), txtJournalEntry.Text, Convert.ToString(mcbDebitAccount.SelectedValue), Convert.ToString(mcbCreditAccount.SelectedValue)) Then

            Slipknot.getCurrentRow(colIndex, ID, gvData)

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub cbbImport_Click(sender As Object, e As EventArgs) Handles cbbImport.Click
        If Slipknot.IsFormOpen(FrmImportLinePerWarehouse) Then
            FrmImportLinePerWarehouse.Focus()
        Else
            If BulletForMyValentine.isRW("fldMDJournalEntry") = False Then
                Slapshock.NoAccessToFunctionMessage()

                Exit Sub
            End If

            frmImportJournalEntry.Show(Me)
        End If
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click
        If BulletForMyValentine.isRW("fldMDJournalEntry") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                If bwDelete.IsBusy = False Then
                    bwDelete.RunWorkerAsync()
                End If
            End If
        End If
    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDelete.DoWork
        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        Dim id As String = Nothing
        Dim percent As Double

        For i As Integer = 0 To rows.Length - 1

            id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwDelete.ReportProgress(Convert.ToInt32(percent))
        Next

        Slipknot.addParameter("IDArray", id)
        Slipknot.dbAED("SP_DeleteJournalEntry")
    End Sub

    Private Sub bwDelete_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwDelete.ProgressChanged
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        RadProgressBarElement1.Text = "Done"
        RadProgressBarElement1.Value1 = 100

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbExport_Click(sender As Object, e As EventArgs) Handles cbbExport.Click
        If gvData.ChildRows.Count > 0 Then

            Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.gvData)
            spreadStreamExport.HiddenColumnOption = HiddenOption.DoNotExport
            spreadStreamExport.HiddenRowOption = HiddenOption.DoNotExport
            spreadStreamExport.ExportVisualSettings = My.Settings.setExportVisualSettings

            SaveFileDialog1.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*"
            SaveFileDialog1.FilterIndex = 1
            SaveFileDialog1.RestoreDirectory = True

            If SaveFileDialog1.ShowDialog = DialogResult.OK Then
                AddHandler spreadStreamExport.AsyncExportProgressChanged, AddressOf SpreadStreamExport_AsyncExportProgressChanged
                AddHandler spreadStreamExport.AsyncExportCompleted, AddressOf SpreadStreamExport_AsyncExportCompleted
                spreadStreamExport.RunExportAsync(SaveFileDialog1.FileName, New SpreadStreamExportRenderer())
            End If

        End If
    End Sub

    Private Sub SpreadStreamExport_AsyncExportCompleted(ByVal sender As Object, ByVal e As AsyncCompletedEventArgs)
        RadMessageBox.Show("Export Completed", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Sub

    Private Sub SpreadStreamExport_AsyncExportProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

End Class
