Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator

Public Class FrmTemplates

    Private myData As DataTable
    Private Sub FrmTemplates_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldName As New GridViewTextBoxColumn("Name")
        fldName.FieldName = "fldName"
        fldName.Width = 250
        gvData.Columns.Add(fldName)

        Dim fldLabelType As New GridViewTextBoxColumn("Label Type")
        fldLabelType.FieldName = "fldLabelType"
        fldLabelType.Width = 120
        gvData.Columns.Add(fldLabelType)

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy HH:mm"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy HH:mm}"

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

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        Select Case txtLabelType.Text
            Case "Resin Info"
                If Slipknot.IsFormOpen(FrmResinInfoLabelTemplate) Then
                    FrmResinInfoLabelTemplate.Focus()
                Else
                    FrmResinInfoLabelTemplate.Show(Me)
                End If
            Case "Resin Material Withdrawal Kanban"
                If Slipknot.IsFormOpen(frmResinWithdrawalTemplate) Then
                    frmResinWithdrawalTemplate.Focus()
                Else
                    frmResinWithdrawalTemplate.Show(Me)
                End If
            Case "IM Machine Label"
                If Slipknot.IsFormOpen(frmIMMachineLabelTemplate) Then
                    frmIMMachineLabelTemplate.Focus()
                Else
                    frmIMMachineLabelTemplate.Show(Me)
                End If
            Case "IM Vertical Processing Kanban"
                If Slipknot.IsFormOpen(frmIMVerticalProcessingKanbanTemplate) Then
                    frmIMVerticalProcessingKanbanTemplate.Focus()
                Else
                    frmIMVerticalProcessingKanbanTemplate.Show(Me)
                End If
            Case "IM Horizontal Processing Kanban"
                If Slipknot.IsFormOpen(frmIMHorizontalProcessingKanbanTemplate) Then
                    frmIMHorizontalProcessingKanbanTemplate.Focus()
                Else
                    frmIMHorizontalProcessingKanbanTemplate.Show(Me)
                End If
            Case "BSS Assy Processing Kanban"
                If Slipknot.IsFormOpen(frmBSSAssyProcessingKanbanTemplate) Then
                    frmBSSAssyProcessingKanbanTemplate.Focus()
                Else
                    frmBSSAssyProcessingKanbanTemplate.Show(Me)
                End If
        End Select

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT * FROM tblLabelTemplates WHERE fldLabelType = '" & txtLabelType.Text & "'")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmTemplates_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                If bwDelete.IsBusy = False Then
                    bwDelete.RunWorkerAsync()
                End If

            End If
        End If

        'Dim check As String = Slipknot.checkPermission(currentUser.Item("fldUsername"), "fldMRModelList")

        'If check = "RW" Then
        '    If gvData.SelectedRows.Count > 0 Then
        '        If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

        '            frmConfirmCode.ShowDialog()

        '            If confirmCode Then
        '                confirmCode = False

        '                If bwOperation.IsBusy = False Then
        '                    bwOperation.RunWorkerAsync()
        '                End If
        '            End If

        '        End If
        '    End If
        'Else
        '    Slapshock.NoAccessToFunctionMessage()
        'End If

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
        Slipknot.dbAED("SP_DeleteTemplates")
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

    Private Sub cbbEdit_Click(sender As Object, e As EventArgs) Handles cbbEdit.Click

        If gvData.SelectedRows.Count > 0 Then

            Dim id As String = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

            Select Case txtLabelType.Text
                Case "Resin Info"
                    If Slipknot.IsFormOpen(FrmResinInfoLabelTemplate) Then
                        FrmResinInfoLabelTemplate.Focus()
                    Else
                        FrmResinInfoLabelTemplate.txtId.Text = id
                        FrmResinInfoLabelTemplate.Show(Me)
                    End If
                Case "Resin Material Withdrawal Kanban"
                    If Slipknot.IsFormOpen(frmResinWithdrawalTemplate) Then
                        frmResinWithdrawalTemplate.Focus()
                    Else
                        frmResinWithdrawalTemplate.txtId.Text = id
                        frmResinWithdrawalTemplate.Show(Me)
                    End If
                Case "IM Machine Label"
                    If Slipknot.IsFormOpen(frmIMMachineLabelTemplate) Then
                        frmIMMachineLabelTemplate.Focus()
                    Else
                        frmIMMachineLabelTemplate.txtId.Text = id
                        frmIMMachineLabelTemplate.Show(Me)
                    End If
                Case "IM Vertical Processing Kanban"
                    If Slipknot.IsFormOpen(frmIMVerticalProcessingKanbanTemplate) Then
                        frmIMVerticalProcessingKanbanTemplate.Focus()
                    Else
                        frmIMVerticalProcessingKanbanTemplate.txtId.Text = id
                        frmIMVerticalProcessingKanbanTemplate.Show(Me)
                    End If
                Case "IM Horizontal Processing Kanban"
                    If Slipknot.IsFormOpen(frmIMHorizontalProcessingKanbanTemplate) Then
                        frmIMHorizontalProcessingKanbanTemplate.Focus()
                    Else
                        frmIMHorizontalProcessingKanbanTemplate.txtId.Text = id
                        frmIMHorizontalProcessingKanbanTemplate.Show(Me)
                    End If
                Case "BSS Assy Processing Kanban"
                    If Slipknot.IsFormOpen(frmBSSAssyProcessingKanbanTemplate) Then
                        frmBSSAssyProcessingKanbanTemplate.Focus()
                    Else
                        frmBSSAssyProcessingKanbanTemplate.txtId.Text = id
                        frmBSSAssyProcessingKanbanTemplate.Show(Me)
                    End If

            End Select

        End If

    End Sub
End Class
