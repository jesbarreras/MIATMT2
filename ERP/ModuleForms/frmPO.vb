Imports System.ComponentModel
Imports System.Runtime.Remoting
Imports MySql.Data.MySqlClient
Imports MySql.Data.Types
Imports Org.BouncyCastle.Ocsp
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class FrmPO

    Private myData As DataTable
    Private Sub FrmPO_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldPONo As New GridViewTextBoxColumn("PO Number")
        fldPONo.FieldName = "fldPONo"
        fldPONo.Width = 150
        gvData.Columns.Add(fldPONo)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 110
        gvData.Columns.Add(customer)

        Dim fldIssuedDate As New GridViewDateTimeColumn("Issued Date")
        fldIssuedDate.FieldName = "fldIssuedDate"
        fldIssuedDate.Width = 150
        fldIssuedDate.Format = DateTimePickerFormat.Custom
        fldIssuedDate.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldIssuedDate)
        gvData.Columns("fldIssuedDate").FormatString = "{0:MMM dd, yyyy}"

        Dim fldDestination As New GridViewTextBoxColumn("Destination")
        fldDestination.FieldName = "fldDestination"
        fldDestination.Width = 150
        gvData.Columns.Add(fldDestination)

        Dim fldETA As New GridViewDateTimeColumn("ETA")
        fldETA.FieldName = "fldETA"
        fldETA.Width = 150
        fldETA.Format = DateTimePickerFormat.Custom
        fldETA.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETA)
        gvData.Columns("fldETA").FormatString = "{0:MMM dd, yyyy}"

        Dim fldETDFEAP As New GridViewDateTimeColumn("ETD FEAP")
        fldETDFEAP.FieldName = "fldETDFEAP"
        fldETDFEAP.Width = 150
        fldETDFEAP.Format = DateTimePickerFormat.Custom
        fldETDFEAP.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETDFEAP)
        gvData.Columns("fldETDFEAP").FormatString = "{0:MMM dd, yyyy}"

        Dim fldVendorPIC As New GridViewTextBoxColumn("Vendor PIC")
        fldVendorPIC.FieldName = "fldVendorPIC"
        fldVendorPIC.Width = 150
        gvData.Columns.Add(fldVendorPIC)

        Dim fldTradeTerms As New GridViewTextBoxColumn("Trade Terms")
        fldTradeTerms.FieldName = "fldTradeTerms"
        fldTradeTerms.Width = 200
        gvData.Columns.Add(fldTradeTerms)

        Dim fldPaymentTerms As New GridViewTextBoxColumn("Payment Terms")
        fldPaymentTerms.FieldName = "fldPaymentTerms"
        fldPaymentTerms.Width = 200
        gvData.Columns.Add(fldPaymentTerms)

        Dim fldVendorCurrency As New GridViewTextBoxColumn("Vendor Currency")
        fldVendorCurrency.FieldName = "fldVendorCurrency"
        fldVendorCurrency.Width = 150
        gvData.Columns.Add(fldVendorCurrency)

        Dim fldNote As New GridViewTextBoxColumn("Note")
        fldNote.FieldName = "fldNote"
        fldNote.Width = 200
        gvData.Columns.Add(fldNote)

        Dim fldCompCode1 As New GridViewTextBoxColumn("Company Code")
        fldCompCode1.FieldName = "fldCompCode1"
        fldCompCode1.Width = 100
        gvData.Columns.Add(fldCompCode1)

        Dim fldCompName1 As New GridViewTextBoxColumn("Company Name")
        fldCompName1.FieldName = "fldCompName1"
        fldCompName1.Width = 200
        gvData.Columns.Add(fldCompName1)

        Dim fldPIC1 As New GridViewTextBoxColumn("PIC")
        fldPIC1.FieldName = "fldPIC1"
        fldPIC1.Width = 200
        gvData.Columns.Add(fldPIC1)

        Dim fldDept1 As New GridViewTextBoxColumn("Department")
        fldDept1.FieldName = "fldDept1"
        fldDept1.Width = 120
        gvData.Columns.Add(fldDept1)

        Dim fldGroup1 As New GridViewTextBoxColumn("Group")
        fldGroup1.FieldName = "fldGroup1"
        fldGroup1.Width = 150
        gvData.Columns.Add(fldGroup1)

        Dim fldAddress1 As New GridViewTextBoxColumn("Address")
        fldAddress1.FieldName = "fldAddress1"
        fldAddress1.Width = 200
        gvData.Columns.Add(fldAddress1)

        Dim fldTelNo1 As New GridViewTextBoxColumn("Tel No.")
        fldTelNo1.FieldName = "fldTelNo1"
        fldTelNo1.Width = 100
        gvData.Columns.Add(fldTelNo1)

        Dim fldFaxNo1 As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo1.FieldName = "fldFaxNo1"
        fldFaxNo1.Width = 100
        gvData.Columns.Add(fldFaxNo1)

        Dim fldCompCode2 As New GridViewTextBoxColumn("Company Code")
        fldCompCode2.FieldName = "fldCompCode2"
        fldCompCode2.Width = 100
        gvData.Columns.Add(fldCompCode2)

        Dim fldCompName2 As New GridViewTextBoxColumn("Company Name")
        fldCompName2.FieldName = "fldCompName2"
        fldCompName2.Width = 200
        gvData.Columns.Add(fldCompName2)

        Dim fldPIC2 As New GridViewTextBoxColumn("PIC")
        fldPIC2.FieldName = "fldPIC2"
        fldPIC2.Width = 200
        gvData.Columns.Add(fldPIC2)

        Dim fldDept2 As New GridViewTextBoxColumn("Department")
        fldDept2.FieldName = "fldDept2"
        fldDept2.Width = 120
        gvData.Columns.Add(fldDept2)

        Dim fldGroup2 As New GridViewTextBoxColumn("Group")
        fldGroup2.FieldName = "fldGroup2"
        fldGroup2.Width = 150
        gvData.Columns.Add(fldGroup2)

        Dim fldAddress2 As New GridViewTextBoxColumn("Address")
        fldAddress2.FieldName = "fldAddress2"
        fldAddress2.Width = 200
        gvData.Columns.Add(fldAddress2)

        Dim fldTelNo2 As New GridViewTextBoxColumn("Tel No.")
        fldTelNo2.FieldName = "fldTelNo2"
        fldTelNo2.Width = 100
        gvData.Columns.Add(fldTelNo2)

        Dim fldFaxNo2 As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo2.FieldName = "fldFaxNo2"
        fldFaxNo2.Width = 100
        gvData.Columns.Add(fldFaxNo2)

        Dim fldCheckCurrency As New GridViewTextBoxColumn("Checking Currency")
        fldCheckCurrency.FieldName = "fldCheckCurrency"
        fldCheckCurrency.Width = 150
        gvData.Columns.Add(fldCheckCurrency)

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

        Dim view As New ColumnGroupsViewDefinition()

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(0).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldId")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldPONo")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("customer")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldIssuedDate")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldDestination")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldETA")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldETDFEAP")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldVendorPIC")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldTradeTerms")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldPaymentTerms")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldVendorCurrency")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldNote")

        view.ColumnGroups.Add(New GridViewColumnGroup("SHIP TO"))
        view.ColumnGroups(1).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldCompCode1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldCompName1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldPIC1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldDept1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldGroup1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldAddress1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldTelNo1")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldFaxNo1")

        view.ColumnGroups.Add(New GridViewColumnGroup("BUYER"))
        view.ColumnGroups(2).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldCompCode2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldCompName2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldPIC2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldDept2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldGroup2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldAddress2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldTelNo2")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldFaxNo2")

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(3).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldCheckCurrency")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldDateAdded")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldAddedBy")

        gvData.ViewDefinition = view

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          *,
                                          (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = tblPOH.fldCustomer) AS customer
                                          FROM tblPOH")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmPO_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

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

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If BulletForMyValentine.isRW("fldModPO") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(frmAddPO) Then
            frmAddPO.Focus()
        Else
            frmAddPO.Show(Me)
        End If

    End Sub

    Private Sub cbbDeleteRecord_Click(sender As Object, e As EventArgs) Handles cbbDeleteRecord.Click

        If BulletForMyValentine.isRW("fldModPO") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then

            Dim poNo As String = Convert.ToString(gvData.CurrentRow.Cells("fldPONo").Value)

            Dim check As DataRow = Slipknot.rowSelectManual("SELECT fldID FROM tblItemPL WHERE fldPONumber = '" & poNo & "' LIMIT 1 ")

            If check IsNot Nothing Then
                RadMessageBox.Show("This PO is already used in packing list, you cannot delete this PO", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

                Exit Sub
            End If

            If RadMessageBox.Show("Are you sure want to delete the selected PO?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                If KillSwitch.deletePO(Convert.ToString(gvData.CurrentRow.Cells("fldPONo").Value)) Then

                    If bwLoadData.IsBusy = False Then
                        bwLoadData.RunWorkerAsync()
                    End If

                End If

            End If

        End If

    End Sub

    Private Sub cbbEditRecord_Click(sender As Object, e As EventArgs) Handles cbbEditRecord.Click

        If gvData.SelectedRows.Count > 0 Then

            If Slipknot.IsFormOpen(frmAddPO) Then
                frmAddPO.Focus()
            Else
                frmAddPO.txtID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
                frmAddPO.Show(Me)
            End If

        End If

    End Sub

    Private Sub cbbViewPO_Click(sender As Object, e As EventArgs) Handles cbbViewPO.Click

        If gvData.SelectedRows.Count > 0 Then

            'temp - Report Server
            'Slipknot.addReportParameter("parPONo", Convert.ToString(gvData.CurrentRow.Cells("fldPONo").Value))

            'reportType = "PO_MIA"

            'Dim frm As New FrmReport
            'frm.Show()

            publicText = Convert.ToString(gvData.CurrentRow.Cells("fldPONo").Value)

            reportType = "109"

            Dim frm As New FrmReport
            frm.Show()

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
End Class
