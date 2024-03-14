Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmPackingListD
    Private Sub FrmPackingListD_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        readyGrid()
    End Sub

    Public Sub readyGrid()

        'Dim box As New Box

        Dim id As New GridViewTextBoxColumn("ID")
        id.FieldName = "fldID"
        id.MinWidth = 80
        id.TextAlignment = ContentAlignment.MiddleCenter
        id.ReadOnly = True
        gvData.Columns.Add(id)

        Dim itemID As New GridViewTextBoxColumn("ID")
        itemID.FieldName = "fldItemID"
        itemID.MinWidth = 80
        itemID.TextAlignment = ContentAlignment.MiddleCenter
        itemID.ReadOnly = True
        itemID.IsVisible = False
        gvData.Columns.Add(itemID)

        Dim poNo As New GridViewTextBoxColumn("PO No.")
        poNo.FieldName = "fldPONumber"
        poNo.MinWidth = 150
        poNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(poNo)

        Dim description As New GridViewTextBoxColumn("Description")
        description.FieldName = "fldDescription"
        description.MinWidth = 80
        description.TextAlignment = ContentAlignment.MiddleCenter
        description.ReadOnly = True
        gvData.Columns.Add(description)

        Dim customerPartNumber As New GridViewTextBoxColumn("Customer P. No.")
        customerPartNumber.FieldName = "fldCustomerPartNumber"
        customerPartNumber.MinWidth = 100
        customerPartNumber.ReadOnly = True
        customerPartNumber.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(customerPartNumber)

        Dim feapPartNumber As New GridViewTextBoxColumn("FEAP P. No.")
        feapPartNumber.FieldName = "fldFeapPartNumber"
        feapPartNumber.MinWidth = 100
        feapPartNumber.ReadOnly = True
        feapPartNumber.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(feapPartNumber)

        Dim partName As New GridViewTextBoxColumn("Part Name")
        partName.FieldName = "fldPartName"
        partName.MinWidth = 150
        partName.ReadOnly = True
        partName.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(partName)

        Dim code As New GridViewTextBoxColumn("Code")
        code.FieldName = "fldCode"
        code.MinWidth = 80
        code.ReadOnly = True
        code.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(code)

        Dim unitPrice As New GridViewDecimalColumn("Unit Price")
        unitPrice.FieldName = "fldUnitPrice"
        unitPrice.MinWidth = 100
        unitPrice.ThousandsSeparator = True
        unitPrice.FormatString = "{0:#,##0.00}"
        unitPrice.ReadOnly = True
        gvData.Columns.Add(unitPrice)

        Dim currencyUnit As New GridViewTextBoxColumn("Currency Unit")
        currencyUnit.FieldName = "fldCurrencyUnit"
        currencyUnit.MinWidth = 100
        currencyUnit.TextAlignment = ContentAlignment.MiddleCenter
        currencyUnit.ReadOnly = True
        gvData.Columns.Add(currencyUnit)

        Dim qtyPerBox As New GridViewComboBoxColumn("Qty Per Box")
        qtyPerBox.FieldName = "fldQtyPerBox"
        qtyPerBox.MinWidth = 100
        'qtyPerBox.ThousandsSeparator = True
        qtyPerBox.TextAlignment = ContentAlignment.MiddleCenter
        'qtyPerBox.DataSource = box.loadQtyPerBox(gridView.Columns(""))     ' -------------- TBA ----------------
        'qtyPerBox.ValueMember = "fldID"
        'qtyPerBox.DisplayMember = "fldQtyPerBox"

        'qtyPerBox.FormatString = "{0:#,##0}"
        'qtyPerBox.ReadOnly = True
        gvData.Columns.Add(qtyPerBox)

        Dim netWeight As New GridViewDecimalColumn("Net Weight")
        netWeight.FieldName = "fldNetWeight"
        netWeight.MinWidth = 100
        netWeight.ThousandsSeparator = True
        netWeight.FormatString = "{0:#,##0.00}"
        netWeight.DecimalPlaces = 2
        netWeight.ReadOnly = True
        gvData.Columns.Add(netWeight)

        Dim grossWeight As New GridViewDecimalColumn("Gross Weight")
        grossWeight.FieldName = "fldGrossWeight"
        grossWeight.MinWidth = 100
        grossWeight.ThousandsSeparator = True
        grossWeight.FormatString = "{0:#,##0.00}"
        grossWeight.DecimalPlaces = 2
        grossWeight.ReadOnly = True
        gvData.Columns.Add(grossWeight)

        Dim cubicMeter As New GridViewDecimalColumn("M3")
        cubicMeter.FieldName = "fldCubicMeter"
        cubicMeter.MinWidth = 100
        cubicMeter.ThousandsSeparator = True
        cubicMeter.FormatString = "{0:#,##0.00}"
        cubicMeter.DecimalPlaces = 2
        cubicMeter.ReadOnly = True
        gvData.Columns.Add(cubicMeter)

        Dim length As New GridViewDecimalColumn("Length")
        length.FieldName = "fldLength"
        length.MinWidth = 100
        length.ThousandsSeparator = True
        length.FormatString = "{0:#,##0.00}"
        length.DecimalPlaces = 2
        length.ReadOnly = True
        gvData.Columns.Add(length)

        Dim width As New GridViewDecimalColumn("Width")
        width.FieldName = "fldWidth"
        width.MinWidth = 100
        width.ThousandsSeparator = True
        width.FormatString = "{0:#,##0.00}"
        width.DecimalPlaces = 2
        width.ReadOnly = True
        gvData.Columns.Add(width)

        Dim height As New GridViewDecimalColumn("Height")
        height.FieldName = "fldHeight"
        height.MinWidth = 100
        height.ThousandsSeparator = True
        height.FormatString = "{0:#,##0.00}"
        height.DecimalPlaces = 2
        height.ReadOnly = True
        gvData.Columns.Add(height)

        Dim lotNo As New GridViewTextBoxColumn("Lot No.")
        lotNo.FieldName = "fldLotNumber"
        lotNo.MinWidth = 100
        lotNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(lotNo)

        Dim noOfBox As New GridViewDecimalColumn("No. of Box")
        noOfBox.FieldName = "fldNoOfBox"
        noOfBox.MinWidth = 100
        noOfBox.ThousandsSeparator = True
        noOfBox.FormatString = "{0:#,##0}"
        gvData.Columns.Add(noOfBox)

        Dim palletNo As New GridViewDecimalColumn("Pallet No.")
        palletNo.FieldName = "fldPalletNumber"
        palletNo.MinWidth = 100
        palletNo.ThousandsSeparator = True
        palletNo.TextAlignment = ContentAlignment.MiddleCenter
        palletNo.FormatString = "{0:0}"
        gvData.Columns.Add(palletNo)

        Dim palletNoYear As New GridViewDecimalColumn("Pallet No. Year")
        palletNoYear.FieldName = "fldPalletNumberYear"
        palletNoYear.MinWidth = 100
        palletNoYear.ThousandsSeparator = True
        palletNoYear.TextAlignment = ContentAlignment.MiddleCenter
        palletNoYear.FormatString = "{0:0000}"
        gvData.Columns.Add(palletNoYear)

        Dim palletType As New GridViewTextBoxColumn("Pallet Type")
        palletType.FieldName = "fldPalletType"
        palletType.MinWidth = 100
        palletType.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(palletType)

        Dim containerType As New GridViewTextBoxColumn("Container Type")
        containerType.FieldName = "fldContainerType"
        containerType.MinWidth = 100
        containerType.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(containerType)

        Dim qty As New GridViewDecimalColumn("Qty")
        qty.FieldName = "fldQty"
        qty.MinWidth = 100
        qty.ThousandsSeparator = True
        qty.FormatString = "{0:#,##0}"
        gvData.Columns.Add(qty)

        Dim uom As New GridViewComboBoxColumn("UOM")
        uom.FieldName = "fldUOM"
        uom.MinWidth = 100
        uom.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDown
        uom.TextAlignment = ContentAlignment.MiddleCenter
        uom.DataSource = New String() {"pc", "kg", "unit", "m", "set"}
        gvData.Columns.Add(uom)

        Dim containerPalletNo As New GridViewDecimalColumn("Container Pallet No.")
        containerPalletNo.FieldName = "fldContainerPalletNumber"
        containerPalletNo.MinWidth = 100
        containerPalletNo.ThousandsSeparator = True
        containerPalletNo.FormatString = "{0:0}"
        gvData.Columns.Add(containerPalletNo)

        Dim timesDelivered As New GridViewComboBoxColumn("Times Delivered")
        timesDelivered.FieldName = "fldTimesDelivered"
        timesDelivered.MinWidth = 100
        timesDelivered.TextAlignment = ContentAlignment.MiddleCenter
        timesDelivered.DataSource = New String() {"", "INITIAL", "2ND", "3RD"}
        gvData.Columns.Add(timesDelivered)

        Dim eciNo As New GridViewTextBoxColumn("ECI No.")
        eciNo.FieldName = "fldECINumber"
        eciNo.MinWidth = 100
        eciNo.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(eciNo)

        Dim eciDescription As New GridViewTextBoxColumn("ECI Description")
        eciDescription.FieldName = "fldECIDescription"
        eciDescription.MinWidth = 100
        eciDescription.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(eciDescription)

        Dim itemType As New GridViewTextBoxColumn("Item Type")
        itemType.FieldName = "fldItemType"
        itemType.MinWidth = 100
        itemType.TextAlignment = ContentAlignment.MiddleCenter
        itemType.ReadOnly = True
        gvData.Columns.Add(itemType)

        Dim remarks As New GridViewTextBoxColumn("Remarks")
        remarks.FieldName = "fldRemarks"
        remarks.MinWidth = 100
        remarks.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(remarks)

        Dim fldLCSID As New GridViewTextBoxColumn("LCS ID")
        fldLCSID.FieldName = "fldLCSID"
        fldLCSID.MinWidth = 120
        fldLCSID.IsVisible = False
        fldLCSID.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldLCSID)

        Dim fldCSVFileName As New GridViewTextBoxColumn("CSV File Name")
        fldCSVFileName.FieldName = "fldCSVFileName"
        fldCSVFileName.MinWidth = 120
        fldCSVFileName.IsVisible = False
        fldCSVFileName.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldCSVFileName)

        Dim fldCustCode As New GridViewTextBoxColumn("FSIB Customer Code")
        fldCustCode.FieldName = "fldCustCode"
        fldCustCode.MinWidth = 120
        fldCustCode.IsVisible = False
        fldCustCode.TextAlignment = ContentAlignment.MiddleCenter
        gvData.Columns.Add(fldCustCode)

        Dim fldDateUploadedToFSIB As New GridViewDateTimeColumn("Date Uploaded to FSIB")
        fldDateUploadedToFSIB.FieldName = "fldDateUploadedToFSIB"
        fldDateUploadedToFSIB.MinWidth = 150
        fldDateUploadedToFSIB.FormatString = "{0:MM/dd/yy - hh:mm tt}"
        fldDateUploadedToFSIB.IsVisible = False
        gvData.Columns.Add(fldDateUploadedToFSIB)

        Dim empAdded As New GridViewTextBoxColumn("Emp. Added")
        empAdded.FieldName = "fldEmpAdded"
        empAdded.MinWidth = 150
        empAdded.ReadOnly = True
        gvData.Columns.Add(empAdded)

        Dim dateAdded As New GridViewDateTimeColumn("Date Added")
        dateAdded.FieldName = "fldDateAdded"
        dateAdded.MinWidth = 150
        dateAdded.FormatString = "{0:MM/dd/yy - hh:mm tt}"
        dateAdded.ReadOnly = True
        gvData.Columns.Add(dateAdded)

        gvData.ShowFilteringRow = False
        gvData.EnableFiltering = True
        gvData.MultiSelect = True
        gvData.ShowGroupPanel = False
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False

        Dim fldUnitPriceSum As New GridViewSummaryItem("fldUnitPrice", "{0:N2}", GridAggregateFunction.Sum)
        Dim fldQtyPerBoxSum As New GridViewSummaryItem("fldQtyPerBox", "{0:N2}", GridAggregateFunction.Sum)
        Dim qtySum As New GridViewSummaryItem("fldQty", "{0:N2}", GridAggregateFunction.Sum)

        Dim summaryRowItem As New GridViewSummaryRowItem

        summaryRowItem.Add(fldUnitPriceSum)
        summaryRowItem.Add(fldQtyPerBoxSum)
        summaryRowItem.Add(qtySum)

        gvData.SummaryRowsBottom.Add(summaryRowItem)

    End Sub

    Private Sub getData()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblItemPL WHERE fldHeaderID = '" & txtID.Text & "'")

        gvData.DataSource = dt

    End Sub

    Private Sub FrmPackingListD_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        getData()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        getData()
    End Sub
End Class
