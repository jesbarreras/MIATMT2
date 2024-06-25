'Imports FEAPNS.DataAccess
Imports Telerik.Documents
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Imports Telerik.Windows.Documents
Imports Telerik.Windows.Documents.Spreadsheet.FormatProviders.TextBased

Public Class frmAndonViewReport
    'Dim connectionDB As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")

    Private Sub FrmAndonEngineerAction_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim andonModelType As DataTable = Slipknot.dbSelect("SP_SelectAndonModelType")

        ddModelType.DataSource = andonModelType
        ddModelType.DisplayMember = "fldPartName"
        ddModelType.ValueMember = "fldId"
        ddModelType.AutoCompleteDataSource = andonModelType
        ddModelType.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddModelType.AutoCompleteDisplayMember = "fldPartName"
        ddModelType.AutoCompleteValueMember = "fldId"
        ddModelType.Text = ""

        readyGrid()
        rgvViewReport.DataSource = Slipknot.dbSelect("SP_SelectAndonReport")
    End Sub

    Private Sub readyGrid()

        Dim fldID As New GridViewTextBoxColumn("ID")
        fldID.FieldName = "fldId"
        fldID.Width = 35
        fldID.IsVisible = False
        fldID.IsPinned = True
        fldID.PinPosition = PinnedColumnPosition.Left
        rgvViewReport.Columns.Add(fldID)

        Dim fldModelType As New GridViewTextBoxColumn("Model Type")
        fldModelType.FieldName = "fldModelType"
        fldModelType.Width = 150
        fldModelType.IsVisible = True
        fldModelType.ReadOnly = True
        rgvViewReport.Columns.Add(fldModelType)

        Dim fldDate As New GridViewTextBoxColumn("Date")
        fldDate.FieldName = "fldDate"
        fldDate.FormatString = "{0:MM/dd/yyyy}"
        fldDate.Width = 100
        fldDate.IsVisible = True
        fldDate.ReadOnly = True
        rgvViewReport.Columns.Add(fldDate)

        Dim fldInCharge As New GridViewTextBoxColumn("Person In-Charge")
        fldInCharge.FieldName = "fldInCharge"
        fldInCharge.Width = 120
        fldInCharge.IsVisible = True
        fldInCharge.ReadOnly = True
        rgvViewReport.Columns.Add(fldInCharge)

        Dim fldMachineNo As New GridViewTextBoxColumn("Machine No.")
        fldMachineNo.FieldName = "fldMachineNo"
        fldMachineNo.Width = 100
        fldMachineNo.IsVisible = True
        fldMachineNo.ReadOnly = True
        rgvViewReport.Columns.Add(fldMachineNo)

        Dim fldProblems As New GridViewTextBoxColumn("Problems")
        fldProblems.FieldName = "fldProblems"
        fldProblems.Width = 100
        fldProblems.IsVisible = True
        fldProblems.ReadOnly = True
        rgvViewReport.Columns.Add(fldProblems)

        Dim fldTimeOn As New GridViewTextBoxColumn("Time ON")
        fldTimeOn.FieldName = "fldTimeOn"
        fldTimeOn.FormatString = "{0:hh:mm tt}"
        fldTimeOn.Width = 75
        fldTimeOn.IsVisible = True
        fldTimeOn.ReadOnly = True
        rgvViewReport.Columns.Add(fldTimeOn)

        Dim fldLL As New GridViewTextBoxColumn("Line Leader")
        fldLL.FieldName = "fldLL"
        fldLL.Width = 120
        fldLL.IsVisible = True
        fldLL.ReadOnly = True
        rgvViewReport.Columns.Add(fldLL)

        Dim fldQC As New GridViewTextBoxColumn("QC")
        fldQC.FieldName = "fldQC"
        fldQC.Width = 120
        fldQC.IsVisible = True
        fldQC.ReadOnly = True
        rgvViewReport.Columns.Add(fldQC)

        Dim fldEngineer As New GridViewTextBoxColumn("Engineer / Technician")
        fldEngineer.FieldName = "fldEngineer"
        fldEngineer.Width = 120
        fldEngineer.IsVisible = True
        fldEngineer.ReadOnly = True
        rgvViewReport.Columns.Add(fldEngineer)

        Dim fldActionStart As New GridViewTextBoxColumn("Action Start Time")
        fldActionStart.FieldName = "fldActionStart"
        fldActionStart.Width = 120
        fldActionStart.IsVisible = True
        fldActionStart.ReadOnly = True
        fldActionStart.FormatString = "{0:hh:mm tt}"
        rgvViewReport.Columns.Add(fldActionStart)

        Dim fldActionCounter As New GridViewTextBoxColumn("Action Countermeasure")
        fldActionCounter.FieldName = "fldActionCounter"
        fldActionCounter.Width = 120
        fldActionCounter.IsVisible = True
        fldActionCounter.ReadOnly = True
        rgvViewReport.Columns.Add(fldActionCounter)

        Dim fldDryer As New GridViewCheckBoxColumn("Dryer")
        fldDryer.FieldName = "fldDryer"
        fldDryer.Width = 40
        fldDryer.IsVisible = True
        fldDryer.ReadOnly = True
        rgvViewReport.Columns.Add(fldDryer)

        Dim fldMTC As New GridViewCheckBoxColumn("MTC")
        fldMTC.FieldName = "fldMTC"
        fldMTC.Width = 40
        fldMTC.IsVisible = True
        fldMTC.ReadOnly = True
        rgvViewReport.Columns.Add(fldMTC)

        Dim fldShotSize As New GridViewCheckBoxColumn("Shot Size")
        fldShotSize.FieldName = "fldShotSize"
        fldShotSize.Width = 40
        fldShotSize.IsVisible = True
        fldShotSize.ReadOnly = True
        rgvViewReport.Columns.Add(fldShotSize)

        Dim fldVerifyLL As New GridViewCheckBoxColumn("LL")
        fldVerifyLL.FieldName = "fldVerifyLL"
        fldVerifyLL.Width = 40
        fldVerifyLL.IsVisible = True
        fldVerifyLL.ReadOnly = True
        rgvViewReport.Columns.Add(fldVerifyLL)

        Dim fldVerifyQC As New GridViewCheckBoxColumn("QC")
        fldVerifyQC.FieldName = "fldVerifyQC"
        fldVerifyQC.Width = 40
        fldVerifyQC.IsVisible = True
        fldVerifyQC.ReadOnly = True
        rgvViewReport.Columns.Add(fldVerifyQC)

        Dim fldVerifySV As New GridViewCheckBoxColumn("SV")
        fldVerifySV.FieldName = "fldVerifySV"
        fldVerifySV.Width = 40
        fldVerifySV.IsVisible = True
        fldVerifySV.ReadOnly = True
        rgvViewReport.Columns.Add(fldVerifySV)

        Dim fldActionFinish As New GridViewTextBoxColumn("Action Finish Time")
        fldActionFinish.FieldName = "fldActionFinish"
        fldActionFinish.Width = 120
        fldActionFinish.IsVisible = True
        fldActionFinish.ReadOnly = True
        fldActionFinish.FormatString = "{0:hh:mm tt}"
        rgvViewReport.Columns.Add(fldActionFinish)

        Dim fldQualityResult As New GridViewTextBoxColumn("Quality Result")
        fldQualityResult.FieldName = "fldQualityResult"
        fldQualityResult.Width = 120
        fldQualityResult.IsVisible = True
        fldQualityResult.ReadOnly = True
        rgvViewReport.Columns.Add(fldQualityResult)

        Dim fldMaterial As New GridViewCheckBoxColumn("Material")
        fldMaterial.FieldName = "fldMaterial"
        fldMaterial.Width = 40
        fldMaterial.IsVisible = True
        fldMaterial.ReadOnly = True
        rgvViewReport.Columns.Add(fldMaterial)

        Dim fldMethod As New GridViewCheckBoxColumn("Method")
        fldMethod.FieldName = "fldMethod"
        fldMethod.Width = 40
        fldMethod.IsVisible = True
        fldMethod.ReadOnly = True
        rgvViewReport.Columns.Add(fldMethod)

        Dim fldMachine As New GridViewCheckBoxColumn("Machine")
        fldMachine.FieldName = "fldMachine"
        fldMachine.Width = 40
        fldMachine.IsVisible = True
        fldMachine.ReadOnly = True
        rgvViewReport.Columns.Add(fldMachine)

        Dim fldMan As New GridViewCheckBoxColumn("Man")
        fldMan.FieldName = "fldMan"
        fldMan.Width = 40
        fldMan.IsVisible = True
        fldMan.ReadOnly = True
        rgvViewReport.Columns.Add(fldMan)

        Dim fldCheckby As New GridViewTextBoxColumn("Checkedby")
        fldCheckby.FieldName = "fldCheckby"
        fldCheckby.Width = 120
        fldCheckby.IsVisible = True
        fldCheckby.ReadOnly = True
        rgvViewReport.Columns.Add(fldCheckby)

        Dim fldEngComment As New GridViewTextBoxColumn("Engineer Comment")
        fldEngComment.FieldName = "fldEngComment"
        fldEngComment.Width = 120
        fldEngComment.IsVisible = True
        fldEngComment.ReadOnly = True
        rgvViewReport.Columns.Add(fldEngComment)

    End Sub

    Private Sub ddModelType_SelectedIndexChanged(sender As Object, e As UI.Data.PositionChangedEventArgs) Handles ddModelType.SelectedIndexChanged
        Try
            If ddModelType.Text IsNot "" Then
                Slipknot.addParameter("parModelType", ddModelType.Text)
                rgvViewReport.DataSource = Slipknot.dbSelect("SP_SelectAndonViewReport")
            End If


        Catch ex As Exception

        End Try

    End Sub
End Class
