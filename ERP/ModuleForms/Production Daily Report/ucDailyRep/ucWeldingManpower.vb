'Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class ucWeldingManpower
    'Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    'Dim Kurumi As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim ProdEmp As DataTable = Slipknot.dbSelectManual("SELECT fldEmpNo,fldEmpName FROM dbHRMSlive.tblEmployee where fldEmpDepartment='PROD' and fldEmpSection='ASSY' and fldEmpStatus='ACTIVE' order by fldEmpName asc")
    Private Sub cbbTemplate_Click(sender As Object, e As EventArgs) Handles cbbTemplate.Click
        FrmWeldingTemplates.ShowDialog()
    End Sub

    Private Sub ucWeldingManpower_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RemoveHandler ddType.SelectedIndexChanged, AddressOf ddType_SelectedIndexChanged
        ReloadWelding()
        GridColManPower()

        lblType.Text = globalVariables.reportType & "-"
        'ManpowerPerfGrid()
        Timerelated()
        AddHandler ddType.SelectedIndexChanged, AddressOf ddType_SelectedIndexChanged
    End Sub

    Private Sub Timerelated()

        If globalVariables.DailyRepShift = "1st Shift" Then

            Dim Timeline As String = "06:00-14:00"
            Dim TimeLineMin As Integer = 480

            tbTimePart.Text = Timeline
            spnOPTime.Value = TimeLineMin

        ElseIf globalVariables.DailyRepShift = "Day Shift" Then

            Dim Timeline As String = "06:00-18:00"
            Dim TimeLineMin As Integer = 720

            tbTimePart.Text = Timeline
            spnOPTime.Value = TimeLineMin

        ElseIf globalVariables.DailyRepShift = "2nd Shift" Then

            Dim Timeline As String = "14:00-22:00"
            Dim TimeLineMin As Integer = 480

            tbTimePart.Text = Timeline
            spnOPTime.Value = TimeLineMin

        ElseIf globalVariables.DailyRepShift = "Night Shift" Then

            Dim Timeline As String = "18:00-06:00"
            Dim TimeLineMin As Integer = 720

            tbTimePart.Text = Timeline
            spnOPTime.Value = TimeLineMin

        ElseIf globalVariables.DailyRepShift = "3rd Shift" Then

            Dim Timeline As String = "22:00-06:00"
            Dim TimeLineMin As Integer = 480

            tbTimePart.Text = Timeline
            spnOPTime.Value = TimeLineMin

        End If

        GetDownTime()

    End Sub

    Private Sub GetDownTime()

        If ddType.Text = "" Then
        Else
            Slipknot.addParameter("parDate", globalVariables.DailyReportDate)
            Slipknot.addParameter("parModel", globalVariables.DailyReportModel)
            Slipknot.addParameter("parType", globalVariables.reportType)
            Slipknot.addParameter("parShift", globalVariables.DailyRepShift)
            Slipknot.addParameter("parPlan", 1)
            Slipknot.addParameter("parNo", ddType.Text)
            Dim DTPlanned As DataTable = Slipknot.dbSelect("SP_SRCDailyReport_SelectWeldingDowntimePlanned")

            If DTPlanned.Rows.Count >= 1 Then
                If IsDBNull(DTPlanned.Rows(0).Item("fldTime")) Then
                    spnPlanDT.Value = 0.00
                Else
                    Dim PlanDT As Decimal = DTPlanned.Rows(0).Item("fldTime")
                    If IsDBNull(PlanDT) Then
                        spnPlanDT.Value = 0.00
                    Else
                        spnPlanDT.Value = PlanDT
                    End If
                End If
            Else
                spnPlanDT.Value = 0.00
            End If

            Slipknot.addParameter("parDate", globalVariables.DailyReportDate)
            Slipknot.addParameter("parModel", globalVariables.DailyReportModel)
            Slipknot.addParameter("parType", globalVariables.reportType)
            Slipknot.addParameter("parShift", globalVariables.DailyRepShift)
            Slipknot.addParameter("parPlan", 0)
            Slipknot.addParameter("parNo", ddType.Text)
            Dim DTUnplanned As DataTable = Slipknot.dbSelect("SP_SRCDailyReport_SelectWeldingDowntimePlanned")

            If DTUnplanned.Rows.Count >= 1 Then
                If IsDBNull(DTUnplanned.Rows(0).Item("fldTime")) Then
                    spnUnplanDT.Value = 0.00
                Else
                    Dim UnPlanDT As Decimal = DTUnplanned.Rows(0).Item("fldTime")
                    If IsDBNull(UnPlanDT) Then
                        spnUnplanDT.Value = 0.00
                    Else
                        spnUnplanDT.Value = UnPlanDT
                    End If
                End If

            Else
                spnUnplanDT.Value = 0.00
            End If
        End If

    End Sub

    Private Sub ReloadData()

        Dim DTEmp As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblDailyReportWeldingManpowerEmp where fldDRID=" & globalVariables.DailyRepID & " and fldType='" & globalVariables.reportType & "' and fldFWPWNo='" & ddType.Text & "'")
        Dim DTMain As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblDailyReportWeldingManpower where fldDRID=" & globalVariables.DailyRepID & " and fldType='" & globalVariables.reportType & "' and fldFWPWNo='" & ddType.Text & "'")
        Dim DTGoodQty As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblDailyReportWeldingManpowerGoodQty where fldDRID=" & globalVariables.DailyRepID & " and fldType='" & globalVariables.reportType & "' and fldPWFWNo='" & ddType.Text & "'")

        gvEmpStatus.DataSource = Nothing
        gvEmpStatus.MasterTemplate.Rows.Clear()

        If DTEmp.Rows.Count >= 1 Then

            gvEmpStatus.DataSource = DTEmp

        Else

            ManpowerPerfGrid()

        End If

        If DTMain.Rows.Count >= 1 Then

            spnHotto.Value = Convert.ToDecimal(DTMain.Rows(0).Item("fldStart"))
            'spnPlanDT.Value = Convert.ToDecimal(DTMain.Rows(0).Item("fldPlanned"))
            'spnUnplanDT.Value = Convert.ToDecimal(DTMain.Rows(0).Item("fldUnplanned"))
            'spnOPTime.Value = Convert.ToDecimal(DTMain.Rows(0).Item("fldOPTime"))
            spnPersons.Value = Convert.ToDecimal(DTMain.Rows(0).Item("fldNoPerson"))
            'tbTimePart.Text = DTMain.Rows(0).Item("fldLineTimePart")

        Else

            Timerelated()

        End If

        If DTGoodQty.Rows.Count >= 1 Then

            gvPartNames.Columns.Clear()
            Dim DTOwO As New DataTable
            Dim ArrayOwO(DTGoodQty.Rows.Count - 1) As String
            Dim i As Integer = 0
            For Each row As DataRow In DTGoodQty.Rows

                DTOwO.Columns.Add(row.Item("fldPartName"))
                ArrayOwO(i) = row.Item("fldQty")
                i = i + 1

            Next

            DTOwO.Rows.Add(ArrayOwO)

            gvPartNames.DataSource = DTOwO

            Dim colno As Integer = 0
            While colno <= DTOwO.Columns.Count - 1
                gvPartNames.Columns(colno).Width = 250
                colno = colno + 1
            End While

        Else

            gvPartNames.Columns.Clear()
            Dim DTPartNames As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblDailyReportWeldingTemplate where fldModel='" & globalVariables.ModelCode & "' and fldLine=" & globalVariables.ModelLineWelding & " and fldType='" & globalVariables.reportType & "' and fldPWFWNo='" & ddType.Text & "'")

            For Each row As DataRow In DTPartNames.Rows

                Dim fldPart As New GridViewDecimalColumn
                fldPart.HeaderText = row.Item("fldPartName").ToString
                fldPart.FieldName = row.Item("fldPartName").ToString
                fldPart.TextAlignment = ContentAlignment.MiddleCenter
                fldPart.Width = 250
                gvPartNames.Columns.Add(fldPart)

            Next

        End If
        GetDownTime()
        'slipknot.addParameter("parDate",)
        'Dim DTDownTimes As DataTable = slipknot.dbSelect("SP_SRCDownTime_SelectDownTimeByShift")

    End Sub


    Private Sub ReloadWelding()
        'MessageBox.Show(globalVariables.ModelCode & " " & globalVariables.SRCReportType)
        Dim DTModel As DataTable = Slipknot.dbSelectManual("Select fldPWFWNo from (SELECT * FROM tblDailyReportWeldingTemplate where fldModel='" & globalVariables.ModelCode & "' and fldLine=" & globalVariables.ModelLineWelding & " and fldType='" & globalVariables.reportType & "') as tblOwO group by fldPWFWNo")

        ddType.DataSource = DTModel
        ddType.DisplayMember = "fldPWFWNo"
        ddType.ValueMember = "fldPWFWNo"
        ddType.AutoCompleteDataSource = DTModel
        ddType.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddType.AutoCompleteDisplayMember = "fldPWFWNo"
        ddType.AutoCompleteValueMember = "fldPWFWNo"
        ddType.Text = ""

    End Sub

    Private Sub ddType_SelectedIndexChanged(sender As Object, e As Telerik.WinControls.UI.Data.PositionChangedEventArgs) Handles ddType.SelectedIndexChanged

        ReloadData()

    End Sub

    Private Sub GridColManPower()

        Dim fldProcessName As New GridViewTextBoxColumn
        fldProcessName.HeaderText = "Assembly Process Name"
        fldProcessName.FieldName = "fldProcName"
        fldProcessName.TextAlignment = ContentAlignment.MiddleCenter
        fldProcessName.Width = 100
        fldProcessName.ReadOnly = True
        gvEmpStatus.Columns.Add(fldProcessName)

        Dim fldEmployee As New GridViewComboBoxColumn
        fldEmployee.FieldName = "fldEmployee"
        fldEmployee.HeaderText = "Employee Name"
        fldEmployee.DataSource = Me.ProdEmp
        fldEmployee.ValueMember = "fldEmpName"
        fldEmployee.DisplayMember = "fldEmpName"
        fldEmployee.Width = 100
        Me.gvEmpStatus.Columns.Add(fldEmployee)

        Dim fldQualified As New GridViewCheckBoxColumn()
        fldQualified.DataType = GetType(Integer)
        fldQualified.Name = "fldQualified"
        fldQualified.FieldName = "fldQualified"
        fldQualified.HeaderText = "Qualified"
        gvEmpStatus.MasterTemplate.Columns.Add(fldQualified)

        Dim fldTransferred As New GridViewCheckBoxColumn()
        fldTransferred.DataType = GetType(Integer)
        fldTransferred.Name = "fldTransfer"
        fldTransferred.FieldName = "fldTransfer"
        fldTransferred.HeaderText = "Transferred"
        gvEmpStatus.MasterTemplate.Columns.Add(fldTransferred)

        Dim fldTrainee As New GridViewCheckBoxColumn()
        fldTrainee.DataType = GetType(Integer)
        fldTrainee.Name = "fldTrainee"
        fldTrainee.FieldName = "fldTrainee"
        fldTrainee.HeaderText = "TRAINEE"
        gvEmpStatus.MasterTemplate.Columns.Add(fldTrainee)

    End Sub

    Private Sub ManpowerPerfGrid()

        If globalVariables.reportType = "FW" Then

            gvEmpStatus.Rows.Add("Mold Key Insertion & Bending")
            gvEmpStatus.Rows.Add("FFC Bending")
            gvEmpStatus.Rows.Add("Visual Inspection")

        ElseIf globalVariables.reportType = "PW" Then

            gvEmpStatus.Rows.Add("Pigtail Assy")
            gvEmpStatus.Rows.Add("Pigtail Insertion & Welding")
            gvEmpStatus.Rows.Add("Visual Inspection & Checking")

        End If

    End Sub

    Private Sub cbbSave_Click(sender As Object, e As EventArgs) Handles cbbSave.Click
        If ddType.Text = "" Then

        End If
        BackgroundWorker1.RunWorkerAsync()

    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Slipknot.addParameter("parID", globalVariables.DailyRepID)
        Slipknot.addParameter("parType", globalVariables.reportType)
        Slipknot.addParameter("parFWPWNo", ddType.Text)
        Slipknot.dbAED("SP_SRCDailyReport_DeleteWeldingManpower")

        For rowcounter As Integer = 0 To Me.gvEmpStatus.Rows.Count - 1

            Try
                Dim parDRID As Integer = globalVariables.DailyRepID
                Dim parType As String = globalVariables.reportType
                Dim parFWPWNo As String = ddType.Text
                Dim parProcName As String = gvEmpStatus.Rows(rowcounter).Cells("fldProcName").Value.ToString

                Dim parEmployee As String
                If IsDBNull(gvEmpStatus.Rows(rowcounter).Cells("fldEmployee").Value) Then
                    parEmployee = "N/A"
                Else
                    parEmployee = DirectCast(gvEmpStatus.Rows(rowcounter).Cells("fldEmployee").Value, String)
                End If

                Dim parQualified As Boolean = gvEmpStatus.Rows(rowcounter).Cells("fldQualified").Value
                Dim parTransfer As Boolean = gvEmpStatus.Rows(rowcounter).Cells("fldTransfer").Value
                Dim parTrainee As Boolean = gvEmpStatus.Rows(rowcounter).Cells("fldTrainee").Value
                Dim parAddedBy As String = globalVariables.currentUser(1)

                Slipknot.addParameter("parDRID", parDRID)
                Slipknot.addParameter("parType", parType)
                Slipknot.addParameter("parFWPWNo", parFWPWNo)
                Slipknot.addParameter("parProcName", parProcName)
                Slipknot.addParameter("parEmployee", parEmployee)
                Slipknot.addParameter("parQualified", parQualified)
                Slipknot.addParameter("parTransfer", parTransfer)
                Slipknot.addParameter("parTrainee", parTrainee)
                Slipknot.addParameter("parAddedBy", parAddedBy)
                Slipknot.dbAED("SP_SRCDailyReport_InsertWeldingManpowerEmp")
            Catch ex As Exception
                RadMessageBox.Show(ex.Message)
                'pbEmp.Visible = True
            End Try


        Next
        Try
            Slipknot.addParameter("parDRID", globalVariables.DailyRepID)
            Slipknot.addParameter("parType", globalVariables.reportType)
            Slipknot.addParameter("parFWPWNo", ddType.Text)
            Slipknot.addParameter("parLineTimePart", tbTimePart.Text)
            Slipknot.addParameter("parStart", spnHotto.Value)
            Slipknot.addParameter("parPlanned", spnPlanDT.Value)
            Slipknot.addParameter("parUnplanned", spnUnplanDT.Value)
            Slipknot.addParameter("parOPTime", spnOPTime.Value)
            Slipknot.addParameter("parNoPerson", spnPersons.Value)
            Slipknot.addParameter("parAddedBy", globalVariables.currentUser(1))
            Slipknot.dbAED("SP_SRCDailyReport_InsertWeldingManpower")
        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
            'pbMain.Visible = True
        End Try


        For partcolcounter As Integer = 0 To Me.gvPartNames.Columns.Count - 1

            For partrowcounter As Integer = 0 To Me.gvPartNames.Rows.Count - 1

                Try
                    Slipknot.addParameter("parDRID", globalVariables.DailyRepID)
                    Slipknot.addParameter("parType", globalVariables.reportType)
                    Slipknot.addParameter("parPWFWNo", ddType.Text)
                    Slipknot.addParameter("parPartName", gvPartNames.Columns(partcolcounter).Name)
                    If gvPartNames.Rows(partrowcounter).Cells(partcolcounter).Value = Nothing Or IsDBNull(gvPartNames.Rows(partrowcounter).Cells(partcolcounter).Value) Then
                        Slipknot.addParameter("parQty", 0)
                    Else
                        Slipknot.addParameter("parQty", gvPartNames.Rows(partrowcounter).Cells(partcolcounter).Value)
                    End If
                    Slipknot.addParameter("parAddedBy", globalVariables.currentUser(1))
                    Slipknot.dbAED("SP_SRCDailyReport_InsertWeldingManpowerGoodQty")
                Catch ex As Exception
                    RadMessageBox.Show(ex.Message)
                    'pbGoodQty.Visible = True
                End Try


            Next

        Next
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        MessageBox.Show("Saved!")
        pbEmp.Visible = False
        pbGoodQty.Visible = False
        pbMain.Visible = False
    End Sub

    Private Sub cbbClear_Click(sender As Object, e As EventArgs) Handles cbbClear.Click
        gvEmpStatus.DataSource = Nothing
        gvPartNames.DataSource = Nothing
        gvEmpStatus.Rows.Clear()
        gvPartNames.Rows.Clear()
        ManpowerPerfGrid()
        spnHotto.Value = 0
        spnPersons.Value = 0
        spnPlanDT.Value = 0
        spnUnplanDT.Value = 0
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        globalVariables.DailyRepEditTimePart = tbTimePart.Text
        globalVariables.DailyRepNewOPTime = spnOPTime.Value

        FrmEditLineTimePart.ShowDialog(Me)

        tbTimePart.Text = globalVariables.DailyRepEditTimePart
        spnOPTime.Value = globalVariables.DailyRepNewOPTime
    End Sub
End Class
