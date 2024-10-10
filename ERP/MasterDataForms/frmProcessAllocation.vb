Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Public Class FrmProcessAllocation

    Private myData As DataTable

    Private colIndex As Integer
    Private ID As String
    Private Sub FrmProcessAllocation_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpMonthYear.ShowUpDown = True
        dtpMonthYear.Value = Today
        dtpMonthYear.Format = DateTimePickerFormat.Custom
        dtpMonthYear.CustomFormat = "MMM, yyyy"

        loadDescription()

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim description As New GridViewTextBoxColumn("Description")
        description.FieldName = "description"
        description.Width = 160
        gvData.Columns.Add(description)

        Dim begQty As New GridViewDecimalColumn("Beginning Qty")
        begQty.FieldName = "begQty"
        begQty.Width = 100
        gvData.Columns.Add(begQty)
        gvData.Columns("begQty").FormatString = "{0:N2}"

        Dim begAmt As New GridViewDecimalColumn("Beginning Amt")
        begAmt.FieldName = "begAmt"
        begAmt.Width = 100
        gvData.Columns.Add(begAmt)
        gvData.Columns("begAmt").FormatString = "{0:N2}"

        Dim unit As New GridViewDecimalColumn("Unit")
        unit.FieldName = "unit"
        unit.Width = 80
        gvData.Columns.Add(unit)
        gvData.Columns("unit").FormatString = "{0:N2}"

        Dim salesQty As New GridViewDecimalColumn("Sales Qty")
        salesQty.FieldName = "salesQty"
        salesQty.Width = 90
        gvData.Columns.Add(salesQty)
        gvData.Columns("salesQty").FormatString = "{0:N2}"

        Dim salesAmt As New GridViewDecimalColumn("Sales Amt")
        salesAmt.FieldName = "salesAmt"
        salesAmt.Width = 90
        gvData.Columns.Add(salesAmt)
        gvData.Columns("salesAmt").FormatString = "{0:N2}"

        Dim fldEndInvQty As New GridViewDecimalColumn("End Inv Qty")
        fldEndInvQty.FieldName = "fldEndInvQty"
        fldEndInvQty.Width = 100
        gvData.Columns.Add(fldEndInvQty)
        gvData.Columns("fldEndInvQty").FormatString = "{0:N2}"

        Dim endInvAmt As New GridViewDecimalColumn("End Inv Amt")
        endInvAmt.FieldName = "endInvAmt"
        endInvAmt.Width = 100
        gvData.Columns.Add(endInvAmt)
        gvData.Columns("endInvAmt").FormatString = "{0:N2}"

        Dim fldProdQty As New GridViewDecimalColumn("Production Qty")
        fldProdQty.FieldName = "fldProdQty"
        fldProdQty.Width = 100
        gvData.Columns.Add(fldProdQty)
        gvData.Columns("fldProdQty").FormatString = "{0:N2}"

        Dim fldProdAmt As New GridViewDecimalColumn("Production Amt")
        fldProdAmt.FieldName = "fldProdAmt"
        fldProdAmt.Width = 100
        gvData.Columns.Add(fldProdAmt)
        gvData.Columns("fldProdAmt").FormatString = "{0:N2}"

        Dim unit2 As New GridViewDecimalColumn("Unit")
        unit2.FieldName = "unit2"
        unit2.Width = 80
        gvData.Columns.Add(unit2)
        gvData.Columns("unit2").FormatString = "{0:N2}"

        Dim salesQty2 As New GridViewDecimalColumn("Sales Qty")
        salesQty2.FieldName = "salesQty2"
        salesQty2.Width = 90
        gvData.Columns.Add(salesQty2)
        gvData.Columns("salesQty2").FormatString = "{0:N2}"

        Dim salesAmt2 As New GridViewDecimalColumn("Sales Amt")
        salesAmt2.FieldName = "salesAmt2"
        salesAmt2.Width = 90
        gvData.Columns.Add(salesAmt2)
        gvData.Columns("salesAmt2").FormatString = "{0:N2}"

        Dim fldMonthYear As New GridViewDateTimeColumn("Month / Year")
        fldMonthYear.FieldName = "fldMonthYear"
        fldMonthYear.Width = 110
        fldMonthYear.Format = DateTimePickerFormat.Custom
        fldMonthYear.CustomFormat = "MMM, yyyy"
        gvData.Columns.Add(fldMonthYear)
        gvData.Columns("fldMonthYear").FormatString = "{0:MMM, yyyy}"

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

    Private Sub loadDescription()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldId, fldTypeOfAmount FROM tblAmount")

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.Width = 160
        fldId.IsVisible = False
        mcbAmountType.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldTypeOfAmount As New GridViewTextBoxColumn("Amount Type")
        fldTypeOfAmount.FieldName = "fldTypeOfAmount"
        fldTypeOfAmount.Width = 200
        mcbAmountType.MultiColumnComboBoxElement.Columns.Add(fldTypeOfAmount)

        mcbAmountType.DataSource = dt
        mcbAmountType.ValueMember = "fldId"
        mcbAmountType.DisplayMember = "fldTypeOfAmount"
        mcbAmountType.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbAmountType.AutoFilter = True
        mcbAmountType.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filter As New FilterDescriptor()
        filter.PropertyName = "fldTypeOfAmount"
        filter.Operator = FilterOperator.Contains
        mcbAmountType.EditorControl.MasterTemplate.FilterDescriptors.Add(filter)

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldId,
                                          T0.fldAmountType,
                                          T0.fldProdQty,
                                          T0.fldProdAmt,
                                          T0.fldSalesQty,
                                          T0.fldEndInvQty,
                                          T0.fldMonthYear,
                                          T0.fldDateAdded,
                                          T0.fldAddedBy,
                                          (SELECT fldTypeOfAmount FROM tblAmount WHERE fldId = T0.fldAmountType) AS description,
                                          IF(DATE_FORMAT(T0.fldMonthYear, '%m') = 9 AND DATE_FORMAT(T0.fldMonthYear, '%Y') = 2022, (SELECT fldBegQty FROM tblSettings LIMIT 1), 0) AS begQty,
                                          IF(DATE_FORMAT(T0.fldMonthYear, '%m') = 9 AND DATE_FORMAT(T0.fldMonthYear, '%Y') = 2022, (SELECT fldBegAmt FROM tblSettings LIMIT 1), 0) AS begAmt,
                                          (SELECT begQty) / (SELECT begAmt) AS unit,
                                          IF(T0.fldSalesQty >= (SELECT begQty),(SELECT begQty), T0.fldSalesQty) AS salesQty,
                                          (SELECT unit) * (SELECT salesQty) AS salesAmt,
                                          (SELECT begAmt) - (SELECT salesAmt) AS endInvAmt,
                                          T0.fldProdAmt / T0.fldProdQty AS unit2,
                                          T0.fldSalesQty - (SELECT salesQty) AS salesQty2
                                          FROM 
                                          tblProcAlloc T0")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Slipknot.locateLastRow(gvData, ID, colIndex)
    End Sub

    Private Sub FrmProcessAllocation_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If mcbAmountType.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select description properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            mcbAmountType.Select()

            Exit Sub
        End If

        If KillSwitch.addProcAlloc(Convert.ToString(mcbAmountType.SelectedValue), seProdQty.Value, seProdAmt.Value, seSalesQty.Value, seEndInvQty.Value, dtpMonthYear.Value) Then

            Slipknot.getCurrentRow(colIndex, ID, gvData)

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If
        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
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

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        Slipknot.getCurrentRow(colIndex, ID, gvData)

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
End Class
