'Imports FEAPNS.DataAccess
'Imports FEAPNS.HRMS
Imports Telerik.Documents
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Fixed.Model.ColorSpaces
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Public Class FrmAndonEdit

    'Dim ConnectionHRMS As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim CompositeFilter As New CompositeFilterDescriptor
    Dim code As New FilterDescriptor
    Dim partName As New FilterDescriptor

    Dim employeeName As New FilterDescriptor
    Dim employeeId As New FilterDescriptor
    Private Sub btnSubmitEngAction_Click(sender As Object, e As EventArgs)

        'Slipknot.addParameter("parActionFinish", rtpFinish.Value)
        '    Slipknot.addParameter("parQualityResult", ddQualityResult.Text)
        '    Slipknot.addParameter("parMaterial", cbMaterial.CheckState)
        '    Slipknot.addParameter("parMethod", cbMethod.CheckState)
        '    Slipknot.addParameter("parMachine", cbMachine.CheckState)
        '    Slipknot.addParameter("parMan", cbMan.CheckState)
        '    Slipknot.addParameter("parCheckedBy", ddCheckby.Text)
        '    Slipknot.addParameter("parEngComment", txtEngComment.Text)
        '    Slipknot.dbAED("SP_UpdateAndonReport1")
        '    RadMessageBox.SetThemeName("VisualStudio2012Dark")
        '    RadMessageBox.Show("The report updated successfully!", "SUCCESS!", MessageBoxButtons.OK, RadMessageIcon.Info)
        '    FrmAndonReport.ReloadTable()
        '    Me.Close()




    End Sub

    Private Sub FrmAndonEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'loadDropdown()

        loadCheckBy()
        loadLineLeader()
        loadQC()

        'Dim AndonPersonCheckedBy As DataTable = ConnectionHRMS.MyQuery("Select fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")
        'ddCheckby.DataSource = AndonPersonCheckedBy
        'ddCheckby.DisplayMember = "fldEmpName"
        'ddCheckby.ValueMember = "fldEmpName"
        'ddCheckby.AutoCompleteDataSource = AndonPersonCheckedBy
        'ddCheckby.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        'ddCheckby.AutoCompleteDisplayMember = "fldEmpName"
        'ddCheckby.AutoCompleteValueMember = "fldEmpName"
        'ddCheckby.Text = ""

        LoadRecord()
    End Sub

    Private Sub loadDropdown()

        CompositeFilter = New CompositeFilterDescriptor()
        partName = New FilterDescriptor("fldPartName", FilterOperator.Contains, "")
        code = New FilterDescriptor("fldItemCode", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(partName)
        CompositeFilter.FilterDescriptors.Add(code)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

    End Sub

    Private Sub LoadRecord()

        Dim dataRow As DataRow = Slipknot.rowSelectManual("Select * from  tblAndonReport where fldId=" + txtID.Text)
        If dataRow IsNot Nothing Then

            If IsDBNull(dataRow.Item("fldActionStart")) Then
                rtpStart.Value = Nothing
            Else
                rtpStart.Value = dataRow.Item("fldActionStart")
            End If

            txtCountermeasure.Text = Convert.ToString(dataRow.Item("fldActionCounter"))

            If IsDBNull(dataRow.Item("fldActionFinish")) Then
                rtpFinish.Value = Nothing
            Else
                rtpFinish.Value = dataRow.Item("fldActionFinish")
            End If

            ddQualityResult.Text = Convert.ToString(dataRow.Item("fldQualityResult"))
            mcbCheckedBy.Text = Convert.ToString(dataRow.Item("fldCheckby"))
            txtEngComment.Text = Convert.ToString(dataRow.Item("fldEngComment"))

            If IsDBNull(dataRow.Item("fldDryer")) Then
                cbDryer.Checked = Nothing
            Else
                cbDryer.Checked = dataRow.Item("fldDryer")
            End If

            If IsDBNull(dataRow.Item("fldMTC")) Then
                cbMTC.Checked = Nothing
            Else
                cbMTC.Checked = dataRow.Item("fldMTC")
            End If

            If IsDBNull(dataRow.Item("fldMaterial")) Then
                cbMaterial.Checked = Nothing
            Else
                cbMaterial.Checked = dataRow.Item("fldMaterial")
            End If

            If IsDBNull(dataRow.Item("fldMachine")) Then
                cbMachine.Checked = Nothing
            Else
                cbMachine.Checked = dataRow.Item("fldMachine")
            End If

            If IsDBNull(dataRow.Item("fldMethod")) Then
                cbMethod.Checked = Nothing
            Else
                cbMethod.Checked = dataRow.Item("fldMethod")
            End If

            If IsDBNull(dataRow.Item("fldMan")) Then
                cbMan.Checked = Nothing
            Else
                cbMan.Checked = dataRow.Item("fldMan")
            End If

            If IsDBNull(dataRow.Item("fldVerifyLL")) Then
                mcbVerifyLineLeader.Text = Nothing
            Else
                mcbVerifyLineLeader.Text = dataRow.Item("fldVerifyLL")
            End If

            If IsDBNull(dataRow.Item("fldVerifyQC")) Then
                mcbVerifyQC.Text = Nothing
            Else
                mcbVerifyQC.Text = dataRow.Item("fldVerifyQC")
            End If

        End If
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click

        If txtCountermeasure.Text <> "" And mcbVerifyLineLeader.Text <> "" And mcbVerifyQC.Text <> "" And
            ddQualityResult.Text <> "" And mcbCheckedBy.Text <> "" And txtEngComment.Text <> "" Then

            Slipknot.addParameter("parID", globalVariables.AndonReportID)
            Slipknot.addParameter("parActionStart", rtpStart.Value)
            Slipknot.addParameter("parCountermeasure", txtCountermeasure.Text)
            Slipknot.addParameter("parDryer", cbDryer.Checked)
            Slipknot.addParameter("parMTC", cbMTC.Checked)
            Slipknot.addParameter("parSM", cbSM.Checked)
            Slipknot.addParameter("parVerifyLL", mcbVerifyLineLeader.Text)
            Slipknot.addParameter("parVerifyLLEmpNo", mcbVerifyLineLeader.SelectedValue)
            Slipknot.addParameter("parVerifyQC", mcbVerifyQC.Text)
            Slipknot.addParameter("parVerifyQCEmpNo", mcbVerifyQC.SelectedValue)
            Slipknot.addParameter("parActionFinish", rtpFinish.Value)
            Slipknot.addParameter("parQualityResult", ddQualityResult.Text)
            Slipknot.addParameter("parMaterial", cbMaterial.Checked)
            Slipknot.addParameter("parMethod", cbMethod.Checked)
            Slipknot.addParameter("parMachine", cbMachine.Checked)
            Slipknot.addParameter("parMan", cbMan.Checked)
            Slipknot.addParameter("parCheckedBy", mcbCheckedBy.Text)
            Slipknot.addParameter("parVerifyCheckbyEmpNo", mcbCheckedBy.SelectedValue)
            Slipknot.addParameter("parEngComment", txtEngComment.Text)
            Slipknot.dbAED("SP_UpdateAndonReport1")

            Me.Close()

        End If



    End Sub

    Private Sub loadLineLeader()
        Dim fldEmpName As New GridViewTextBoxColumn("NAME")
        fldEmpName.FieldName = "fldEmpName"
        fldEmpName.Width = 200
        mcbVerifyLineLeader.MultiColumnComboBoxElement.Columns.Add(fldEmpName)

        Dim fldEmpNo As New GridViewTextBoxColumn("ID")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 80
        mcbVerifyLineLeader.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim Employee As DataTable = Slipknot.dbSelectEmp_Sql("Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")

        mcbVerifyLineLeader.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbVerifyLineLeader.DataSource = Employee

        mcbVerifyLineLeader.AutoFilter = True
        mcbVerifyLineLeader.ValueMember = "fldEmpNo"

        CompositeFilter = New CompositeFilterDescriptor()
        employeeName = New FilterDescriptor("fldEmpName", FilterOperator.Contains, "")
        employeeId = New FilterDescriptor("fldEmpNo", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(employeeName)
        CompositeFilter.FilterDescriptors.Add(employeeId)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

        mcbVerifyLineLeader.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbVerifyLineLeader.MultiColumnComboBoxElement.DropDownWidth = 350

        mcbVerifyLineLeader.Text = ""

    End Sub

    Private Sub loadQC()
        Dim fldEmpName As New GridViewTextBoxColumn("NAME")
        fldEmpName.FieldName = "fldEmpName"
        fldEmpName.Width = 200
        mcbVerifyQC.MultiColumnComboBoxElement.Columns.Add(fldEmpName)

        Dim fldEmpNo As New GridViewTextBoxColumn("ID")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 80
        mcbVerifyQC.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim Employee As DataTable = Slipknot.dbSelectEmp_Sql("Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")

        mcbVerifyQC.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbVerifyQC.DataSource = Employee

        mcbVerifyQC.AutoFilter = True
        mcbVerifyQC.ValueMember = "fldEmpNo"

        CompositeFilter = New CompositeFilterDescriptor()
        employeeName = New FilterDescriptor("fldEmpName", FilterOperator.Contains, "")
        employeeId = New FilterDescriptor("fldEmpNo", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(employeeName)
        CompositeFilter.FilterDescriptors.Add(employeeId)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

        mcbVerifyQC.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbVerifyQC.MultiColumnComboBoxElement.DropDownWidth = 350

        mcbVerifyQC.Text = ""

    End Sub

    Private Sub loadCheckBy()
        Dim fldEmpName As New GridViewTextBoxColumn("NAME")
        fldEmpName.FieldName = "fldEmpName"
        fldEmpName.Width = 200
        mcbCheckedBy.MultiColumnComboBoxElement.Columns.Add(fldEmpName)

        Dim fldEmpNo As New GridViewTextBoxColumn("ID")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 80
        mcbCheckedBy.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim Employee As DataTable = Slipknot.dbSelectEmp_Sql("Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")

        mcbCheckedBy.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbCheckedBy.DataSource = Employee

        mcbCheckedBy.AutoFilter = True
        mcbCheckedBy.ValueMember = "fldEmpNo"

        CompositeFilter = New CompositeFilterDescriptor()
        employeeName = New FilterDescriptor("fldEmpName", FilterOperator.Contains, "")
        employeeId = New FilterDescriptor("fldEmpNo", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(employeeName)
        CompositeFilter.FilterDescriptors.Add(employeeId)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

        mcbCheckedBy.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbCheckedBy.MultiColumnComboBoxElement.DropDownWidth = 350

        mcbCheckedBy.Text = ""

    End Sub
End Class
