Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator
Imports Telerik.WinControls.UI.Export

Public Class FrmShipmentCalendar

    Private myData As DataTable
    Private Sub FrmShipmentCalendar_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpEtdFEAP.Format = DateTimePickerFormat.Custom
        dtpEtdFEAP.CustomFormat = "MMM dd, yyyy"
        dtpEtdFEAP.Value = Today

        loadDropDown()
        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.ReadOnly = True
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.ReadOnly = True
        customer.Width = 140
        gvData.Columns.Add(customer)

        Dim fldETDFEAP As New GridViewDateTimeColumn("ETD FEAP")
        fldETDFEAP.FieldName = "fldETDFEAP"
        fldETDFEAP.ReadOnly = True
        fldETDFEAP.Width = 150
        fldETDFEAP.Format = DateTimePickerFormat.Custom
        fldETDFEAP.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETDFEAP)
        gvData.Columns("fldETDFEAP").FormatString = "{0:MMM dd, yyyy}"

        Dim fldETDManila As New GridViewDateTimeColumn("ETD Manila")
        fldETDManila.FieldName = "fldETDManila"
        fldETDManila.ReadOnly = True
        fldETDManila.Width = 150
        fldETDManila.Format = DateTimePickerFormat.Custom
        fldETDManila.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETDManila)
        gvData.Columns("fldETDManila").FormatString = "{0:MMM dd, yyyy}"

        Dim fldETADestination As New GridViewDateTimeColumn("ETA Destination")
        fldETADestination.FieldName = "fldETADestination"
        fldETADestination.ReadOnly = True
        fldETADestination.Width = 170
        fldETADestination.Format = DateTimePickerFormat.Custom
        fldETADestination.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETADestination)
        gvData.Columns("fldETADestination").FormatString = "{0:MMM dd, yyyy}"

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.ReadOnly = True
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy hh:mm tt"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy hh:mm tt}"
        gvData.Columns("fldDateAdded").ExcelExportType = DisplayFormatType.LongDateTime
        gvData.Columns("fldDateAdded").ExcelExportFormatString = "{0:MMM dd, yyyy hh:mm tt}"

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.ReadOnly = True
        fldAddedBy.Width = 100
        gvData.Columns.Add(fldAddedBy)

        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub loadDropDown()

        'LOAD CUSTOMER

        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_SelectAllCustomers")

        Dim fldCustomerName As New GridViewTextBoxColumn("CUSROMER NAME")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 150
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        Dim fldCustomerCode As New GridViewTextBoxColumn("CODE")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        mcbCustomer.DataSource = dtCustomer
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim customerName As New FilterDescriptor()
        customerName.PropertyName = "fldCustomerName"
        customerName.Operator = FilterOperator.Contains
        mcbCustomer.EditorControl.MasterTemplate.FilterDescriptors.Add(customerName)

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT 
                                          fldId,
                                          fldETDFEAP,
                                          fldETDManila,
                                          fldETADestination,
                                          fldDateAdded,
                                          fldAddedBy,
                                          (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = tblShipmentCalendar.fldCustomer) AS customer                                          
                                          FROM tblShipmentCalendar ORDER BY fldETDFEAP")
    End Sub

    Private Sub FrmShipmentCalendar_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        bwLoadData.RunWorkerAsync()

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If BulletForMyValentine.isRW("fldModActualGroupAssignment") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbCustomer.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select customer properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbCustomer.Select()
            Exit Sub
        End If

        If KillSwitch.addShipCalendar(Convert.ToString(mcbCustomer.SelectedValue), dtpEtdFEAP.Value) Then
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
        Slipknot.dbAED("SP_DeleteShipCalendar")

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
    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldModActualGroupAssignment") = False Then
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

End Class
