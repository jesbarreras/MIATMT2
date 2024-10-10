Imports Telerik.WinControls.UI
Imports System.ComponentModel
Imports Telerik.WinControls
Imports System.Text.RegularExpressions
Imports System.Data
Imports Telerik.WinForms.Controls.Spreadsheet.Dialogs
Imports Telerik.WinControls.UI.Export

Public Class FrmInvoice
    Private myData As DataTable = Nothing

    Private dtpFrom As New RadDateTimePicker
    Private dtpTo As New RadDateTimePicker
    Private Sub FrmInvoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        cbhFrom.HostedItem = dtpFrom.DateTimePickerElement
        cbhTo.HostedItem = dtpTo.DateTimePickerElement

        dtpFrom.Format = DateTimePickerFormat.Custom
        dtpFrom.CustomFormat = "MMM dd, yyyy"

        dtpTo.Format = DateTimePickerFormat.Custom
        dtpTo.CustomFormat = "MMM dd, yyyy"

        dtpFrom.Value = New Date(Now.Year, Now.Month, 1)
        dtpTo.Value = New Date(Now.Year, Now.Month, DateTime.DaysInMonth(Now.Year, Now.Month))

        readyGrid()

    End Sub

    Private Sub readyGrid()

        Dim fldID As New GridViewDecimalColumn("ID")
        fldID.FieldName = "fldID"
        fldID.IsVisible = False
        gvData.Columns.Add(fldID)

        Dim fldPLID As New GridViewDecimalColumn("PLID")
        fldPLID.FieldName = "fldPLID"
        fldPLID.IsVisible = False
        gvData.Columns.Add(fldPLID)

        Dim fldInvoiceNo As New GridViewTextBoxColumn("Invoice No.")
        fldInvoiceNo.FieldName = "fldInvoiceNo"
        fldInvoiceNo.Width = 120
        gvData.Columns.Add(fldInvoiceNo)

        Dim fldInvoiceDate As New GridViewDateTimeColumn("Invoice Date")
        fldInvoiceDate.FieldName = "fldInvoiceDate"
        fldInvoiceDate.Width = 150
        fldInvoiceDate.Format = DateTimePickerFormat.Custom
        fldInvoiceDate.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldInvoiceDate)
        gvData.Columns("fldInvoiceDate").FormatString = "{0:MMM dd, yyyy}"

        Dim fldTriangularTrade As New GridViewCheckBoxColumn("Triangular Trade")
        fldTriangularTrade.FieldName = "fldTriangularTrade"
        fldTriangularTrade.Width = 150
        gvData.Columns.Add(fldTriangularTrade)

        Dim shippedTo As New GridViewTextBoxColumn("Customer")
        shippedTo.FieldName = "shippedTo"
        shippedTo.Width = 100
        gvData.Columns.Add(shippedTo)

        Dim fldShippedToCompName As New GridViewTextBoxColumn("Company Name")
        fldShippedToCompName.FieldName = "fldShippedToCompName"
        fldShippedToCompName.Width = 200
        gvData.Columns.Add(fldShippedToCompName)

        Dim fldShippedToPIC As New GridViewTextBoxColumn("PIC")
        fldShippedToPIC.FieldName = "fldShippedToPIC"
        fldShippedToPIC.Width = 120
        gvData.Columns.Add(fldShippedToPIC)

        Dim fldShippedToDept As New GridViewTextBoxColumn("Department")
        fldShippedToDept.FieldName = "fldShippedToDept"
        fldShippedToDept.Width = 150
        gvData.Columns.Add(fldShippedToDept)

        Dim fldShippedToAddress As New GridViewTextBoxColumn("Address")
        fldShippedToAddress.FieldName = "fldShippedToAddress"
        fldShippedToAddress.Width = 170
        gvData.Columns.Add(fldShippedToAddress)

        Dim fldShippedToTelNo As New GridViewTextBoxColumn("Tel. No.")
        fldShippedToTelNo.FieldName = "fldShippedToTelNo"
        fldShippedToTelNo.Width = 100
        gvData.Columns.Add(fldShippedToTelNo)

        Dim fldShippedToFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldShippedToFaxNo.FieldName = "fldShippedToFaxNo"
        fldShippedToFaxNo.Width = 100
        gvData.Columns.Add(fldShippedToFaxNo)

        Dim soldTo As New GridViewTextBoxColumn("Customer")
        soldTo.FieldName = "soldTo"
        soldTo.Width = 100
        gvData.Columns.Add(soldTo)

        Dim fldSoldToCompName As New GridViewTextBoxColumn("Company Name")
        fldSoldToCompName.FieldName = "fldSoldToCompName"
        fldSoldToCompName.Width = 200
        gvData.Columns.Add(fldSoldToCompName)

        Dim fldSoldToPIC As New GridViewTextBoxColumn("PIC")
        fldSoldToPIC.FieldName = "fldSoldToPIC"
        fldSoldToPIC.Width = 120
        gvData.Columns.Add(fldSoldToPIC)

        Dim fldSoldToDept As New GridViewTextBoxColumn("Department")
        fldSoldToDept.FieldName = "fldSoldToDept"
        fldSoldToDept.Width = 150
        gvData.Columns.Add(fldSoldToDept)

        Dim fldSoldToAddress As New GridViewTextBoxColumn("Address")
        fldSoldToAddress.FieldName = "fldSoldToAddress"
        fldSoldToAddress.Width = 170
        gvData.Columns.Add(fldSoldToAddress)

        Dim fldSoldToTelNo As New GridViewTextBoxColumn("Tel. No.")
        fldSoldToTelNo.FieldName = "fldSoldToTelNo"
        fldSoldToTelNo.Width = 100
        gvData.Columns.Add(fldSoldToTelNo)

        Dim fldSoldToFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldSoldToFaxNo.FieldName = "fldSoldToFaxNo"
        fldSoldToFaxNo.Width = 100
        gvData.Columns.Add(fldSoldToFaxNo)

        Dim fldETDManila As New GridViewDateTimeColumn("ETD Manila")
        fldETDManila.FieldName = "fldETDManila"
        fldETDManila.Width = 100
        fldETDManila.Format = DateTimePickerFormat.Custom
        fldETDManila.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETDManila)
        gvData.Columns("fldETDManila").FormatString = "{0:MMM dd, yyyy}"

        Dim fldETDFEAP As New GridViewDateTimeColumn("ETD FEAP")
        fldETDFEAP.FieldName = "fldETDFEAP"
        fldETDFEAP.Width = 100
        fldETDFEAP.Format = DateTimePickerFormat.Custom
        fldETDFEAP.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETDFEAP)
        gvData.Columns("fldETDFEAP").FormatString = "{0:MMM dd, yyyy}"

        Dim fldATACustomer As New GridViewDateTimeColumn("ATA Customer")
        fldATACustomer.FieldName = "fldATACustomer"
        fldATACustomer.Width = 100
        fldATACustomer.Format = DateTimePickerFormat.Custom
        fldATACustomer.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldATACustomer)
        gvData.Columns("fldATACustomer").FormatString = "{0:MMM dd, yyyy}"

        Dim fldETACustomer As New GridViewDateTimeColumn("ETA Customer")
        fldETACustomer.FieldName = "fldETACustomer"
        fldETACustomer.Width = 100
        fldETACustomer.Format = DateTimePickerFormat.Custom
        fldETACustomer.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldETACustomer)
        gvData.Columns("fldETACustomer").FormatString = "{0:MMM dd, yyyy}"

        Dim fldDRNo As New GridViewTextBoxColumn("DR No.")
        fldDRNo.FieldName = "fldDRNo"
        fldDRNo.Width = 100
        gvData.Columns.Add(fldDRNo)

        Dim fldPONo As New GridViewTextBoxColumn("PO No.")
        fldPONo.FieldName = "fldPONo"
        fldPONo.Width = 100
        gvData.Columns.Add(fldPONo)

        Dim fldPCNo As New GridViewTextBoxColumn("PC No.")
        fldPCNo.FieldName = "fldPCNo"
        fldPCNo.Width = 100
        gvData.Columns.Add(fldPCNo)

        Dim fldTerms As New GridViewTextBoxColumn("Payment Terms")
        fldTerms.FieldName = "fldTerms"
        fldTerms.Width = 120
        gvData.Columns.Add(fldTerms)

        Dim fldFreightTerms As New GridViewTextBoxColumn("Freight Terms")
        fldFreightTerms.FieldName = "fldFreightTerms"
        fldFreightTerms.Width = 120
        gvData.Columns.Add(fldFreightTerms)

        Dim fldTradeTerms As New GridViewTextBoxColumn("Trade Terms")
        fldTradeTerms.FieldName = "fldTradeTerms"
        fldTradeTerms.Width = 120
        gvData.Columns.Add(fldTradeTerms)

        Dim fldFreightCondition As New GridViewTextBoxColumn("Freight Condition")
        fldFreightCondition.FieldName = "fldFreightCondition"
        fldFreightCondition.Width = 120
        gvData.Columns.Add(fldFreightCondition)

        Dim fldNoOfDays As New GridViewDecimalColumn("No. of Days")
        fldNoOfDays.FieldName = "fldNoOfDays"
        fldNoOfDays.Width = 100
        gvData.Columns.Add(fldNoOfDays)

        Dim fldCurrency As New GridViewTextBoxColumn("Currency")
        fldCurrency.FieldName = "fldCurrency"
        fldCurrency.Width = 100
        gvData.Columns.Add(fldCurrency)

        Dim fldForex As New GridViewDecimalColumn("Forex (JPY)")
        fldForex.FieldName = "fldForex"
        fldForex.Width = 100
        gvData.Columns.Add(fldForex)

        Dim fldForexUSD As New GridViewDecimalColumn("Forex (USD)")
        fldForexUSD.FieldName = "fldForexUSD"
        fldForexUSD.Width = 100
        gvData.Columns.Add(fldForexUSD)

        Dim fldShipVia As New GridViewTextBoxColumn("Shipped Via")
        fldShipVia.FieldName = "fldShipVia"
        fldShipVia.Width = 100
        gvData.Columns.Add(fldShipVia)

        Dim fldSailingOnOrAbout As New GridViewDateTimeColumn("Sailing on or About")
        fldSailingOnOrAbout.FieldName = "fldSailingOnOrAbout"
        fldSailingOnOrAbout.Width = 150
        fldSailingOnOrAbout.Format = DateTimePickerFormat.Custom
        fldSailingOnOrAbout.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldSailingOnOrAbout)
        gvData.Columns("fldSailingOnOrAbout").FormatString = "{0:MMM dd, yyyy}"

        Dim fldInvoiceUOM As New GridViewTextBoxColumn("UOM")
        fldInvoiceUOM.FieldName = "fldInvoiceUOM"
        fldInvoiceUOM.Width = 80
        gvData.Columns.Add(fldInvoiceUOM)

        Dim fldNoOfPackages As New GridViewTextBoxColumn("No. of Packages")
        fldNoOfPackages.FieldName = "fldNoOfPackages"
        fldNoOfPackages.Width = 120
        gvData.Columns.Add(fldNoOfPackages)

        Dim fldPackingStyle As New GridViewTextBoxColumn("Packing Style")
        fldPackingStyle.FieldName = "fldPackingStyle"
        fldPackingStyle.Width = 120
        gvData.Columns.Add(fldPackingStyle)

        Dim fldAccountNo As New GridViewTextBoxColumn("Account No.")
        fldAccountNo.FieldName = "fldAccountNo"
        fldAccountNo.Width = 120
        gvData.Columns.Add(fldAccountNo)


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

        gvData.TableElement.RowHeight = 25

        Dim view As New ColumnGroupsViewDefinition()

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(0).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldID")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldPLID")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldInvoiceNo")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldInvoiceDate")
        view.ColumnGroups(0).Rows(0).ColumnNames.Add("fldTriangularTrade")

        view.ColumnGroups.Add(New GridViewColumnGroup("SHIP TO / DELIVER TO"))
        view.ColumnGroups(1).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("shippedTo")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShippedToCompName")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShippedToPIC")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShippedToDept")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShippedToAddress")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShippedToTelNo")
        view.ColumnGroups(1).Rows(0).ColumnNames.Add("fldShippedToFaxNo")

        view.ColumnGroups.Add(New GridViewColumnGroup("SOLD TO"))
        view.ColumnGroups(2).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("soldTo")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldSoldToCompName")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldSoldToPIC")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldSoldToDept")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldSoldToAddress")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldSoldToTelNo")
        view.ColumnGroups(2).Rows(0).ColumnNames.Add("fldSoldToFaxNo")

        view.ColumnGroups.Add(New GridViewColumnGroup(""))
        view.ColumnGroups(3).Rows.Add(New GridViewColumnGroupRow())
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldETDManila")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldETDFEAP")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldATACustomer")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldETACustomer")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldDRNo")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldPONo")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldPCNo")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldTerms")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldFreightTerms")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldTradeTerms")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldFreightCondition")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldNoOfDays")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldCurrency")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldForex")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldForexUSD")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldShipVia")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldSailingOnOrAbout")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldInvoiceUOM")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldNoOfPackages")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldPackingStyle")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldAccountNo")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldDateAdded")
        view.ColumnGroups(3).Rows(0).ColumnNames.Add("fldAddedBy")

        gvData.ViewDefinition = view

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          *,
                                          (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldShippedTo) AS shippedTo,
                                          (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldSoldTo) AS soldTo
                                          FROM tblInvoice T0 WHERE T0.fldInvoiceDate BETWEEN '" & dtpFrom.Value.ToString("yyyy-MM-dd") & "' AND '" & dtpTo.Value.ToString("yyyy-MM-dd") & "'")

        'Dim joint = (From T0 In myData.AsEnumerable
        '             Select New With {
        '                     .fldID = T0("fldID"),
        '                     .fldPLID = T0("fldPLID"),
        '                     .fldInvoiceNo = T0("fldInvoiceNo"),
        '                     .fldInvoiceDate = Convert.ToDateTime(T0("fldInvoiceDate")),
        '                     .fldCustomer = T0("fldCustomer"),
        '                     .fldActivity = T0("fldActivity"),
        '                     .fldDescription = T0("fldDescription"),
        '                     .fldTriangularTrade = T0("fldTriangularTrade"),
        '                     .fldShippedTo = T0("fldShippedTo"),
        '                     .fldShippedToCompName = T0("fldShippedToCompName"),
        '                     .fldShippedToPIC = T0("fldShippedToPIC"),
        '                     .fldShippedToDept = T0("fldShippedToDept"),
        '                     .fldShippedToAddress = T0("fldShippedToAddress"),
        '                     .fldShippedToTelNo = T0("fldShippedToTelNo"),
        '                     .fldShippedToFaxNo = T0("fldShippedToFaxNo"),
        '                     .fldSoldTo = T0("fldSoldTo"),
        '                     .fldSoldToCompName = T0("fldSoldToCompName"),
        '                     .fldSoldToPIC = T0("fldSoldToPIC"),
        '                     .fldSoldToDept = T0("fldSoldToDept"),
        '                     .fldSoldToAddress = T0("fldSoldToAddress"),
        '                     .fldSoldToTelNo = T0("fldSoldToTelNo"),
        '                     .fldSoldToFaxNo = T0("fldSoldToFaxNo"),
        '                     .fldETDFEAP = T0("fldETDFEAP"),
        '                     .fldATDFEAP = T0("fldATDFEAP"),
        '                     .fldETDManila = T0("fldETDManila"),
        '                     .fldATDManila = T0("fldATDManila"),
        '                     .fldATACustomer = T0("fldATACustomer"),
        '                     .fldETACustomer = T0("fldETACustomer"),
        '                     .fldDRNo = T0("fldDRNo"),
        '                     .fldPONo = T0("fldPONo"),
        '                     .fldPCNo = T0("fldPCNo"),
        '                     .fldTerms = T0("fldTerms"),
        '                     .fldFreightTerms = T0("fldFreightTerms"),
        '                     .fldTradeTerms = T0("fldTradeTerms"),
        '                     .fldFreightCondition = T0("fldFreightCondition"),
        '                     .fldNoOfDays = T0("fldNoOfDays"),
        '                     .fldCurrency = T0("fldCurrency"),
        '                     .fldForex = T0("fldForex"),
        '                     .fldForexUSD = T0("fldForexUSD"),
        '                     .fldShipVia = T0("fldShipVia"),
        '                     .fldSailingOnOrAbout = T0("fldSailingOnOrAbout"),
        '                     .fldInvoiceUOM = T0("fldInvoiceUOM"),
        '                     .fldNoOfPackages = T0("fldNoOfPackages"),
        '                     .fldPackingStyle = T0("fldPackingStyle"),
        '                     .fldRemarks = T0("fldRemarks"),
        '                     .fldPreparedBy = T0("fldPreparedBy"),
        '                     .fldCheckedBy = T0("fldCheckedBy"),
        '                     .fldNotedBy = T0("fldNotedBy"),
        '                     .fldApprovedBy = T0("fldApprovedBy"),
        '                     .fldBIRReferenceID = T0("fldBIRReferenceID"),
        '                     .fldAccountNo = T0("fldAccountNo"),
        '                     .fldDateAdded = T0("fldDateAdded"),
        '                     .fldAddedBy = T0("fldAddedBy")
        '                 }).ToList

        'myData = Slipknot.convertToDatatable(joint)

    End Sub

    Private Sub bwLoadData_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwLoadData.ProgressChanged

        If e.ProgressPercentage = 0 Then
            RadProgressBarElement1.Text = "Preparing..."
        ElseIf e.ProgressPercentage = 100 Then
            RadProgressBarElement1.Text = "Done"
        Else
            RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        End If

        RadProgressBarElement1.Value1 = e.ProgressPercentage

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted

        gvData.DataSource = myData

    End Sub

    Private Sub cbbAddItem_Click(sender As Object, e As EventArgs) Handles cbbEditInvoice.Click

        If gvData.SelectedRows.Count > 0 Then

            If Slipknot.IsFormOpen(FrmCreateInvoice) Then
                FrmCreateInvoice.Focus()
            Else

                If Convert.ToBoolean(gvData.CurrentRow.Cells("fldTriangularTrade").Value) = False Then
                    FrmCreateInvoice.txtType.Text = 1
                Else
                    FrmCreateInvoice.txtType.Text = 2
                End If

                FrmCreateInvoice.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldInvoiceNo").Value)
                FrmCreateInvoice.Show(Me)

            End If

        End If

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldModInvoice") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("It will also delete all items under this invoice, are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                Dim id As String = Convert.ToString(gvData.CurrentRow.Cells("fldInvoiceNo").Value)

                Slipknot.addParameter("IDArray", id)
                If Slipknot.dbAED("SP_P_DeleteInvoice") Then

                    If bwLoadData.IsBusy = False Then
                        bwLoadData.RunWorkerAsync()
                    End If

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

            id += "," & Convert.ToString(rows(i).Cells("fldID").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwOperation.ReportProgress(Convert.ToInt32(percent))

        Next

        Slipknot.addParameter("IDArray", id)
        Slipknot.dbAED("SP_P_DeleteInvoice")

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

    'Private Sub cbbReport_Click(sender As Object, e As EventArgs) Handles cbbReport.Click
    '    Dim reportSelector As New FrmSalesInvoiceReportSelector
    '    reportSelector.ShowDialog(Me)
    'End Sub

    Private Sub miEnableFiltering_Click(sender As Object, e As EventArgs) Handles miEnableFiltering.Click
        If miEnableFiltering.IsChecked Then
            gvData.EnableFiltering = True
            gvData.MasterTemplate.ShowHeaderCellButtons = True
            gvData.MasterTemplate.ShowFilteringRow = True
        Else
            gvData.EnableFiltering = False
            gvData.MasterTemplate.ShowHeaderCellButtons = False
            gvData.MasterTemplate.ShowFilteringRow = False
        End If
    End Sub

    Private Sub miEnableGrouping_Click(sender As Object, e As EventArgs) Handles miEnableGrouping.Click
        If miEnableGrouping.IsChecked Then
            gvData.ShowGroupPanel = True
        Else
            gvData.ShowGroupPanel = False
        End If
    End Sub

    Private Sub gvData_ContextMenuOpening(sender As Object, e As ContextMenuOpeningEventArgs) Handles gvData.ContextMenuOpening

        'Dim cell As GridDataCellElement = TryCast(e.ContextMenuProvider, GridDataCellElement)

        'If cell Is Nothing Then
        '    Return
        'End If

        'e.ContextMenu = cmActionChooser.DropDown

    End Sub

    Private Sub miCopy_Click(sender As Object, e As EventArgs) Handles miCopy.Click
        Dim selectionMode As GridViewSelectionMode = Me.gvData.SelectionMode
        Me.gvData.SelectionMode = GridViewSelectionMode.CellSelect
        Me.gvData.CurrentRow.Cells(Me.gvData.CurrentColumn.Name).IsSelected = True
        Me.gvData.Copy()
        Me.gvData.SelectionMode = selectionMode
        Me.gvData.CurrentRow.IsSelected = True
    End Sub

    Private Sub miGenerateInvoice_Click(sender As Object, e As EventArgs) Handles miGenerateInvoice.Click

        Try

            reportType = "INVOICE"

            publicText = gvData.CurrentRow.Cells("fldID").Value

            Dim frm As New FrmReport
            FrmReport.Show()

        Catch ex As Exception

            RadMessageBox.Show(Me, ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)

        End Try

    End Sub

    Private Sub miViewItems_Click(sender As Object, e As EventArgs) Handles miViewItems.Click

        Try

            Dim invoiceID As Int64 = gvData.CurrentRow.Cells("fldID").Value

            Dim viewForm As New FrmViewInvoiceItem
            viewForm.ShowDialog(invoiceID)

        Catch ex As Exception

            RadMessageBox.Show(Me, ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)

        End Try

    End Sub

    Private Sub miEditInvoice_Click(sender As Object, e As EventArgs) Handles miEditInvoice.Click

        Try

            Dim invoiceID As Int64 = gvData.CurrentRow.Cells("fldID").Value

            Dim editForm As New FrmEditInvoice
            editForm.ShowDialog(invoiceID)
            If editForm.Saved Then
                If bwLoadData.IsBusy = False Then
                    bwLoadData.RunWorkerAsync()
                End If
            End If

        Catch ex As Exception

            RadMessageBox.Show(Me, ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Error)

        End Try

    End Sub

    Private Sub gvData_CommandCellClick(ByVal sender As Object, ByVal e As GridViewCellEventArgs)
        If TypeOf e.Column Is GridViewCommandColumn Then

            If gvData.CurrentCell.ColumnInfo.FieldName = "fldInvoice" Then

                reportType = "INVOICE"

                publicText = gvData.CurrentRow.Cells("fldID").Value

                Dim frm As New FrmReport
                frm.Show()

            ElseIf gvData.CurrentCell.ColumnInfo.FieldName = "fldItems" Then

                Dim invoiceID As Int64 = gvData.CurrentRow.Cells("fldID").Value

                Dim viewForm As New FrmViewInvoiceItem
                viewForm.ShowDialog(invoiceID)

            End If
        End If
    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As UI.CellFormattingEventArgs) Handles gvData.CellFormatting

        'If e.CellElement.ColumnInfo.FieldName = "fldETDFEAP" OrElse
        '    e.CellElement.ColumnInfo.FieldName = "fldETDManila" OrElse
        '    e.CellElement.ColumnInfo.FieldName = "fldATDFEAP" OrElse
        '    e.CellElement.ColumnInfo.FieldName = "fldATDManila" OrElse
        '    e.CellElement.ColumnInfo.FieldName = "fldATACustomer" Then
        '    If e.CellElement.Value = #0001-01-01# Then
        '        e.CellElement.ForeColor = Color.Transparent
        '    Else
        '        e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        '    End If
        'Else
        '    e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
        'End If

    End Sub

    Public Shared Function ConvertToDatatable(Of T)(ByVal data As IList(Of T)) As DataTable
        Dim properties As PropertyDescriptorCollection = TypeDescriptor.GetProperties(GetType(T))
        Dim table As DataTable = New DataTable()
        For Each prop As PropertyDescriptor In properties
            table.Columns.Add(prop.Name, prop.PropertyType)
        Next

        For Each item As T In data
            Dim row As DataRow = table.NewRow()
            For Each prop As PropertyDescriptor In properties
                row(prop.Name) = If(prop.GetValue(item), DBNull.Value)
            Next

            table.Rows.Add(row)
        Next

        Return table
    End Function

    'Private Sub SetUpColumns()

    '    Dim fldID As New GridViewDecimalColumn("ID") With {
    '        .FieldName = "fldID",
    '        .MinWidth = 80,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldID)

    '    Dim fldInvoice As New GridViewCommandColumn("INVOICE") With {
    '        .FieldName = "fldInvoice",
    '        .DefaultText = "View",
    '        .UseDefaultText = True,
    '        .IsPinned = True,
    '        .TextAlignment = ContentAlignment.MiddleCenter,
    '        .MinWidth = 80,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldInvoice)

    '    Dim fldItems As New GridViewCommandColumn("ITEM/S") With {
    '        .FieldName = "fldItems",
    '        .DefaultText = "View",
    '        .UseDefaultText = True,
    '        .IsPinned = True,
    '        .TextAlignment = ContentAlignment.MiddleCenter,
    '        .MinWidth = 80,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldItems)

    '    Dim fldInvoiceNo As New GridViewDecimalColumn("INVOICE NO") With {
    '        .FieldName = "fldInvoiceNo",
    '        .MinWidth = 120,
    '        .IsPinned = True,
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldInvoiceNo)

    '    Dim fldCustomer As New GridViewTextBoxColumn("CUSTOMER") With {
    '        .FieldName = "fldCustomer",
    '        .MinWidth = 100,
    '        .TextAlignment = ContentAlignment.MiddleCenter,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldCustomer)

    '    Dim fldCustomerName As New GridViewTextBoxColumn("CUSTOMER") With {
    '        .FieldName = "fldCustomerName",
    '        .MinWidth = 120,
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldCustomerName)

    '    Dim fldActivity As New GridViewTextBoxColumn("ACTIVITY") With {
    '        .FieldName = "fldActivity",
    '        .MinWidth = 120,
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldActivity)

    '    Dim fldDescription As New GridViewTextBoxColumn("DESCRIPTION") With {
    '        .FieldName = "fldDescription",
    '        .MinWidth = 150,
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldDescription)

    '    Dim fldInvoiceDate As New GridViewDateTimeColumn("INVOICE DATE") With {
    '        .FieldName = "fldInvoiceDate",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldInvoiceDate)
    '    gvData.Columns("fldInvoiceDate").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldETDFEAP As New GridViewDateTimeColumn("ETD FEAP") With {
    '        .FieldName = "fldETDFEAP",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldETDFEAP)
    '    gvData.Columns("fldETDFEAP").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldATDFEAP As New GridViewDateTimeColumn("ATD FEAP") With {
    '        .FieldName = "fldATDFEAP",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldATDFEAP)
    '    gvData.Columns("fldATDFEAP").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldETDManila As New GridViewDateTimeColumn("ETD MNL") With {
    '        .FieldName = "fldETDManila",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldETDManila)
    '    gvData.Columns("fldETDManila").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldATDManila As New GridViewDateTimeColumn("ATD MNL") With {
    '        .FieldName = "fldATDManila",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldATDManila)
    '    gvData.Columns("fldATDManila").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldATACustomer As New GridViewDateTimeColumn("ATA CUSTOMER") With {
    '        .FieldName = "fldATACustomer",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldATACustomer)
    '    gvData.Columns("fldATACustomer").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldDRNo As New GridViewTextBoxColumn("DR NO") With {
    '        .FieldName = "fldDRNo",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldDRNo)

    '    Dim fldPONo As New GridViewTextBoxColumn("PO NO") With {
    '        .FieldName = "fldPONo",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldPONo)

    '    Dim fldPCNo As New GridViewTextBoxColumn("PC NO") With {
    '        .FieldName = "fldPCNo",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldPCNo)

    '    Dim fldSoldTo As New GridViewDecimalColumn("SOLD TO") With {
    '        .FieldName = "fldSoldTo",
    '        .Width = 80,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldSoldTo)

    '    Dim fldSoldToName As New GridViewTextBoxColumn("SOLD TO") With {
    '        .FieldName = "fldSoldToName",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldSoldToName)

    '    Dim fldShippedTo As New GridViewDecimalColumn("SHIPPED TO") With {
    '        .FieldName = "fldShippedTo",
    '        .Width = 80,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldShippedTo)

    '    Dim fldShippedToName As New GridViewTextBoxColumn("SHIPPED TO") With {
    '        .FieldName = "fldShippedToName",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldShippedToName)

    '    Dim fldTerms As New GridViewTextBoxColumn("TERMS") With {
    '        .FieldName = "fldTerms",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldTerms)

    '    Dim fldCurrency As New GridViewTextBoxColumn("CURRENCY") With {
    '        .FieldName = "fldCurrency",
    '        .MinWidth = 100,
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldCurrency)

    '    Dim fldForex As New GridViewDecimalColumn("FOREX") With {
    '        .FieldName = "fldForex",
    '        .MinWidth = 100,
    '        .TextAlignment = ContentAlignment.MiddleRight,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldForex)

    '    Dim fldForexUSD As New GridViewDecimalColumn("FOREX (USD)") With {
    '        .FieldName = "fldForexUSD",
    '        .MinWidth = 100,
    '        .TextAlignment = ContentAlignment.MiddleRight,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldForexUSD)

    '    Dim fldShipVia As New GridViewTextBoxColumn("SHIP VIA") With {
    '        .FieldName = "fldShipVia",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldShipVia)

    '    Dim fldSailingOnOrAbout As New GridViewDateTimeColumn("SAILING ON OR ABOUT") With {
    '        .FieldName = "fldSailingOnOrAbout",
    '        .MinWidth = 150,
    '        .Format = DateTimePickerFormat.Custom,
    '        .CustomFormat = "MMM dd, yyyy",
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldSailingOnOrAbout)
    '    gvData.Columns("fldSailingOnOrAbout").FormatString = "{0:MMM dd, yyyy}"

    '    Dim fldFreightTerms As New GridViewTextBoxColumn("FREIGHT TERMS") With {
    '        .FieldName = "fldFreightTerms",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldFreightTerms)

    '    Dim fldFreightCondition As New GridViewTextBoxColumn("FREIGHT CONDITION") With {
    '        .FieldName = "fldFreightCondition",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldFreightCondition)

    '    Dim fldNoOfPackages As New GridViewTextBoxColumn("NO OF PACKAGES") With {
    '        .FieldName = "fldNoOfPackages",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldNoOfPackages)

    '    Dim fldRemarks As New GridViewTextBoxColumn("REMARKS") With {
    '        .FieldName = "fldRemarks",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldRemarks)

    '    Dim fldInvoiceUOM As New GridViewTextBoxColumn("UOM") With {
    '        .FieldName = "fldInvoiceUOM",
    '        .MinWidth = 100,
    '        .TextAlignment = ContentAlignment.MiddleCenter
    '    }
    '    gvData.Columns.Add(fldInvoiceUOM)

    '    Dim fldPreparedBy As New GridViewTextBoxColumn("PREPARED BY") With {
    '        .FieldName = "fldPreparedBy",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldPreparedBy)

    '    Dim fldCheckedBy As New GridViewTextBoxColumn("CHECKED BY") With {
    '        .FieldName = "fldCheckedBy",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldCheckedBy)

    '    Dim fldNotedBy As New GridViewTextBoxColumn("NOTED BY") With {
    '        .FieldName = "fldNotedBy",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldNotedBy)

    '    Dim fldApprovedBy As New GridViewTextBoxColumn("APPROVED BY") With {
    '        .FieldName = "fldApprovedBy",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldApprovedBy)

    '    Dim fldBIRReferenceID As New GridViewDecimalColumn("BIR REF") With {
    '        .FieldName = "fldBIRReferenceID",
    '        .Width = 80,
    '        .IsVisible = False
    '    }
    '    gvData.Columns.Add(fldBIRReferenceID)

    '    Dim fldBIRPermitNo As New GridViewTextBoxColumn("BIR PERMIT NO") With {
    '        .FieldName = "fldBIRPermitNo",
    '        .MinWidth = 150
    '    }
    '    gvData.Columns.Add(fldBIRPermitNo)

    '    gvData.TableElement.RowHeight = 25

    '    AddHandler gvData.CommandCellClick, AddressOf gvData_CommandCellClick

    'End Sub

    Private Sub FrmInvoice_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        If Me.bwLoadData.IsBusy Then
            Me.bwLoadData.CancelAsync()
        End If

        If Me.bwOperation.IsBusy Then
            Me.bwOperation.CancelAsync()
        End If

    End Sub

    'Private Sub cbbAddFromPL_Click(sender As Object, e As EventArgs) Handles cbbAddFromPL.Click

    '    If gvData.SelectedRows.Count > 0 Then

    '        If Slipknot.IsFormOpen(frmAddPLtoInv) Then
    '            frmAddPLtoInv.Focus()
    '        Else
    '            frmAddPLtoInv.txtInvHeaderID.Text = Convert.ToString(gvData.CurrentRow.Cells("fldID").Value)
    '            frmAddPLtoInv.txtInvoiceNo.Text = Convert.ToString(gvData.CurrentRow.Cells("fldInvoiceNo").Value)
    '            frmAddPLtoInv.txtCustomer.Text = Convert.ToString(gvData.CurrentRow.Cells("fldCustomerName").Value)
    '            frmAddPLtoInv.Show(Me)
    '        End If

    '    End If

    'End Sub

    Private Sub cbbPriceSource_Click(sender As Object, e As EventArgs) Handles cbbPriceSource.Click

        If BulletForMyValentine.isRW("fldModInvoice") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmImportPriceSource) Then
            FrmImportPriceSource.Focus()
        Else
            FrmImportPriceSource.Show(Me)
        End If

    End Sub

    Private Sub cbbViewPriceSource_Click(sender As Object, e As EventArgs) Handles cbbViewPriceSource.Click

        If Slipknot.IsFormOpen(FrmPriceSource) Then
            FrmPriceSource.Focus()
        Else
            FrmPriceSource.Show(Me)
        End If
    End Sub

    Private Sub FrmInvoice_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub miLocal_Click(sender As Object, e As EventArgs) Handles miLocal.Click

        If gvData.SelectedRows.Count > 0 Then

            Dim dateAdded As Date = Convert.ToDateTime(gvData.CurrentRow.Cells("fldDateAdded").Value)

            If dateAdded >= New Date(2024, 7, 30) Then

                publicText = gvData.CurrentRow.Cells("fldInvoiceNo").Value
                publicText2 = "LOCAL"
                reportType = "114"

            Else

                publicText = gvData.CurrentRow.Cells("fldID").Value
                reportType = "INVOICE-LOCAL"

            End If

            Dim frm As New FrmReport
            FrmReport.Show()

        End If

    End Sub

    Private Sub miExport_Click(sender As Object, e As EventArgs) Handles miExport.Click

        If gvData.SelectedRows.Count > 0 Then

            Dim dateAdded As Date = Convert.ToDateTime(gvData.CurrentRow.Cells("fldDateAdded").Value)

            If dateAdded >= New Date(2024, 7, 30) Then

                publicText = gvData.CurrentRow.Cells("fldInvoiceNo").Value
                publicText2 = "EXPORT"
                reportType = "115"

            Else

                reportType = "INVOICE-EXPORT"
                publicText = gvData.CurrentRow.Cells("fldID").Value

            End If

            Dim frm As New FrmReport
            FrmReport.Show()

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub


    Private Sub gvData_SelectionChanged(sender As Object, e As EventArgs) Handles gvData.SelectionChanged

        If Convert.ToBoolean(gvData.CurrentRow.Cells("fldTriangularTrade").Value) Then

            miLocal.Enabled = False
            miExport.Enabled = False
            miTriangularTrade.Enabled = True

        Else

            miLocal.Enabled = True
            miExport.Enabled = True
            miTriangularTrade.Enabled = False

        End If

    End Sub

    Private Sub miTriangularTrade_Click(sender As Object, e As EventArgs) Handles miTriangularTrade.Click

        If gvData.SelectedRows.Count > 0 Then

            publicText = gvData.CurrentRow.Cells("fldInvoiceNo").Value
            reportType = "116"

            Dim frm As New FrmReport
            FrmReport.Show()

        End If

    End Sub

    Private Sub miAddLocal_Click(sender As Object, e As EventArgs) Handles miAddLocal.Click

        If BulletForMyValentine.isRW("fldModInvoice") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmCreateInvoice) Then
            FrmCreateInvoice.Focus()
        Else
            FrmCreateInvoice.txtType.Text = 1
            FrmCreateInvoice.Show(Me)
        End If

    End Sub

    Private Sub miAddTriangularTrade_Click(sender As Object, e As EventArgs) Handles miAddTriangularTrade.Click

        If BulletForMyValentine.isRW("fldModInvoice") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmCreateInvoice) Then
            FrmCreateInvoice.Focus()
        Else
            FrmCreateInvoice.txtType.Text = 2
            FrmCreateInvoice.Show(Me)
        End If

    End Sub
End Class
