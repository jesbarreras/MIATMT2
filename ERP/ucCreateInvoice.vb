Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.Export
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Export

Public Class ucCreateInvoice

    Private myData As DataTable
    Private Sub ucCreateInvoice_Load(sender As Object, e As EventArgs) Handles Me.Load

        Slipknot.changeTheme(Me)

        'seInvoiceNo.Value = GetMaxInvoiceNo() + 1

        loadPackingList()

        loadShippedTo()
        loadSoldTo()

        LoadFreightConditionDropDown(mcbFreightCondition)
        LoadPreparedByDropDown(mcbPreparedBy)
        LoadCheckedByDropDown(mcbCheckedBy)
        LoadNotedByDropDown(mcbNotedBy)
        LoadApprovedByDropDown(mcbApprovedBy)
        LoadBIRReferenceDropDown(mcbBIRReference)

        loadBankAccounts()

        dtpETDManila.Value = Today

        dtpSailOnOrAbout.Value = Today

        'drpCurrency.SelectedIndex = drpCurrency.FindStringExact("JPY")

        If FrmCreateInvoice.txtId.Text <> String.Empty Then

            lblLabel.Text = "Edit Invoice Header"
            cbbUpload.Text = "Edit Header"

            CommandBarStripElement1.Items.RemoveAt(0)
            CommandBarStripElement1.Items.RemoveAt(0)
            CommandBarStripElement1.Items.RemoveAt(0)

            readyGridInvoiceItem()

            loadData()

            mcbPackingList.ReadOnly = True
            seInvoiceNo.ReadOnly = True
            ddActivity.ReadOnly = True

        Else

            txtPaymentTerms.Text = "T.T. Remittance within 90 days after B/L date"
            seNoOfDays.Value = 90

            readyGridPL()

        End If

    End Sub

    Private Sub readyGridPL()

        Dim fldStatColumn As New GridViewTextBoxColumn("Status")
        fldStatColumn.FieldName = "Status"
        fldStatColumn.Width = 60
        fldStatColumn.TextAlignment = ContentAlignment.MiddleCenter
        fldStatColumn.ReadOnly = True
        fldStatColumn.IsPinned = True
        fldStatColumn.PinPosition = PinnedColumnPosition.Left
        gvData.Columns.Add(fldStatColumn)

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.Width = 120
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvData.Columns.Add(fldId)

        Dim fldType As New GridViewTextBoxColumn("Type")
        fldType.FieldName = "fldType"
        fldType.Width = 150
        fldType.ReadOnly = True
        gvData.Columns.Add(fldType)

        Dim fldPONumber As New GridViewTextBoxColumn("PO Number")
        fldPONumber.FieldName = "fldPONumber"
        fldPONumber.Width = 120
        fldPONumber.ReadOnly = True
        gvData.Columns.Add(fldPONumber)

        Dim category As New GridViewTextBoxColumn("Activity")
        category.FieldName = "fldDescription"
        category.Width = 100
        gvData.Columns.Add(category)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 100
        customer.IsVisible = False
        customer.ReadOnly = True
        gvData.Columns.Add(customer)

        Dim fldCustomerPartNumber As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNumber.FieldName = "fldCustomerPartNumber"
        fldCustomerPartNumber.Width = 140
        fldCustomerPartNumber.ReadOnly = True
        gvData.Columns.Add(fldCustomerPartNumber)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        fldPartName.ReadOnly = True
        gvData.Columns.Add(fldPartName)

        Dim fldModelCode As New GridViewTextBoxColumn("Note")
        fldModelCode.FieldName = "fldModelCode"
        fldModelCode.Width = 80
        fldModelCode.ReadOnly = True
        gvData.Columns.Add(fldModelCode)

        Dim fldLotNumber As New GridViewTextBoxColumn("Lot No.")
        fldLotNumber.FieldName = "fldLotNumber"
        fldLotNumber.Width = 120
        fldLotNumber.ReadOnly = True
        gvData.Columns.Add(fldLotNumber)

        Dim fldLCSID As New GridViewTextBoxColumn("Record ID")
        fldLCSID.FieldName = "fldLCSID"
        fldLCSID.Width = 160
        fldLCSID.ReadOnly = True
        gvData.Columns.Add(fldLCSID)

        Dim fldQty As New GridViewDecimalColumn("Quantity")
        fldQty.FieldName = "fldQty"
        fldQty.Width = 80
        fldQty.ReadOnly = True
        fldQty.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldQty)

        Dim fldNoOfBox As New GridViewDecimalColumn("No. of Box")
        fldNoOfBox.FieldName = "fldNoOfBox"
        fldNoOfBox.Width = 80
        fldNoOfBox.ReadOnly = True
        fldNoOfBox.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldNoOfBox)

        Dim fldCSVFileName As New GridViewTextBoxColumn("CSV File Name")
        fldCSVFileName.FieldName = "fldCSVFileName"
        fldCSVFileName.Width = 160
        fldCSVFileName.ReadOnly = True
        gvData.Columns.Add(fldCSVFileName)

        Dim fldDateUploadedToFSIB As New GridViewDateTimeColumn("Date Uploaded")
        fldDateUploadedToFSIB.FieldName = "fldDateUploadedToFSIB"
        fldDateUploadedToFSIB.Width = 140
        fldDateUploadedToFSIB.ReadOnly = True
        fldDateUploadedToFSIB.Format = DateTimePickerFormat.Custom
        fldDateUploadedToFSIB.CustomFormat = "MM/dd/yyyy HH:mm:ss"
        gvData.Columns.Add(fldDateUploadedToFSIB)
        gvData.Columns("fldDateUploadedToFSIB").FormatString = "{0:MM/dd/yyyy HH:mm:ss}"

        Dim fldUOM As New GridViewTextBoxColumn("UOM")
        fldUOM.FieldName = "fldUOM"
        fldUOM.Width = 70
        fldUOM.ReadOnly = True
        gvData.Columns.Add(fldUOM)

        Dim fldBoxType As New GridViewTextBoxColumn("Box Type")
        fldBoxType.FieldName = "boxType"
        fldBoxType.Width = 70
        fldBoxType.IsVisible = False
        fldBoxType.ReadOnly = True
        gvData.Columns.Add(fldBoxType)

        Dim fldNetWeight As New GridViewDecimalColumn("Net Weight")
        fldNetWeight.FieldName = "fldNetWeight"
        fldNetWeight.Width = 90
        fldNetWeight.ReadOnly = True
        gvData.Columns.Add(fldNetWeight)

        Dim fldGrossWeight As New GridViewDecimalColumn("Gross Weight")
        fldGrossWeight.FieldName = "fldGrossWeight"
        fldGrossWeight.Width = 100
        fldGrossWeight.ReadOnly = True
        gvData.Columns.Add(fldGrossWeight)

        Dim fldM3 As New GridViewDecimalColumn("M3")
        fldM3.FieldName = "fldM3"
        fldM3.Width = 70
        fldM3.ReadOnly = True
        gvData.Columns.Add(fldM3)

        Dim fldL As New GridViewDecimalColumn("L")
        fldL.FieldName = "fldL"
        fldL.Width = 70
        fldL.ReadOnly = True
        gvData.Columns.Add(fldL)

        Dim fldW As New GridViewDecimalColumn("W")
        fldW.FieldName = "fldW"
        fldW.Width = 70
        fldW.ReadOnly = True
        gvData.Columns.Add(fldW)

        Dim fldH As New GridViewDecimalColumn("H")
        fldH.FieldName = "fldH"
        fldH.Width = 70
        fldH.ReadOnly = True
        gvData.Columns.Add(fldH)

        Dim fldNoOfInitialDelivery As New GridViewTextBoxColumn("No. of Initial Delivery")
        fldNoOfInitialDelivery.FieldName = "noOfInitialDelivery"
        fldNoOfInitialDelivery.Width = 180
        gvData.Columns.Add(fldNoOfInitialDelivery)

        Dim fldECINumber As New GridViewTextBoxColumn("ECI No.")
        fldECINumber.FieldName = "fldECINumber"
        fldECINumber.Width = 80
        gvData.Columns.Add(fldECINumber)

        Dim fldECIDescription As New GridViewTextBoxColumn("ECI Description")
        fldECIDescription.FieldName = "fldECIDescription"
        fldECIDescription.Width = 180
        gvData.Columns.Add(fldECIDescription)

        Dim fldPalletNumber As New GridViewTextBoxColumn("Pallet No.")
        fldPalletNumber.FieldName = "fldPalletNumber"
        fldPalletNumber.Width = 100
        gvData.Columns.Add(fldPalletNumber)

        Dim fldPalletNumberYear As New GridViewTextBoxColumn("Pallet No. Year")
        fldPalletNumberYear.FieldName = "fldPalletNumberYear"
        fldPalletNumberYear.Width = 120
        gvData.Columns.Add(fldPalletNumberYear)

        Dim fldRemarks As New GridViewTextBoxColumn("Remarks")
        fldRemarks.FieldName = "fldRemarks"
        fldRemarks.Width = 180
        gvData.Columns.Add(fldRemarks)

        Dim fldWarningColumn As New GridViewTextBoxColumn("Warning")
        fldWarningColumn.FieldName = "fldWarning"
        fldWarningColumn.Width = 300
        fldWarningColumn.ReadOnly = True
        gvData.Columns.Add(fldWarningColumn)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub


    Private Sub readyGridInvoiceItem()

        Dim fldID As New GridViewDecimalColumn("ID")
        fldID.FieldName = "fldID"
        fldID.IsVisible = False
        gvData.Columns.Add(fldID)

        Dim fldReferenceNo As New GridViewTextBoxColumn("Reference No.")
        fldReferenceNo.FieldName = "fldReferenceNo"
        fldReferenceNo.Width = 120
        fldReferenceNo.ReadOnly = True
        gvData.Columns.Add(fldReferenceNo)

        Dim fldCustomerPartNo As New GridViewTextBoxColumn("Customer Part No.")
        fldCustomerPartNo.FieldName = "fldCustomerPartNo"
        fldCustomerPartNo.Width = 140
        fldCustomerPartNo.ReadOnly = True
        gvData.Columns.Add(fldCustomerPartNo)

        Dim fldPartNo As New GridViewTextBoxColumn("Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 100
        gvData.Columns.Add(fldPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        fldPartName.ReadOnly = True
        gvData.Columns.Add(fldPartName)

        Dim fldQuantity As New GridViewDecimalColumn("Quantity")
        fldQuantity.FieldName = "fldQuantity"
        fldQuantity.Width = 100
        fldQuantity.ReadOnly = True
        fldQuantity.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldQuantity)

        Dim fldUnitPrice As New GridViewDecimalColumn("Unit Price")
        fldUnitPrice.FieldName = "fldUnitPrice"
        fldUnitPrice.Width = 100
        fldUnitPrice.ReadOnly = True
        fldUnitPrice.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldUnitPrice)

        Dim fldUnit As New GridViewTextBoxColumn("Unit")
        fldUnit.FieldName = "fldUnit"
        fldUnit.Width = 80
        gvData.Columns.Add(fldUnit)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        gvData.Columns.Add(fldDescription)

        Dim fldModelCode As New GridViewTextBoxColumn("Model Code")
        fldModelCode.FieldName = "fldModelCode"
        fldModelCode.Width = 100
        gvData.Columns.Add(fldModelCode)

        Dim fldNetWeight As New GridViewDecimalColumn("Net Weight")
        fldNetWeight.FieldName = "fldNetWeight"
        fldNetWeight.Width = 90
        fldNetWeight.ReadOnly = True
        gvData.Columns.Add(fldNetWeight)

        Dim fldGrossWeight As New GridViewDecimalColumn("Gross Weight")
        fldGrossWeight.FieldName = "fldGrossWeight"
        fldGrossWeight.Width = 100
        fldGrossWeight.ReadOnly = True
        gvData.Columns.Add(fldGrossWeight)

        Dim fldM3 As New GridViewDecimalColumn("M3")
        fldM3.FieldName = "fldM3"
        fldM3.Width = 70
        fldM3.ReadOnly = True
        gvData.Columns.Add(fldM3)

        Dim fldL As New GridViewDecimalColumn("L")
        fldL.FieldName = "fldL"
        fldL.Width = 70
        fldL.ReadOnly = True
        gvData.Columns.Add(fldL)

        Dim fldW As New GridViewDecimalColumn("W")
        fldW.FieldName = "fldW"
        fldW.Width = 70
        fldW.ReadOnly = True
        gvData.Columns.Add(fldW)

        Dim fldH As New GridViewDecimalColumn("H")
        fldH.FieldName = "fldH"
        fldH.Width = 70
        fldH.ReadOnly = True
        gvData.Columns.Add(fldH)

        Dim fldNoOfBox As New GridViewDecimalColumn("No. of Box")
        fldNoOfBox.FieldName = "fldNoOfBox"
        fldNoOfBox.Width = 100
        fldNoOfBox.ReadOnly = True
        gvData.Columns.Add(fldNoOfBox)

        Dim fldLotNumber As New GridViewTextBoxColumn("Lot No.")
        fldLotNumber.FieldName = "fldLotNumber"
        fldLotNumber.Width = 120
        fldLotNumber.ReadOnly = True
        gvData.Columns.Add(fldLotNumber)

        Dim fldPalletNumber As New GridViewTextBoxColumn("Pallet No.")
        fldPalletNumber.FieldName = "fldPalletNumber"
        fldPalletNumber.Width = 100
        gvData.Columns.Add(fldPalletNumber)

        Dim fldPalletNumberYear As New GridViewTextBoxColumn("Pallet No. Year")
        fldPalletNumberYear.FieldName = "fldPalletNumberYear"
        fldPalletNumberYear.Width = 120
        gvData.Columns.Add(fldPalletNumberYear)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub
    Private Sub cbETDManila_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles chkETDManila.ToggleStateChanged
        If chkETDManila.Checked Then
            dtpETDManila.Enabled = True
        Else
            dtpETDManila.Enabled = False
            dtpETDManila.Value = Nothing
        End If
    End Sub

    Private Sub cbATDFEAP_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles chkETDFEAP.ToggleStateChanged
        If chkETDFEAP.Checked Then
            dtpETDFEAP.Enabled = True
        Else
            dtpETDFEAP.Enabled = False
            dtpETDFEAP.Value = Nothing
        End If
    End Sub

    'Private Sub drpCurrency_SelectedIndexChanged(sender As Object, e As UI.Data.PositionChangedEventArgs) Handles drpCurrency.SelectedIndexChanged

    '    If drpCurrency.Text = "JPY" Then
    '        lblForex.Text = "Forex (JPY)"
    '        numForex.Value = 0
    '    ElseIf drpCurrency.Text = "PHP" Then
    '        lblForex.Text = "Forex (PHP)"
    '        numForex.Value = 1
    '    ElseIf drpCurrency.Text = "USD" Then
    '        lblForex.Text = "Forex (USD)"
    '        numForex.Value = 0
    '    Else
    '        lblForex.Text = "Forex (XXX)"
    '        numForex.Value = 0
    '    End If

    'End Sub

    Private Sub btnCreateInvoice_Click(sender As Object, e As EventArgs)


        'Try

        '    If Not HasDuplicateInvoiceNo(numInvoiceNo.Value) Then

        '        Dim notNullList As String = String.Empty

        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbCustomer.SelectedValue), Environment.NewLine & "Customer", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(drpActivity.Text), Environment.NewLine & "Activity", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbSoldTo.SelectedValue), Environment.NewLine & "Sold To", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbShippedTo.SelectedValue), Environment.NewLine & "Shipped To", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(drpCurrency.Text), Environment.NewLine & "Currency", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(drpInvoiceUOM.Text), Environment.NewLine & "Invoice UOM", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbPreparedBy.SelectedValue), Environment.NewLine & "Prepared By", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbCheckedBy.SelectedValue), Environment.NewLine & "Checked By", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbNotedBy.SelectedValue), Environment.NewLine & "Noted By", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbApprovedBy.SelectedValue), Environment.NewLine & "Approved By", "")
        '        notNullList &= IIf(String.IsNullOrWhiteSpace(mcbBIRReference.SelectedValue), Environment.NewLine & "BIR Reference", "")

        '        If String.IsNullOrWhiteSpace(notNullList) Then

        '            Dim confirmResult As DialogResult = RadMessageBox.Show(Me, "Please confirm to create Invoice with invoice no. " & numInvoiceNo.Value, "SAVING",
        '                                                       MessageBoxButtons.YesNo, RadMessageIcon.Question, MessageBoxDefaultButton.Button2)
        '            If confirmResult = DialogResult.Yes Then

        '                Slipknot.addParameter("parInvoiceNo", numInvoiceNo.Value)
        '                Slipknot.addParameter("parCustomer", IIf(Not String.IsNullOrWhiteSpace(mcbCustomer.SelectedValue), mcbCustomer.SelectedValue, ""))
        '                Slipknot.addParameter("parActivity", drpActivity.Text)
        '                Slipknot.addParameter("parDescription", Regex.Replace(Trim(txtDescription.Text), "\s+", " "))
        '                Slipknot.addParameter("parInvoiceDate", dtInvoiceDate.Value)
        '                Slipknot.addParameter("parETDFEAP", IIf(cbETDFEAP.Checked, dtETDFEAP.Value, New Date(1, 1, 1)))
        '                Slipknot.addParameter("parATDFEAP", IIf(cbATDFEAP.Checked, dtATDFEAP.Value, New Date(1, 1, 1)))
        '                Slipknot.addParameter("parETDManila", IIf(cbETDManila.Checked, dtETDManila.Value, New Date(1, 1, 1)))
        '                Slipknot.addParameter("parATDManila", IIf(cbATDManila.Checked, dtATDManila.Value, New Date(1, 1, 1)))
        '                Slipknot.addParameter("parATACustomer", IIf(cbATACustomer.Checked, dtATACustomer.Value, New Date(1, 1, 1)))
        '                Slipknot.addParameter("parDRNo", Regex.Replace(Trim(txtDRNo.Text), "\s+", " "))
        '                Slipknot.addParameter("parPONo", Regex.Replace(Trim(txtPONo.Text), "\s+", " "))
        '                Slipknot.addParameter("parPCNo", Regex.Replace(Trim(txtPCNo.Text), "\s+", " "))
        '                Slipknot.addParameter("parSoldTo", IIf(Not String.IsNullOrWhiteSpace(mcbSoldTo.SelectedValue), mcbSoldTo.SelectedValue, 0))
        '                Slipknot.addParameter("parShippedTo", IIf(Not String.IsNullOrWhiteSpace(mcbShippedTo.SelectedValue), mcbShippedTo.SelectedValue, 0))
        '                Slipknot.addParameter("parTerms", Regex.Replace(Trim(txtTerms.Text), "\s+", " "))
        '                Slipknot.addParameter("parCurrency", drpCurrency.Text)
        '                Slipknot.addParameter("parForex", numForex.Value)
        '                Slipknot.addParameter("parForexUSD", numForexUSD.Value)
        '                Slipknot.addParameter("parShipVia", Regex.Replace(Trim(drpShipVia.Text), "\s+", " "))
        '                Slipknot.addParameter("parSailingOnOrAbout", dtSailingOnOrAbout.Value)
        '                Slipknot.addParameter("parFreightTerms", Regex.Replace(Trim(txtFreightTerms.Text), "\s+", " "))
        '                Slipknot.addParameter("parFreightCondition", mcbFreightCondition.Text)
        '                Slipknot.addParameter("parNoOfPackages", Regex.Replace(Trim(txtNoOfPackages.Text), "\s+", " "))
        '                Slipknot.addParameter("parRemarks", Regex.Replace(Trim(txtRemarks.Text), "\s+", " "))
        '                Slipknot.addParameter("parInvoiceUOM", drpInvoiceUOM.Text)
        '                Slipknot.addParameter("parPreparedBy", IIf(Not String.IsNullOrWhiteSpace(mcbPreparedBy.SelectedValue), mcbPreparedBy.SelectedValue, ""))
        '                Slipknot.addParameter("parCheckedBy", IIf(Not String.IsNullOrWhiteSpace(mcbCheckedBy.SelectedValue), mcbCheckedBy.SelectedValue, ""))
        '                Slipknot.addParameter("parNotedBy", IIf(Not String.IsNullOrWhiteSpace(mcbNotedBy.SelectedValue), mcbNotedBy.SelectedValue, ""))
        '                Slipknot.addParameter("parApprovedBy", IIf(Not String.IsNullOrWhiteSpace(mcbApprovedBy.SelectedValue), mcbApprovedBy.SelectedValue, ""))
        '                Slipknot.addParameter("parBIRReferenceID", IIf(Not String.IsNullOrWhiteSpace(mcbBIRReference.SelectedValue), mcbBIRReference.SelectedValue, 0))
        '                Slipknot.addParameter("parAddedBy", Regex.Replace(Trim(currentUser.Item("fldUsername")), "\s+", " "))
        '                If Slipknot.dbAED("SP_P_InsertInvoice") Then
        '                    RadMessageBox.Show("Invoice successfully created.", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)
        '                    Saved = True
        '                    Me.Close()
        '                End If

        '            End If

        '        Else

        '            RadMessageBox.Show("The following field/s are required:" & Environment.NewLine & notNullList, "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

        '        End If

        '    Else

        '        RadMessageBox.Show("Invoice No. has duplicate entry", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

        '    End If

        'Catch ex As Exception
        '    RadMessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
        'End Try

    End Sub

    Private Function GetMaxInvoiceNo() As Int64

        Slipknot.addParameter("parMaxInvoiceNo", 0)
        Return Convert.ToInt64(Slipknot.SPOutput_MIA("SP_P_GetMaxInvoiceNo", "parMaxInvoiceNo")("parMaxInvoiceNo"))

    End Function

    Private Function HasDuplicateInvoiceNo(invoiceNo As Int64) As Boolean

        Slipknot.addParameter("parInvoiceNo", invoiceNo)
        Slipknot.addParameter("parHasDuplicate", False)
        Return Convert.ToInt64(Slipknot.SPOutput_MIA("SP_P_HasDuplicateInvoiceNo", "parHasDuplicate")("parHasDuplicate"))

    End Function

    Private Sub LoadCustomerDropDown(mcb As RadMultiColumnComboBox)

        Dim fldId As New GridViewTextBoxColumn("ID") With {
            .FieldName = "fldId",
            .Width = 80,
            .IsVisible = False
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldCustomerCode As New GridViewTextBoxColumn("CUST. CODE") With {
            .FieldName = "fldCustomerCode",
            .Width = 100
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldCustomerName As New GridViewTextBoxColumn("CUSTOMER") With {
            .FieldName = "fldCustomerName",
            .Width = 120
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_SelectAllCustomers")
        mcb.DataSource = dtCustomer
        mcb.DisplayMember = "fldCustomerName"
        mcb.ValueMember = "fldCustomerCode"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 270

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim customerPartNo As New FilterDescriptor With {
            .PropertyName = "fldCustomerName",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(customerPartNo)

        mcb.SelectedIndex = -1
        mcb.Text = String.Empty

    End Sub

    Private Sub LoadCustomerRefDropDown(mcb As RadMultiColumnComboBox)

        Dim fldId As New GridViewTextBoxColumn("ID") With {
            .FieldName = "fldId",
            .Width = 80,
            .IsVisible = False
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldName As New GridViewTextBoxColumn("NAME") With {
            .FieldName = "fldName",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldName)

        Dim fldAddress As New GridViewTextBoxColumn("ADDRESS") With {
            .FieldName = "fldAddress",
            .Width = 250
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("TEL NO") With {
            .FieldName = "fldTelNo",
            .Width = 150
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("FAX NO") With {
            .FieldName = "fldFaxNo",
            .Width = 150
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        Dim fldBusinessStyle As New GridViewTextBoxColumn("BUSINESS STYLE") With {
            .FieldName = "fldBusinessStyle",
            .Width = 180
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldBusinessStyle)

        Dim fldCountryOrigin As New GridViewTextBoxColumn("COUNTRY ORIGIN") With {
            .FieldName = "fldCountryOrigin",
            .Width = 180
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldCountryOrigin)

        Dim fldTIN As New GridViewTextBoxColumn("TIN") With {
            .FieldName = "fldTIN",
            .Width = 150
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldTIN)

        Dim fldContactPerson As New GridViewTextBoxColumn("CONTACT PERSON") With {
            .FieldName = "fldContactPerson",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldContactPerson)

        Dim fldContactPosition As New GridViewTextBoxColumn("POSITION") With {
            .FieldName = "fldContactPosition",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldContactPosition)

        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_P_SelectAllCustomerReference")
        mcb.DataSource = dtCustomer
        mcb.DisplayMember = "fldName"
        mcb.ValueMember = "fldID"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 500

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim customerName As New FilterDescriptor With {
            .PropertyName = "fldName",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(customerName)

        mcb.SelectedIndex = -1
        mcb.Text = String.Empty

    End Sub

    Private Sub LoadFreightConditionDropDown(mcb As RadMultiColumnComboBox)

        Dim FldValue As New GridViewTextBoxColumn("VALUE") With {
            .FieldName = "FldValue",
            .Width = 70
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(FldValue)

        Dim Descr As New GridViewTextBoxColumn("DESCRIPTION") With {
            .FieldName = "Descr",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(Descr)

        Dim dtFreightCondition As DataTable = SAP.fetchSapDbTable("SELECT MAX(FldValue) AS FldValue, Descr FROM dbo.UFD1 WHERE FieldID = 8 GROUP BY Descr") 'SAP.dbSelect("SP_SelectAllFreightCondition")
        'Dim dtFreightCondition As DataTable = SAP.fetchSapDbTable("SELECT FldValue, Descr FROM dbo.UFD1 WHERE FieldID = 8 ") 'SAP.dbSelect("SP_SelectAllFreightCondition")

        mcb.DataSource = dtFreightCondition
        mcb.DisplayMember = "Descr"
        mcb.ValueMember = "Descr"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 270

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        'Dim desc As New FilterDescriptor With {
        '    .PropertyName = "Descr",
        '    .Operator = FilterOperator.Contains
        '}
        'mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(desc)

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim filterName As New FilterDescriptor("Descr", FilterOperator.Contains, "")
        Dim filterID As New FilterDescriptor("FldValue", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(filterName)
        compositeFilter.FilterDescriptors.Add(filterID)
        compositeFilter.LogicalOperator = FilterLogicalOperator.Or
        mcb.MultiColumnComboBoxElement.EditorControl.FilterDescriptors.Add(compositeFilter)

        mcb.SelectedIndex = -1
        mcb.Text = String.Empty

    End Sub

    Private Sub LoadPreparedByDropDown(mcb As RadMultiColumnComboBox)

        Dim fldEmpNo As New GridViewTextBoxColumn("EMP NO") With {
            .FieldName = "fldEmpNo",
            .Width = 80
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim fldEmpFullName As New GridViewTextBoxColumn("FULL NAME") With {
            .FieldName = "fldEmpFullName",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpFullName)

        Dim fldEmpJobTitle As New GridViewTextBoxColumn("JOB TITLE") With {
            .FieldName = "fldEmpJobTitle",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpJobTitle)

        Dim dtFreightCondition As DataTable = Slipknot.dbSelectEmp_Sql("SELECT
                                                                            fldEmpNo, 
                                                                            TRIM(
			                                                                    CONCAT(
				                                                                    fldEmpLastName,
				                                                                    ' ',
				                                                                    fldEmpSuffix,
				                                                                    ', ',
				                                                                    fldEmpFirstName,
				                                                                    ' ',
				                                                                    fldEmpMiddleName
			                                                                    )
		                                                                    ) AS fldEmpFullName,
                                                                            (SELECT fldJobTitle FROM tblJobTitle WHERE fldCode = tblEmployee.fldEmpJobTitle LIMIT 1) AS fldEmpJobTitle
	                                                                    FROM tblEmployee")

        mcb.DataSource = dtFreightCondition
        mcb.DisplayMember = "fldEmpFullName"
        mcb.ValueMember = "fldEmpNo"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 500

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim name As New FilterDescriptor With {
            .PropertyName = "fldEmpFullName",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(name)

        mcb.SelectedValue = My.Settings.setInvPreparedBy

    End Sub

    Private Sub LoadCheckedByDropDown(mcb As RadMultiColumnComboBox)

        Dim fldEmpNo As New GridViewTextBoxColumn("EMP NO") With {
            .FieldName = "fldEmpNo",
            .Width = 80
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim fldEmpFullName As New GridViewTextBoxColumn("FULL NAME") With {
            .FieldName = "fldEmpFullName",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpFullName)

        Dim fldEmpJobTitle As New GridViewTextBoxColumn("JOB TITLE") With {
                 .FieldName = "fldEmpJobTitle",
                 .Width = 200
             }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpJobTitle)

        Dim dtFreightCondition As DataTable = Slipknot.dbSelectEmp_Sql("SELECT
                                                                            fldEmpNo, 
                                                                            TRIM(
			                                                                    CONCAT(
				                                                                    fldEmpLastName,
				                                                                    ' ',
				                                                                    fldEmpSuffix,
				                                                                    ', ',
				                                                                    fldEmpFirstName,
				                                                                    ' ',
				                                                                    fldEmpMiddleName
			                                                                    )
		                                                                    ) AS fldEmpFullName,
                                                                            (SELECT fldJobTitle FROM tblJobTitle WHERE fldCode = tblEmployee.fldEmpJobTitle LIMIT 1) AS fldEmpJobTitle
	                                                                    FROM tblEmployee")
        mcb.DataSource = dtFreightCondition
        mcb.DisplayMember = "fldEmpFullName"
        mcb.ValueMember = "fldEmpNo"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 330

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim name As New FilterDescriptor With {
            .PropertyName = "fldEmpFullName",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(name)

        mcb.SelectedValue = My.Settings.setInvCheckedBy
    End Sub

    Private Sub LoadNotedByDropDown(mcb As RadMultiColumnComboBox)

        Dim fldEmpNo As New GridViewTextBoxColumn("EMP NO") With {
            .FieldName = "fldEmpNo",
            .Width = 80
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim fldEmpFullName As New GridViewTextBoxColumn("FULL NAME") With {
            .FieldName = "fldEmpFullName",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpFullName)

        Dim fldEmpJobTitle As New GridViewTextBoxColumn("JOB TITLE") With {
                 .FieldName = "fldEmpJobTitle",
                 .Width = 200
             }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpJobTitle)

        Dim dtFreightCondition As DataTable = Slipknot.dbSelectEmp_Sql("SELECT
                                                                            fldEmpNo, 
                                                                            TRIM(
			                                                                    CONCAT(
				                                                                    fldEmpLastName,
				                                                                    ' ',
				                                                                    fldEmpSuffix,
				                                                                    ', ',
				                                                                    fldEmpFirstName,
				                                                                    ' ',
				                                                                    fldEmpMiddleName
			                                                                    )
		                                                                    ) AS fldEmpFullName,
                                                                            (SELECT fldJobTitle FROM tblJobTitle WHERE fldCode = tblEmployee.fldEmpJobTitle LIMIT 1) AS fldEmpJobTitle
	                                                                    FROM tblEmployee")
        mcb.DataSource = dtFreightCondition
        mcb.DisplayMember = "fldEmpFullName"
        mcb.ValueMember = "fldEmpNo"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 330

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim name As New FilterDescriptor With {
            .PropertyName = "fldEmpFullName",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(name)

        mcb.SelectedValue = My.Settings.setInvNotedBy

    End Sub

    Private Sub LoadApprovedByDropDown(mcb As RadMultiColumnComboBox)

        Dim fldEmpNo As New GridViewTextBoxColumn("EMP NO") With {
            .FieldName = "fldEmpNo",
            .Width = 80
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim fldEmpFullName As New GridViewTextBoxColumn("FULL NAME") With {
            .FieldName = "fldEmpFullName",
            .Width = 200
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpFullName)

        Dim fldEmpJobTitle As New GridViewTextBoxColumn("JOB TITLE") With {
                 .FieldName = "fldEmpJobTitle",
                 .Width = 200
             }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldEmpJobTitle)

        Dim dtFreightCondition As DataTable = Slipknot.dbSelectEmp_Sql("SELECT
                                                                            fldEmpNo, 
                                                                            TRIM(
			                                                                    CONCAT(
				                                                                    fldEmpLastName,
				                                                                    ' ',
				                                                                    fldEmpSuffix,
				                                                                    ', ',
				                                                                    fldEmpFirstName,
				                                                                    ' ',
				                                                                    fldEmpMiddleName
			                                                                    )
		                                                                    ) AS fldEmpFullName,
                                                                            (SELECT fldJobTitle FROM tblJobTitle WHERE fldCode = tblEmployee.fldEmpJobTitle LIMIT 1) AS fldEmpJobTitle
	                                                                    FROM tblEmployee")
        mcb.DataSource = dtFreightCondition
        mcb.DisplayMember = "fldEmpFullName"
        mcb.ValueMember = "fldEmpNo"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 330

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim name As New FilterDescriptor With {
            .PropertyName = "fldEmpFullName",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(name)

        mcb.SelectedValue = My.Settings.setInvApprovedBy

    End Sub

    Private Sub LoadBIRReferenceDropDown(mcb As RadMultiColumnComboBox)

        Dim fldId As New GridViewTextBoxColumn("ID") With {
            .FieldName = "fldId",
            .Width = 80,
            .IsVisible = False
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldId)

        Dim fldPermitNo As New GridViewTextBoxColumn("PERMIT NO") With {
            .FieldName = "fldPermitNo",
            .Width = 150
        }
        mcb.MultiColumnComboBoxElement.Columns.Add(fldPermitNo)

        Dim fldDateIssued As New GridViewDateTimeColumn("DATE ISSUED") With {
            .FieldName = "fldDateIssued",
            .MinWidth = 150,
            .Format = DateTimePickerFormat.Custom,
            .CustomFormat = "dd-MMM-yyyy",
            .TextAlignment = ContentAlignment.MiddleCenter
        }
        mcb.Columns.Add(fldDateIssued)
        mcb.Columns("fldDateIssued").FormatString = "{0:dd-MMM-yyyy}"

        Dim dtCustomer As DataTable = Slipknot.dbSelect("SP_P_SelectAllBIRReference")
        mcb.DataSource = dtCustomer
        mcb.DisplayMember = "fldPermitNo"
        mcb.ValueMember = "fldId"
        mcb.MultiColumnComboBoxElement.DropDownWidth = 350

        mcb.AutoFilter = True
        mcb.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim oermitNo As New FilterDescriptor With {
            .PropertyName = "fldPermitNo",
            .Operator = FilterOperator.Contains
        }
        mcb.EditorControl.MasterTemplate.FilterDescriptors.Add(oermitNo)

        mcb.SelectedValue = My.Settings.setInvBIRRef

    End Sub

    Private Sub loadPackingList()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT 
                                                       CONVERT(T0.fldID, CHAR) AS fldID, 
                                                       T0.fldName,
                                                       T0.fldDestination,
                                                       T0.fldDate,
                                                       T0.fldETD,
                                                       T0.fldETADestination,
                                                       T0.fldShippedVia,
                                                       T0.fldCustomerCode,
                                                       (SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = T0.fldCustomerCode LIMIT 1) AS customer
                                                       FROM tblHeaderPL T0 WHERE T0.fldClosed = 1")

        Dim fldID As New GridViewTextBoxColumn("ID")
        fldID.FieldName = "fldID"
        fldID.IsVisible = True
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldID)

        Dim fldName As New GridViewTextBoxColumn("Packing List Name")
        fldName.FieldName = "fldName"
        fldName.Width = 200
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldName)

        Dim fldCustomerCode As New GridViewTextBoxColumn("Customer Code")
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.IsVisible = False
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim customer As New GridViewTextBoxColumn("Customer")
        customer.FieldName = "customer"
        customer.Width = 120
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(customer)

        Dim fldDestination As New GridViewTextBoxColumn("Destination")
        fldDestination.FieldName = "fldDestination"
        fldDestination.Width = 150
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldDestination)

        Dim fldDate As New GridViewDateTimeColumn("Date")
        fldDate.FieldName = "fldDate"
        fldDate.Width = 120
        fldDate.Format = DateTimePickerFormat.Custom
        fldDate.CustomFormat = "MM/dd/yyyy"
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldDate)
        mcbPackingList.MultiColumnComboBoxElement.Columns("fldDate").FormatString = "{0:MM/dd/yyyy}"

        Dim fldETD As New GridViewDateTimeColumn("ETD")
        fldETD.FieldName = "fldETD"
        fldETD.Width = 120
        fldETD.Format = DateTimePickerFormat.Custom
        fldETD.CustomFormat = "MM/dd/yyyy"
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldETD)
        mcbPackingList.MultiColumnComboBoxElement.Columns("fldETD").FormatString = "{0:MM/dd/yyyy}"

        Dim fldETADestination As New GridViewDateTimeColumn("ETD Destination")
        fldETADestination.FieldName = "fldETADestination"
        fldETADestination.Width = 150
        fldETADestination.Format = DateTimePickerFormat.Custom
        fldETADestination.CustomFormat = "MM/dd/yyyy"
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldETADestination)
        mcbPackingList.MultiColumnComboBoxElement.Columns("fldETADestination").FormatString = "{0:MM/dd/yyyy}"

        Dim fldShippedVia As New GridViewTextBoxColumn("Shipped Via")
        fldShippedVia.FieldName = "fldShippedVia"
        fldShippedVia.Width = 150
        mcbPackingList.MultiColumnComboBoxElement.Columns.Add(fldShippedVia)

        mcbPackingList.DataSource = dt
        mcbPackingList.DisplayMember = "fldName"
        mcbPackingList.ValueMember = "fldID"
        'mcbPIC1.MultiColumnComboBoxElement.DropDownWidth = 500

        mcbPackingList.AutoSizeDropDownToBestFit = True
        mcbPackingList.AutoSizeDropDownColumnMode = BestFitColumnMode.AllCells
        mcbPackingList.AutoSizeDropDownHeight = True

        mcbPackingList.AutoFilter = True
        mcbPackingList.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim compositeFilter As New CompositeFilterDescriptor()
        Dim filterName As New FilterDescriptor("fldName", FilterOperator.Contains, "")
        Dim filterID As New FilterDescriptor("fldID", FilterOperator.Contains, "")
        compositeFilter.FilterDescriptors.Add(filterName)
        compositeFilter.FilterDescriptors.Add(filterID)
        compositeFilter.LogicalOperator = FilterLogicalOperator.Or
        Me.mcbPackingList.MultiColumnComboBoxElement.EditorControl.FilterDescriptors.Add(compositeFilter)

    End Sub

    Private Sub mcbPackingList_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPackingList.SelectedIndexChanged

        If FrmCreateInvoice.txtId.Text = String.Empty Then

            If mcbPackingList.SelectedIndex <> -1 Then
                If bwLoadData.IsBusy = False Then

                    mcbCustomer1.SelectedValue = Convert.ToString(mcbPackingList.EditorControl.CurrentRow.Cells("fldCustomerCode").Value)

                    dtpInvoiceDate.Value = Convert.ToDateTime(mcbPackingList.EditorControl.CurrentRow.Cells("fldETD").Value)
                    dtpETDFEAP.Value = Convert.ToDateTime(mcbPackingList.EditorControl.CurrentRow.Cells("fldETD").Value)

                    bwLoadData.RunWorkerAsync()
                End If
            Else
                mcbCustomer1.SelectedIndex = -1
                gvData.DataSource = Nothing

                dtpInvoiceDate.Value = Nothing
                dtpETDFEAP.Value = Nothing

                txtPONo.Clear()
            End If

        End If

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT 
                                          T0.fldID,
                                          T0.fldType,
                                          T0.fldHeaderID,
                                          T0.fldPONumber,
                                          T0.fldDescription,
                                          T0.fldItemID,
                                          T0.fldCustomerPartNumber,
                                          T0.fldPartName,
                                          T0.fldModelCode,
                                          T0.fldQtyPerBoxID,
                                          T0.fldNetWeight,
                                          T0.fldGrossWeight,
                                          T0.fldM3,
                                          T0.fldL,
                                          T0.fldW,
                                          T0.fldH,
                                          T0.fldNoOfBox,
                                          T0.fldLotNumber,
                                          T0.fldPalletNumber,
                                          T0.fldPalletNumberYear,
                                          T0.fldPalletID,
                                          T0.fldContainerID,
                                          T0.fldQty,
                                          T0.fldUOM,
                                          T0.fldContainerPalletNumber,
                                          T0.fldECINumber,
                                          T0.fldTimesDelivered,
                                          T0.fldECIDescription,
                                          T0.fldRemarks,
                                          T0.fldLCSID,
                                          T0.fldCSVFileName,
                                          T0.fldDateUploadedToFSIB,
                                          T0.fldCustCode,
                                          T0.fldEmpAdded,
                                          T0.fldDateAdded,
                                          CONCAT(T0.fldPalletNumber, ' / ', T0.fldPalletNumberYear) AS palletNo                                          
                                          FROM tblItemPL T0
                                          WHERE fldHeaderID = '" & Convert.ToString(mcbPackingList.SelectedValue) & "'                                                         
                                          ")

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData

        Dim result = (From T0 In myData.AsEnumerable
                      Group By Keys = New With {
                          Key .fldDescription = T0.Field(Of String)("fldDescription")
                          } Into G1 = Group
                      Select New With {
                           .itemActivity = G1.Select(Function(i) i.Field(Of String)("fldDescription"))
                      }).ToList


        ddActivity.Items.Clear()
        ddActivity.Items.Add("")

        For Each r In result
            ddActivity.Items.Add(r.itemActivity.Max)
        Next

        '//

        getPONumbersAndPallets()
    End Sub

    Private Sub loadShippedTo()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer ORDER BY fldCustomerName")

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.IsVisible = False
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer1.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.IsVisible = False
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        mcbCustomer1.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.IsVisible = False
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        mcbCustomer1.MultiColumnComboBoxElement.Columns.Add(fldLocation)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.IsVisible = False
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 100
        mcbCustomer1.MultiColumnComboBoxElement.Columns.Add(fldBusinessType)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 100
        mcbCustomer1.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        mcbCustomer1.DataSource = dt
        mcbCustomer1.DisplayMember = "fldCustomerName"
        mcbCustomer1.ValueMember = "fldCustomerCode"
        mcbCustomer1.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer1.AutoFilter = True
        mcbCustomer1.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldCustomerName"
        filterName.Operator = FilterOperator.Contains
        mcbCustomer1.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub loadSoldTo()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer ORDER BY fldCustomerName")

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.IsVisible = False
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer2.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.IsVisible = False
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        mcbCustomer2.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.IsVisible = False
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        mcbCustomer2.MultiColumnComboBoxElement.Columns.Add(fldLocation)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.IsVisible = False
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 100
        mcbCustomer2.MultiColumnComboBoxElement.Columns.Add(fldBusinessType)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 100
        mcbCustomer2.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        mcbCustomer2.DataSource = dt
        mcbCustomer2.DisplayMember = "fldCustomerName"
        mcbCustomer2.ValueMember = "fldCustomerCode"
        mcbCustomer2.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer2.AutoFilter = True
        mcbCustomer2.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldCustomerName"
        filterName.Operator = FilterOperator.Contains
        mcbCustomer2.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub mcbCustomer1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbCustomer1.SelectedIndexChanged

        If mcbCustomer1.SelectedIndex <> -1 Then

            txtCompName1.Text = Convert.ToString(mcbCustomer1.EditorControl.CurrentRow.Cells("fldDescription").Value)

            loadPIC1()

        Else

            mcbPIC1.DataSource = Nothing

            txtCompName1.Clear()

            mcbPIC1.Columns.Clear()

            txtAddress1.Clear()
            txtDept1.Clear()
            txtTelNo1.Clear()
            txtFaxNo1.Clear()

        End If

    End Sub

    Private Sub loadPIC1()

        mcbPIC1.Columns.Clear()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldDesignation, fldDepartment, fldGroup, fldAddress, fldTelNo, fldFaxNo, CONCAT(fldFirstName, ' ', fldLastName) AS contactPerson FROM tblContactPersons WHERE fldCustCode = '" & mcbCustomer1.SelectedValue & "' ")

        Dim contactPerson As New GridViewTextBoxColumn("Contacr Person")
        contactPerson.FieldName = "contactPerson"
        contactPerson.Width = 200
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(contactPerson)

        Dim fldDepartment As New GridViewTextBoxColumn("Department")
        fldDepartment.FieldName = "fldDepartment"
        fldDepartment.Width = 150
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldDepartment)

        Dim fldDesignation As New GridViewTextBoxColumn("Designation")
        fldDesignation.FieldName = "fldDesignation"
        fldDesignation.Width = 150
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldDesignation)

        Dim fldGroup As New GridViewTextBoxColumn("Group")
        fldGroup.FieldName = "fldGroup"
        fldGroup.Width = 150
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldGroup)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 200
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        mcbPIC1.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        mcbPIC1.DataSource = dt
        mcbPIC1.DisplayMember = "contactPerson"
        mcbPIC1.ValueMember = "contactPerson"
        'mcbPIC1.MultiColumnComboBoxElement.DropDownWidth = 500
        mcbPIC1.AutoSizeDropDownToBestFit = True
        mcbPIC1.AutoSizeDropDownColumnMode = BestFitColumnMode.AllCells
        mcbPIC1.AutoSizeDropDownHeight = True

        mcbPIC1.AutoFilter = True
        mcbPIC1.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "contactPerson"
        filterName.Operator = FilterOperator.Contains
        mcbPIC1.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub loadPIC2()

        mcbPIC2.Columns.Clear()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldDesignation, fldDepartment, fldGroup, fldAddress, fldTelNo, fldFaxNo, CONCAT(fldFirstName, ' ', fldLastName) AS contactPerson FROM tblContactPersons WHERE fldCustCode = '" & mcbCustomer2.SelectedValue & "' ")

        Dim contactPerson As New GridViewTextBoxColumn("Contacr Person")
        contactPerson.FieldName = "contactPerson"
        contactPerson.Width = 200
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(contactPerson)

        Dim fldDepartment As New GridViewTextBoxColumn("Department")
        fldDepartment.FieldName = "fldDepartment"
        fldDepartment.Width = 150
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldDepartment)

        Dim fldDesignation As New GridViewTextBoxColumn("Designation")
        fldDesignation.FieldName = "fldDesignation"
        fldDesignation.Width = 150
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldDesignation)

        Dim fldGroup As New GridViewTextBoxColumn("Group")
        fldGroup.FieldName = "fldGroup"
        fldGroup.Width = 150
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldGroup)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 200
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("Fax No.")
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        mcbPIC2.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        mcbPIC2.DataSource = dt
        mcbPIC2.DisplayMember = "contactPerson"
        mcbPIC2.ValueMember = "contactPerson"
        'mcbPIC1.MultiColumnComboBoxElement.DropDownWidth = 500
        mcbPIC2.AutoSizeDropDownToBestFit = True
        mcbPIC2.AutoSizeDropDownColumnMode = BestFitColumnMode.AllCells
        mcbPIC2.AutoSizeDropDownHeight = True

        mcbPIC2.AutoFilter = True
        mcbPIC2.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "contactPerson"
        filterName.Operator = FilterOperator.Contains
        mcbPIC2.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub mcbPIC1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPIC1.SelectedIndexChanged

        If mcbPIC1.SelectedIndex <> -1 Then

            txtDept1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldDepartment").Value)
            txtAddress1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldAddress").Value)
            txtTelNo1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldTelNo").Value)
            txtFaxNo1.Text = Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldFaxNo").Value)

        Else

            txtDept1.Clear()
            txtAddress1.Clear()
            txtTelNo1.Clear()
            txtFaxNo1.Clear()

        End If

    End Sub

    Private Sub mcbCustomer2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbCustomer2.SelectedIndexChanged

        If mcbCustomer2.SelectedIndex <> -1 Then

            txtCompName2.Text = Convert.ToString(mcbCustomer2.EditorControl.CurrentRow.Cells("fldDescription").Value)

            loadPIC2()

        Else

            mcbPIC2.DataSource = Nothing

            txtCompName2.Clear()

            mcbPIC2.Columns.Clear()

            txtAddress2.Clear()
            txtDept2.Clear()
            txtTelNo2.Clear()
            txtFaxNo2.Clear()

        End If

    End Sub

    Private Sub mcbPIC2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPIC2.SelectedIndexChanged

        If mcbPIC2.SelectedIndex <> -1 Then

            txtDept2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldDepartment").Value)
            txtAddress2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldAddress").Value)
            txtTelNo2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldTelNo").Value)
            txtFaxNo2.Text = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldFaxNo").Value)

        Else

            txtDept2.Clear()
            txtAddress2.Clear()
            txtTelNo2.Clear()
            txtFaxNo2.Clear()

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub loadBankAccounts()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT 
                                                       T0.fldId,
                                                       T0.fldAccountNo,
                                                       T0.fldAccountName,
                                                       T1.fldBankName,
                                                       T1.fldBranch,
                                                       T1.fldAddress,
                                                       T1.fldSwiftCode
                                                       FROM 
                                                       tblBankAccounts T0
                                                       LEFT JOIN tblBanks T1 ON T0.fldBank = T1.fldSwiftCode
                                                       ")

        Dim fldAccountNo As New GridViewTextBoxColumn("Account No.")
        fldAccountNo.FieldName = "fldAccountNo"
        fldAccountNo.Width = 120
        mcbAccountNo.MultiColumnComboBoxElement.Columns.Add(fldAccountNo)

        Dim fldAccountName As New GridViewTextBoxColumn("Account Name")
        fldAccountName.FieldName = "fldAccountName"
        fldAccountName.IsVisible = False
        mcbAccountNo.MultiColumnComboBoxElement.Columns.Add(fldAccountName)

        Dim fldBankName As New GridViewTextBoxColumn("Bank Name")
        fldBankName.FieldName = "fldBankName"
        fldBankName.IsVisible = False
        mcbAccountNo.MultiColumnComboBoxElement.Columns.Add(fldBankName)

        Dim fldBranch As New GridViewTextBoxColumn("Branch")
        fldBranch.FieldName = "fldBranch"
        fldBranch.IsVisible = False
        mcbAccountNo.MultiColumnComboBoxElement.Columns.Add(fldBranch)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.FieldName = "fldAddress"
        fldAddress.IsVisible = False
        mcbAccountNo.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldSwiftCode As New GridViewTextBoxColumn("Swift Code")
        fldSwiftCode.FieldName = "fldSwiftCode"
        fldSwiftCode.IsVisible = False
        mcbAccountNo.MultiColumnComboBoxElement.Columns.Add(fldSwiftCode)

        mcbAccountNo.DataSource = dt
        mcbAccountNo.DisplayMember = "fldAccountNo"
        mcbAccountNo.ValueMember = "fldAccountNo"
        mcbAccountNo.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbAccountNo.AutoFilter = True
        mcbAccountNo.AutoCompleteMode = AutoCompleteMode.Suggest

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldAccountNo"
        filterName.Operator = FilterOperator.Contains
        mcbAccountNo.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub mcbAccountNo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbAccountNo.SelectedIndexChanged

        If mcbAccountNo.SelectedIndex <> -1 Then

            txtAccountName.Text = Convert.ToString(mcbAccountNo.EditorControl.CurrentRow.Cells("fldAccountName").Value)
            txtBankName.Text = Convert.ToString(mcbAccountNo.EditorControl.CurrentRow.Cells("fldBankName").Value)
            txtBankBranch.Text = Convert.ToString(mcbAccountNo.EditorControl.CurrentRow.Cells("fldBranch").Value)
            txtBankAddress.Text = Convert.ToString(mcbAccountNo.EditorControl.CurrentRow.Cells("fldAddress").Value)
            txtSwiftCode.Text = Convert.ToString(mcbAccountNo.EditorControl.CurrentRow.Cells("fldSwiftCode").Value)

        Else

            txtAccountName.Clear()
            txtBankName.Clear()
            txtBankBranch.Clear()
            txtBankAddress.Clear()
            txtSwiftCode.Clear()

        End If

    End Sub

    Private Sub cbbUpload_Click(sender As Object, e As EventArgs) Handles cbbUpload.Click

        If BulletForMyValentine.isRW("fldModInvoice") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        My.Settings.setInvPreparedBy = mcbPreparedBy.SelectedValue
        My.Settings.setInvCheckedBy = mcbCheckedBy.SelectedValue
        My.Settings.setInvNotedBy = mcbNotedBy.SelectedValue
        My.Settings.setInvApprovedBy = mcbApprovedBy.SelectedValue
        My.Settings.setInvBIRRef = mcbBIRReference.SelectedValue
        My.Settings.Save()

        If FrmCreateInvoice.txtId.Text = String.Empty Then

            If mcbPackingList.SelectedIndex = -1 Then

                mcbPackingList.Select()
                RadMessageBox.Show("Invalid packing list", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            If seInvoiceNo.Value <= 0 Then

                seInvoiceNo.Focus()
                RadMessageBox.Show("Invalid invoice number", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            If mcbCustomer1.SelectedIndex = -1 Then

                mcbCustomer1.Select()
                RadMessageBox.Show("Invalid shipped to", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            If gvData.Rows.Count < 1 Then
                RadMessageBox.Show("No items to add", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            If RadMessageBox.Show("Are you sure want to save the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                cbbRefresh.Enabled = False
                cbbDeleteRow.Enabled = False
                cbbUpload.Enabled = False
                cbbExportData.Enabled = False
                cbbOptions.Enabled = False
                RadCollapsiblePanel1.Enabled = False

                Dim soldTo As String = Nothing
                Dim soldToCompName As String = Nothing
                Dim soldToPIC As String = Nothing
                Dim soldToPos As String = Nothing
                Dim soldToDept As String = Nothing
                Dim soldToAddress As String = Nothing
                Dim soldToTelNo As String = Nothing
                Dim soldToFaxNo As String = Nothing

                Dim etdMnl As Nullable(Of Date) = dtpETDManila.Value
                Dim etdFeap As Nullable(Of Date) = dtpETDFEAP.Value
                Dim etaCustomer As Nullable(Of Date) = dtpETACustomer.Value

                Dim accountNo As String = mcbAccountNo.SelectedValue

                If chkTriangularTrade.Checked = False Then

                    accountNo = Nothing

                    soldTo = mcbCustomer2.SelectedValue
                    soldToCompName = txtCompName2.Text
                    soldToPIC = Convert.ToString(mcbPIC2.SelectedValue)
                    soldToPos = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldDesignation").Value)
                    soldToDept = txtDept2.Text
                    soldToAddress = txtAddress2.Text
                    soldToTelNo = txtTelNo2.Text
                    soldToFaxNo = txtFaxNo2.Text

                End If

                If chkETDManila.Checked = False Then
                    etdMnl = Nothing
                End If

                If chkETDFEAP.Checked = False Then
                    etdFeap = Nothing
                End If

                If chkETACustomer.Checked = False Then
                    etaCustomer = Nothing
                End If

                If KillSwitch.addInvoiceHeader(mcbPackingList.SelectedValue,
                                            seInvoiceNo.Value,
                                            dtpInvoiceDate.Value,
                                            chkTriangularTrade.Checked,
                                            ddActivity.Text,
                                            mcbCustomer1.SelectedValue,
                                            txtCompName1.Text,
                                            mcbPIC1.SelectedValue,
                                            Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldDesignation").Value),
                                            txtDept1.Text,
                                            txtAddress1.Text,
                                            txtTelNo1.Text,
                                            txtFaxNo1.Text,
                                            soldTo,
                                            soldToCompName,
                                            soldToPIC,
                                            soldToPos,
                                            soldToDept,
                                            soldToAddress,
                                            soldToTelNo,
                                            soldToFaxNo,
                                            etdMnl,
                                            etdFeap,
                                            etaCustomer,
                                            txtDRNo.Text,
                                            txtPONo.Text,
                                            txtPCNo.Text,
                                            txtPaymentTerms.Text,
                                            txtFreightTerms.Text,
                                            ddTradeTerms.Text,
                                            mcbFreightCondition.SelectedValue,
                                            seNoOfDays.Value,
                                            ddCurrency.Text,
                                            seForexJPY.Value,
                                            seForexUSD.Value,
                                            ddShipVia.Text,
                                            dtpSailOnOrAbout.Value,
                                            txtUOM.Text,
                                            txtNoOfPackages.Text,
                                            txtPackingStyle.Text,
                                            Convert.ToString(mcbPreparedBy.SelectedValue),
                                            Convert.ToString(mcbPreparedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbPreparedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            Convert.ToString(mcbCheckedBy.SelectedValue),
                                            Convert.ToString(mcbCheckedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbCheckedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            Convert.ToString(mcbNotedBy.SelectedValue),
                                            Convert.ToString(mcbNotedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbNotedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            Convert.ToString(mcbApprovedBy.SelectedValue),
                                            Convert.ToString(mcbApprovedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbApprovedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            mcbBIRReference.SelectedValue,
                                            accountNo) Then

                    bwSave.RunWorkerAsync()

                End If

            End If

        Else

            If mcbCustomer1.SelectedIndex = -1 Then

                mcbCustomer1.Select()
                RadMessageBox.Show("Invalid shipped to", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
                Exit Sub
            End If

            If RadMessageBox.Show("Are you sure want to save the data?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                cbbRefresh.Enabled = False
                cbbDeleteRow.Enabled = False
                cbbUpload.Enabled = False
                cbbExportData.Enabled = False
                RadCollapsiblePanel1.Enabled = False

                Dim soldTo As String = Nothing
                Dim soldToCompName As String = Nothing
                Dim soldToPIC As String = Nothing
                Dim soldToPos As String = Nothing
                Dim soldToDept As String = Nothing
                Dim soldToAddress As String = Nothing
                Dim soldToTelNo As String = Nothing
                Dim soldToFaxNo As String = Nothing

                Dim etdMnl As Nullable(Of Date) = dtpETDManila.Value
                Dim etdFeap As Nullable(Of Date) = dtpETDFEAP.Value
                Dim etaCustomer As Nullable(Of Date) = dtpETACustomer.Value

                Dim accountNo As String = mcbAccountNo.SelectedValue

                If chkTriangularTrade.Checked = False Then

                    accountNo = Nothing

                    soldTo = mcbCustomer2.SelectedValue
                    soldToCompName = txtCompName2.Text
                    soldToPIC = Convert.ToString(mcbPIC2.SelectedValue)
                    soldToPos = Convert.ToString(mcbPIC2.EditorControl.CurrentRow.Cells("fldDesignation").Value)
                    soldToDept = txtDept2.Text
                    soldToAddress = txtAddress2.Text
                    soldToTelNo = txtTelNo2.Text
                    soldToFaxNo = txtFaxNo2.Text

                End If

                If chkETDManila.Checked = False Then
                    etdMnl = Nothing
                End If

                If chkETDFEAP.Checked = False Then
                    etdFeap = Nothing
                End If

                If chkETACustomer.Checked = False Then
                    etaCustomer = Nothing
                End If

                If KillSwitch.editInvoiceHeader(FrmCreateInvoice.txtId.Text,
                                            dtpInvoiceDate.Value,
                                            chkTriangularTrade.Checked,
                                            mcbCustomer1.SelectedValue,
                                            txtCompName1.Text,
                                            mcbPIC1.SelectedValue,
                                            Convert.ToString(mcbPIC1.EditorControl.CurrentRow.Cells("fldDesignation").Value),
                                            txtDept1.Text,
                                            txtAddress1.Text,
                                            txtTelNo1.Text,
                                            txtFaxNo1.Text,
                                            soldTo,
                                            soldToCompName,
                                            soldToPIC,
                                            soldToPos,
                                            soldToDept,
                                            soldToAddress,
                                            soldToTelNo,
                                            soldToFaxNo,
                                            etdMnl,
                                            etdFeap,
                                            etaCustomer,
                                            txtDRNo.Text,
                                            txtPONo.Text,
                                            txtPCNo.Text,
                                            txtPaymentTerms.Text,
                                            txtFreightTerms.Text,
                                            ddTradeTerms.Text,
                                            mcbFreightCondition.SelectedValue,
                                            seNoOfDays.Value,
                                            ddCurrency.Text,
                                            seForexJPY.Value,
                                            seForexUSD.Value,
                                            ddShipVia.Text,
                                            dtpSailOnOrAbout.Value,
                                            txtUOM.Text,
                                            txtNoOfPackages.Text,
                                            txtPackingStyle.Text,
                                            Convert.ToString(mcbPreparedBy.SelectedValue),
                                            Convert.ToString(mcbPreparedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbPreparedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            Convert.ToString(mcbCheckedBy.SelectedValue),
                                            Convert.ToString(mcbCheckedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbCheckedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            Convert.ToString(mcbNotedBy.SelectedValue),
                                            Convert.ToString(mcbNotedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbNotedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            Convert.ToString(mcbApprovedBy.SelectedValue),
                                            Convert.ToString(mcbApprovedBy.EditorControl.CurrentRow.Cells("fldEmpFullName").Value),
                                            Convert.ToString(mcbApprovedBy.EditorControl.CurrentRow.Cells("fldEmpJobTitle").Value),
                                            mcbBIRReference.SelectedValue,
                                            accountNo) Then

                    RadMessageBox.Show("Updated Successfully", "Info", MessageBoxButtons.OK, RadMessageIcon.Info)

                End If

            End If

        End If

    End Sub

    Private Sub loadData()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblInvoice WHERE fldId = '" & FrmCreateInvoice.txtId.Text & "'")

        If row IsNot Nothing Then

            mcbPackingList.SelectedValue = Convert.ToInt32(row.Item("fldPLID"))
            seInvoiceNo.Value = Convert.ToString(row.Item("fldInvoiceNo"))
            dtpInvoiceDate.Value = Convert.ToDateTime(row.Item("fldInvoiceDate"))
            chkTriangularTrade.Checked = Convert.ToBoolean(row.Item("fldTriangularTrade"))
            ddActivity.Text = Convert.ToString(row.Item("fldActivity"))
            mcbCustomer1.SelectedValue = Convert.ToString(row.Item("fldShippedTo"))
            txtCompName1.Text = Convert.ToString(row.Item("fldShippedToCompName"))
            mcbPIC1.SelectedValue = Convert.ToString(row.Item("fldShippedToPIC"))
            txtDept1.Text = Convert.ToString(row.Item("fldShippedToDept"))
            txtAddress1.Text = Convert.ToString(row.Item("fldShippedToAddress"))
            txtTelNo1.Text = Convert.ToString(row.Item("fldShippedToTelNo"))
            txtFaxNo1.Text = Convert.ToString(row.Item("fldShippedToFaxNo"))
            mcbCustomer2.SelectedValue = Convert.ToString(row.Item("fldSoldTo"))
            txtCompName2.Text = Convert.ToString(row.Item("fldSoldToCompName"))
            mcbPIC2.SelectedValue = Convert.ToString(row.Item("fldSoldToPIC"))
            txtDept2.Text = Convert.ToString(row.Item("fldSoldToDept"))
            txtAddress2.Text = Convert.ToString(row.Item("fldSoldToAddress"))
            txtTelNo2.Text = Convert.ToString(row.Item("fldSoldToTelNo"))
            txtFaxNo2.Text = Convert.ToString(row.Item("fldSoldToFaxNo"))

            If IsDBNull(row.Item("fldETDManila")) = False Then

                dtpETDManila.Value = Convert.ToDateTime(row.Item("fldETDManila"))
                chkETDManila.Checked = True

            Else

                dtpETDManila.Value = Nothing
                chkETDManila.Checked = False

            End If

            If IsDBNull(row.Item("fldETDFEAP")) = False Then

                dtpETDFEAP.Value = Convert.ToDateTime(row.Item("fldETDFEAP"))
                chkETDFEAP.Checked = True

            Else

                dtpETDFEAP.Value = Nothing
                chkETDFEAP.Checked = False

            End If

            If IsDBNull(row.Item("fldETACustomer")) = False Then

                dtpETACustomer.Value = Convert.ToDateTime(row.Item("fldETACustomer"))
                chkETACustomer.Checked = True

            Else

                dtpETACustomer.Value = Nothing
                chkETACustomer.Checked = False

            End If

            txtDRNo.Text = Convert.ToString(row.Item("fldDRNo"))
            txtPONo.Text = Convert.ToString(row.Item("fldPONo"))
            txtPCNo.Text = Convert.ToString(row.Item("fldPCNo"))
            txtPaymentTerms.Text = Convert.ToString(row.Item("fldTerms"))
            txtFreightTerms.Text = Convert.ToString(row.Item("fldFreightTerms"))
            ddTradeTerms.Text = Convert.ToString(row.Item("fldTradeTerms"))
            mcbFreightCondition.SelectedValue = Convert.ToString(row.Item("fldFreightCondition"))
            seNoOfDays.Value = Convert.ToInt32(row.Item("fldNoOfDays"))
            ddCurrency.Text = Convert.ToString(row.Item("fldCurrency"))
            seForexJPY.Value = Convert.ToInt32(row.Item("fldForex"))
            seForexUSD.Value = Convert.ToInt32(row.Item("fldForexUSD"))
            ddShipVia.Text = Convert.ToString(row.Item("fldShipVia"))
            dtpSailOnOrAbout.Value = Convert.ToDateTime(row.Item("fldSailingOnOrAbout"))
            txtUOM.Text = Convert.ToString(row.Item("fldInvoiceUOM"))
            txtNoOfPackages.Text = Convert.ToString(row.Item("fldNoOfPackages"))
            txtPackingStyle.Text = Convert.ToString(row.Item("fldPackingStyle"))
            mcbPreparedBy.SelectedValue = Convert.ToString(row.Item("fldPreparedBy"))
            mcbCheckedBy.SelectedValue = Convert.ToString(row.Item("fldCheckedBy"))
            mcbNotedBy.SelectedValue = Convert.ToString(row.Item("fldNotedBy"))
            mcbApprovedBy.SelectedValue = Convert.ToString(row.Item("fldApprovedBy"))
            mcbBIRReference.SelectedValue = Convert.ToString(row.Item("fldBIRReferenceID"))
            mcbAccountNo.SelectedValue = Convert.ToString(row.Item("fldAccountNo"))

            Dim dtItems As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblActual WHERE fldInvoiceID = '" & seInvoiceNo.Value & "'")

            gvData.DataSource = dtItems

        End If

    End Sub

    Private Sub chkETACustomer_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles chkETACustomer.ToggleStateChanged

        If chkETACustomer.Checked Then
            dtpETACustomer.Enabled = True
        Else
            dtpETACustomer.Enabled = False
            dtpETACustomer.Value = Nothing
        End If

    End Sub

    Private Sub chkTriangularTrade_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles chkTriangularTrade.ToggleStateChanged

        If chkTriangularTrade.Checked Then
            mcbPIC2.SelectedIndex = -1
            mcbCustomer2.SelectedIndex = -1

            panelSoldTo.Enabled = False
            panelBankAccount.Enabled = True
        Else
            mcbAccountNo.SelectedIndex = -1

            panelSoldTo.Enabled = True
            panelBankAccount.Enabled = False
        End If

    End Sub

    Private Sub cbbDeleteRow_Click(sender As Object, e As EventArgs) Handles cbbDeleteRow.Click

        If BulletForMyValentine.isRW("fldModInvoice") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If RadMessageBox.Show("Are you sure you want to delete " & gvData.SelectedRows.Count & " selected row(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
            Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(Me.gvData.SelectedRows.Count - 1) {}
            Me.gvData.SelectedRows.CopyTo(rows, 0)

            For i As Integer = 0 To rows.Length - 1
                Me.gvData.Rows.Remove(rows(i))
            Next
        End If

    End Sub

    'Private Sub test()

    '    Dim fldReferenceNo As String
    '    Dim fldCustomerPartNo As String
    '    Dim fldPartNo As String
    '    Dim fldPartName As String
    '    Dim fldQuantity As Decimal
    '    Dim fldUnitPrice As Decimal
    '    Dim fldUnit As String
    '    Dim fldDescription As String
    '    Dim fldModelCode As String
    '    Dim fldNetWeight As Decimal
    '    Dim fldGrossWeight As Decimal
    '    Dim fldM3 As Double
    '    Dim fldL As Double
    '    Dim fldW As Double
    '    Dim fldH As Double
    '    Dim fldNoOfBox As Integer
    '    Dim fldLotNumber As String

    '    For counter As Integer = 0 To gvData.Rows.Count - 1

    '        fldReferenceNo = Convert.ToString(gvData.Rows(counter).Cells("fldPONumber").Value)
    '        fldCustomerPartNo = Convert.ToString(gvData.Rows(counter).Cells("fldCustomerPartNumber").Value)
    '        fldPartName = Convert.ToString(gvData.Rows(counter).Cells("fldPartName").Value)
    '        fldQuantity = Convert.ToDecimal(gvData.Rows(counter).Cells("fldQty").Value)
    '        fldUnit = Convert.ToString(gvData.Rows(counter).Cells("fldUOM").Value)
    '        fldDescription = Convert.ToString(gvData.Rows(counter).Cells("fldDescription").Value)
    '        fldModelCode = Convert.ToString(gvData.Rows(counter).Cells("fldModelCode").Value)
    '        fldNetWeight = Convert.ToDouble(gvData.Rows(counter).Cells("fldNetWeight").Value)
    '        fldGrossWeight = Convert.ToDouble(gvData.Rows(counter).Cells("fldGrossWeight").Value)
    '        fldM3 = Convert.ToDouble(gvData.Rows(counter).Cells("fldM3").Value)
    '        fldL = Convert.ToDouble(gvData.Rows(counter).Cells("fldL").Value)
    '        fldW = Convert.ToDouble(gvData.Rows(counter).Cells("fldW").Value)
    '        fldH = Convert.ToDouble(gvData.Rows(counter).Cells("fldH").Value)
    '        fldNoOfBox = Convert.ToInt32(gvData.Rows(counter).Cells("fldNoOfBox").Value)
    '        fldLotNumber = Convert.ToString(gvData.Rows(counter).Cells("fldLotNumber").Value)

    '        fldPartNo = Slapshock.getItemCode(fldCustomerPartNo, Convert.ToString(mcbCustomer1.EditorControl.CurrentRow.Cells("fldCustomerName").Value))
    '        fldUnitPrice = Slapshock.getUnitPrice(fldCustomerPartNo)

    '        'If KillSwitch.addInvoiceItem(FrmCreateInvoice.txtId.Text, fldReferenceNo, fldCustomerPartNo, fldPartNo, fldPartName, fldQuantity, fldUnitPrice, fldUnit, fldDescription, fldModelCode, fldNetWeight, fldGrossWeight, fldM3, fldL, fldW, fldH, fldNoOfBox, fldLotNumber) Then
    '        '    lineStat = "OK"
    '        'Else
    '        '    lineStat = "NG"

    '        'End If

    '        'Dim percent As Double = counter / gvData.Rows.Count * 100
    '        'lineNo = counter
    '        'RadProgressBarElement1.Text = "Saving..."
    '        'bwSave.ReportProgress(Convert.ToInt32(percent))
    '        'Threading.Thread.Sleep(50)

    '    Next

    'End Sub

    Private lineNo As Integer
    Private lineStat As String

    Private Sub bwSave_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwSave.DoWork

        aedType = 1

        Dim fldReferenceNo As String
        Dim fldCustomerPartNo As String
        Dim fldPartNo As String
        Dim fldPartName As String
        Dim fldQuantity As Decimal
        Dim fldUnitPrice As Decimal
        Dim fldUnit As String
        Dim fldDescription As String
        Dim fldModelCode As String
        Dim fldNetWeight As Decimal
        Dim fldGrossWeight As Decimal
        Dim fldM3 As Double
        Dim fldL As Double
        Dim fldW As Double
        Dim fldH As Double
        Dim fldNoOfBox As Integer
        Dim fldLotNumber As String
        Dim fldPalletNumber As String
        Dim fldPalletNumberYear As String

        For counter As Integer = 0 To gvData.ChildRows.Count - 1

            fldReferenceNo = Convert.ToString(gvData.ChildRows(counter).Cells("fldPONumber").Value)
            fldCustomerPartNo = Convert.ToString(gvData.ChildRows(counter).Cells("fldCustomerPartNumber").Value)
            fldPartName = Convert.ToString(gvData.ChildRows(counter).Cells("fldPartName").Value)
            fldQuantity = Convert.ToDecimal(gvData.ChildRows(counter).Cells("fldQty").Value)
            fldUnit = Convert.ToString(gvData.ChildRows(counter).Cells("fldUOM").Value)
            fldDescription = Convert.ToString(gvData.ChildRows(counter).Cells("fldDescription").Value)
            fldModelCode = Convert.ToString(gvData.ChildRows(counter).Cells("fldModelCode").Value)
            fldNetWeight = Convert.ToDecimal(gvData.ChildRows(counter).Cells("fldNetWeight").Value)
            fldGrossWeight = Convert.ToDecimal(gvData.ChildRows(counter).Cells("fldGrossWeight").Value)
            fldM3 = Convert.ToDouble(gvData.ChildRows(counter).Cells("fldM3").Value)
            fldL = Convert.ToDouble(gvData.ChildRows(counter).Cells("fldL").Value)
            fldW = Convert.ToDouble(gvData.ChildRows(counter).Cells("fldW").Value)
            fldH = Convert.ToDouble(gvData.ChildRows(counter).Cells("fldH").Value)
            fldNoOfBox = Convert.ToInt32(gvData.ChildRows(counter).Cells("fldNoOfBox").Value)
            fldLotNumber = Convert.ToString(gvData.ChildRows(counter).Cells("fldLotNumber").Value)
            fldPalletNumber = Convert.ToString(gvData.ChildRows(counter).Cells("fldPalletNumber").Value)
            fldPalletNumberYear = Convert.ToString(gvData.ChildRows(counter).Cells("fldPalletNumberYear").Value)

            fldPartNo = Slapshock.getItemCode(fldCustomerPartNo, Convert.ToString(mcbCustomer1.EditorControl.CurrentRow.Cells("fldCustomerName").Value))
            fldUnitPrice = Slapshock.getUnitPrice(fldCustomerPartNo)

            If KillSwitch.addInvoiceItem(seInvoiceNo.Value,
                                         fldReferenceNo,
                                         fldCustomerPartNo,
                                         fldPartNo,
                                         fldPartName,
                                         fldQuantity,
                                         fldUnitPrice,
                                         fldUnit,
                                         fldDescription,
                                         fldModelCode,
                                         fldNetWeight,
                                         fldGrossWeight,
                                         fldM3,
                                         fldL,
                                         fldW,
                                         fldH,
                                         fldNoOfBox,
                                         fldLotNumber,
                                         fldPalletNumber,
                                         fldPalletNumberYear) Then
                lineStat = "OK"
            Else
                lineStat = "NG"

            End If

            Dim percent As Double = counter / gvData.ChildRows.Count * 100
            lineNo = counter
            RadProgressBarElement1.Text = "Saving..."
            bwSave.ReportProgress(Convert.ToInt32(percent))
            Threading.Thread.Sleep(50)

        Next

    End Sub

    Private Sub bwSave_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwSave.ProgressChanged
        gvData.CurrentRow = gvData.ChildRows(lineNo)
        gvData.CurrentRow.Cells("Status").Value = lineStat
        gvData.CurrentRow.Cells("fldWarning").Value = errorMessage

        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwSave_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwSave.RunWorkerCompleted
        RadProgressBarElement1.Value1 = 100
        RadProgressBarElement1.Text = "Done"
    End Sub

    Private Sub gvData_CellFormatting(sender As Object, e As Telerik.WinControls.UI.CellFormattingEventArgs) Handles gvData.CellFormatting

        If FrmCreateInvoice.txtId.Text = String.Empty Then

            If (e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "OK") Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.LimeGreen
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            ElseIf e.CellElement.ColumnInfo.Name = "Status" And Convert.ToString(e.CellElement.RowInfo.Cells("Status").Value) = "NG" Then
                e.CellElement.DrawFill = True
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                e.CellElement.BackColor = Color.Red
                e.CellElement.Font = New Font("Arial", 10, FontStyle.Bold)
            Else
                e.CellElement.DrawFill = False
                e.CellElement.BackColor = DefaultBackColor
            End If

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

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub ddActivity_SelectedIndexChanged(sender As Object, e As UI.Data.PositionChangedEventArgs) Handles ddActivity.SelectedIndexChanged

        If ddActivity.Text = "" Then
            gvData.FilterDescriptors.Clear()
        Else
            gvData.FilterDescriptors.Clear()

            Dim activityFilter As New FilterDescriptor
            activityFilter.PropertyName = "fldDescription"
            activityFilter.Operator = FilterOperator.Contains
            activityFilter.Value = ddActivity.Text
            gvData.FilterDescriptors.Add(activityFilter)
        End If

        getPONumbersAndPallets()

    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub getPONumbersAndPallets()

        If gvData.ChildRows.Count > 0 Then
            Dim dtPO As New DataTable
            dtPO.Columns.Add("PONo", GetType(String))
            dtPO.Columns.Add("Pallet", GetType(String))
            dtPO.Columns.Add("UOM", GetType(String))

            For Each row As GridViewRowInfo In gvData.ChildRows

                'If Convert.ToString(row.Cells("fldPONumber").Value).TrimStart.TrimEnd <> String.Empty Then
                dtPO.Rows.Add(Convert.ToString(row.Cells("fldPONumber").Value),
                              Convert.ToString(row.Cells("fldPalletNumber").Value) & Convert.ToString(row.Cells("fldPalletNumberYear").Value),
                              Convert.ToString(row.Cells("fldUOM").Value))
                'End If

            Next

            'GET NUMBER OF PO's

            Dim result = (From T0 In dtPO.AsEnumerable
                          Group By Keys = New With {
                            Key .PONo = T0.Field(Of String)("PONo")
                          } Into G1 = Group
                          Select New With {
                            .PONumber = G1.Select(Function(i) i.Field(Of String)("PONo"))
                         }).ToList

            Dim poNoCollection As String = String.Empty

            For Each r In result
                poNoCollection = poNoCollection & "," & Convert.ToString(r.PONumber.Max)
            Next

            If poNoCollection <> String.Empty Then
                txtPONo.Text = poNoCollection.TrimStart(","c).TrimEnd(","c).TrimStart.TrimEnd
            Else
                txtPONo.Clear()
            End If

            'GET HOW MANY PALLETS

            Dim result2 = (From T0 In dtPO.AsEnumerable
                           Group By Keys = New With {
                            Key .pallet = T0.Field(Of String)("Pallet")
                          } Into G1 = Group
                           Select New With {
                            .palletNo = G1.Select(Function(i) i.Field(Of String)("Pallet"))
                         }).ToList

            txtNoOfPackages.Text = result2.Count.ToString

            'GET HOW MANY UOM
            Dim result3 = (From T0 In dtPO.AsEnumerable
                           Group By Keys = New With {
                            Key .UOM = T0.Field(Of String)("UOM").ToUpper
                          } Into G1 = Group
                           Select New With {
                            .UNIT = G1.Select(Function(i) i.Field(Of String)("UOM"))
                         }).ToList

            Dim UOMCollection As String = String.Empty

            For Each r In result3
                UOMCollection = UOMCollection & "," & Convert.ToString(r.UNIT.Max)
            Next

            If UOMCollection <> String.Empty Then
                txtUOM.Text = UOMCollection.TrimStart(","c).TrimEnd(","c).TrimStart.TrimEnd
            Else
                txtUOM.Clear()
            End If

        Else
            txtPONo.Clear()
            txtNoOfPackages.Clear()
            txtUOM.Clear()
        End If

    End Sub

End Class
