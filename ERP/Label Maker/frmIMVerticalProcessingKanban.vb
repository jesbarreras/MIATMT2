Imports System.ComponentModel
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Imports Telerik.WinControls.UI.Calculator

Public Class frmIMVerticalProcessingKanban

    Private thisRecordID As String = Nothing
    Private myData As DataTable
    Private Sub FrmResinInfo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Slipknot.changeTheme(Me)

        loadDropDown()

        loadTemplates()

        readyGrid()
    End Sub

    Private Sub loadTemplates()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldName FROM tblLabelTemplates WHERE fldLabelType = 'IM Vertical Processing Kanban'")

        cbddTemplate.DataSource = dt
        cbddTemplate.DisplayMember = "fldName"
        cbddTemplate.ValueMember = "fldName"

    End Sub
    Private Sub readyGrid()

        Dim fldId As New GridViewDecimalColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        gvData.Columns.Add(fldId)

        Dim fldCustomTitle As New GridViewTextBoxColumn("Custom Title")
        fldCustomTitle.FieldName = "fldCustomTitle"
        fldCustomTitle.Width = 200
        gvData.Columns.Add(fldCustomTitle)

        Dim fldPartNo As New GridViewTextBoxColumn("Part No.")
        fldPartNo.FieldName = "fldPartNo"
        fldPartNo.Width = 100
        gvData.Columns.Add(fldPartNo)

        Dim fldDesc As New GridViewTextBoxColumn("Description")
        fldDesc.FieldName = "fldDesc"
        fldDesc.Width = 200
        gvData.Columns.Add(fldDesc)

        Dim fldMachineNo As New GridViewTextBoxColumn("Machine No.")
        fldMachineNo.FieldName = "fldMachineNo"
        fldMachineNo.Width = 150
        gvData.Columns.Add(fldMachineNo)

        Dim fldRMNo As New GridViewTextBoxColumn("RM No.")
        fldRMNo.FieldName = "fldRMNo"
        fldRMNo.Width = 100
        gvData.Columns.Add(fldRMNo)

        Dim fldGrade As New GridViewTextBoxColumn("Grade")
        fldGrade.FieldName = "fldGrade"
        fldGrade.Width = 100
        gvData.Columns.Add(fldGrade)

        Dim fldStdQty As New GridViewDecimalColumn("Standard Qty")
        fldStdQty.FieldName = "fldStdQty"
        fldStdQty.Width = 110
        gvData.Columns.Add(fldStdQty)
        gvData.Columns("fldStdQty").FormatString = "{0:N2}"

        Dim fldCycleTime As New GridViewDecimalColumn("Cycle Time")
        fldCycleTime.FieldName = "fldCycleTime"
        fldCycleTime.Width = 110
        gvData.Columns.Add(fldCycleTime)
        gvData.Columns("fldCycleTime").FormatString = "{0:N2}"

        Dim fldDateAdded As New GridViewDateTimeColumn("Date Added")
        fldDateAdded.FieldName = "fldDateAdded"
        fldDateAdded.Width = 150
        fldDateAdded.Format = DateTimePickerFormat.Custom
        fldDateAdded.CustomFormat = "MMM dd, yyyy HH:mm"
        gvData.Columns.Add(fldDateAdded)
        gvData.Columns("fldDateAdded").FormatString = "{0:MMM dd, yyyy HH:mm}"

        Dim fldAddedBy As New GridViewTextBoxColumn("Added By")
        fldAddedBy.FieldName = "fldAddedBy"
        fldAddedBy.Width = 100
        gvData.Columns.Add(fldAddedBy)

        gvData.ReadOnly = True
        gvData.AllowAddNewRow = False
        gvData.AllowDeleteRow = False
        gvData.EnableFiltering = True
        gvData.ShowFilteringRow = False
        gvData.ShowGroupPanel = False
        gvData.MultiSelect = True

        gvData.TableElement.RowHeight = 25
    End Sub

    Private Sub loadDropDown()

        'LOAD ITEM CODE

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim fldCompanyPartNo As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo.FieldName = "fldItemCode"
        fldCompanyPartNo.Width = 160
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo)

        Dim fldPartName As New GridViewTextBoxColumn("Part Name")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldCategory As New GridViewTextBoxColumn("Category")
        fldCategory.FieldName = "fldCategory"
        fldCategory.IsVisible = False
        mcbItemCode.MultiColumnComboBoxElement.Columns.Add(fldCategory)

        mcbItemCode.DataSource = dtProduct
        mcbItemCode.ValueMember = "fldItemCode"
        mcbItemCode.DisplayMember = "fldItemCode"
        mcbItemCode.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbItemCode.AutoFilter = True
        mcbItemCode.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim itemCode As New FilterDescriptor()
        itemCode.PropertyName = "fldItemCode"
        itemCode.Operator = FilterOperator.Contains
        mcbItemCode.EditorControl.MasterTemplate.FilterDescriptors.Add(itemCode)

        'LOAD MACHINES
        Dim dtMachines As DataTable = Slipknot.dbSelectManual("SELECT fldMachineName FROM tblMachineList")

        Dim fldMachineName As New GridViewTextBoxColumn("Machine name")
        fldMachineName.FieldName = "fldMachineName"
        fldMachineName.Width = 160
        mcbMachineNo.MultiColumnComboBoxElement.Columns.Add(fldMachineName)

        mcbMachineNo.DataSource = dtMachines
        mcbMachineNo.ValueMember = "fldMachineName"
        mcbMachineNo.DisplayMember = "fldMachineName"
        mcbMachineNo.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbMachineNo.AutoFilter = True
        mcbMachineNo.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim machineName As New FilterDescriptor()
        machineName.PropertyName = "fldMachineName"
        machineName.Operator = FilterOperator.Contains
        mcbMachineNo.EditorControl.MasterTemplate.FilterDescriptors.Add(machineName)

        'LOAD RM NO.

        Dim dtRm As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblItemCodeAdditionalInfo")

        Dim fldCompanyPartNo2 As New GridViewTextBoxColumn("Item Code")
        fldCompanyPartNo2.FieldName = "fldItemCode"
        fldCompanyPartNo2.Width = 160
        mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldCompanyPartNo2)

        Dim fldDesc As New GridViewTextBoxColumn("Description")
        fldDesc.FieldName = "fldDesc"
        fldDesc.Width = 200
        mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldDesc)

        Dim fldGrade As New GridViewTextBoxColumn("Grade")
        fldGrade.FieldName = "fldGrade"
        fldGrade.Width = 120
        mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldGrade)

        Dim fldMade As New GridViewTextBoxColumn("Made")
        fldMade.FieldName = "fldMade"
        fldMade.Width = 120
        mcbRMNo.MultiColumnComboBoxElement.Columns.Add(fldMade)

        mcbRMNo.DataSource = dtRm
        mcbRMNo.ValueMember = "fldItemCode"
        mcbRMNo.DisplayMember = "fldItemCode"
        mcbRMNo.MultiColumnComboBoxElement.DropDownWidth = 630

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbRMNo.AutoFilter = True
        mcbRMNo.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim rmNoFilter As New FilterDescriptor()
        rmNoFilter.PropertyName = "fldItemCode"
        rmNoFilter.Operator = FilterOperator.Contains
        mcbRMNo.EditorControl.MasterTemplate.FilterDescriptors.Add(rmNoFilter)
    End Sub

    Private Sub bwLoadData_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles bwLoadData.DoWork
        myData = Slipknot.dbSelectManual("SELECT * FROM tblLabels WHERE fldType = 'IM Vertical Processing Kanban'")
    End Sub

    Private Sub bwLoadData_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwLoadData.RunWorkerCompleted
        gvData.DataSource = myData
    End Sub

    Private Sub FrmResinInfo_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        bwLoadData.RunWorkerAsync()
    End Sub

    Private Sub cbbRefresh_Click(sender As Object, e As EventArgs) Handles cbbRefresh.Click

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

    End Sub

    Private Sub cbbAddRecord_Click(sender As Object, e As EventArgs) Handles cbbAddRecord.Click

        If BulletForMyValentine.isRW("fldLabelIMVerticalProcessingKanban") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If mcbItemCode.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select Part No. properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbItemCode.Select()
            Exit Sub
        End If

        If txtDesc.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Description", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtDesc.Focus()
            Exit Sub
        End If

        If txtGrade.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid Grade", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtGrade.Focus()
            Exit Sub
        End If

        For i As Integer = 0 To seCount.Value - 1

            Dim rnd = New Random()
            Dim nextValue = rnd.Next(999999)
            thisRecordID = nextValue.ToString

            KillSwitch.addIMProcessingKanban(thisRecordID, txtCustomTitle.Text, mcbItemCode.SelectedValue, txtDesc.Text, mcbMachineNo.SelectedValue, mcbRMNo.SelectedValue, txtGrade.Text, seStdQty.Value, seCycleTime.Value)
            Slipknot.savePicture(OpenFileDialog1, thisRecordID, "SP_UpdateLabelPhoto")

        Next

        If bwLoadData.IsBusy = False Then
            bwLoadData.RunWorkerAsync()
        End If

        seCount.Value = 1
    End Sub

    Private Sub cbbDelete_Click(sender As Object, e As EventArgs) Handles cbbDelete.Click

        If BulletForMyValentine.isRW("fldLabelIMVerticalProcessingKanban") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If gvData.SelectedRows.Count > 0 Then
            If RadMessageBox.Show("Are you you want to delete " & gvData.SelectedRows.Count & " record(s)?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then
                If bwOperation.IsBusy = False Then
                    bwOperation.RunWorkerAsync()
                End If
            End If
        End If

    End Sub

    Private Sub bwOperation_DoWork(sender As Object, e As DoWorkEventArgs) Handles bwOperation.DoWork
        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        Dim id As String = Nothing
        Dim percent As Double

        For i As Integer = 0 To rows.Length - 1

            id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)

            Threading.Thread.Sleep(delay)
            percent = i / rows.Length * 100
            bwOperation.ReportProgress(Convert.ToInt32(percent))
        Next

        Slipknot.addParameter("parIdArray", id)
        Slipknot.dbAED("SP_DeleteLabels")
    End Sub

    Private Sub bwOperation_ProgressChanged(sender As Object, e As ProgressChangedEventArgs) Handles bwOperation.ProgressChanged
        RadProgressBarElement1.Text = e.ProgressPercentage & "%"
        RadProgressBarElement1.Value1 = e.ProgressPercentage
    End Sub

    Private Sub bwOperation_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles bwOperation.RunWorkerCompleted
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

    Private Sub gvData_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.RowsChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub gvData_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvData.FilterChanged
        leCountRec.Text = gvData.ChildRows.Count.ToString
    End Sub

    Private Sub cbbView_Click(sender As Object, e As EventArgs) Handles cbbView.Click

        reportType = 103

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        gvData.SelectedRows.CopyTo(rows, 0)

        publicText = Nothing

        For i As Integer = 0 To rows.Length - 1
            publicText = publicText & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        Next

        Dim frm As New FrmReport
        frm.Show()

        'reportType = 103

        'Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(gvData.SelectedRows.Count - 1) {}

        'gvData.SelectedRows.CopyTo(rows, 0)

        'Dim id As String = Nothing

        'For i As Integer = 0 To rows.Length - 1
        '    id = id & "," & Convert.ToString(rows(i).Cells("fldId").Value)
        'Next

        'Slipknot.addReportParameter("parIdArray", id)

        'Dim frm As New FrmReport
        'frm.Show()

    End Sub

    Private Sub btnChangePhoto_Click(sender As Object, e As EventArgs) Handles btnChangePhoto.Click

        Try

            If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                ResizeImageProfile(OpenFileDialog1.FileName, 400, 400)

                Dim ImageStream As System.IO.Stream
                OpenFileDialog1.FileName = (New System.IO.FileInfo(OpenFileDialog1.FileName)).DirectoryName & "\" & mcbItemCode.SelectedValue.ToString + ".jpg"

                'If OpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                ImageStream = OpenFileDialog1.OpenFile()
                PictureBox1.Image = Image.FromStream(ImageStream)
                'End If

                ImageStream.Dispose()

            End If

        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub ResizeImageProfile(ByVal fileName As String, ByVal width As Integer, ByVal height As Integer)
        Try
            'following code resizes picture to fit
            Dim bm As New Bitmap(fileName)
            Dim thumb As New Bitmap(width, height)
            Dim g As Graphics = Graphics.FromImage(thumb)

            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic

            g.DrawImage(bm, New Rectangle(0, 0, width, height), New Rectangle(0, 0, bm.Width, bm.Height), GraphicsUnit.Pixel)
            g.Dispose()
            bm.Dispose()

            Dim myPath = (New System.IO.FileInfo(OpenFileDialog1.FileName)).DirectoryName

            'image path.
            thumb.Save(myPath & "\" & mcbItemCode.SelectedValue.ToString & ".jpg", System.Drawing.Imaging.ImageFormat.Jpeg) 'can use any image format 

            thumb.Dispose()

        Catch ex As Exception
            RadMessageBox.Show(ex.Message)
        End Try

    End Sub

    Private Sub cbbTemplates_Click(sender As Object, e As EventArgs) Handles cbbTemplates.Click

        If BulletForMyValentine.isRW("fldLabelIMVerticalProcessingKanban") = False Then
            Slapshock.NoAccessToFunctionMessage()

            Exit Sub
        End If

        If Slipknot.IsFormOpen(FrmTemplates) Then
            FrmTemplates.Focus()
        Else
            FrmTemplates.txtLabelType.Text = "IM Vertical Processing Kanban"
            FrmTemplates.Show(Me)
        End If

    End Sub

    Private Sub mcbRMNo_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbRMNo.SelectedIndexChanged

        If mcbRMNo.SelectedIndex <> -1 Then
            txtDesc.Text = Convert.ToString(mcbRMNo.EditorControl.CurrentRow.Cells("fldDesc").Value)
            txtGrade.Text = Convert.ToString(mcbRMNo.EditorControl.CurrentRow.Cells("fldGrade").Value)
        Else
            txtDesc.Clear()
            txtGrade.Clear()
        End If

    End Sub
End Class
