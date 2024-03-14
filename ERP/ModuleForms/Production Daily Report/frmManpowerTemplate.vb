Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class FrmManpowerTemplate
    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Dim Kurumi As New DB("192.168.191.252", "dbHRMSlive", "feap", "45|iF$")
    Dim ProdEmp As DataTable = Kurumi.MyQuery("SELECT fldEmpNo,fldEmpName FROM dbHRMSlive.tblEmployee where fldEmpDepartment='PROD' and fldEmpSection='ASSY' and fldEmpStatus='ACTIVE' order by fldEmpName asc")
    Private Sub FrmManpowerTemplate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)
        dpDate.Value = DateTime.Now
        GridCol()
        GetModels()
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

        ddEmp.DataSource = ProdEmp
        ddEmp.DisplayMember = "fldEmpName"
        ddEmp.ValueMember = "fldEmpName"
        ddEmp.AutoCompleteDataSource = ProdEmp
        ddEmp.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddEmp.AutoCompleteDisplayMember = "fldEmpName"
        ddEmp.AutoCompleteValueMember = "fldEmpName"
        ddEmp.Text = ""

    End Sub
    Private Sub GridCol()

        Dim fldID As New GridViewTextBoxColumn
        fldID.HeaderText = "ID"
        fldID.FieldName = "fldID"
        fldID.TextAlignment = ContentAlignment.MiddleCenter
        fldID.Width = 20
        fldID.IsVisible = False
        gvData.Columns.Add(fldID)

        Dim fldDate As New GridViewTextBoxColumn
        fldDate.HeaderText = "Date"
        fldDate.FieldName = "fldDate"
        fldDate.TextAlignment = ContentAlignment.MiddleCenter
        fldDate.FormatString = "{0:MM/dd/yyy}"
        fldDate.Width = 80
        gvData.Columns.Add(fldDate)

        Dim fldProcessName As New GridViewTextBoxColumn
        fldProcessName.HeaderText = "Process Name"
        fldProcessName.FieldName = "fldProcessName"
        fldProcessName.TextAlignment = ContentAlignment.MiddleCenter
        fldProcessName.Width = 150
        gvData.Columns.Add(fldProcessName)

        Dim fldEmployee As New GridViewComboBoxColumn
        fldEmployee.FieldName = "fldEmployee"
        fldEmployee.HeaderText = "Employee Name"
        fldEmployee.DataSource = Me.ProdEmp
        fldEmployee.ValueMember = "fldEmpName"
        fldEmployee.DisplayMember = "fldEmpName"
        fldEmployee.Width = 100
        Me.gvData.Columns.Add(fldEmployee)

        Dim fldAddedDate As New GridViewTextBoxColumn
        fldAddedDate.HeaderText = "Date Added"
        fldAddedDate.FieldName = "fldAddedDate"
        fldAddedDate.TextAlignment = ContentAlignment.MiddleCenter
        fldAddedDate.Width = 80
        gvData.Columns.Add(fldAddedDate)

        Dim fldAddedBy As New GridViewTextBoxColumn
        fldAddedBy.HeaderText = "Added By"
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.TextAlignment = ContentAlignment.MiddleCenter
        fldAddedBy.Width = 80
        gvData.Columns.Add(fldAddedBy)

    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click
        Maria.AddMySqlParameters("parCode", ddModel.SelectedValue)
        Maria.AddMySqlParameters("parDate", dpDate.Value)
        Maria.AddMySqlParameters("parProcName", tbProcName.Text)
        Maria.AddMySqlParameters("parEmpName", ddEmp.Text)
        Maria.AddMySqlParameters("parUser", globalVariables.currentUser(1))

        Maria.SPADE("SP_InsertDailyReportManpowerTemplate")
        RadMessageBox.Show("Process name added")

    End Sub
    Private Sub ReloadGrid()
        gvData.DataSource = Maria.MyQuery("SELECT * FROM tblDailyReportSRCManpowerTemp")
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        ReloadGrid()
    End Sub
End Class
