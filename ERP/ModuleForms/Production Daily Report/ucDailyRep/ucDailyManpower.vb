Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class ucDailyManpower
    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Dim Kurumi As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim ProdEmp As DataTable = Kurumi.MyQuery("SELECT fldEmpNo,fldEmpName FROM dbHRMSlive.tblEmployee where fldEmpDepartment='PROD' and fldEmpSection='ASSY' and fldEmpStatus='ACTIVE' order by fldEmpName asc")
    Dim rowIndex As Integer
    Private Sub ucDailyManpower_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeThemeUC(Me)
        GridCol()
        ReloadData()
    End Sub

    Private Sub GridCol()
        Dim fldProcessName As New GridViewTextBoxColumn
        fldProcessName.HeaderText = "Assembly Process Name"
        fldProcessName.FieldName = "fldProcessName"
        fldProcessName.TextAlignment = ContentAlignment.MiddleCenter
        fldProcessName.Width = 100
        fldProcessName.ReadOnly = True
        gvData.Columns.Add(fldProcessName)

        Dim fldEmployee As New GridViewComboBoxColumn
        fldEmployee.FieldName = "fldEmployee"
        fldEmployee.HeaderText = "Employee Name"
        fldEmployee.DataSource = Me.ProdEmp
        fldEmployee.ValueMember = "fldEmpName"
        fldEmployee.DisplayMember = "fldEmpName"
        fldEmployee.Width = 100
        Me.gvData.Columns.Add(fldEmployee)


        Dim fldQualified As New GridViewCheckBoxColumn()
        fldQualified.DataType = GetType(Integer)
        fldQualified.Name = "fldQualified"
        fldQualified.FieldName = "fldQualified"
        fldQualified.HeaderText = "Qualified"
        gvData.MasterTemplate.Columns.Add(fldQualified)

        Dim fldTransferred As New GridViewCheckBoxColumn()
        fldTransferred.DataType = GetType(Integer)
        fldTransferred.Name = "fldTransferred"
        fldTransferred.FieldName = "fldTransferred"
        fldTransferred.HeaderText = "Transferred"
        gvData.MasterTemplate.Columns.Add(fldTransferred)

        Dim fldTrainee As New GridViewCheckBoxColumn()
        fldTrainee.DataType = GetType(Integer)
        fldTrainee.Name = "fldTrainee"
        fldTrainee.FieldName = "fldTrainee"
        fldTrainee.HeaderText = "TRAINEE"
        gvData.MasterTemplate.Columns.Add(fldTrainee)
    End Sub

    Private Sub ReloadData()

        Dim checkexist As DataTable = Maria.MyQuery("SELECT * FROM tblDailyReportSRCManpower where fldDRID=" & globalVariables.DailyRepID & "")

        If checkexist.Rows.Count >= 1 Then

            gvData.DataSource = checkexist

        Else
            Maria.AddMySqlParameters("parCode", globalVariables.ModelCode)

            gvData.DataSource = Maria.SPSelect("SP_SRCDailyReport_SelectManpowerTemp")

        End If

    End Sub

    Private Sub cbbTemplate_Click(sender As Object, e As EventArgs) Handles cbbTemplate.Click
        FrmManpowerTemplate.MdiParent = frmBase
        FrmManpowerTemplate.Show()
    End Sub

    Private Sub cbbSave_Click(sender As Object, e As EventArgs) Handles cbbSave.Click
        Dim checkexist As DataTable = Maria.MyQuery("SELECT * FROM tblDailyReportSRCManpower where fldDRID=" & globalVariables.DailyRepID & "")
        If checkexist.Rows.Count >= 1 Then
            Maria.MyQuery("Delete from tblDailyReportSRCManpower where fldDRID=" & globalVariables.DailyRepID & "")
        End If
        BackgroundWorker1.RunWorkerAsync()
    End Sub



    Private Sub gvData_CellFormatting(sender As Object, e As CellFormattingEventArgs) Handles gvData.CellFormatting
        Try
            If e.CellElement.ColumnInfo.FieldName = "fldEmployee" Then
                If e.CellElement.RowInfo.Cells("fldEmployee").Value.ToString.Trim = "" Then
                    e.CellElement.DrawFill = True
                    e.CellElement.ForeColor = Color.White
                    e.CellElement.BackColor = Color.LightPink
                    e.CellElement.BackColor2 = Color.LightPink
                Else
                    e.CellElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local)
                    e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
                    e.CellElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local)
                    e.CellElement.ResetValue(LightVisualElement.BackColor2Property, ValueResetFlags.Local)
                End If
            ElseIf e.CellElement.ColumnInfo.FieldName = "fldQualified" Or e.CellElement.ColumnInfo.FieldName = "fldTransferred" Or e.CellElement.ColumnInfo.FieldName = "fldTrainee" Then
                If e.CellElement.RowInfo.Cells("fldQualified").Value = False And e.CellElement.RowInfo.Cells("fldTransferred").Value = False And e.CellElement.RowInfo.Cells("fldTrainee").Value = False Then
                    e.CellElement.DrawFill = True
                    e.CellElement.ForeColor = Color.White
                    e.CellElement.BackColor = Color.LightPink
                    e.CellElement.BackColor2 = Color.LightPink
                Else
                    e.CellElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local)
                    e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
                    e.CellElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local)
                    e.CellElement.ResetValue(LightVisualElement.BackColor2Property, ValueResetFlags.Local)
                End If

            ElseIf e.CellElement.ColumnInfo.FieldName = "fldProcessName" Then
                e.CellElement.DrawFill = True
                e.CellElement.ForeColor = Color.Black
                e.CellElement.BackColor = Color.Silver
                e.CellElement.BackColor2 = Color.Silver
            Else

                e.CellElement.ResetValue(LightVisualElement.DrawFillProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.ForeColorProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.BackColorProperty, ValueResetFlags.Local)
                e.CellElement.ResetValue(LightVisualElement.BackColor2Property, ValueResetFlags.Local)

            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        For rowcounter As Integer = 0 To Me.gvData.Rows.Count - 1

            Dim DRID As Integer = globalVariables.DailyRepID
            Dim ProcessName As String = gvData.Rows(rowcounter).Cells("fldProcessName").Value.ToString
            Dim Employee As String = DirectCast(gvData.Rows(rowcounter).Cells("fldEmployee").Value, String)
            Dim Qualified As Boolean = gvData.Rows(rowcounter).Cells("fldQualified").Value
            Dim Transferred As Boolean = gvData.Rows(rowcounter).Cells("fldTransferred").Value
            Dim Trainee As Boolean = gvData.Rows(rowcounter).Cells("fldTrainee").Value
            Dim CurrUser As String = globalVariables.currentUser(1)

            Maria.AddMySqlParameters("parDRID", DRID)
            Maria.AddMySqlParameters("parProcName", ProcessName)
            Maria.AddMySqlParameters("parEmp", Employee)
            Maria.AddMySqlParameters("parQualified", Qualified)
            Maria.AddMySqlParameters("parTrans", Transferred)
            Maria.AddMySqlParameters("parTrain", Trainee)
            Maria.AddMySqlParameters("parUser", CurrUser)
            Maria.SPADE("SP_SRC_InsertManpowerData")

            Threading.Thread.Sleep(60)
            Dim RowCount As Integer = gvData.Rows.Count
            rowIndex = rowcounter
            Dim percent As Double = (rowcounter / RowCount * 100)
            BackgroundWorker1.ReportProgress(Convert.ToInt32(percent))

        Next
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        RadMessageBox.Show("Done!")
    End Sub

    Private Sub BackgroundWorker1_ProgressChanged(sender As Object, e As System.ComponentModel.ProgressChangedEventArgs) Handles BackgroundWorker1.ProgressChanged
        gvData.CurrentRow = gvData.Rows(rowIndex)
    End Sub

    Private Sub cbbReload_Click(sender As Object, e As EventArgs) Handles cbbReload.Click
        Dim result As Integer = RadMessageBox.Show("Reloading Template will remove all the the data you inputed. Continue?", "Yes or No?", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then

            Maria.AddMySqlParameters("parCode", globalVariables.ModelCode)
            gvData.DataSource = Nothing
            gvData.DataSource = Maria.SPSelect("SP_SRCDailyReport_SelectManpowerTemp")
        End If

    End Sub

    Private Sub cbbClear_Click(sender As Object, e As EventArgs) Handles cbbClear.Click
        Dim result As Integer = RadMessageBox.Show("Reloading Template will remove all the the data you inputed. Continue?", "Yes or No?", MessageBoxButtons.YesNo)
        If result = DialogResult.Yes Then

            Maria.AddMySqlParameters("parCode", globalVariables.ModelCode)
            gvData.DataSource = Nothing
            gvData.DataSource = Maria.SPSelect("SP_SRCDailyReport_SelectManpowerTemp")
        End If
    End Sub
End Class
