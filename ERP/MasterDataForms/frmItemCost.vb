Imports System.ComponentModel
Imports MySql.Data.Types
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator
Imports Telerik.WinControls.UI.Export

Public Class frmItemCost

    Private myData As DataTable

    Private colIndex As Integer
    Private ID As String

    Private Sub frmItemCost_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        dtpYear.Format = DateTimePickerFormat.Custom
        dtpYear.CustomFormat = "MMM dd, yyyy"
        dtpYear.Value = Today

        loadItemCode()
        loadCustomer()

        readyGrid()

    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 150
        gvData.Columns.Add(fldItemCode)

        Dim fldNewItemCode As New GridViewTextBoxColumn("New Item Code")
        fldNewItemCode.FieldName = "fldNewItemCode"
        fldNewItemCode.Width = 150
        gvData.Columns.Add(fldNewItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "partName"
        fldPartName.Width = 250
        gvData.Columns.Add(fldPartName)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 120
        gvData.Columns.Add(customer)

        Dim fldEffectDate As New GridViewDateTimeColumn("Effectivity Date")
        fldEffectDate.FieldName = "fldEffectDate"
        fldEffectDate.Width = 150
        fldEffectDate.Format = DateTimePickerFormat.Custom
        fldEffectDate.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldEffectDate)
        gvData.Columns("fldEffectDate").FormatString = "{0:MMM dd, yyyy}"

        Dim fldPackCost As New GridViewDecimalColumn("Packaging Cost")
        fldPackCost.FieldName = "fldPackCost"
        fldPackCost.Width = 120
        gvData.Columns.Add(fldPackCost)
        gvData.Columns("fldPackCost").FormatString = "{0:N2}"

        Dim fldShipCost As New GridViewDecimalColumn("Shipping Cost")
        fldShipCost.FieldName = "fldShipCost"
        fldShipCost.Width = 120
        gvData.Columns.Add(fldShipCost)
        gvData.Columns("fldShipCost").FormatString = "{0:N2}"

        Dim fldDepCost As New GridViewDecimalColumn("Depreciation Cost")
        fldDepCost.FieldName = "fldDepCost"
        fldDepCost.Width = 140
        gvData.Columns.Add(fldDepCost)
        gvData.Columns("fldDepCost").FormatString = "{0:N2}"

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

    Private Sub loadItemCode()

        Dim dtProduct As DataTable = Slipknot.dbSelectManual("SELECT T0.fldItemCode, T0.fldPartName FROM tblItemMasterData T0")

        Dim fldItemCode As New GridViewTextBoxColumn("Item Code")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 150
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 250
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        mcbItemCode.DataSource = dtProduct
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim filterCode As New FilterDescriptor("fldItemCode", FilterOperator.Contains, "")
        Dim filterName As New FilterDescriptor("fldPartName", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(filterCode)
        compositeFilter.FilterDescriptors.Add(filterName)
        compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        mcbItemCode.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Private Sub loadCustomer()

        'LOAD CUSTOMER

        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_SelectAllCustomers")

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer Name")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 150
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        mcbCustomer.DataSource = dtCustomer
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim customerName As New FilterDescriptor()
        customerName.PropertyName = "fldCustomerName"
        customerName.Operator = FilterOperator.Contains
        mcbCustomer.EditorControl.MasterTemplate.FilterDescriptors.Add(customerName)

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

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        Slipknot.getCurrentRow(colIndex, ID, gvData)

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If BulletForMyValentine.isRW("fldMDItemCost") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select item code properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If mcbCustomer.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select customer properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If KillSwitch.addItemCost(Convert.ToString(mcbItemCode.SelectedValue), Convert.ToString(mcbCustomer.SelectedValue), dtpYear.Value, sePackCost.Value, seShipCost.Value, seDepCost.Value) Then

            Slipknot.getCurrentRow(colIndex, ID, gvData)

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT 
                                         T0.fldId, 
                                         T0.fldItemCode,
                                         T0.fldNewItemCode,                                          
                                         T0.fldEffectDate,
                                         T0.fldPackCost, 
                                         T0.fldShipCost, 
                                         T0.fldDepCost, 
                                         T0.fldAddedBy, 
                                         T0.fldDateAdded,                                         
                                         (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = T0.fldItemCode) AS partName,
                                         (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldCustomerCode) AS customer
                                         FROM 
                                         tblItemCost T0                                          
                                        ")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Slipknot.locateLastRow(gvData, ID, colIndex)
    End Sub

    Private Sub frmItemCost_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldMDItemCost") = False Then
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
        Slipknot.dbAED("SP_DeleteItemCost")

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

    Private Sub cbbImport_Click(sender As Object, e As EventArgs) Handles cbbImport.Click

        If Slipknot.IsFormOpen(frmImportItemCost) Then
            frmImportItemCost.Focus()
        Else
            If BulletForMyValentine.isRW("fldMDItemCost") = False Then
                Slapshock.NoAccessToFunctionMessage()

                Exit Sub
            End If

            frmImportItemCost.Show(Me)
        End If

    End Sub
End Class
