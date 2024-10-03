Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Public Class FrmDRH

    Private myData As DataTable
    Private thisRecordID As String
    Private Sub FrmDRH_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpDate.Format = DateTimePickerFormat.Custom
        dtpDate.CustomFormat = "MMM dd, yyyy"
        dtpDate.Value = Today

        loadItemCode()
        loadMachine()
        loadLines()

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldType As New GridViewTextBoxColumn("Type")
        fldType.FieldName = "fldType"
        fldType.Width = 120
        gvData.Columns.Add(fldType)

        Dim fldDate As New GridViewDateTimeColumn("Date")
        fldDate.FieldName = "fldDate"
        fldDate.Width = 100
        fldDate.Format = DateTimePickerFormat.Custom
        fldDate.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldDate)
        gvData.Columns("fldDate").FormatString = "{0:MMM dd, yyyy}"

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItem"
        fldItemCode.Width = 90
        gvData.Columns.Add(fldItemCode)

        Dim partName As New GridViewTextBoxColumn("Part Name")
        partName.FieldName = "partName"
        partName.Width = 300
        gvData.Columns.Add(partName)

        Dim fldLot As New GridViewTextBoxColumn("Lot No.")
        fldLot.FieldName = "fldLot"
        fldLot.Width = 100
        gvData.Columns.Add(fldLot)

        Dim fldGroup As New GridViewTextBoxColumn("Group")
        fldGroup.FieldName = "fldGroup"
        fldGroup.Width = 130
        gvData.Columns.Add(fldGroup)

        Dim machine As New GridViewTextBoxColumn("Machine")
        machine.FieldName = "machine"
        machine.Width = 120
        gvData.Columns.Add(machine)

        Dim line As New GridViewTextBoxColumn("Line")
        line.FieldName = "line"
        line.Width = 120
        gvData.Columns.Add(line)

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
                                          T0.fldType,
                                          T0.fldDate,
                                          T0.fldItem,
                                          T0.fldLot,
                                          T0.fldGroup,
                                          T0.fldDateAdded,
                                          T0.fldAddedBy,
                                          (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = T0.fldItem) AS partName,
                                          (SELECT fldMachineName FROM tblMachineList WHERE fldCode = T0.fldMachine LIMIT 1) AS machine,
                                          (SELECT fldLineName FROM tblLines WHERE fldCode = T0.fldLine LIMIT 1) AS line
                                          FROM 
                                          tblDRH T0")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub loadItemCode()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldItemCode, fldPartName FROM tblItemMasterData")

        Dim fldItemCode As New GridViewTextBoxColumn("Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 90
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbItemCode.DataSource = dt
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldPartName"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim myFilter As New FilterDescriptor()
        myFilter.PropertyName = "fldPartName"
        myFilter.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(myFilter)

    End Sub

    Private Sub loadMachine()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldCode, fldMachineName FROM tblMachineList")

        Dim fldCode As New GridViewTextBoxColumn("Code")
        fldCode.FieldName = "fldCode"
        fldCode.Width = 90
        fldCode.IsVisible = False
        mcbMachine.MultiColumnComboBoxElement.Columns.Add(fldCode)

        Dim fldMachineName As New GridViewTextBoxColumn("Machine")
        fldMachineName.FieldName = "fldMachineName"
        fldMachineName.Width = 200
        mcbMachine.MultiColumnComboBoxElement.Columns.Add(fldMachineName)

        mcbMachine.DataSource = dt
        mcbMachine.ValueMember = "fldCode"
        mcbMachine.DisplayMember = "fldMachineName"
        mcbMachine.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbMachine.AutoFilter = True
        mcbMachine.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim machineFilter As New FilterDescriptor()
        machineFilter.PropertyName = "fldMachineName"
        machineFilter.Operator = FilterOperator.Contains
        mcbMachine.EditorControl.MasterTemplate.FilterDescriptors.Add(machineFilter)

    End Sub

    Private Sub loadLines()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldCode, fldLineName FROM tblLines")

        Dim fldCode As New GridViewTextBoxColumn("Code")
        fldCode.FieldName = "fldCode"
        fldCode.Width = 90
        fldCode.IsVisible = False
        mcbLine.MultiColumnComboBoxElement.Columns.Add(fldCode)

        Dim fldLineName As New GridViewTextBoxColumn("Line Name")
        fldLineName.FieldName = "fldLineName"
        fldLineName.Width = 200
        mcbLine.MultiColumnComboBoxElement.Columns.Add(fldLineName)

        mcbLine.DataSource = dt
        mcbLine.ValueMember = "fldCode"
        mcbLine.DisplayMember = "fldLineName"
        mcbLine.MultiColumnComboBoxElement.DropDownWidth = 400

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbLine.AutoFilter = True
        mcbLine.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim lineFilter As New FilterDescriptor()
        lineFilter.PropertyName = "fldLineName"
        lineFilter.Operator = FilterOperator.Contains
        mcbLine.EditorControl.MasterTemplate.FilterDescriptors.Add(lineFilter)

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If BulletForMyValentine.isRW("fldModDRIM") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If ddType.Text = String.Empty Then
            RadMessageBox.Show("Type number", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            ddType.Focus()

            Exit Sub
        End If

        If txtLotNo.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid lot number", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtLotNo.Focus()

            Exit Sub
        End If

        If txtGroup.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid group", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtGroup.Focus()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select item properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbItemCode.Select()

            Exit Sub
        End If

        If mcbMachine.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select machine properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbMachine.Select()

            Exit Sub
        End If

        If mcbLine.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select line properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbLine.Select()

            Exit Sub
        End If

        If txtTL1.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Team leader for shift 1", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtTL1.Focus()

            Exit Sub
        End If

        If txtTL2.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Team leader for shift 2", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtTL2.Focus()

            Exit Sub
        End If

        If txtTL3.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Team leader for shift 3", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            txtTL3.Focus()

            Exit Sub
        End If

        Dim rnd = New Random()
        Dim nextValue = rnd.Next(999999)
        thisRecordID = nextValue.ToString

        If KillSwitch.addIMDailyReportHeader(thisRecordID, ddType.Text, mcbItemCode.SelectedValue, dtpDate.Value, txtLotNo.Text, txtGroup.Text, mcbMachine.SelectedValue, mcbLine.SelectedValue, txtTL1.Text, txtTL2.Text, txtTL3.Text) Then

            txtLotNo.Clear()
            txtGroup.Clear()
            txtTL1.Clear()
            txtTL2.Clear()
            txtTL3.Clear()

            createManpower()

            If ddType.Text = "PREPROCESS" Then
                createHourlyProdStatus()
                createComponentScrap()
            Else
                createMaterialScrapReport()
                createDisposalShot()
            End If

            createOthDetails()
            createRMLot()

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub createManpower()

        KillSwitch.addDRManpowerAndLineEfficiency(thisRecordID, "1st Shift", "", False, "06:00:00", "14:00:00", 0, 0, 0, 0, 0, 0, 0)
        KillSwitch.addDRManpowerAndLineEfficiency(thisRecordID, "2nd Shift", "", False, "14:00:00", "22:00:00", 0, 0, 0, 0, 0, 0, 0)
        KillSwitch.addDRManpowerAndLineEfficiency(thisRecordID, "3rd Shift", "", False, "22:00:00", "06:00:00", 0, 0, 0, 0, 0, 0, 0)

    End Sub

    Private Sub createHourlyProdStatus()

        '1ST SHIFT
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "06:00:00", "07:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "07:00:00", "08:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "08:00:00", "09:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "09:00:00", "10:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "10:00:00", "11:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "11:00:00", "12:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "12:00:00", "13:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "1st Shift", "13:00:00", "14:00:00", 0, 0, txtTL1.Text)

        '2ND SHIFT
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "14:00:00", "15:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "15:00:00", "16:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "16:00:00", "17:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "17:00:00", "18:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "18:00:00", "19:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "19:00:00", "20:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "20:00:00", "21:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "2nd Shift", "21:00:00", "22:00:00", 0, 0, txtTL1.Text)

        '3RD SHIFT
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "22:00:00", "23:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "23:00:00", "00:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "00:00:00", "01:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "01:00:00", "02:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "02:00:00", "03:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "03:00:00", "04:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "04:00:00", "05:00:00", 0, 0, txtTL1.Text)
        KillSwitch.addDRHourlyProdStatus(thisRecordID, "3rd Shift", "05:00:00", "06:00:00", 0, 0, txtTL1.Text)

    End Sub

    Private Sub createOthDetails()

        For x As Integer = 0 To 23
            KillSwitch.addDROthDetails(thisRecordID, "")
        Next

    End Sub

    Private Sub createRMLot()

        '1ST SHIFT
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "06:00:00", "07:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "07:00:00", "08:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "08:00:00", "09:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "09:00:00", "10:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "10:00:00", "11:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "11:00:00", "12:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "12:00:00", "13:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "1st Shift", "13:00:00", "14:00:00", "", "", "", "", "")

        '2ND SHIFT
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "14:00:00", "15:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "15:00:00", "16:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "16:00:00", "17:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "17:00:00", "18:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "18:00:00", "19:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "19:00:00", "20:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "20:00:00", "21:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "2nd Shift", "21:00:00", "22:00:00", "", "", "", "", "")

        '3RD SHIFT
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "22:00:00", "23:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "23:00:00", "00:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "00:00:00", "01:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "01:00:00", "02:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "02:00:00", "03:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "03:00:00", "04:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "04:00:00", "05:00:00", "", "", "", "", "")
        KillSwitch.addDRLotNo(thisRecordID, "3rd Shift", "05:00:00", "06:00:00", "", "", "", "", "")

    End Sub

    Private Sub createComponentScrap()

        '1ST SHIFT
        KillSwitch.addDRComponentScrap(thisRecordID, "1st Shift", "QA/QC Sample", "(Normal)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "1st Shift", "QA/QC Sample", "(Additional)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "1st Shift", "Eng Sample", "(Start-up/Set-up)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "1st Shift", "Eng Sample", "(Adjustment)", "", "", "")

        '2ND SHIFT
        KillSwitch.addDRComponentScrap(thisRecordID, "2nd Shift", "QA/QC Sample", "(Normal)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "2nd Shift", "QA/QC Sample", "(Additional)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "2nd Shift", "Eng Sample", "(Start-up/Set-up)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "2nd Shift", "Eng Sample", "(Adjustment)", "", "", "")

        '3RD SHIFT
        KillSwitch.addDRComponentScrap(thisRecordID, "3rd Shift", "QA/QC Sample", "(Normal)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "3rd Shift", "QA/QC Sample", "(Additional)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "3rd Shift", "Eng Sample", "(Start-up/Set-up)", "", "", "")
        KillSwitch.addDRComponentScrap(thisRecordID, "3rd Shift", "Eng Sample", "(Adjustment)", "", "", "")

    End Sub

    Private Sub createMaterialScrapReport()

        KillSwitch.addDRMaterialScrap(thisRecordID, "A. Start Purge Loss (g) /1000", 0, 0, 0)
        KillSwitch.addDRMaterialScrap(thisRecordID, "End Purge Loss (g) / 1000", 0, 0, 0)
        KillSwitch.addDRMaterialScrap(thisRecordID, "B. Adjustment Purge Loss (g) / 1000", 0, 0, 0)
        KillSwitch.addDRMaterialScrap(thisRecordID, "C. Man's Purge Loss (g) / 1000", 0, 0, 0)
        KillSwitch.addDRMaterialScrap(thisRecordID, "D. Waiting Material Purge Loss (g) /1000", 0, 0, 0)
        KillSwitch.addDRMaterialScrap(thisRecordID, "E. Condition Setting/Trial Purge Loss", 0, 0, 0)

    End Sub

    Private Sub createDisposalShot()

        KillSwitch.addDRDisposalSlip(thisRecordID, "Start Up Shot", "No.of shot per cavity", 0, 0, 0)
        KillSwitch.addDRDisposalSlip(thisRecordID, "Start Up Shot", "Total Quantity", 0, 0, 0)
        KillSwitch.addDRDisposalSlip(thisRecordID, "", "Adjustment Disposal", 0, 0, 0)
        KillSwitch.addDRDisposalSlip(thisRecordID, "", "Others", 0, 0, 0)

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub FrmDRH_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbEditRecord_Click(sender As Object, e As EventArgs) Handles cbbEditRecord.Click

        FrmDRIM.txtId.Text = Convert.ToInt32(gvData.CurrentRow.Cells("fldId").Value)
        FrmDRIM.txtType.Text = Convert.ToString(gvData.CurrentRow.Cells("fldType").Value)

        FrmDRIM.Show()

    End Sub

    Private Sub cbbDeleteRecord_Click(sender As Object, e As EventArgs) Handles cbbDeleteRecord.Click

        If BulletForMyValentine.isRW("fldModDRIM") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you sure want to delete this Daily Report?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                If KillSwitch.deleteIMDailyReportHeader(Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)) Then
                    If bwLoadData.IsBusy = False Then
                        bwLoadData.RunWorkerAsync()
                    End If
                End If
            End If
        End If

    End Sub

    Private Sub cbbViewReport_Click(sender As Object, e As EventArgs) Handles cbbViewReport.Click

        If gvData.SelectedRows.Count > 0 Then
            Dim row As DataRow = Slipknot.rowSelectManual("SELECT 
                                                          *,
                                                          (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = tblDRH.fldItem) AS item
                                                           FROM tblDRH WHERE fldId = '" & Convert.ToInt32(gvData.CurrentRow.Cells("fldId").Value) & "' ")

            If row IsNot Nothing Then

                Slipknot.addReportParameter("parMainId", Convert.ToInt32(gvData.CurrentRow.Cells("fldId").Value))
                Slipknot.addReportParameter("parItem", Convert.ToString(row.Item("item")))
                Slipknot.addReportParameter("parRM1", Convert.ToString(row.Item("fldRM1")))
                Slipknot.addReportParameter("parRM2", Convert.ToString(row.Item("fldRM2")))
                Slipknot.addReportParameter("parRM3", Convert.ToString(row.Item("fldRM3")))

                If Convert.ToString(gvData.CurrentRow.Cells("fldType").Value) = "PREPROCESS" Then
                    reportType = 16
                Else
                    reportType = 17
                End If

                Dim frm As New FrmReport
                frm.Show()

            End If

        End If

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
        RadMessageBox.Show("Export Completed", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
    End Sub

    Private Sub SpreadStreamExport_AsyncExportProgressChanged(ByVal sender As Object, ByVal e As ProgressChangedEventArgs)
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub
End Class
