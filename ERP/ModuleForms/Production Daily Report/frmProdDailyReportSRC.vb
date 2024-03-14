Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class FrmProdDailyReportSRC
    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Private Sub FrmProdDailyReportSRC_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)
        dpDate.Value = DateTime.Now
        GetModels()
        GridCol()
        ddModel.Text = "TMR-051"
    End Sub

    Private Sub GridCol()

        Dim fldID As New GridViewTextBoxColumn
        fldID.HeaderText = "ID"
        fldID.FieldName = "fldID"
        fldID.TextAlignment = ContentAlignment.MiddleCenter
        fldID.Width = 100
        fldID.IsVisible = False
        gvData.Columns.Add(fldID)

        Dim fldModel As New GridViewTextBoxColumn
        fldModel.HeaderText = "Model"
        fldModel.FieldName = "fldModel"
        fldModel.TextAlignment = ContentAlignment.MiddleCenter
        fldModel.Width = 150
        gvData.Columns.Add(fldModel)

        Dim fldCode As New GridViewTextBoxColumn
        fldCode.HeaderText = "Model Code"
        fldCode.FieldName = "fldCode"
        fldCode.TextAlignment = ContentAlignment.MiddleCenter
        fldCode.Width = 150
        fldCode.IsVisible = False
        gvData.Columns.Add(fldCode)

        Dim fldLineNo As New GridViewTextBoxColumn
        fldLineNo.HeaderText = "Line No"
        fldLineNo.FieldName = "fldLineNo"
        fldLineNo.TextAlignment = ContentAlignment.MiddleCenter
        fldLineNo.Width = 80
        gvData.Columns.Add(fldLineNo)

        Dim fldDate As New GridViewTextBoxColumn
        fldDate.HeaderText = "Date"
        fldDate.FieldName = "fldDate"
        fldDate.TextAlignment = ContentAlignment.MiddleCenter
        fldDate.Width = 150
        gvData.Columns.Add(fldDate)

        Dim fldShift As New GridViewTextBoxColumn
        fldShift.HeaderText = "Shift"
        fldShift.FieldName = "fldShift"
        fldShift.TextAlignment = ContentAlignment.MiddleCenter
        fldShift.Width = 150
        gvData.Columns.Add(fldShift)

        Dim fldGroup As New GridViewTextBoxColumn
        fldGroup.HeaderText = "Group"
        fldGroup.FieldName = "fldGroup"
        fldGroup.TextAlignment = ContentAlignment.MiddleCenter
        fldGroup.Width = 80
        gvData.Columns.Add(fldGroup)

    End Sub

    Private Sub GetModels()

        Dim DTModel As DataTable = Maria.MyQuery("SELECT * FROM tblModelList")

        ddModel.DataSource = DTModel
        ddModel.DisplayMember = "fldModelName"
        ddModel.ValueMember = "fldCode"
        ddModel.AutoCompleteDataSource = DTModel
        ddModel.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddModel.AutoCompleteDisplayMember = "fldModelName"
        ddModel.AutoCompleteValueMember = "fldCode"
        ddModel.Text = ""

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click
        If ddModel.Text = "" Then
            RadMessageBox.Show("Model is required")
        ElseIf spnLine.Value = 0 Then
            RadMessageBox.Show("Line number is required")
        ElseIf dpDate.Value = Nothing Then
            RadMessageBox.Show("Date is required")
        ElseIf ddShift.Text = "" Then
            RadMessageBox.Show("Shift is required")
        ElseIf spnGroup.Value = 0 Then
            RadMessageBox.Show("Group is required")
        Else

            Maria.AddMySqlParameters("parModel", ddModel.SelectedValue)
            Maria.AddMySqlParameters("parLine", spnLine.Value)
            Maria.AddMySqlParameters("parDate", dpDate.Value)
            Maria.AddMySqlParameters("parShift", ddShift.Text)
            Maria.AddMySqlParameters("parGroup", spnGroup.Value)
            Maria.AddMySqlParameters("parUser", globalVariables.currentUser(1))
            Maria.SPADE("SP_SRC_InsertDailyReport")

            RadMessageBox.Show("Data Added!")

        End If
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        ReloadGrid()
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click
        Dim result As Integer = MessageBox.Show("Are you sure you want to delete?", "Yes or No?", MessageBoxButtons.YesNo)
        If result = DialogResult.No Then
        Else

            Maria.AddMySqlParameters("parID", gvData.CurrentRow.Cells("fldID").Value)
            Maria.SPADE("SP_SRCDailyReportDeleteRecord")
            RadMessageBox.Show("Item Deleted")
            ReloadGrid()
        End If

    End Sub
    Private Sub ReloadGrid()
        gvData.DataSource = Maria.MyQuery("SELECT DR.fldID,DR.fldModel as fldCode,ML.fldModelName as fldModel,DR.fldLineNo,DR.fldDate,DR.fldShift,DR.fldGroup FROM tblDailyReportSRC DR join tblModelList ML on DR.fldModel=ML.fldCode;")
    End Sub

    Private Sub cbbDailyReport_Click(sender As Object, e As EventArgs) Handles cbbDailyReport.Click
        If gvData.Rows.Count <= 0 Then

        Else
            globalVariables.DailyRepID = gvData.CurrentRow.Cells("fldID").Value
            globalVariables.ModelCode = gvData.CurrentRow.Cells("fldCode").Value
            globalVariables.DailyRepShift = gvData.CurrentRow.Cells("fldShift").Value.ToString
            globalVariables.AssyDownTimeModel = gvData.CurrentRow.Cells("fldModel").Value.ToString
            globalVariables.AssyDownTimeShift = gvData.CurrentRow.Cells("fldShift").Value.ToString
            globalVariables.AssyDownTimeDate = gvData.CurrentRow.Cells("fldDate").Value
            FrmDailyReportData.MdiParent = frmBase
            FrmDailyReportData.Show()
        End If
    End Sub

    Private Sub cbbReport_Click(sender As Object, e As EventArgs) Handles cbbReport.Click
        globalVariables.DailyRepID = gvData.CurrentRow.Cells("fldID").Value
        globalVariables.ModelCode = gvData.CurrentRow.Cells("fldCode").Value
        globalVariables.SRCReportType = "Daily Report"
        FrmSRCDailyReportViewer.Show()
    End Sub

    Private Sub cbbDownTime_Click(sender As Object, e As EventArgs) Handles cbbDownTime.Click
        'FldAssemblyDowntimeMain.MdiParent = frmBase
        FldAssemblyDowntimeMain.ShowDialog()
    End Sub
End Class
