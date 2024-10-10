Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator
Imports Telerik.WinControls.UI.Export

Public Class FrmBudgetDemandSource

    Private myData As DataTable
    Private Sub FrmBudgetDemandSource_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
        fldName.Width = 300
        gvData.Columns.Add(fldName)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 150
        gvData.Columns.Add(customer)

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
        gvData.MultiSelect = False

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
                                          *,
                                          (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = tblPPDSH.fldCustomer LIMIT 1) AS customer
                                          FROM tblPPDSH")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmBudgetDemandSource_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If BulletForMyValentine.isRW("fldModBudgetReference") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(frmAddDemandSource) Then
            frmAddDemandSource.Focus()
        Else
            frmAddDemandSource.Show(Me)
        End If

    End Sub

    Private Sub cbbEdit_Click(sender As Object, e As EventArgs) Handles cbbEdit.Click

        If BulletForMyValentine.isRW("fldModBudgetReference") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then

            If Slipknot.IsFormOpen(frmAddDemandSource) Then
                frmAddDemandSource.Focus()
            Else
                frmAddDemandSource.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
                frmAddDemandSource.Show(Me)
            End If

        End If

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldModBudgetReference") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                If KillSwitch.deleteDemandSource(gvData.CurrentRow.Cells("fldId").Value) Then
                    If bwLoadData.IsBusy = False Then
                        bwLoadData.RunWorkerAsync()
                    End If
                End If

            End If
        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbGroupings_Click(sender As Object, e As EventArgs) Handles cbbGroupings.Click

        If Slipknot.IsFormOpen(FrmDemandGroup) Then
            FrmDemandGroup.Focus()
        Else
            FrmDemandGroup.Show(Me)
        End If

    End Sub
End Class
