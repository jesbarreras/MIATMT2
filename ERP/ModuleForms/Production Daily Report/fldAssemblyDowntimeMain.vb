Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class FldAssemblyDowntimeMain
    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Private Sub FldAssemblyDowntimeMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dpDate.Value = Now
        GetModels()
        GridCol()
        ReloadGrid()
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
    Private Sub ReloadGrid()

        gvData.DataSource = Maria.MyQuery("SELECT * FROM tblDailyReportDownMain")

    End Sub
    Private Sub GridCol()

        Dim fldID As New GridViewTextBoxColumn
        fldID.HeaderText = "ID"
        fldID.FieldName = "fldID"
        fldID.TextAlignment = ContentAlignment.MiddleCenter
        fldID.Width = 100
        fldID.ReadOnly = True
        fldID.IsVisible = False
        gvData.Columns.Add(fldID)

        Dim fldDate As New GridViewTextBoxColumn
        fldDate.HeaderText = "DATE"
        fldDate.FieldName = "fldDate"
        fldDate.TextAlignment = ContentAlignment.MiddleCenter
        fldDate.Width = 100
        fldDate.FormatString = "{0:MMM/dd/yyy}"
        fldDate.ReadOnly = True
        gvData.Columns.Add(fldDate)

        Dim fldModel As New GridViewTextBoxColumn
        fldModel.HeaderText = "MODEL"
        fldModel.FieldName = "fldModel"
        fldModel.TextAlignment = ContentAlignment.MiddleCenter
        fldModel.Width = 100
        fldModel.ReadOnly = True
        gvData.Columns.Add(fldModel)

        Dim fldLine As New GridViewTextBoxColumn
        fldLine.HeaderText = "LINE"
        fldLine.FieldName = "fldLine"
        fldLine.TextAlignment = ContentAlignment.MiddleCenter
        fldLine.Width = 100
        fldLine.ReadOnly = True
        gvData.Columns.Add(fldLine)

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click
        Try

            Maria.AddMySqlParameters("parDate", dpDate.Value)
            Maria.AddMySqlParameters("parModel", ddModel.Text)
            Maria.AddMySqlParameters("parLine", ddLine.Text)
            Maria.SPADE("SP_SRCDownTime_InsertDownTimeMain")
            RadMessageBox.Show("Done")
            ReloadGrid()
        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
        End Try


    End Sub

    Private Sub cbbDownTime_Click(sender As Object, e As EventArgs) Handles cbbDownTime.Click

        globalVariables.AssyDownTimeID = gvData.CurrentRow.Cells("fldID").Value
        globalVariables.AssyDownTimeModel = gvData.CurrentRow.Cells("fldModel").Value.ToString
        globalVariables.AssyDownTimeLine = gvData.CurrentRow.Cells("fldLine").Value.ToString
        globalVariables.AssyDownTimeDate = gvData.CurrentRow.Cells("fldDate").Value

        'FrmAssemblyDownTime.MdiParent = frmBase
        FrmAssemblyDownTime.Show()
        Me.Close()

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

    End Sub

    Private Sub cbbReport_Click(sender As Object, e As EventArgs) Handles cbbReport.Click
        globalVariables.AssyDownTimeID = gvData.CurrentRow.Cells("fldID").Value
        globalVariables.SRCReportType = "Down Time"
        FrmSRCDailyReportViewer.Show()
    End Sub
End Class
