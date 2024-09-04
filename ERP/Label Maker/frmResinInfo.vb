Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator

Public Class FrmResinInfo

    Private myData As DataTable
    Private Sub FrmResinInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        dtpReceivedDate.Format = DateTimePickerFormat.Custom
        dtpReceivedDate.CustomFormat = "MMM dd, yyyy"
        dtpReceivedDate.Value = Today

        loadDropDown()

        loadTemplates()

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldDesc As New GridViewTextBoxColumn("Description")
        fldDesc.FieldName = "fldDesc"
        fldDesc.Width = 200
        gvData.Columns.Add(fldDesc)

        Dim fldPartNo As New GridViewTextBoxColumn("Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 100
        gvData.Columns.Add(fldPartNo)

        Dim fldGrade As New GridViewTextBoxColumn("Grade")
        fldGrade.FieldName = "fldGrade"
        fldGrade.Width = 100
        gvData.Columns.Add(fldGrade)

        Dim fldMade As New GridViewTextBoxColumn("Made By")
        fldMade.FieldName = "fldMade"
        fldMade.Width = 140
        gvData.Columns.Add(fldMade)

        Dim fldReceivedDate As New GridViewDateTimeColumn("Received Date")
        fldReceivedDate.FieldName = "fldReceivedDate"
        fldReceivedDate.Width = 150
        fldReceivedDate.Format = DateTimePickerFormat.Custom
        fldReceivedDate.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldReceivedDate)
        gvData.Columns("fldReceivedDate").FormatString = "{0:MMM dd, yyyy}"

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

    Private Sub loadTemplates()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldName FROM tblLabelTemplates WHERE fldLabelType = 'Resin Info'")

        cbbddTemplate.DataSource = dt
        cbbddTemplate.DisplayMember = "fldName"
        cbbddTemplate.ValueMember = "fldName"

    End Sub

    Private Sub loadDropDown()

        'LOAD PART NO. HISTORY

        Dim dtProduct As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblItemCodeAdditionalInfo")

        Dim fldCompanyPartNo As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo.FieldName = "fldItemCode"
        fldCompanyPartNo.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo)

        Dim fldDesc As New GridViewTextBoxColumn("Description")
        fldDesc.FieldName = "fldDesc"
        fldDesc.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldDesc)

        Dim fldGrade As New GridViewTextBoxColumn("Grade")
        fldGrade.FieldName = "fldGrade"
        fldGrade.Width = 120
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldGrade)

        Dim fldMade As New GridViewTextBoxColumn("Made")
        fldMade.FieldName = "fldMade"
        fldMade.Width = 120
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldMade)

        mcbItemCode.DataSource = dtProduct
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT * FROM tblLabels WHERE fldType = 'Resin Info'")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmResinInfo_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If BulletForMyValentine.isRW("fldLabelResinInfo") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select Part No. properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If txtDesc.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Description", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtDesc.Focus()
            Exit Sub
        End If

        If txtGrade.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Grade", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtGrade.Focus()
            Exit Sub
        End If

        If txtMadeBy.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Made By", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtMadeBy.Focus()
            Exit Sub
        End If

        For i As Integer = 0 To seCount.Value - 1
            KillSwitch.addResinInfoLabel(txtDesc.Text, mcbItemCode.SelectedValue, txtGrade.Text, txtMadeBy.Text, dtpReceivedDate.Value)
        Next

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

        seCount.Value = 1
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldLabelResinInfo") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                If bwOperation.IsBusy = False Then
                    bwOperation.RunWorkerAsync()
                End If
            End If
        End If

    End Sub

    Private Sub bwOperation_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwOperation.DoWork
        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        Dim id As String = Nothing
        Dim percent As Double

        For i As Integer = 0 To rows.Length - 1

            id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwOperation.ReportProgress(Convert.ToInt32(percent))
        Next

        Slipknot.addParameter("parIdArray", id)
        Slipknot.dbAED("SP_DeleteLabels")
    End Sub

    Private Sub bwOperation_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwOperation.ProgressChanged
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwOperation_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwOperation.RunWorkerCompleted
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

    Private Sub cbbView_Click(sender As Object, e As EventArgs) Handles cbbView.Click

        reportType = 100

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        publicText = Nothing

        For i As Integer = 0 To rows.Length - 1
            publicText = publicText & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        Next

        Dim frm As New FrmReport
        frm.Show()

        'reportType = 100

        'Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        'gvData.SelectedRows.CopyTo(rows, 0)

        'Dim id As String = Nothing

        'For i As Integer = 0 To rows.Length - 1
        '    id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        'Next

        'Slipknot.addReportParameter("parIdArray", id)

        'Dim frm As New FrmReport
        'frm.Show()

    End Sub

    Private Sub cbbTemplates_Click(sender As Object, e As EventArgs) Handles cbbTemplates.Click

        If BulletForMyValentine.isRW("fldLabelResinInfo") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmTemplates) Then
            FrmTemplates.Focus()
        Else
            FrmTemplates.txtLabelType.Text = "Resin Info"
            FrmTemplates.Show(Me)
        End If

    End Sub

    Private Sub mcbItemCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbItemCode.SelectedIndexChanged

        If mcbItemCode.SelectedIndex <> -1 Then

            txtDesc.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldDesc").Value)
            txtGrade.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldGrade").Value)
            txtMadeBy.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldMade").Value)

        Else
            txtDesc.Clear()
            txtGrade.Clear()
            txtMadeBy.Clear()
        End If

    End Sub
End Class
