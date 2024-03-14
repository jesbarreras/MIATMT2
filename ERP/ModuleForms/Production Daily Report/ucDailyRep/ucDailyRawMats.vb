Imports FEAPNS.DataAccess
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class ucDailyRawMats
    Dim Maria As New DB("192.168.191.22", "dbMIA", "feap", "45|iF$")
    Private Sub ucDailyRawMats_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReloadGrid()
        ReloadPartName()
        ReloadTimeDD()
    End Sub

    Private Sub ReloadPartName()

        Dim GetModels As DataTable = Maria.MyQuery("SELECT fldModelName FROM tblModelList where fldCode='" & globalVariables.ModelCode & "'")

        Dim GetPartNames As DataTable = Maria.MyQuery("SELECT fldPartName FROM tblDailyReportSRCRawMatsTemplate where fldModel='" & GetModels.Rows(0).Item("fldModelName").ToString & "'")

        ddItemCode.DataSource = GetPartNames
        ddItemCode.DisplayMember = "fldPartName"
        ddItemCode.ValueMember = "fldPartName"
        ddItemCode.AutoCompleteDataSource = GetPartNames
        ddItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend
        ddItemCode.AutoCompleteDisplayMember = "fldPartName"
        ddItemCode.AutoCompleteValueMember = "fldPartName"
        ddItemCode.Text = ""

    End Sub

    Private Sub cbbTemplate_Click(sender As Object, e As EventArgs) Handles cbbTemplate.Click
        FrmRawMatsWPTemplate.Show()
    End Sub

    Private Sub cbbReload_Click(sender As Object, e As EventArgs) Handles cbbReload.Click

        ReloadData()

    End Sub

    Private Sub ReloadData()

        gvData.DataSource = Maria.MyQuery("SELECT * FROM tblDailyReportSRCRMWIP where fldDRID=" & globalVariables.DailyRepID & " and fldPartName='" & ddItemCode.Text & "' order by fldTime,fldBoxNo")

    End Sub

    Private Sub ReloadTimeDD()
        ddTime.Items.Clear()
        If globalVariables.DailyRepShift = "6AM-2PM(1st Shift)" Then
            Dim InitialTime As Integer = 6
            Dim InitialHour As Integer = 0
            While InitialHour < 8

                InitialHour = InitialHour + 1
                InitialTime = InitialTime + 1

                ddTime.Items.Add(InitialTime.ToString)


            End While
        ElseIf globalVariables.DailyRepShift = "6AM-6PM" Then
            Dim InitialTime As Integer = 6
            Dim InitialHour As Integer = 0
            While InitialHour < 12

                InitialHour = InitialHour + 1
                InitialTime = InitialTime + 1

                ddTime.Items.Add(InitialTime.ToString)

            End While
        ElseIf globalVariables.DailyRepShift = "2PM-10PM(2nd Shift)" Then
            Dim InitialTime As Integer = 14
            Dim InitialHour As Integer = 0
            While InitialHour < 8

                InitialHour = InitialHour + 1
                InitialTime = InitialTime + 1

                ddTime.Items.Add(InitialTime.ToString)
            End While
        ElseIf globalVariables.DailyRepShift = "6PM-6AM" Then
            Dim InitialTime As Integer = 18
            Dim InitialHour As Integer = 0
            Dim After24Hrs As Integer = 0
            While InitialHour < 12

                InitialHour = InitialHour + 1
                InitialTime = InitialTime + 1
                If InitialTime > 24 Then
                    After24Hrs = After24Hrs + 1
                    ddTime.Items.Add(After24Hrs.ToString)
                Else
                    ddTime.Items.Add(InitialTime.ToString)
                End If
            End While
        ElseIf globalVariables.DailyRepShift = "10PM-6AM(3rd Shift)" Then
            Dim InitialTime As Integer = 22
            Dim InitialHour As Integer = 0
            Dim After24Hrs As Integer = 0
            While InitialHour < 8

                InitialHour = InitialHour + 1
                InitialTime = InitialTime + 1
                If InitialTime > 24 Then
                    After24Hrs = After24Hrs + 1
                    ddTime.Items.Add(After24Hrs.ToString)
                Else
                    ddTime.Items.Add(InitialTime.ToString)
                End If
            End While
        End If

    End Sub
    Private Sub ReloadGrid()
        gvData.Columns.Clear()

        Dim fldID As New GridViewTextBoxColumn()
        fldID.DataType = GetType(String)
        fldID.Name = "fldID"
        fldID.FieldName = "fldID"
        fldID.HeaderText = "ID"
        fldID.MinWidth = 80
        fldID.IsVisible = False
        gvData.MasterTemplate.Columns.Add(fldID)

        Dim fldTime As New GridViewTextBoxColumn()
        fldTime.DataType = GetType(String)
        fldTime.Name = "fldTime"
        fldTime.FieldName = "fldTime"
        fldTime.HeaderText = "Time"
        fldTime.MinWidth = 80
        fldTime.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldTime)

        Dim fldPartName As New GridViewTextBoxColumn()
        fldPartName.DataType = GetType(String)
        fldPartName.Name = "fldPartName"
        fldPartName.FieldName = "fldPartName"
        fldPartName.HeaderText = "Part Name"
        fldPartName.MinWidth = 140
        fldPartName.ReadOnly = True
        gvData.MasterTemplate.Columns.Add(fldPartName)

        Dim fldBoxNo As New GridViewTextBoxColumn()
        fldBoxNo.DataType = GetType(String)
        fldBoxNo.Name = "fldBoxNo"
        fldBoxNo.FieldName = "fldBoxNo"
        fldBoxNo.HeaderText = "Box No."
        fldBoxNo.MinWidth = 120
        gvData.MasterTemplate.Columns.Add(fldBoxNo)

        Dim fldLotNo As New GridViewTextBoxColumn()
        fldLotNo.DataType = GetType(String)
        fldLotNo.Name = "fldLotNo"
        fldLotNo.FieldName = "fldLotNo"
        fldLotNo.HeaderText = "Lot No."
        fldLotNo.MinWidth = 80
        gvData.MasterTemplate.Columns.Add(fldLotNo)

        Dim fldCavNo As New GridViewTextBoxColumn()
        fldCavNo.DataType = GetType(String)
        fldCavNo.Name = "fldCavNo"
        fldCavNo.FieldName = "fldCavNo"
        fldCavNo.HeaderText = "Cavity No."
        fldCavNo.MinWidth = 80
        gvData.MasterTemplate.Columns.Add(fldCavNo)

    End Sub

    Private Sub ddItemCode_SelectedIndexChanged(sender As Object, e As Data.PositionChangedEventArgs) Handles ddItemCode.SelectedIndexChanged
        ReloadData()
    End Sub

    Private Sub cbbSave_Click(sender As Object, e As EventArgs) Handles cbbSave.Click
        Try
            Maria.AddMySqlParameters("parDRID", globalVariables.DailyRepID)
            Maria.AddMySqlParameters("parPartName", ddItemCode.Text)
            Maria.AddMySqlParameters("parTime", ddTime.Text)
            Maria.AddMySqlParameters("parBoxNo", tbBoxNo.Text)
            Maria.AddMySqlParameters("parLotNo", tbLotNo.Text)
            Maria.AddMySqlParameters("parCavNo", tbCavNo.Text)
            Maria.AddMySqlParameters("parAddedBy", globalVariables.currentUser(1))
            Maria.SPADE("SP_SRCDailyReport_InsertRMWIP")

            ReloadData()
        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click
        Dim result As Integer = MessageBox.Show("Are you sure you want to delete?", "Yes or No?", MessageBoxButtons.YesNo)

        If result = DialogResult.Yes Then
            Dim parID As Integer = gvData.CurrentRow.Cells("fldID").Value
            Maria.MyQuery("Delete from tblDailyReportSRCRMWIP where fldID=" & parID & "")
            ReloadData()
        End If
    End Sub

    Private Sub gvData_CellEndEdit(sender As Object, e As GridViewCellEventArgs) Handles gvData.CellEndEdit
        Dim parID As Integer = gvData.CurrentRow.Cells("fldID").Value
        Dim parBoxNo As String = gvData.CurrentRow.Cells("fldBoxNo").Value.ToString
        Dim parLotNo As String = gvData.CurrentRow.Cells("fldLotNo").Value.ToString
        Dim parCavNo As Integer = Nothing

        If gvData.CurrentRow.Cells("fldCavNo").Value.ToString = Nothing Then

        Else

            parCavNo = gvData.CurrentRow.Cells("fldCavNo").Value

        End If

        Maria.MyQuery("Update tblDailyReportSRCRMWIP set fldBoxNo='" & parBoxNo & "',fldLotNo='" & parLotNo & "',fldCavNo=" & parCavNo & " where fldID=" & parID & "")
    End Sub
End Class
