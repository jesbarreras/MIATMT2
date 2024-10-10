Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator
Imports Telerik.WinControls.UI.Export

Public Class frmShipReq

    Private myData As DataTable
    Private thisRecordID As String
    Private Sub FrmShipmentCalendar_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        dtpFrom.Format = DateTimePickerFormat.Custom
        dtpFrom.CustomFormat = "MMM, yyyy"
        dtpFrom.ShowUpDown = True
        dtpFrom.Value = Today

        dtpTo.Format = DateTimePickerFormat.Custom
        dtpTo.CustomFormat = "MMM, yyyy"
        dtpTo.ShowUpDown = True
        dtpTo.Value = Today

        loadSource()

        readyGrid()
    End Sub

    Private Sub readyGrid()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.ReadOnly = True
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldFrom As New GridViewDateTimeColumn("From")
        fldFrom.FieldName = "fldFrom"
        fldFrom.ReadOnly = True
        fldFrom.Width = 150
        fldFrom.Format = DateTimePickerFormat.Custom
        fldFrom.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldFrom)
        gvData.Columns("fldFrom").FormatString = "{0:MMM dd, yyyy}"

        Dim fldTo As New GridViewDateTimeColumn("To")
        fldTo.FieldName = "fldTo"
        fldTo.ReadOnly = True
        fldTo.Width = 150
        fldTo.Format = DateTimePickerFormat.Custom
        fldTo.CustomFormat = "MMM dd, yyyy"
        gvData.Columns.Add(fldTo)
        gvData.Columns("fldTo").FormatString = "{0:MMM dd, yyyy}"

        Dim source As New GridViewTextBoxColumn("Source")
        source.FieldName = "source"
        source.ReadOnly = True
        source.Width = 300
        gvData.Columns.Add(source)

        Dim fldSource As New GridViewTextBoxColumn("Source Id")
        fldSource.FieldName = "fldSource"
        fldSource.ReadOnly = True
        fldSource.IsVisible = False
        gvData.Columns.Add(fldSource)

        Dim withContent As New GridViewCheckBoxColumn("With Contents")
        withContent.FieldName = "withContent"
        withContent.Width = 120
        withContent.ReadOnly = True
        gvData.Columns.Add(withContent)

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.ReadOnly = True
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy hh:mm tt"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy hh:mm tt}"
        gvData.Columns("fldDateAdded").ExcelExportType = DisplayFormatType.LongDateTime
        gvData.Columns("fldDateAdded").ExcelExportFormatString = "{0:MMM dd, yyyy hh:mm tt}"

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.ReadOnly = True
        fldAddedBy.Width = 100
        gvData.Columns.Add(fldAddedBy)

        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25

    End Sub

    Private Sub loadData()

        myData = Slipknot.dbSelectManual("SELECT *, 
                                          IF((SELECT fldId FROM tblShiftReqDataH WHERE fldMainId = tblShiftRecDates.fldId LIMIT 1) IS NOT NULL, TRUE, FALSE) AS withContent 
                                          FROM 
                                          tblShiftRecDates")

        gvData.DataSource = myData

    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork

        myData = Slipknot.dbSelectManual("SELECT *, 
                                          IF((SELECT fldId FROM tblShiftReqDataH WHERE fldMainId = tblShiftRecDates.fldId LIMIT 1) IS NOT NULL, TRUE, FALSE) AS withContent,
                                          (SELECT fldGroupName FROM tblDemandGroup WHERE fldId = tblShiftRecDates.fldSource) AS source
                                          FROM 
                                          tblShiftRecDates")

    End Sub

    Private Sub FrmShipmentCalendar_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        bwLoadData.RunWorkerAsync()

    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click
        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub cbbAdd_Click(sender As Object, e As EventArgs) Handles cbbAdd.Click

        If BulletForMyValentine.isRW("fldModProductionPlanning") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbSource.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select source properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)
            Exit Sub
        End If

        If KillSwitch.addShiftRecDates(dtpFrom.Value, dtpTo.Value, Convert.ToString(mcbSource.SelectedValue)) Then

            If bwLoadData.IsBusy = False Then
                bwLoadData.RunWorkerAsync()
            End If

        End If

    End Sub

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub bwDelete_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwDelete.DoWork

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        Dim id As String = Nothing
        Dim percent As Double

        For i As Integer = 0 To rows.Length - 1

            id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwDelete.ReportProgress(Convert.ToInt32(percent))
        Next

        Slipknot.addParameter("parIdArray", id)
        Slipknot.dbAED("SP_DeleteShipCalendar")

    End Sub

    Private Sub bwDelete_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwDelete.ProgressChanged
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwDelete_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwDelete.RunWorkerCompleted
        RadProgressBarElement1.Text = "Done"
        RadProgressBarElement1.Value1 = 100

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If
    End Sub

    Private Sub miEnableFiltering_Click(sender As Object, e As EventArgs) Handles miEnableFiltering.Click
        If miEnableFiltering.IsChecked Then
            gvData.ShowFilteringRow = True
        Else
            gvData.ShowFilteringRow = False
        End If
    End Sub

    Private Sub miEnableGrouping_Click(sender As Object, e As EventArgs) Handles miEnableGrouping.Click
        If miEnableGrouping.IsChecked Then
            gvData.ShowGroupPanel = True
        Else
            gvData.ShowGroupPanel = False
        End If
    End Sub
    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldModProductionPlanning") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "CONFIRMATION", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                If KillSwitch.deleteShiftReq(Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)) Then

                    If bwLoadData.IsBusy = False Then
                        bwLoadData.RunWorkerAsync()
                    End If

                End If

            End If
        End If

    End Sub

    Private Sub cbbLineIntialSetup_Click(sender As Object, e As EventArgs) Handles cbbLineIntialSetup.Click

        If Slipknot.IsFormOpen(FrmLineInitialSetup) Then
            FrmLineInitialSetup.Focus()
        Else
            FrmLineInitialSetup.Show(Me)
        End If

    End Sub

    Private Sub cbbOpen_Click(sender As Object, e As EventArgs) Handles cbbConstructionArea.Click

        If Slipknot.IsFormOpen(frmShiftReqEditor) Then
            frmShiftReqEditor.Focus()
        Else
            frmShiftReqEditor.txtId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)
            frmShiftReqEditor.txtSourceId.Text = Convert.ToString(gvData.CurrentRow.Cells("fldSource").Value)
            frmShiftReqEditor.dtpFrom.Value = Convert.ToDateTime(gvData.CurrentRow.Cells("fldFrom").Value)
            frmShiftReqEditor.dtpTo.Value = Convert.ToDateTime(gvData.CurrentRow.Cells("fldTo").Value)

            frmShiftReqEditor.Show(Me)
        End If

    End Sub

    Private Sub loadSource()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblDemandGroup")

        Dim fldGroupName As New GridViewTextBoxColumn("Group Name")
        fldGroupName.FieldName = "fldGroupName"
        fldGroupName.Width = 160
        mcbSource.MultiColumnComboBoxElement.Columns.Add(fldGroupName)

        Dim fldId As New GridViewDateTimeColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.Width = 160
        mcbSource.MultiColumnComboBoxElement.Columns.Add(fldId)

        mcbSource.DataSource = dt
        mcbSource.ValueMember = "fldId"
        mcbSource.DisplayMember = "fldGroupName"
        mcbSource.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbSource.AutoFilter = True
        mcbSource.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim filter As New FilterDescriptor()
        filter.PropertyName = "fldGroupName"
        filter.Operator = FilterOperator.Contains
        mcbSource.EditorControl.MasterTemplate.FilterDescriptors.Add(filter)

    End Sub

    Private Sub CommandBarButton1_Click(sender As Object, e As EventArgs) Handles cbbAddContents.Click

        If BulletForMyValentine.isRW("fldModProductionPlanning") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then

            If gvData.CurrentRow.Cells("withContent").Value = False Then

                If RadMessageBox.Show("Are you you want to put content on this record?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

                    If KillSwitch.updateShiftDatesWithContent(gvData.CurrentRow.Cells("fldId").Value) Then

                        gvData.CurrentRow.Cells("withContent").Value = True

                        Dim dtH As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblASRH")

                        Dim line As String
                        Dim workingHours As Decimal
                        Dim initHID As Integer
                        Dim mainId As String = Convert.ToString(gvData.CurrentRow.Cells("fldId").Value)

                        Dim dateStart As Date = Convert.ToDateTime(gvData.CurrentRow.Cells("fldFrom").Value)
                        Dim groupNo As Integer = 0

                        Do While dateStart <= Convert.ToDateTime(gvData.CurrentRow.Cells("fldTo").Value)

                            For Each row As DataRow In dtH.Rows

                                initHID = Convert.ToInt32(row.Item("fldId"))
                                line = Convert.ToString(row.Item("fldLine"))
                                workingHours = Convert.ToDecimal(row.Item("fldWorkingHrs"))

                                KillSwitch.addShiftReqDataH(mainId, initHID, line, workingHours, dateStart, groupNo)

                            Next

                            dateStart = dateStart.AddMonths(1)
                            groupNo = groupNo + 1

                        Loop

                        dateStart = Convert.ToDateTime(gvData.CurrentRow.Cells("fldFrom").Value)

                        Do While dateStart <= Convert.ToDateTime(gvData.CurrentRow.Cells("fldTo").Value)

                            Dim dtDetails As DataTable = Slipknot.dbSelectManual("SELECT 
                                                              T0.fldId,
                                                              T0.fldMainId,
                                                              T0.fldCT, 
                                                              T0.fldOA 
                                                              FROM 
                                                              tblASRD T0")

                            For Each row As DataRow In dtDetails.Rows
                                KillSwitch.addShiftReqDataD(Convert.ToString(row.Item("fldMainId")), Convert.ToString(row.Item("fldId")), Convert.ToDecimal(row.Item("fldCT")), Convert.ToDecimal(row.Item("fldOA")), dateStart)
                            Next

                            dateStart = dateStart.AddMonths(1)

                        Loop

                        dateStart = Convert.ToDateTime(gvData.CurrentRow.Cells("fldFrom").Value)

                        Do While dateStart <= Convert.ToDateTime(gvData.CurrentRow.Cells("fldTo").Value)

                            Dim dtDetails As DataTable = Slipknot.dbSelectManual("SELECT 
                                                              T0.fldMainId,
                                                              T0.fldModelCode                                                                      
                                                              FROM 
                                                              tblASRM T0")

                            For Each row As DataRow In dtDetails.Rows
                                KillSwitch.addShiftReqDataM(Convert.ToString(row.Item("fldMainId")), Convert.ToString(row.Item("fldModelCode")), dateStart)
                            Next

                            dateStart = dateStart.AddMonths(1)

                        Loop

                    End If

                End If

            End If

        End If

    End Sub
End Class
