Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator

Public Class frmIMLCS

    Private thisRecordID As String = Nothing
    Private myData As DataTable
    Private Sub FrmResinInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        loadDropDown()

        loadTemplates()

        readyGrid()
    End Sub
    Private Sub loadTemplates()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldName FROM tblLabelTemplates WHERE fldLabelType = 'IM Horizontal Processing Kanban'")

        cbddTemplate.DataSource = dt
        cbddTemplate.DisplayMember = "fldName"
        cbddTemplate.ValueMember = "fldName"

    End Sub
    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldPartNo As New GridViewTextBoxColumn("Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 100
        gvData.Columns.Add(fldPartNo)

        Dim partName1 As New GridViewTextBoxColumn("Part Name")
        partName1.FieldName = "partName1"
        partName1.Width = 200
        gvData.Columns.Add(partName1)

        Dim fldLotNo As New GridViewTextBoxColumn("Lot No.")
        fldLotNo.FieldName = "fldLotNo"
        fldLotNo.Width = 150
        gvData.Columns.Add(fldLotNo)

        Dim fldStdQty As New GridViewDecimalColumn("Standard Qty")
        fldStdQty.FieldName = "fldStdQty"
        fldStdQty.Width = 110
        gvData.Columns.Add(fldStdQty)
        gvData.Columns("fldStdQty").FormatString = "{0:N2}"

        Dim fldActualQty1 As New GridViewDecimalColumn("Actual Qty")
        fldActualQty1.FieldName = "fldActualQty1"
        fldActualQty1.Width = 110
        gvData.Columns.Add(fldActualQty1)
        gvData.Columns("fldActualQty1").FormatString = "{0:N2}"

        Dim fldOperator1 As New GridViewTextBoxColumn("Operator")
        fldOperator1.FieldName = "fldOperator1"
        fldOperator1.Width = 120
        gvData.Columns.Add(fldOperator1)

        Dim fldVisualInspector As New GridViewTextBoxColumn("Visual Inspector")
        fldVisualInspector.FieldName = "fldVisualInspector"
        fldVisualInspector.Width = 150
        gvData.Columns.Add(fldVisualInspector)

        Dim fldReworkOperator As New GridViewTextBoxColumn("Reworking Operator")
        fldReworkOperator.FieldName = "fldReworkOperator"
        fldReworkOperator.Width = 170
        gvData.Columns.Add(fldReworkOperator)

        Dim fldVacuumOperator As New GridViewTextBoxColumn("Vacuum Operator")
        fldVacuumOperator.FieldName = "fldVacuumOperator"
        fldVacuumOperator.Width = 150
        gvData.Columns.Add(fldVacuumOperator)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 150
        gvData.Columns.Add(fldRemarks)

        Dim fldRMNo As New GridViewTextBoxColumn("Part No.")
        fldRMNo.FieldName = "fldRMNo"
        fldRMNo.Width = 100
        gvData.Columns.Add(fldRMNo)

        Dim partName2 As New GridViewTextBoxColumn("Part Name")
        partName2.FieldName = "partName2"
        partName2.Width = 200
        gvData.Columns.Add(partName2)

        Dim fldCustomQty As New GridViewDecimalColumn("Standard Qty")
        fldCustomQty.FieldName = "fldCustomQty"
        fldCustomQty.Width = 110
        gvData.Columns.Add(fldCustomQty)
        gvData.Columns("fldCustomQty").FormatString = "{0:N2}"

        Dim fldActualQty2 As New GridViewDecimalColumn("Actual Qty")
        fldActualQty2.FieldName = "fldActualQty2"
        fldActualQty2.Width = 110
        gvData.Columns.Add(fldActualQty2)
        gvData.Columns("fldActualQty2").FormatString = "{0:N2}"

        Dim fldOperator2 As New GridViewTextBoxColumn("Operator")
        fldOperator2.FieldName = "fldOperator2"
        fldOperator2.Width = 120
        gvData.Columns.Add(fldOperator2)

        Dim fldRemarks2 As New GridViewTextBoxColumn("Remarks")
        fldRemarks2.FieldName = "fldRemarks2"
        fldRemarks2.Width = 150
        gvData.Columns.Add(fldRemarks2)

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

    Private Sub loadDropDown()

        'LOAD ITEM CODE

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldCompanyPartNo As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo.FieldName = "fldItemCode"
        fldCompanyPartNo.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldCategory As New GridViewTextBoxColumn("Category")
        fldCategory.FieldName = "fldCategory"
        fldCategory.IsVisible = False
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCategory)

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

        ''LOAD RM NO.

        'Dim dtRm As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblItemCodeAdditionalInfo")

        'Dim fldCompanyPartNo2 As New GridViewTextBoxColumn("Item Code")
        'fldCompanyPartNo2.FieldName = "fldItemCode"
        'fldCompanyPartNo2.Width = 160
        'mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo2)

        'Dim fldDesc As New GridViewTextBoxColumn("Description")
        'fldDesc.FieldName = "fldDesc"
        'fldDesc.Width = 200
        'mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldDesc)

        'Dim fldGrade As New GridViewTextBoxColumn("Grade")
        'fldGrade.FieldName = "fldGrade"
        'fldGrade.Width = 120
        'mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldGrade)

        'Dim fldMade As New GridViewTextBoxColumn("Made")
        'fldMade.FieldName = "fldMade"
        'fldMade.Width = 120
        'mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldMade)

        'mcbRMNo.DataSource = dtRm
        'mcbRMNo.ValueMember = "fldItemCode"
        'mcbRMNo.DisplayMember = "fldItemCode"
        'mcbRMNo.MultiColumnComboBoxElement.DropDownWidth = 630

        ''mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        ''mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        'mcbRMNo.AutoFilter = True
        'mcbRMNo.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        'Dim rmNoFilter As New FilterDescriptor()
        'rmNoFilter.PropertyName = "fldItemCode"
        'rmNoFilter.Operator = FilterOperator.Contains
        'mcbRMNo.EditorControl.MasterTemplate.FilterDescriptors.Add(rmNoFilter)
    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT * FROM tblLabels WHERE fldType = 'IM Horizontal Processing Kanban'")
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

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select Part No. properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If txtLotNo.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Description", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtLotNo.Focus()
            Exit Sub
        End If

        'For i As Integer = 0 To seCount.Value - 1

        '    Dim rnd = New Random()
        '    Dim nextValue = rnd.Next(999999)
        '    thisRecordID = nextValue.ToString

        '    KillSwitch.addIMHorizontalProcessingKanban(thisRecordID, mcbItemCode.SelectedValue, txtLotNo.Text, mcbMachineNo.SelectedValue, seGroupNo.Value, mcbRMNo.SelectedValue, txtGrade.Text, seStdQty.Value, seCycleTime.Value)
        '    Slipknot.savePicture(OpenFileDialog1, thisRecordID, "SP_UpdateLabelPhoto")

        'Next

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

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

        reportType = 105

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        publicText = Nothing

        For i As Integer = 0 To rows.Length - 1
            publicText = publicText & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        Next

        Dim frm As New FrmReport
        frm.Show()

    End Sub

    Private Sub cbbTemplates_Click(sender As Object, e As EventArgs) Handles cbbTemplates.Click

        If Slipknot.IsFormOpen(FrmTemplates) Then
            FrmTemplates.Focus()
        Else
            FrmTemplates.txtLabelType.Text = "IM Horizontal Processing Kanban"
            FrmTemplates.Show(Me)
        End If

    End Sub

End Class
