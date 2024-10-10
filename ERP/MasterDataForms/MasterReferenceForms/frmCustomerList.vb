Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export

Public Class FrmCustomerList

    Private colIndex As Integer
    Private ID As String
    Private Sub FrmCustomerList_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.ReadOnly = True
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldCustomerCode As New GridViewTextBoxColumn("Customer Name")
        fldCustomerCode.FieldName = "fldCustomerName"
        fldCustomerCode.ReadOnly = True
        fldCustomerCode.Width = 140
        gvData.Columns.Add(fldCustomerCode)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer Code")
        fldCustomerName.FieldName = "fldCustomerCode"
        fldCustomerName.ReadOnly = True
        fldCustomerName.Width = 160
        gvData.Columns.Add(fldCustomerName)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 250
        gvData.Columns.Add(fldDescription)

        Dim fldTIN As New GridViewTextBoxColumn("TIN")
        fldTIN.FieldName = "fldTIN"
        fldTIN.Width = 120
        gvData.Columns.Add(fldTIN)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 150
        gvData.Columns.Add(fldLocation)

        Dim fldETD1 As New GridViewComboBoxColumn("ETD FEAP")
        fldETD1.DataSource = New [String]() {"Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "Everyday", ""}
        fldETD1.FieldName = "fldETD1"
        fldETD1.Width = 160
        gvData.Columns.Add(fldETD1)

        Dim fldSched As New GridViewComboBoxColumn("Schedule")
        fldSched.DataSource = New [String]() {"Daily", "Weekly", "Bi-Weekly", "Monthly", "Bi-Monthly", ""}
        fldSched.FieldName = "fldSched"
        fldSched.Width = 150
        gvData.Columns.Add(fldSched)

        Dim fldETD2 As New GridViewDecimalColumn("ETD Manila")
        fldETD2.FieldName = "fldETD2"
        fldETD2.ShowUpDownButtons = False
        fldETD2.Width = 150
        gvData.Columns.Add(fldETD2)

        Dim fldETA As New GridViewDecimalColumn("ETA Destination")
        fldETA.FieldName = "fldETA"
        fldETA.ShowUpDownButtons = False
        fldETA.Width = 150
        gvData.Columns.Add(fldETA)

        Dim totalLeadtime As New GridViewDecimalColumn("Total Leadtime")
        totalLeadtime.FieldName = "totalLeadtime"
        totalLeadtime.ReadOnly = True
        totalLeadtime.Width = 150
        gvData.Columns.Add(totalLeadtime)

        Dim fldDestination As New GridViewTextBoxColumn("Destination")
        fldDestination.FieldName = "fldDestination"
        fldDestination.Width = 150
        gvData.Columns.Add(fldDestination)

        Dim fldTradeTerms As New GridViewTextBoxColumn("Trade Terms")
        fldTradeTerms.FieldName = "fldTradeTerms"
        fldTradeTerms.Width = 100
        gvData.Columns.Add(fldTradeTerms)

        Dim fldPaymentTerms As New GridViewTextBoxColumn("Payment Terms")
        fldPaymentTerms.FieldName = "fldPaymentTerms"
        fldPaymentTerms.Width = 120
        gvData.Columns.Add(fldPaymentTerms)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 150
        gvData.Columns.Add(fldBusinessType)

        Dim fldCountry As New GridViewTextBoxColumn("Country")
        fldCountry.FieldName = "fldCountry"
        fldCountry.Width = 100
        gvData.Columns.Add(fldCountry)

        Dim fldContactPerson As New GridViewTextBoxColumn("Contact Person")
        fldContactPerson.FieldName = "fldContactPerson"
        fldContactPerson.Width = 200
        gvData.Columns.Add(fldContactPerson)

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

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private myData As DataTable
    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelect("SP_SelectAllCustomers")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Slipknot.locateLastRow(gvData, ID, colIndex)
    End Sub

    Private Sub FrmCustomerList_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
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
        Slipknot.dbAED("SP_DeleteCustomer")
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

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        Slipknot.getCurrentRow(colIndex, ID, gvData)

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        Dim check As String = Slipknot.checkPermission(currentUser.Item("fldUsername"), "fldMRCustomerList")

        If check = "RW" Then

            If txtCustomerCode.Text.TrimStart.TrimEnd = String.Empty Then
                RadMessageBox.Show("Customer code. should not be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            If txtCustomerName.Text.TrimStart.TrimEnd = String.Empty Then
                RadMessageBox.Show("Customer name should not be empty", "WARNING", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            Slipknot.addParameter("parCustomerCode", txtCustomerCode.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parCustomerName", txtCustomerName.Text.TrimStart.TrimEnd)
            Slipknot.addParameter("parAddedBy", currentUser.Item("fldUsername"))

            If Slipknot.dbAED("SP_InsertCustomer") Then

                Slipknot.getCurrentRow(colIndex, ID, gvData)

                txtCustomerCode.Clear()
                txtCustomerName.Clear()

                txtCustomerCode.Focus()

                If bwLoadData.IsBusy = False Then
                    bwLoadData.RunWorkerAsync()
                End If
            End If

        Else

            Slapshock.NoAccessToFunctionMessage()
        End If

    End Sub

    Private Sub cbbDeleteRecord_Click(sender As Object, e As EventArgs) Handles cbbDeleteRecord.Click

        Dim check As String = Slipknot.checkPermission(currentUser.Item("fldUsername"), "fldMRCustomerList")

        If check = "RW" Then
            If gvData.SelectedRows.Count > 0 Then
                If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                    frmConfirmCode.ShowDialog()

                    If confirmCode Then
                        confirmCode = False

                        If bwOperation.IsBusy = False Then
                            bwOperation.RunWorkerAsync()
                        End If
                    End If
                End If
            End If
        Else
            Slapshock.NoAccessToFunctionMessage()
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

    Private Sub cbbExportData_Click(sender As Object, e As EventArgs) Handles cbbExportData.Click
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

    'Private Sub gvData_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvData.CellEndEdit

    '    Dim id As String = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
    '    Dim desc As String = Convert.ToString(gvData.CurrentRow.Cells("fldDescription").Value)
    '    Dim location As String = Convert.ToString(gvData.CurrentRow.Cells("fldLocation").Value)
    '    Dim etdFEAP As String = Convert.ToString(gvData.CurrentRow.Cells("fldETD1").Value)
    '    Dim sched As String = Convert.ToString(gvData.CurrentRow.Cells("fldSched").Value)
    '    Dim etdManila As Integer = Convert.ToInt32(gvData.CurrentRow.Cells("fldETD2").Value)
    '    Dim eta As Integer = Convert.ToInt32(gvData.CurrentRow.Cells("fldETA").Value)
    '    Dim destination As String = Convert.ToString(gvData.CurrentRow.Cells("fldDestination").Value)

    '    KillSwitch.updateCustomer(id, desc, location, etdFEAP, sched, etdManila, eta, destination)

    'End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As UI.CellFormattingEventArgs) Handles gvData.CellFormatting

        Try
            e.CellElement.RowInfo.Cells("totalLeadtime").Value = Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldETD2").Value) + Convert.ToDecimal(e.CellElement.RowInfo.Cells("fldETA").Value)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub cbbEdit_Click(sender As Object, e As EventArgs) Handles cbbEdit.Click

        If gvData.SelectedRows.Count > 0 Then

            Dim check As String = Slipknot.checkPermission(currentUser.Item("fldUsername"), "fldMRCustomerList")

            If check = "RW" Then

                Dim id As String = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

                If Slipknot.IsFormOpen(FrmEditCustomer) Then
                    FrmEditCustomer.Focus()
                Else
                    FrmEditCustomer.txtId.Text = id
                    FrmEditCustomer.Show(Me)
                End If

            Else
                Slapshock.NoAccessToFunctionMessage()
            End If

        End If

    End Sub
End Class
