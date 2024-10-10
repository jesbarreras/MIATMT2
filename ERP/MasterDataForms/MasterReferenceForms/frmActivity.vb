Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export

Public Class FrmActivity

    Private myData As DataTable
    Private oldValue As String

    Private colIndex As Integer
    Private ID As String

    Private Sub FrmActivity_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvData.Columns.Add(fldId)

        Dim fldActivity As New GridViewTextBoxColumn("Activity")
        fldActivity.FieldName = "fldActivity"
        fldActivity.Width = 120
        gvData.Columns.Add(fldActivity)

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy HH:mm tt"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy HH:mm tt}"
        gvData.Columns("fldDateAdded").ExcelExportType = DisplayFormatType.LongDateTime
        gvData.Columns("fldDateAdded").ExcelExportFormatString = "{0:MMM dd, yyyy hh:mm tt}"

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.ReadOnly = True
        fldAddedBy.Width = 100
        gvData.Columns.Add(fldAddedBy)

        gvData.ReadOnly = True
        gvData.MultiSelect = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = True
        gvData.ShowGroupPanel = False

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

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        Dim check As String = Slipknot.checkPermission(currentUser.Item("fldUsername"), "fldMRActivities")

        If check = "RW" Then

            If txtActivity.Text.TrimStart.TrimEnd = String.Empty Then
                RadMessageBox.Show("Invalid Activity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                txtActivity.Focus()

                Exit Sub
            End If

            If KillSwitch.addActivity(txtActivity.Text) Then
                Slipknot.getCurrentRow(colIndex, ID, gvData)

                txtActivity.Clear()
                If bwLoadData.IsBusy = False Then
                    bwLoadData.RunWorkerAsync()
                End If
            End If

        Else
            Slapshock.NoAccessToFunctionMessage()
        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT * FROM tblActivity")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Slipknot.locateLastRow(gvData, ID, colIndex)
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        Dim check As String = Slipknot.checkPermission(currentUser.Item("fldUsername"), "fldMRActivities")

        If check = "RW" Then
            If gvData.SelectedRows.Count > 0 Then

                If RadMessageBox.Show("Are you sure you want to delete this activity?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                    frmConfirmCode.ShowDialog()

                    If confirmCode Then
                        confirmCode = False
                        If bwDelete.IsBusy = False Then
                            bwDelete.RunWorkerAsync()
                        End If
                    End If

                End If

            End If
        Else
            Slapshock.NoAccessToFunctionMessage()
        End If

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        Slipknot.getCurrentRow(colIndex, ID, gvData)

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub getCurrentRow()

        If gvData.SelectedRows.Count > 0 Then
            colIndex = gvData.CurrentColumn.Index
            ID = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
        End If

    End Sub

    Private Sub gvData_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvData.CellEndEdit

        If gvData.SelectedRows.Count > 0 Then

            Dim id As Integer = Convert.ToInt32(gvData.CurrentRow.Cells("fldId").Value)
            Dim activity As String = Convert.ToString(gvData.CurrentRow.Cells("fldActivity").Value)

            If Convert.ToString(gvData.CurrentRow.Cells("fldActivity").Value).TrimStart.TrimEnd = String.Empty Then
                RadMessageBox.Show("Invalid Activity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                gvData.CurrentRow.Cells("fldActivity").Value = oldValue
            Else
                KillSwitch.updateActivity(id, activity)
            End If

        End If

    End Sub

    Private Sub gvData_CellBeginEdit(sender As Object, e As GridViewCellCancelEventArgs) Handles gvData.CellBeginEdit
        oldValue = Convert.ToString(gvData.CurrentCell.Value)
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
                spreadStreamExport.SheetName = "As of " & Now.ToString("MMM dd, yyyy HH-mm-ss")
                spreadStreamExport.RunExportAsync(SaveFileDialog1.FileName, New SpreadStreamExportRenderer())
            End If

        End If
    End Sub

    Private Sub SpreadStreamExport_AsyncExportCompleted(ByVal sender As Object, ByVal e As AsyncCompletedEventArgs)
        RadMessageBox.Show("Export Completed", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Sub

    Private Sub SpreadStreamExport_AsyncExportProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub FrmActivity_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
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

        Slipknot.addParameter("parIdArray", id)
        Slipknot.dbAED("SP_DeleteActivity")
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
End Class
