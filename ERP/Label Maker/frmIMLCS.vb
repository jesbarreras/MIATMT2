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
        loadMachineNo()

        readyGrid()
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

        Dim fldCavity As New GridViewTextBoxColumn("Cavity")
        fldCavity.FieldName = "fldCavity"
        fldCavity.Width = 90
        gvData.Columns.Add(fldCavity)

        Dim fldMachineNo As New GridViewTextBoxColumn("Machine No.")
        fldMachineNo.FieldName = "fldMachineNo"
        fldMachineNo.Width = 90
        gvData.Columns.Add(fldMachineNo)

        Dim fldSequence As New GridViewTextBoxColumn("Sequence")
        fldSequence.FieldName = "fldSeq"
        fldSequence.Width = 90
        gvData.Columns.Add(fldSequence)

        Dim fldShift As New GridViewTextBoxColumn("Shift")
        fldShift.FieldName = "fldShift"
        fldShift.Width = 90
        gvData.Columns.Add(fldShift)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 100
        gvData.Columns.Add(fldCustomerPartNo)

        Dim partName2 As New GridViewTextBoxColumn("Part Name")
        partName2.FieldName = "partName2"
        partName2.Width = 200
        gvData.Columns.Add(partName2)

        Dim fldLotNo2 As New GridViewTextBoxColumn("Lot No.")
        fldLotNo2.FieldName = "fldLotNo2"
        fldLotNo2.Width = 150
        gvData.Columns.Add(fldLotNo2)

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

        Dim view As New ColumnGroupsViewDefinition

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(0).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldId")

        view.ColumnGroups.Add(New GridViewColumnGroup("1st"))
        view.ColumnGroups(1).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldPartNo")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("partName1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldLotNo")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldStdQty")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldActualQty1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldOperator1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldVisualInspector")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldReworkOperator")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldVacuumOperator")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldRemarks")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldCavity")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldSequence")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShift")

        view.ColumnGroups.Add(New GridViewColumnGroup("2nd"))
        view.ColumnGroups(2).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldCustomerPartNo")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("partName2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldLotNo2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldCustomQty")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldActualQty2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldOperator2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldRemarks2")

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(3).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldDateAdded")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldAddedBy")

        gvData.ViewDefinition = view

    End Sub

    Private Sub loadDropDown()

        'LOAD ITEM CODE 1

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldCompanyPartNo As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo.FieldName = "fldItemCode"
        fldCompanyPartNo.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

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

        'LOAD ITEM CODE 2

        Dim dtRm As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldCompanyPartNo2 As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo2.FieldName = "fldItemCode"
        fldCompanyPartNo2.Width = 160
        mcbItemCode2.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo2)

        Dim fldPartName2 As New GridViewTextBoxColumn("Part Name")
        fldPartName2.FieldName = "fldPartName"
        fldPartName2.Width = 200
        mcbItemCode2.MultiColumnComboBoxElement.Columns.Add(fldPartName2)

        mcbItemCode2.DataSource = dtRm
        mcbItemCode2.ValueMember = "fldItemCode"
        mcbItemCode2.DisplayMember = "fldItemCode"
        mcbItemCode2.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode2.AutoFilter = True
        mcbItemCode2.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim rmNoFilter As New FilterDescriptor()
        rmNoFilter.PropertyName = "fldItemCode"
        rmNoFilter.Operator = FilterOperator.Contains
        mcbItemCode2.EditorControl.MasterTemplate.FilterDescriptors.Add(rmNoFilter)
    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldId,
                                          T0.fldPartNo,
                                          T0.fldLotNo,
                                          T0.fldStdQty,
                                          T0.fldActualQty1,
                                          T0.fldOperator1,
                                          T0.fldVisualInspector,
                                          T0.fldReworkOperator,
                                          T0.fldVacuumOperator,
                                          T0.fldRemarks,
                                          T0.fldCavity,
                                          T0.fldMachineNo,
                                          T0.fldSeq,
                                          T0.fldShift,
                                          T0.fldCustomerPartNo,
                                          T0.fldLotNo2,
                                          T0.fldCustomQty,
                                          T0.fldActualQty2,
                                          T0.fldOperator2,
                                          T0.fldRemarks2,
                                          T0.fldDateAdded,
                                          T0.fldAddedBy,
                                          (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = T0.fldPartNo LIMIT 1) AS partName1,
                                          (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = T0.fldCustomerPartNo LIMIT 1) AS partName2
                                          FROM tblLabels T0 WHERE T0.fldType = 'IM LCS'")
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

        If BulletForMyValentine.isRW("fldLabelIMLCS") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select Part No. properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If txtLotNo.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Lot No.", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtLotNo.Focus()
            Exit Sub
        End If

        If seStdQty.Value <= 0 Then
            RadMessageBox.Show("Invalid Standard Quantity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            seStdQty.Focus()
            Exit Sub
        End If

        If seActualQty.Value <= 0 Then
            RadMessageBox.Show("Invalid Actual Quantity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            seActualQty.Focus()
            Exit Sub
        End If

        If mcbItemCode2.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select Part No. properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode2.Select()
            Exit Sub
        End If

        If seStdQty2.Value <= 0 Then
            RadMessageBox.Show("Invalid Standard Quantity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            seStdQty2.Focus()
            Exit Sub
        End If

        If seActualQty2.Value <= 0 Then
            RadMessageBox.Show("Invalid Actual Quantity", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            seActualQty2.Focus()
            Exit Sub
        End If

        For i As Integer = seFrom.Value To seTo.Value

            KillSwitch.addIMLCS(mcbItemCode.SelectedValue, txtLotNo.Text & " " & i & ddShift.Text, seStdQty.Value, seActualQty.Value, txtOperator.Text, txtVisualInsp.Text, txtReworkingQptr.Text, txtVacuumOptr.Text, txtRemarks.Text, txtCavity.Text, mcbMachineNo.SelectedValue, i, ddShift.Text, mcbItemCode2.SelectedValue, txtLotNo.Text & " " & i & ddShift.Text, seStdQty2.Value, seActualQty2.Value, txtOperator2.Text, txtRemarks2.Text)

        Next

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

        txtLotNo.Clear()
        seActualQty.Value = 0
        seActualQty.Value = 0
        txtOperator.Clear()
        txtVisualInsp.Clear()
        txtReworkingQptr.Clear()
        txtVacuumOptr.Clear()
        txtRemarks.Clear()
        txtCavity.Clear()
        seStdQty2.Value = 0
        seActualQty2.Value = 0
        txtOperator2.Clear()
        txtRemarks2.Clear()
        mcbItemCode.Select()

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldLabelIMLCS") = False Then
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

        reportType = 117

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        publicText = Nothing

        For i As Integer = 0 To rows.Length - 1
            publicText = publicText & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        Next

        Dim frm As New FrmReport
        frm.Show()

    End Sub

    Private Sub loadMachineNo()

        'LOAD MACHINES
        Dim dtMachines As DataTable = Slipknot.dbSelectManual("SELECT fldMachineName FROM tblMachineList")

        Dim fldMachineName As New GridViewTextBoxColumn("Machine name")
        fldMachineName.FieldName = "fldMachineName"
        fldMachineName.Width = 160
        mcbMachineNo.MultiColumnComboBoxElement.Columns.Add(fldMachineName)

        mcbMachineNo.DataSource = dtMachines
        mcbMachineNo.ValueMember = "fldMachineName"
        mcbMachineNo.DisplayMember = "fldMachineName"
        mcbMachineNo.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbMachineNo.AutoFilter = True
        mcbMachineNo.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim machineName As New FilterDescriptor()
        machineName.PropertyName = "fldMachineName"
        machineName.Operator = FilterOperator.Contains
        mcbMachineNo.EditorControl.MasterTemplate.FilterDescriptors.Add(machineName)

    End Sub

End Class
