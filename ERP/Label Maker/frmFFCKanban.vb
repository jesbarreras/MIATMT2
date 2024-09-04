Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator

Public Class frmFFCKanban

    Private thisRecordID As String = Nothing
    Private myData As DataTable
    Private Sub FrmResinInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        loadDropDown()

        readyGrid()
        ReadyPrintGrid()
    End Sub

    Private Sub readyGrid()
        Dim fldDelete As New GridViewCheckBoxColumn()
        fldDelete.HeaderText = "SELECT"
        fldDelete.FieldName = "fldSelect"
        fldDelete.Width = 70
        gvData.MasterTemplate.Columns.Add(fldDelete)

        Dim fldId As New GridViewTextBoxColumn()
        fldId.HeaderText = "ID"
        fldId.FieldName = "fldId"
        fldId.ReadOnly = True
        fldId.IsVisible = False
        gvData.MasterTemplate.Columns.Add(fldId)

        Dim fldModelCode As New GridViewTextBoxColumn()
        fldModelCode.HeaderText = "Model Name"
        fldModelCode.FieldName = "fldModelCode"
        fldModelCode.Width = 130
        fldModelCode.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldModelCode)

        Dim fldPartNo As New GridViewTextBoxColumn()
        fldPartNo.HeaderText = "Part Number"
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 140
        fldPartNo.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldPartNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn()
        fldCustomerPartNo.HeaderText = "Customer Part No."
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 150
        fldCustomerPartNo.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldCustomerPartNo)

        Dim fldPartName As New GridViewTextBoxColumn()
        fldPartName.HeaderText = "Part Name"
        fldPartName.FieldName = "partname"
        fldPartName.Width = 150
        fldPartName.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldPartName)

        Dim fldMT1 As New GridViewTextBoxColumn()
        fldMT1.HeaderText = "MT1"
        fldMT1.FieldName = "fldMT1"
        fldMT1.Width = 60
        fldMT1.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldMT1)

        Dim fldMT2 As New GridViewTextBoxColumn()
        fldMT2.HeaderText = "MT2"
        fldMT2.FieldName = "fldMT2"
        fldMT2.Width = 60
        fldMT2.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldMT2)

        Dim fldColor As New GridViewTextBoxColumn()
        fldColor.HeaderText = "Leadwire Color"
        fldColor.FieldName = "fldColor"
        fldColor.Width = 100
        fldColor.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldColor)

        Dim fldLength As New GridViewTextBoxColumn()
        fldLength.HeaderText = "Length"
        fldLength.FieldName = "fldLength"
        fldLength.Width = 80
        fldLength.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldLength)

        gvData.AllowAddNewRow = False
        gvData.EnableGrouping = True
        gvData.ShowGroupPanel = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False

    End Sub

    Private Sub ReadyPrintGrid()
        Dim fldModelName As New GridViewTextBoxColumn()
        fldModelName.HeaderText = "Model Name"
        fldModelName.FieldName = "fldModelName"
        fldModelName.Width = 100
        gvForPrint.MasterTemplate.Columns.Add(fldModelName)

        Dim fldPartNo As New GridViewTextBoxColumn()
        fldPartNo.HeaderText = "Part Number"
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 120
        gvForPrint.MasterTemplate.Columns.Add(fldPartNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn()
        fldCustomerPartNo.HeaderText = "Customer Part No."
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 150
        gvForPrint.MasterTemplate.Columns.Add(fldCustomerPartNo)

        Dim fldPartName As New GridViewTextBoxColumn()
        fldPartName.HeaderText = "Part Name"
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 150
        gvForPrint.MasterTemplate.Columns.Add(fldPartName)

        Dim fldMT1 As New GridViewTextBoxColumn()
        fldMT1.HeaderText = "MT1"
        fldMT1.FieldName = "fldMT1"
        fldMT1.Width = 60
        gvForPrint.MasterTemplate.Columns.Add(fldMT1)

        Dim fldMT2 As New GridViewTextBoxColumn()
        fldMT2.HeaderText = "MT2"
        fldMT2.FieldName = "fldMT2"
        fldMT2.Width = 60
        gvForPrint.MasterTemplate.Columns.Add(fldMT2)

        Dim fldColor As New GridViewTextBoxColumn()
        fldColor.HeaderText = "Leadwire Color"
        fldColor.FieldName = "fldColor"
        fldColor.Width = 100
        fldColor.ReadOnly = True
        gvForPrint.MasterTemplate.Columns.Add(fldColor)

        Dim fldLength As New GridViewTextBoxColumn()
        fldLength.HeaderText = "Length"
        fldLength.FieldName = "fldLength"
        fldLength.Width = 80
        fldLength.ReadOnly = True
        gvForPrint.MasterTemplate.Columns.Add(fldLength)

        gvForPrint.ReadOnly = True
        gvForPrint.AllowAddNewRow = False
        gvForPrint.EnableGrouping = False
        gvForPrint.ShowGroupPanel = False
        gvForPrint.EnableFiltering = False
        gvForPrint.ShowFilteringRow = False
        gvForPrint.MultiSelect = True
    End Sub

    Private Sub loadDropDown()

        'LOAD ITEM CODE

        Dim dtProduct1 As DataTable = Slipknot.dbSelectManual("
                                                        SELECT 
                                                        X.fldCustomerPartNo,
                                                        X.fldItemCode,
                                                        X.fldModelCode,
                                                        X.fldStdQty,
                                                        X.fldCustomerCode,
                                                        X.fldPartName,
                                                        (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = X.fldCustomerCode LIMIT 1) AS customerName
                                                        FROM
                                                              (SELECT 
                                                              T0.fldCustomerPartNo, 
                                                              T0.fldItemCode,
                                                              T0.fldModelCode,
                                                              T0.fldStdQty,
                                                              T0.fldCustomerCode,
                                                              T1.fldPartName                                                              
                                                              FROM
                                                              tblItemMasterPerCustomer T0
                                                              LEFT JOIN tblItemMasterData T1 ON T0.fldItemCode = T1.fldItemCode

                                                              UNION ALL

                                                              SELECT 
                                                              T0.fldPartLevel AS fldCustomerPartNo, 
                                                              T0.fldItemCode,
                                                              T0.fldModelCode,
                                                              T0.fldStdQty,
                                                              T0.fldCustomerCode,
                                                              T1.fldPartName                                                              
                                                              FROM
                                                              tblItemMasterPerCustomer T0
                                                              LEFT JOIN tblItemMasterData T1 ON T0.fldItemCode = T1.fldItemCode) 
                                                         X 
                                                         ORDER BY X.fldItemCode ASC
                                                         ")

        Dim fldCompanyPartNo As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo.FieldName = "fldItemCode"
        fldCompanyPartNo.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 120
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCustomerPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldCustomerCode As New GridViewTextBoxColumn("Customer Code")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 200
        fldCustomerCode.IsVisible = False
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim customerName As New GridViewTextBoxColumn("Customer")
        customerName.FieldName = "customerName"
        customerName.Width = 120
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(customerName)

        Dim fldModelCode As New GridViewTextBoxColumn("Model Code")
        fldModelCode.FieldName = "fldModelCode"
        fldModelCode.Width = 100
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldModelCode)

        Dim fldStdQty As New GridViewTextBoxColumn("Standard Quatity")
        fldStdQty.FieldName = "fldStdQty"
        fldStdQty.Width = 150
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldStdQty)

        mcbItemCode.DataSource = dtProduct1
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 800

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

        'Dim compositeFilter As New CompositeFilterDescriptor()
        'Dim itemCodeFilter As New FilterDescriptor("fldItemCode", FilterOperator.Contains, "")
        'Dim customerPartNoFilter As New FilterDescriptor("fldCustomerPartNo", FilterOperator.Contains, "")
        'Dim partNameFilter As New FilterDescriptor("fldPartName", FilterOperator.Contains, "")
        'Dim modelCodeFilter As New FilterDescriptor("fldModelCode", FilterOperator.Contains, "")
        'compositeFilter.FilterDescriptors.Add(itemCodeFilter)
        'compositeFilter.FilterDescriptors.Add(customerPartNoFilter)
        'compositeFilter.FilterDescriptors.Add(partNameFilter)
        'compositeFilter.FilterDescriptors.Add(modelCodeFilter)
        'compositeFilter.LogicalOperator = FilterLogicalOperator.[Or]
        'Me.mcbItemCode.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldId,
                                          T0.fldCustomerPartNo,
                                          T0.fldPartNo,
                                          T0.fldMT1,
                                          T0.fldMT2,
                                          T0.fldColor,
                                          T0.fldLength,                                          
                                          T1.fldModelCode,
                                          (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = T0.fldPartNo) AS partName
                                          FROM tblLabels T0 
                                          LEFT JOIN tblItemMasterPerCustomer T1 ON T0.fldPartNo = T1.fldItemCode AND T0.fldCustomer = T1.fldCustomerCode
                                          WHERE fldType = 'FFC Lot Control'")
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

        If BulletForMyValentine.isRW("fldLabelFFCLotManager") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select item code properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If KillSwitch.addFFCLotControl(mcbItemCode.SelectedValue, txtCustomerPartNo.Text, txtMT1.Text, txtMT2.Text, txtColor.Text, txtLength.Text, txtCustomerCode.Text) Then

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If

            txtMT1.Clear()
            txtMT2.Clear()
            txtColor.Clear()
            txtLength.Clear()

        End If

    End Sub

    Private Sub ClearSelection()
        For x As Integer = 0 To gvData.Rows.Count - 1
            gvData.Rows(x).Cells("fldSelect").Value = False
        Next
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldLabelFFCLotManager") = False Then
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

    Private Sub cbbView_Click(sender As Object, e As EventArgs)

        reportType = 104

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        publicText = Nothing

        For i As Integer = 0 To rows.Length - 1
            publicText = publicText & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        Next

        Dim frm As New FrmReport
        frm.Show()

    End Sub

    Private Sub mcbItemCode_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbItemCode.SelectedIndexChanged

        If mcbItemCode.SelectedIndex <> -1 Then

            txtModelName.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldModelCode").Value)
            txtCustomerPartNo.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldCustomerPartNo").Value)
            txtPartname.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldPartName").Value)
            txtCustomer.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("customerName").Value)
            txtCustomerCode.Text = Convert.ToString(mcbItemCode.EditorControl.CurrentRow.Cells("fldCustomerCode").Value)

        Else
            txtModelName.Clear()
            txtCustomerPartNo.Clear()
            txtPartname.Clear()
            txtCustomer.Clear()
            txtCustomerCode.Clear()
        End If

    End Sub

    Private Sub cbbClearSelection_Click(sender As Object, e As EventArgs) Handles cbbClearSelection.Click
        ClearSelection()
    End Sub

    Private Sub AddToPrinting()
        For x As Integer = 0 To gvData.Rows.Count - 1
            If Convert.ToBoolean(gvData.Rows(x).Cells("fldSelect").Value) Then
                Dim modelName As String = Convert.ToString(gvData.Rows(x).Cells("fldModelCode").Value)
                Dim partNo As String = Convert.ToString(gvData.Rows(x).Cells("fldPartNo").Value)
                Dim customerPartNo As String = Convert.ToString(gvData.Rows(x).Cells("fldCustomerPartNo").Value)
                Dim partName As String = Convert.ToString(gvData.Rows(x).Cells("partName").Value)
                Dim mt1 As String = Convert.ToString(gvData.Rows(x).Cells("fldMT1").Value)
                Dim mt2 As String = Convert.ToString(gvData.Rows(x).Cells("fldMT2").Value)
                Dim color As String = Convert.ToString(gvData.Rows(x).Cells("fldColor").Value)
                Dim length As String = Convert.ToString(gvData.Rows(x).Cells("fldLength").Value)

                gvForPrint.Rows.Add(modelName, partNo, customerPartNo, partName, mt1, mt2, color, length)
            End If
        Next
    End Sub

    Private Sub cbbAddToPrinting_Click(sender As Object, e As EventArgs) Handles cbbAddToPrinting.Click

        AddToPrinting()

    End Sub

    Private Sub ViewReport()
        Dim tempTable As New DataTable()
        tempTable.Columns.Add("partNo", GetType(String))
        tempTable.Columns.Add("partName", GetType(String))
        tempTable.Columns.Add("modelName", GetType(String))
        tempTable.Columns.Add("mt1", GetType(String))
        tempTable.Columns.Add("mt2", GetType(String))
        tempTable.Columns.Add("color", GetType(String))
        tempTable.Columns.Add("length", GetType(String))
        tempTable.Columns.Add("qrCode", GetType(Object))

        For x As Integer = 0 To gvForPrint.Rows.Count - 1
            Dim partNo As String = Convert.ToString(gvForPrint.Rows(x).Cells("fldPartNo").Value)
            Dim partName As String = Convert.ToString(gvForPrint.Rows(x).Cells("fldPartName").Value)
            Dim modelName As String

            If cbddReportType.Text = "FFC" OrElse cbddReportType.Text = "TERMINAL CRIMPING" Then
                modelName = Convert.ToString(gvForPrint.Rows(x).Cells("fldModelName").Value)
            Else
                modelName = Convert.ToString(gvForPrint.Rows(x).Cells("fldCustomerPartNo").Value)
            End If

            Dim mt1 As String = Convert.ToString(gvForPrint.Rows(x).Cells("fldMT1").Value)
            Dim mt2 As String = Convert.ToString(gvForPrint.Rows(x).Cells("fldMT2").Value)
            Dim color As String = Convert.ToString(gvForPrint.Rows(x).Cells("fldColor").Value)
            Dim length As String = Convert.ToString(gvForPrint.Rows(x).Cells("fldLength").Value)

            Dim id As String = Nothing

            Dim qrPartNo As String = If(partNo.Length >= 20, partNo.Substring(0, 20), partNo & New String(" "c, 20 - partNo.Length))
            Dim qrPartName As String = If(partName.Length >= 25, partName.Substring(0, 25), partName & New String(" "c, 25 - partName.Length))
            Dim qrModelName As String = If(modelName.Length >= 20, modelName.Substring(0, 20), modelName & New String(" "c, 20 - modelName.Length))

            id = DateTime.Now.ToString("MMddyyyyHHmmss") & x.ToString()

            Dim qrId As String = If(id.Length >= 20, id.Substring(0, 20), id & New String(" "c, 20 - id.Length))

            qrImage.Text = qrPartNo & qrPartName & qrModelName & qrId

            Dim finalQrCodeValue As Object = qrImage.Image

            tempTable.Rows.Add(partNo, partName, modelName, mt1, mt2, color, length, finalQrCodeValue)
        Next

        dtReportData = Slipknot.CopyDataTable(tempTable)

        Dim frm As New FrmReport()
        frm.Show()
    End Sub

    Private Sub cbbViewReport_Click(sender As Object, e As EventArgs) Handles cbbViewReport.Click

        If cbddReportType.Text = "FFC" Then
            globalVariables.reportType = 106
        ElseIf cbddReportType.Text = "EXPORT" Then
            globalVariables.reportType = 107
        Else
            globalVariables.reportType = 108
        End If

        ViewReport()

    End Sub

    Private Sub cbbDeleteSelected_Click(sender As Object, e As EventArgs) Handles cbbDeleteSelected.Click

        If Me.gvForPrint.SelectedRows.Count > 0 Then
            Dim rows(Me.gvForPrint.SelectedRows.Count - 1) As GridViewDataRowInfo
            Me.gvForPrint.SelectedRows.CopyTo(rows, 0)

            Me.gvForPrint.GridViewElement.BeginEdit()

            For i As Integer = 0 To rows.Length - 1
                Me.gvForPrint.Rows.Remove(rows(i))
            Next

            Me.gvForPrint.GridViewElement.EndEdit()
        End If

    End Sub
End Class
