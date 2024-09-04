'Imports FEAPNS.DataAccess
Imports Telerik.Documents
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Fixed.Model.ColorSpaces
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased
Imports Telerik.WinControls.Export
Imports CellFormattingEventArgs = Telerik.WinControls.UI.CellFormattingEventArgs
Imports Telerik.Windows.Documents.Model.Drawing.Theming
Imports Org.BouncyCastle.Asn1.X509.Qualified
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window
Imports Telerik.WinControls.UI.Export
Imports System.ComponentModel
'Imports FEAPNS.HRMS

Public Class FrmAndonReport
    'Dim connectionDB As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    'Dim ConnectionHRMS As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim rowIndex As Integer
    Dim rowValue As String

    Dim CompositeFilter As New CompositeFilterDescriptor
    Dim code As New FilterDescriptor
    Dim partName As New FilterDescriptor

    Dim employeeName As New FilterDescriptor
    Dim employeeId As New FilterDescriptor





    Private Sub FrmAndonReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load


        loadDropdown()
        loadInCharge()
        loadLineLeader()
        loadQC()

        Dim AndonDefect As DataTable = Slipknot.dbSelect("SP_SelectAndonDefect")

        ddProblems.DataSource = AndonDefect
        ddProblems.DisplayMember = "fldDefect"
        ddProblems.ValueMember = "fldID"
        ddProblems.AutoCompleteDataSource = AndonDefect
        ddProblems.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddProblems.AutoCompleteDisplayMember = "fldDefect"
        ddProblems.AutoCompleteValueMember = "fldID"
        ddProblems.Text = ""

        Dim AndonMachineNo As DataTable = Slipknot.dbSelect("SP_SelectMachineNo")
        ddMachineNo.DataSource = AndonMachineNo
        ddMachineNo.DisplayMember = "fldCode"
        ddMachineNo.ValueMember = "fldCode"
        ddMachineNo.AutoCompleteDataSource = AndonMachineNo
        ddMachineNo.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddMachineNo.AutoCompleteDisplayMember = "fldCode"
        ddMachineNo.AutoCompleteValueMember = "fldCode"
        ddMachineNo.Text = ""


        readyGrid()
        ReloadTable()
        mcbModelType.Text = ""
        dtpDate.Value = Date.Now.ToString()
        'dtpTime.Value = DateTime.Now.ToString("HH:mm tt")




    End Sub

    Private Sub loadDropdown()
        mcbModelType.Text = ""

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbModelType.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 80
        mcbModelType.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        Dim andonModelType As DataTable = Slipknot.dbSelect("SP_SelectAndonModelType")


        mcbModelType.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbModelType.DataSource = andonModelType

        mcbModelType.AutoFilter = True
        mcbModelType.ValueMember = "fldItemCode"

        CompositeFilter = New CompositeFilterDescriptor()
        partName = New FilterDescriptor("fldPartName", FilterOperator.Contains, "")
        code = New FilterDescriptor("fldItemCode", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(partName)
        CompositeFilter.FilterDescriptors.Add(code)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or
        mcbModelType.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbModelType.MultiColumnComboBoxElement.DropDownWidth = 350

        rowValue = mcbModelType.SelectedValue
        mcbModelType.Text = ""

    End Sub

    Private Sub loadInCharge()
        Dim fldEmpName As New GridViewTextBoxColumn("NAME")
        fldEmpName.FieldName = "fldEmpName"
        fldEmpName.Width = 200
        mcbIncharge.MultiColumnComboBoxElement.Columns.Add(fldEmpName)

        Dim fldEmpNo As New GridViewTextBoxColumn("ID")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 80
        mcbIncharge.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim Employee As DataTable = Slipknot.dbSelectEmp_Sql("Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")

        mcbIncharge.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbIncharge.DataSource = Employee

        mcbIncharge.AutoFilter = True
        mcbIncharge.ValueMember = "fldEmpNo"

        CompositeFilter = New CompositeFilterDescriptor()
        employeeName = New FilterDescriptor("fldEmpName", FilterOperator.Contains, "")
        employeeId = New FilterDescriptor("fldEmpNo", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(employeeName)
        CompositeFilter.FilterDescriptors.Add(employeeId)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

        mcbIncharge.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbIncharge.MultiColumnComboBoxElement.DropDownWidth = 350

        mcbIncharge.Text = ""

    End Sub

    Private Sub loadLineLeader()
        Dim fldEmpName As New GridViewTextBoxColumn("NAME")
        fldEmpName.FieldName = "fldEmpName"
        fldEmpName.Width = 200
        mcbLineLead.MultiColumnComboBoxElement.Columns.Add(fldEmpName)

        Dim fldEmpNo As New GridViewTextBoxColumn("ID")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 80
        mcbLineLead.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim Employee As DataTable = Slipknot.dbSelectEmp_Sql("Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")

        mcbLineLead.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbLineLead.DataSource = Employee

        mcbLineLead.AutoFilter = True
        mcbLineLead.ValueMember = "fldEmpNo"

        CompositeFilter = New CompositeFilterDescriptor()
        employeeName = New FilterDescriptor("fldEmpName", FilterOperator.Contains, "")
        employeeId = New FilterDescriptor("fldEmpNo", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(employeeName)
        CompositeFilter.FilterDescriptors.Add(employeeId)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

        mcbLineLead.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbLineLead.MultiColumnComboBoxElement.DropDownWidth = 350

        mcbLineLead.Text = ""

    End Sub

    Private Sub loadQC()
        Dim fldEmpName As New GridViewTextBoxColumn("NAME")
        fldEmpName.FieldName = "fldEmpName"
        fldEmpName.Width = 200
        mcbQc.MultiColumnComboBoxElement.Columns.Add(fldEmpName)

        Dim fldEmpNo As New GridViewTextBoxColumn("ID")
        fldEmpNo.FieldName = "fldEmpNo"
        fldEmpNo.Width = 80
        mcbQc.MultiColumnComboBoxElement.Columns.Add(fldEmpNo)

        Dim Employee As DataTable = Slipknot.dbSelectEmp_Sql("Select fldEmpNo, fldEmpName FROM dbHRMSlive.tblEmployee Where fldEMpStatus = 'ACTIVE' ORDER BY fldEmpName ASC")

        mcbQc.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        mcbQc.DataSource = Employee

        mcbQc.AutoFilter = True
        mcbQc.ValueMember = "fldEmpNo"

        CompositeFilter = New CompositeFilterDescriptor()
        employeeName = New FilterDescriptor("fldEmpName", FilterOperator.Contains, "")
        employeeId = New FilterDescriptor("fldEmpNo", FilterOperator.Contains, "")

        CompositeFilter.FilterDescriptors.Add(employeeName)
        CompositeFilter.FilterDescriptors.Add(employeeId)
        CompositeFilter.LogicalOperator = FilterLogicalOperator.Or

        mcbQc.EditorControl.FilterDescriptors.Add(CompositeFilter)
        mcbQc.MultiColumnComboBoxElement.DropDownWidth = 350

        mcbQc.Text = ""

    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If BulletForMyValentine.isRW("fldModIMAndon") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        rowValue = mcbModelType.SelectedValue
        If mcbModelType.Text <> "" And dtpDate.Value <> Nothing And mcbIncharge.Text <> "" And ddMachineNo.Text <> "" And ddProblems.Text <> "" And dtpTime.Value IsNot Nothing Then
            Slipknot.addParameter("parCode", rowValue)
            Slipknot.addParameter("parModelType", mcbModelType.Text)
            Slipknot.addParameter("parDate", dtpDate.Value)
            Slipknot.addParameter("parInCharge", mcbIncharge.Text)
            Slipknot.addParameter("parMachineNo", ddMachineNo.Text)
            Slipknot.addParameter("parProblems", ddProblems.Text)
            Slipknot.addParameter("parTimeOn", dtpTime.Value)
            Slipknot.addParameter("parLL", mcbLineLead.Text)
            Slipknot.addParameter("parLLEmpNo", mcbLineLead.SelectedValue)
            Slipknot.addParameter("parQC", mcbQc.Text)
            Slipknot.addParameter("parQCEmpNo", mcbQc.SelectedValue)

            Slipknot.dbAED("SP_InsertAndonReport1")

            mcbModelType.Text = ""
            mcbIncharge.Text = ""
            ddMachineNo.Text = ""
            ddProblems.Text = ""
            dtpTime.Text = DateTime.Now.ToString("HH:mm")
            mcbLineLead.Text = ""
            mcbQc.Text = ""

            ReloadTable()
        Else
            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("Please fill all the information needed!", "WARNING!", MessageBoxButtons.OK, RadMessageIcon.Error)
        End If




    End Sub
    Private Sub readyGrid()

        'Dim fldSelectColumn As New GridViewCommandColumn(" ")
        'fldSelectColumn.FieldName = " "
        'fldSelectColumn.Width = 75
        'fldSelectColumn.DefaultText = "Select"
        'fldSelectColumn.UseDefaultText = True
        'fldSelectColumn.TextAlignment = ContentAlignment.MiddleCenter
        'fldSelectColumn.IsVisible = True
        'fldSelectColumn.IsPinned = True
        'fldSelectColumn.PinPosition = PinnedColumnPosition.Left
        'rgvAndonReport.Columns.Add(fldSelectColumn)

        Dim fldID As New GridViewTextBoxColumn("ID")
        fldID.FieldName = "fldId"
        fldID.Width = 35
        fldID.IsVisible = False
        fldID.IsPinned = True
        fldID.PinPosition = PinnedColumnPosition.Left
        rgvAndonReport.Columns.Add(fldID)

        Dim fldStatus As New GridViewTextBoxColumn("Status")
        fldStatus.FieldName = "fldStatus"
        fldStatus.Width = 80
        fldStatus.ReadOnly = True
        fldStatus.IsVisible = True
        fldStatus.IsPinned = True
        fldStatus.TextAlignment = ContentAlignment.MiddleCenter
        rgvAndonReport.Columns.Add(fldStatus)

        Dim fldCode As New GridViewTextBoxColumn("Model Code")
        fldCode.FieldName = "fldCode"
        fldCode.Width = 80
        fldCode.IsVisible = True
        fldCode.ReadOnly = True
        rgvAndonReport.Columns.Add(fldCode)

        Dim fldModelType As New GridViewTextBoxColumn("Model Type")
        fldModelType.FieldName = "fldModelType"
        fldModelType.Width = 150
        fldModelType.IsVisible = True
        fldModelType.ReadOnly = True
        rgvAndonReport.Columns.Add(fldModelType)

        Dim fldDate As New GridViewTextBoxColumn("Date")
        fldDate.FieldName = "fldDate"
        fldDate.FormatString = "{0:MM/dd/yyyy}"
        fldDate.Width = 100
        fldDate.IsVisible = True
        fldDate.ReadOnly = True
        rgvAndonReport.Columns.Add(fldDate)

        Dim fldInCharge As New GridViewTextBoxColumn("Person In-Charge")
        fldInCharge.FieldName = "fldInCharge"
        fldInCharge.Width = 120
        fldInCharge.IsVisible = True
        fldInCharge.ReadOnly = True
        rgvAndonReport.Columns.Add(fldInCharge)

        Dim fldMachineNo As New GridViewTextBoxColumn("Machine No.")
        fldMachineNo.FieldName = "fldMachineNo"
        fldMachineNo.Width = 100
        fldMachineNo.IsVisible = True
        fldMachineNo.ReadOnly = True
        rgvAndonReport.Columns.Add(fldMachineNo)

        Dim fldProblems As New GridViewTextBoxColumn("Problems")
        fldProblems.FieldName = "fldProblems"
        fldProblems.Width = 100
        fldProblems.IsVisible = True
        fldProblems.ReadOnly = True
        rgvAndonReport.Columns.Add(fldProblems)

        Dim fldTimeOn As New GridViewTextBoxColumn("Time ON")
        fldTimeOn.FieldName = "fldTimeOn"
        fldTimeOn.FormatString = "{0:hh:mm tt}"
        fldTimeOn.Width = 75
        fldTimeOn.IsVisible = True
        fldTimeOn.ReadOnly = True
        rgvAndonReport.Columns.Add(fldTimeOn)

        Dim fldLL As New GridViewTextBoxColumn("Line Leader")
        fldLL.FieldName = "fldLL"
        fldLL.Width = 120
        fldLL.IsVisible = True
        fldLL.ReadOnly = True
        rgvAndonReport.Columns.Add(fldLL)

        Dim fldLineLeaderEmpNo As New GridViewTextBoxColumn("Line Emp")
        fldLineLeaderEmpNo.FieldName = "fldLineLeaderEmpNo"
        fldLineLeaderEmpNo.Width = 80
        fldLineLeaderEmpNo.IsVisible = False
        rgvAndonReport.Columns.Add(fldLineLeaderEmpNo)

        Dim fldLineLeaderVerify As New GridViewCommandColumn("Line Permission")
        fldLineLeaderVerify.FieldName = "fldLineLeaderVerify"
        fldLineLeaderVerify.TextAlignment = ContentAlignment.MiddleCenter
        fldLineLeaderVerify.Width = 80
        fldLineLeaderVerify.IsVisible = True
        fldLineLeaderVerify.ReadOnly = False
        rgvAndonReport.Columns.Add(fldLineLeaderVerify)

        Dim fldQC As New GridViewTextBoxColumn("QC")
        fldQC.FieldName = "fldQC"
        fldQC.ReadOnly = False
        fldQC.Width = 120
        fldQC.IsVisible = True
        fldQC.ReadOnly = True
        rgvAndonReport.Columns.Add(fldQC)

        Dim fldQCEmpNo As New GridViewTextBoxColumn("QC Emp")
        fldQCEmpNo.FieldName = "fldQCEmpNo"
        fldQCEmpNo.Width = 35
        fldQCEmpNo.IsVisible = False
        rgvAndonReport.Columns.Add(fldQCEmpNo)

        Dim fldQCVerify As New GridViewCommandColumn("QC Permission")
        fldQCVerify.FieldName = "fldQCVerify"
        fldQCVerify.TextAlignment = ContentAlignment.MiddleCenter
        fldQCVerify.Width = 80
        fldQCVerify.ReadOnly = False
        rgvAndonReport.Columns.Add(fldQCVerify)

        Dim fldActionStart As New GridViewTextBoxColumn("Action Start Time")
        fldActionStart.FieldName = "fldActionStart"
        fldActionStart.Width = 120
        fldActionStart.IsVisible = True
        fldActionStart.ReadOnly = True
        fldActionStart.FormatString = "{0:hh:mm tt}"
        rgvAndonReport.Columns.Add(fldActionStart)

        Dim fldActionCounter As New GridViewTextBoxColumn("Action Countermeasure")
        fldActionCounter.FieldName = "fldActionCounter"
        fldActionCounter.Width = 120
        fldActionCounter.IsVisible = True
        fldActionCounter.ReadOnly = True
        rgvAndonReport.Columns.Add(fldActionCounter)

        Dim fldDryer As New GridViewCheckBoxColumn("Dryer")
        fldDryer.FieldName = "fldDryer"
        fldDryer.Width = 40
        fldDryer.IsVisible = True
        fldDryer.ReadOnly = True
        rgvAndonReport.Columns.Add(fldDryer)

        Dim fldMTC As New GridViewCheckBoxColumn("MTC")
        fldMTC.FieldName = "fldMTC"
        fldMTC.Width = 40
        fldMTC.IsVisible = True
        fldMTC.ReadOnly = True
        rgvAndonReport.Columns.Add(fldMTC)

        Dim fldShotSize As New GridViewCheckBoxColumn("Shot Size")
        fldShotSize.FieldName = "fldShotSize"
        fldShotSize.Width = 40
        fldShotSize.IsVisible = True
        fldShotSize.ReadOnly = True
        rgvAndonReport.Columns.Add(fldShotSize)

        Dim fldVerifyLL As New GridViewTextBoxColumn("Line Leader")
        fldVerifyLL.FieldName = "fldVerifyLL"
        fldVerifyLL.Width = 120
        fldVerifyLL.IsVisible = True
        fldVerifyLL.ReadOnly = True
        rgvAndonReport.Columns.Add(fldVerifyLL)

        Dim fldVerifyLLEmpNo As New GridViewTextBoxColumn("After LL Emp")
        fldVerifyLLEmpNo.FieldName = "fldVerifyLLEmpNo"
        fldVerifyLLEmpNo.Width = 80
        fldVerifyLLEmpNo.IsVisible = False
        fldVerifyLLEmpNo.ReadOnly = True
        rgvAndonReport.Columns.Add(fldVerifyLLEmpNo)

        Dim fldAfterVerifyLL As New GridViewCommandColumn("A Line Permission")
        fldAfterVerifyLL.FieldName = "fldAfterVerifyLL"
        fldAfterVerifyLL.Width = 80
        fldAfterVerifyLL.IsVisible = True
        fldAfterVerifyLL.ReadOnly = False
        fldAfterVerifyLL.TextAlignment = ContentAlignment.MiddleCenter
        rgvAndonReport.Columns.Add(fldAfterVerifyLL)

        Dim fldVerifyQC As New GridViewTextBoxColumn("QC")
        fldVerifyQC.FieldName = "fldVerifyQC"
        fldVerifyQC.Width = 120
        fldVerifyQC.IsVisible = True
        fldVerifyQC.ReadOnly = True
        rgvAndonReport.Columns.Add(fldVerifyQC)

        Dim fldVerifyQCEmpNo As New GridViewTextBoxColumn("After QC Emp")
        fldVerifyQCEmpNo.FieldName = "fldVerifyQCEmpNo"
        fldVerifyQCEmpNo.Width = 80
        fldVerifyQCEmpNo.IsVisible = False
        fldVerifyQCEmpNo.ReadOnly = True
        rgvAndonReport.Columns.Add(fldVerifyQCEmpNo)

        Dim fldAfterVerifyQC As New GridViewCommandColumn("A QC Permission")
        fldAfterVerifyQC.FieldName = "fldAfterVerifyQC"
        fldAfterVerifyQC.Width = 80
        fldAfterVerifyQC.IsVisible = True
        fldAfterVerifyQC.ReadOnly = False
        fldAfterVerifyQC.TextAlignment = ContentAlignment.MiddleCenter
        rgvAndonReport.Columns.Add(fldAfterVerifyQC)

        Dim fldActionFinish As New GridViewTextBoxColumn("Action Finish Time")
        fldActionFinish.FieldName = "fldActionFinish"
        fldActionFinish.Width = 120
        fldActionFinish.IsVisible = True
        fldActionFinish.ReadOnly = True
        fldActionFinish.FormatString = "{0:hh:mm tt}"
        rgvAndonReport.Columns.Add(fldActionFinish)

        Dim fldQualityResult As New GridViewTextBoxColumn("Quality Result")
        fldQualityResult.FieldName = "fldQualityResult"
        fldQualityResult.Width = 120
        fldQualityResult.IsVisible = True
        fldQualityResult.ReadOnly = True
        rgvAndonReport.Columns.Add(fldQualityResult)

        Dim fldMaterial As New GridViewTextBoxColumn("Material")
        fldMaterial.TextAlignment = ContentAlignment.MiddleCenter
        fldMaterial.FieldName = "fldMaterial"
        fldMaterial.Width = 40
        fldMaterial.IsVisible = True
        fldMaterial.ReadOnly = True
        rgvAndonReport.Columns.Add(fldMaterial)

        Dim fldMethod As New GridViewTextBoxColumn("Method")
        fldMethod.TextAlignment = ContentAlignment.MiddleCenter
        fldMethod.FieldName = "fldMethod"
        fldMethod.Width = 40
        fldMethod.IsVisible = True
        fldMethod.ReadOnly = True
        rgvAndonReport.Columns.Add(fldMethod)

        Dim fldMachine As New GridViewTextBoxColumn("Machine")
        fldMachine.TextAlignment = ContentAlignment.MiddleCenter
        fldMachine.FieldName = "fldMachine"
        fldMachine.Width = 40
        fldMachine.IsVisible = True
        fldMachine.ReadOnly = True
        rgvAndonReport.Columns.Add(fldMachine)

        Dim fldMan As New GridViewTextBoxColumn("Man")
        fldMan.TextAlignment = ContentAlignment.MiddleCenter
        fldMan.FieldName = "fldMan"
        fldMan.Width = 40
        fldMan.IsVisible = True
        fldMan.ReadOnly = True
        rgvAndonReport.Columns.Add(fldMan)

        Dim fldCheckby As New GridViewTextBoxColumn("Checkedby")
        fldCheckby.FieldName = "fldCheckby"
        fldCheckby.Width = 120
        fldCheckby.IsVisible = True
        fldCheckby.ReadOnly = True
        rgvAndonReport.Columns.Add(fldCheckby)

        Dim fldEngComment As New GridViewTextBoxColumn("Engineer Comment")
        fldEngComment.FieldName = "fldEngComment"
        fldEngComment.Width = 120
        fldEngComment.IsVisible = True
        fldEngComment.ReadOnly = True
        rgvAndonReport.Columns.Add(fldEngComment)

    End Sub

    Private Sub rgvAndonReport_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles rgvAndonReport.CommandCellClick


        If GetCurrentRowValue("fldStatus") <> "CLOSE" Then

            If rgvAndonReport.CurrentColumn.HeaderText = "Line Permission" And GetCurrentRowValue("fldLineLeaderVerify") <> "VERIFIED" Then
                globalVariables.HeaderName = "LINE VERIFY"
                EnterPassEmployeeNo = GetCurrentRowValue("fldLineLeaderEmpNo")
                FrmProdOutputPass.ShowDialog(Me)

            ElseIf rgvAndonReport.CurrentColumn.HeaderText = "QC Permission" And GetCurrentRowValue("fldQCVerify") <> "VERIFIED" Then
                globalVariables.HeaderName = "QC VERIFY"
                EnterPassEmployeeNo = GetCurrentRowValue("fldQCEmpNo")
                FrmProdOutputPass.ShowDialog(Me)

            ElseIf rgvAndonReport.CurrentColumn.HeaderText = "A Line Permission" And GetCurrentRowValue("fldVerifyLLEmpNo") <> "" Then

                If GetCurrentRowValue("fldAfterVerifyLL") <> "VERIFIED" Then

                    globalVariables.HeaderName = "After LL VERIFY"
                    EnterPassEmployeeNo = GetCurrentRowValue("fldVerifyLLEmpNo")
                    FrmProdOutputPass.ShowDialog(Me)

                End If

            ElseIf rgvAndonReport.CurrentColumn.HeaderText = "A QC Permission" And GetCurrentRowValue("fldVerifyQCEmpNo") <> "" Then

                If GetCurrentRowValue("fldAfterVerifyQC") <> "VERIFIED" Then

                    globalVariables.HeaderName = "After QC VERIFY"
                    EnterPassEmployeeNo = GetCurrentRowValue("fldVerifyQCEmpNo")
                    FrmProdOutputPass.ShowDialog(Me)

                End If

            End If

        End If




        'If rgvAndonReport.CurrentRow.Cells("fldStatus").Value = "Open" Then
        '    FrmAndonEdit.Show()
        '    globalVariables.AndonReportID = rgvAndonReport.CurrentRow.Cells("fldId").Value
        'ElseIf rgvAndonReport.CurrentRow.Cells("fldLineLeaderVerify").Value = 0 Then
        '    MessageBox.Show("Open")
        'Else
        '    RadMessageBox.Show("Warning! Close Report Cannot be edited", "ERROR", MessageBoxButtons.OK, RadMessageIcon.Error)
        'End If

    End Sub

    Public Sub UpdateStatus(ByVal Condition As String)

        Slipknot.addParameter("parID", rgvAndonReport.CurrentRow.Cells("fldId").Value)
        Slipknot.addParameter("parUpdate", Condition)
        Slipknot.dbSelect("SP_UpdateAndonReportStatus")

        FrmProdOutputPass.Close()
        ReloadTable()
    End Sub

    Private Sub rgvAndonReport_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles rgvAndonReport.CellFormatting

        If e.CellElement.ColumnInfo.FieldName = "fldLineLeaderVerify" Then
            If e.CellElement.RowInfo.Cells("fldLineLeaderVerify").Value = "VERIFY" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(255, 102, 102)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            ElseIf e.CellElement.RowInfo.Cells("fldLineLeaderVerify").Value = "VERIFIED" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(51, 255, 51)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            End If

        Else
            e.CellElement.DrawFill = True
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.White

        End If

        If e.CellElement.ColumnInfo.FieldName = "fldQCVerify" Then
            If e.CellElement.RowInfo.Cells("fldQCVerify").Value = "VERIFY" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(255, 102, 102)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            ElseIf e.CellElement.RowInfo.Cells("fldQCVerify").Value = "VERIFIED" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(51, 255, 51)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid
                'element.CommandButton.Enabled = False

            End If

        Else
            e.CellElement.DrawFill = True
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.White

        End If

        'After Engineering Action Line Leader Permission
        If e.CellElement.ColumnInfo.FieldName = "fldAfterVerifyLL" Then

            If e.CellElement.RowInfo.Cells("fldAfterVerifyLL").Value = "VERIFY" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(255, 102, 102)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            ElseIf e.CellElement.RowInfo.Cells("fldAfterVerifyLL").Value = "VERIFIED" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(51, 255, 51)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            End If
        Else
            e.CellElement.DrawFill = True
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.White

        End If

        'After Engineering Action QC Permission
        If e.CellElement.ColumnInfo.FieldName = "fldAfterVerifyQC" Then

            If e.CellElement.RowInfo.Cells("fldAfterVerifyQC").Value = "VERIFY" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(255, 102, 102)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            ElseIf e.CellElement.RowInfo.Cells("fldAfterVerifyQC").Value = "VERIFIED" Then
                Dim element As GridCommandCellElement = CType(e.CellElement, GridCommandCellElement)
                element.CommandButton.ButtonFillElement.BackColor = Color.FromArgb(51, 255, 51)
                element.CommandButton.ButtonFillElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            End If
        Else
            e.CellElement.DrawFill = True
            e.CellElement.ForeColor = Color.Black
            e.CellElement.BackColor = Color.White

        End If

        If e.CellElement.ColumnInfo.FieldName = "fldStatus" Then
            If e.CellElement.RowInfo.Cells("fldStatus").Value = "CLOSE" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.FromArgb(255, 102, 102)
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid

            ElseIf e.CellElement.RowInfo.Cells("fldStatus").Value = "OPEN" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.FromArgb(51, 255, 51)
                e.CellElement.GradientStyle = Telerik.WinControls.GradientStyles.Solid



            End If
        End If

        If e.CellElement.ColumnInfo.FieldName = "fldMethod" Then
            If e.CellElement.RowInfo.Cells("fldMethod").Value = "X" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(255, 102, 102)

            ElseIf e.CellElement.RowInfo.Cells("fldMethod").Value = "✓" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(51, 255, 51)
            End If
            e.CellElement.Font = New System.Drawing.Font("Verdana", 10.0F, FontStyle.Bold)

        End If

        If e.CellElement.ColumnInfo.FieldName = "fldMaterial" Then
            If e.CellElement.RowInfo.Cells("fldMaterial").Value = "X" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(255, 102, 102)

            ElseIf e.CellElement.RowInfo.Cells("fldMaterial").Value = "✓" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(51, 255, 51)
            End If
            e.CellElement.Font = New System.Drawing.Font("Verdana", 10.0F, FontStyle.Bold)

        End If

        If e.CellElement.ColumnInfo.FieldName = "fldMachine" Then
            If e.CellElement.RowInfo.Cells("fldMachine").Value = "X" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(255, 102, 102)

            ElseIf e.CellElement.RowInfo.Cells("fldMachine").Value = "✓" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(51, 255, 51)
            End If
            e.CellElement.Font = New System.Drawing.Font("Verdana", 10.0F, FontStyle.Bold)

        End If

        If e.CellElement.ColumnInfo.FieldName = "fldMan" Then
            If e.CellElement.RowInfo.Cells("fldMan").Value = "X" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(255, 102, 102)

            ElseIf e.CellElement.RowInfo.Cells("fldMan").Value = "✓" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.FromArgb(51, 255, 51)
            End If
            e.CellElement.Font = New System.Drawing.Font("Verdana", 10.0F, FontStyle.Bold)

        End If


    End Sub

    Private Sub rgvAndonReport_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles rgvAndonReport.CellEndEdit



    End Sub

    Private Sub cbbclose_Click(sender As Object, e As EventArgs) Handles cbbclose.Click

        If BulletForMyValentine.isRW("fldModIMAndon") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If GetCurrentRowValue("fldStatus") = "OPEN" Then

            If GetCurrentRowValue("fldAfterVerifyLL") = "VERIFIED" Or GetCurrentRowValue("fldAfterVerifyQC") = "VERIFIED" Then

                If IsDBNull(GetCurrentRowValue("fldActionStart")) And
                    IsDBNull(GetCurrentRowValue("fldActionFinish")) And GetCurrentRowValue("fldActionCounter") IsNot Nothing And
                    GetCurrentRowValue("fldQualityResult") IsNot Nothing And GetCurrentRowValue("fldCheckby") IsNot Nothing Then

                    RadMessageBox.SetThemeName("VisualStudio2012Dark")
                    RadMessageBox.Show("Please fill information first before closing the report!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Info)

                Else

                    RadMessageBox.SetThemeName("VisualStudio2012Dark")
                    If RadMessageBox.Show("Are you sure you want to close the report?", "CLOSE CONFORMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                        UpdateStatus("CLOSE")
                        RadMessageBox.Show("Close Successfully")
                        rowIndex = rgvAndonReport.CurrentRow.Index
                        ReloadTable()

                    End If

                End If

            Else

                RadMessageBox.SetThemeName("VisualStudio2012Dark")
                RadMessageBox.Show("Please Verify first to LL/QC!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Error)

            End If

        Else

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("The report is already close!", "INFORMATION", MessageBoxButtons.OK, RadMessageIcon.Error)

        End If
    End Sub

    Public Sub ReloadTable()

        rgvAndonReport.DataSource = Slipknot.dbSelect("SP_SelectAndonReport")

        Try
            rgvAndonReport.CurrentRow = rgvAndonReport.Rows(rowIndex)
        Catch ex As Exception

        End Try

        leCountRec.Text = rgvAndonReport.Rows.Count

    End Sub

    Private Sub cbbEditRecord_Click(sender As Object, e As EventArgs) Handles cbbEditRecord.Click

        If BulletForMyValentine.isRW("fldModIMAndon") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        globalVariables.AndonReportID = rgvAndonReport.CurrentRow.Cells("fldId").Value
        If GetCurrentRowValue("fldLineLeaderVerify") = "VERIFIED" Or GetCurrentRowValue("fldQCVerify") = "VERIFIED" Then

            If GetCurrentRowValue("fldStatus") = "OPEN" Then

                FrmAndonEdit.txtID.Text = AndonReportID
                rowIndex = rgvAndonReport.CurrentRow.Index
                FrmAndonEdit.ShowDialog(Me)

                ReloadTable()

            Else

                RadMessageBox.SetThemeName("VisualStudio2012Dark")
                RadMessageBox.Show("The report is already close!", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

            End If

        Else

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("The Line Leader/QC is not verified yet!", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

        End If

    End Sub

    Private Sub cbbDeleteRecord_Click(sender As Object, e As EventArgs) Handles cbbDeleteRecord.Click

        If BulletForMyValentine.isRW("fldModIMAndon") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If rgvAndonReport.CurrentRow.Cells("fldStatus").Value = "OPEN" Then

            RadMessageBox.SetThemeName("VisualStudio2012Dark")

            If RadMessageBox.Show("Are you sure you want to delete the report?", "DELETE CONFORMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                Slipknot.addParameter("parID", rgvAndonReport.CurrentRow.Cells("fldId").Value)
                Slipknot.dbAED("SP_DeleteAndonReport")

                RadMessageBox.SetThemeName("VisualStudio2012Dark")
                RadMessageBox.Show("Deleted Successfully!", "SUCCESS!", MessageBoxButtons.OK, RadMessageIcon.Info)

                If (rgvAndonReport.CurrentRow.Index <> 0) Then

                    rowIndex = rgvAndonReport.CurrentRow.Index - 1

                ElseIf (rgvAndonReport.CurrentRow.Index = 0) Then

                    rowIndex = rgvAndonReport.CurrentRow.Index

                End If

                ReloadTable()

            End If

        Else

            RadMessageBox.SetThemeName("VisualStudio2012Dark")
            RadMessageBox.Show("The report already close, Cannot be Deleted!", "ERROR!", MessageBoxButtons.OK, RadMessageIcon.Error)

        End If

    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        rowIndex = rgvAndonReport.CurrentRow.Index
        ReloadTable()
    End Sub

    Private Sub rmiByMachine_Click(sender As Object, e As EventArgs) Handles rmiByMachine.Click
        Slipknot.addReportParameter("parItem", "Machine")
        Slipknot.addReportParameter("parModelType", rgvAndonReport.CurrentRow.Cells("fldModelType").Value)
        Slipknot.addReportParameter("parMachineNo", rgvAndonReport.CurrentRow.Cells("fldMachineNo").Value)
        reportType = 18
        Dim frm As New FrmReport
        frm.Show()
    End Sub

    Private Sub rmiByModelType_Click(sender As Object, e As EventArgs) Handles rmiByModelType.Click
        Slipknot.addReportParameter("parItem", "Model Type")
        Slipknot.addReportParameter("parModelType", rgvAndonReport.CurrentRow.Cells("fldModelType").Value)
        Slipknot.addReportParameter("parMachineNo", rgvAndonReport.CurrentRow.Cells("fldMachineNo").Value)
        reportType = 18
        Dim frm As New FrmReport
        frm.Show()
    End Sub

    Private Sub rgvAndonReport_Click(sender As Object, e As EventArgs) Handles rgvAndonReport.Click

    End Sub

    Public Function GetCurrentRowValue(ByVal currentRow As String) As String

        If IsDBNull(rgvAndonReport.CurrentRow.Cells(currentRow).Value) Then
            Return ""
        Else
            Return rgvAndonReport.CurrentRow.Cells(currentRow).Value
        End If



    End Function

    Private Sub cbbExport_Click(sender As Object, e As EventArgs) Handles cbbExport.Click

        If rgvAndonReport.ChildRows.Count > 0 Then

            Dim spreadStreamExport As New GridViewSpreadStreamExport(Me.rgvAndonReport)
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
