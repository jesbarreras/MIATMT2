Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class FrmPO
    Private Sub FrmPO_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpIssuedDate.Format = DateTimePickerFormat.Custom
        dtpIssuedDate.CustomFormat = "MMM dd, yyyy"
        dtpIssuedDate.Value = Today

        dtpETA.Format = DateTimePickerFormat.Custom
        dtpETA.CustomFormat = "MMM dd, yyyy"
        dtpETA.Value = Today

        loadCustomer()
    End Sub

    Private Sub loadCustomer()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblCustomer")

        Dim fldCustomerCode As New GridViewTextBoxColumn("Code")
        fldCustomerCode.IsVisible = False
        fldCustomerCode.FieldName = "fldCustomerCode"
        fldCustomerCode.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerCode)

        Dim fldDescription As New GridViewTextBoxColumn("Description")
        fldDescription.IsVisible = False
        fldDescription.FieldName = "fldDescription"
        fldDescription.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldDescription)

        Dim fldLocation As New GridViewTextBoxColumn("Location")
        fldLocation.IsVisible = False
        fldLocation.FieldName = "fldLocation"
        fldLocation.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldLocation)

        Dim fldAddress As New GridViewTextBoxColumn("Address")
        fldAddress.IsVisible = False
        fldAddress.FieldName = "fldAddress"
        fldAddress.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldAddress)

        Dim fldTelNo As New GridViewTextBoxColumn("Tel No.")
        fldTelNo.IsVisible = False
        fldTelNo.FieldName = "fldTelNo"
        fldTelNo.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldTelNo)

        Dim fldFaxNo As New GridViewTextBoxColumn("FAX No.")
        fldFaxNo.IsVisible = False
        fldFaxNo.FieldName = "fldFaxNo"
        fldFaxNo.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldFaxNo)

        Dim fldBusinessType As New GridViewTextBoxColumn("Business Type")
        fldBusinessType.IsVisible = False
        fldBusinessType.FieldName = "fldBusinessType"
        fldBusinessType.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldBusinessType)

        Dim fldContactPerson As New GridViewTextBoxColumn("Contact Person")
        fldContactPerson.IsVisible = False
        fldContactPerson.FieldName = "fldContactPerson"
        fldContactPerson.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldContactPerson)

        Dim fldCustomerName As New GridViewTextBoxColumn("Customer")
        fldCustomerName.FieldName = "fldCustomerName"
        fldCustomerName.Width = 100
        mcbCustomer.MultiColumnComboBoxElement.Columns.Add(fldCustomerName)

        mcbCustomer.DataSource = dt
        mcbCustomer.DisplayMember = "fldCustomerName"
        mcbCustomer.ValueMember = "fldCustomerCode"
        mcbCustomer.MultiColumnComboBoxElement.DropDownWidth = 300

        mcbCustomer.AutoFilter = True
        mcbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filterName As New FilterDescriptor()
        filterName.PropertyName = "fldCustomerName"
        filterName.Operator = FilterOperator.Contains
        mcbCustomer.EditorControl.MasterTemplate.FilterDescriptors.Add(filterName)

    End Sub

    Private Sub mcbCustomer_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbCustomer.SelectedIndexChanged

        If mcbCustomer.SelectedIndex < 0 Then

        Else

        End If

    End Sub
End Class
