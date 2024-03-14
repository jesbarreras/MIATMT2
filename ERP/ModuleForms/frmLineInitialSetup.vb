Imports Org.BouncyCastle.Ocsp
Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class FrmLineInitialSetup

    Private thisRecordID As String
    Private Sub FrmLineInitialSetup_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadModel()

        readyGridH()
        readyGridD()
        readyGridModels()

        loadH()
    End Sub

    Private Sub readyGridH()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvH.Columns.Add(fldId)

        Dim fldLine As New GridViewTextBoxColumn("Line")
        fldLine.FieldName = "fldLine"
        fldLine.Width = 120
        gvH.Columns.Add(fldLine)

        Dim fldWorkingHrs As New GridViewDecimalColumn("Working Hrs")
        fldWorkingHrs.FieldName = "fldWorkingHrs"
        fldWorkingHrs.Width = 120
        fldWorkingHrs.ShowUpDownButtons = False
        fldWorkingHrs.DecimalPlaces = 3
        gvH.Columns.Add(fldWorkingHrs)
        gvH.Columns("fldWorkingHrs").FormatString = "{0:N3}"

        Dim delete As New GridViewCommandColumn("")
        delete.HeaderText = ""
        delete.FieldName = "delete"
        delete.Width = 100
        delete.UseDefaultText = True
        delete.DefaultText = "Delete"
        delete.TextAlignment = ContentAlignment.MiddleCenter
        gvH.Columns.Add(delete)

        gvH.AllowAddNewRow = False
        gvH.AllowDeleteRow = False
        gvH.ShowFilteringRow = False
        gvH.ShowGroupPanel = False

    End Sub

    Private Sub readyGridD()

        Dim fldId As New GridViewTextBoxColumn("ID")
        fldId.FieldName = "fldId"
        fldId.IsVisible = False
        fldId.ReadOnly = True
        gvD.Columns.Add(fldId)

        Dim fldMainId As New GridViewTextBoxColumn("Main ID")
        fldMainId.FieldName = "fldMainId"
        fldMainId.IsVisible = False
        fldMainId.ReadOnly = True
        gvD.Columns.Add(fldMainId)

        Dim model As New GridViewTextBoxColumn("Model")
        model.FieldName = "model"
        model.Width = 300
        gvD.Columns.Add(model)

        Dim fldCT As New GridViewDecimalColumn("C.T")
        fldCT.FieldName = "fldCT"
        fldCT.Width = 100
        fldCT.ShowUpDownButtons = False
        gvD.Columns.Add(fldCT)
        gvD.Columns("fldCT").FormatString = "{0:N2}"

        Dim fldOA As New GridViewDecimalColumn("O.A (%)")
        fldOA.FieldName = "fldOA"
        fldOA.Width = 100
        fldOA.ShowUpDownButtons = False
        gvD.Columns.Add(fldOA)
        gvD.Columns("fldOA").FormatString = "{0:N2}"

        Dim hour1 As New GridViewDecimalColumn("@ 1 hr")
        hour1.FieldName = "hour1"
        hour1.Width = 100
        hour1.ShowUpDownButtons = False
        hour1.DecimalPlaces = 0
        gvD.Columns.Add(hour1)
        gvD.Columns("hour1").FormatString = "{0:N0}"

        Dim hour2 As New GridViewDecimalColumn("@7.083")
        hour2.FieldName = "hour2"
        hour2.Width = 100
        hour2.ShowUpDownButtons = False
        hour2.DecimalPlaces = 0
        gvD.Columns.Add(hour2)
        gvD.Columns("hour2").FormatString = "{0:N0}"

        Dim delete As New GridViewCommandColumn("")
        delete.HeaderText = ""
        delete.FieldName = "delete"
        delete.Width = 100
        delete.UseDefaultText = True
        delete.DefaultText = "Delete"
        delete.TextAlignment = ContentAlignment.MiddleCenter
        gvD.Columns.Add(delete)

        gvD.AllowAddNewRow = False
        gvD.AllowDeleteRow = False
        gvD.ShowFilteringRow = False
        gvD.ShowGroupPanel = False

    End Sub

    Private Sub readyGridModels()

        Dim modelCode As New GridViewTextBoxColumn("")
        modelCode.FieldName = "modelCode"
        modelCode.IsVisible = False
        gvModels.Columns.Add(modelCode)

        Dim modelName As New GridViewTextBoxColumn("MODEL")
        modelName.FieldName = "modelName"
        modelName.Width = 200
        gvModels.Columns.Add(modelName)

        Dim delete As New GridViewCommandColumn("")
        delete.HeaderText = ""
        delete.FieldName = "delete"
        delete.Width = 100
        delete.UseDefaultText = True
        delete.DefaultText = "Delete"
        delete.TextAlignment = ContentAlignment.MiddleCenter
        gvModels.Columns.Add(delete)

        gvModels.ReadOnly = True
        gvModels.AllowAddNewRow = False
        gvModels.ShowFilteringRow = False
        gvModels.ShowGroupPanel = False
        gvModels.AllowColumnReorder = False
        gvModels.AllowRowReorder = False
        gvModels.AllowDeleteRow = True

    End Sub

    Private Sub loadModel()

        Dim dtModel As DataTable = Slipknot.dbSelect("SP_SelectAllModel")

        Dim fldModel As New GridViewTextBoxColumn("MODEL")
        fldModel.FieldName = "fldModelName"
        fldModel.Width = 160
        mcbModel.MultiColumnComboBoxElement.Columns.Add(fldModel)

        Dim fldCode As New GridViewTextBoxColumn("CODE")
        fldCode.FieldName = "fldCode"
        fldCode.IsVisible = False
        fldCode.Width = 200
        mcbModel.MultiColumnComboBoxElement.Columns.Add(fldCode)

        mcbModel.DataSource = dtModel
        mcbModel.ValueMember = "fldCode"
        mcbModel.DisplayMember = "fldModelName"
        mcbModel.MultiColumnComboBoxElement.DropDownWidth = 200

        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeMode = RadAutoSizeMode.Auto
        'mcbCustomerPartNo.MultiColumnComboBoxElement.AutoSizeDropDownToBestFit = True
        mcbModel.AutoFilter = True
        mcbModel.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim model As New FilterDescriptor()
        model.PropertyName = "fldModelName"
        model.Operator = FilterOperator.Contains
        mcbModel.EditorControl.MasterTemplate.FilterDescriptors.Add(model)

    End Sub

    Private Sub gvH_RowsChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvH.RowsChanged
        leCountRec.Text = gvH.ChildRows.Count.ToString
    End Sub

    Private Sub gvH_FilterChanged(sender As Object, e As GridViewCollectionChangedEventArgs) Handles gvH.FilterChanged
        leCountRec.Text = gvH.ChildRows.Count.ToString
    End Sub

    Private Sub btnAddH_Click(sender As Object, e As EventArgs) Handles btnAddH.Click

        If txtLine.Text.TrimStart.TrimEnd = String.Empty Then
            RadMessageBox.Show("Invalid line", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            txtLine.Focus()
            Exit Sub
        End If

        If KillSwitch.addShiftReqH(txtLine.Text, seWorkingHrs.Value) Then

            txtLine.Clear()
            txtLine.Focus()

            loadH()

        End If

    End Sub

    Private Sub btnPick_Click(sender As Object, e As EventArgs) Handles btnPick.Click
        If mcbModel.SelectedIndex <> -1 Then
            If checkExists(Convert.ToString(mcbModel.SelectedValue)) Then
                gvModels.Rows.Add(Convert.ToString(mcbModel.SelectedValue), Convert.ToString(mcbModel.EditorControl.CurrentRow.Cells("fldModelName").Value))
            End If
        End If
    End Sub

    Private Sub gvModels_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvModels.CommandCellClick

        gvModels.CurrentRow.Delete()

    End Sub

    Private Function checkExists(ByVal code As String) As Boolean

        For Each row As GridViewRowInfo In gvModels.Rows

            If Convert.ToString(row.Cells("modelCode").Value) = code Then

                Return False
                Exit Function
            End If

        Next

        Return True
    End Function

    Private Sub addModels(ByVal id As String)

        For Each row As GridViewRowInfo In gvModels.Rows

            KillSwitch.addShiftReqModels(id, Convert.ToString(row.Cells("modelCode").Value))

        Next

    End Sub

    Private Sub loadD()

        If gvH.SelectedRows.Count > 0 Then

            Dim dt As DataTable = Slipknot.dbSelectManual("SELECT 
                                                           *,
                                                           (SELECT GROUP_CONCAT(tblModelList.fldModelName SEPARATOR '/') FROM tblASRM LEFT JOIN tblModelList ON tblASRM.fldModelCode = tblModelList.fldCode WHERE tblASRM.fldMainId = tblASRD.fldId) AS model,
                                                           (3600 / fldCT * (1 * (fldOA / 100))) AS hour1,
                                                           (SELECT hour1) * (SELECT fldWorkingHrs FROM tblASRH WHERE fldId = tblASRD.fldMainId) AS hour2
                                                           FROM tblASRD WHERE fldMainId = '" & Convert.ToString(gvH.CurrentRow.Cells("fldId").Value) & "'")

            gvD.DataSource = dt

        End If

    End Sub

    Private Sub gvH_SelectionChanged(sender As Object, e As EventArgs) Handles gvH.SelectionChanged

        loadD()

    End Sub

    Private Sub gvD_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvD.CommandCellClick

        If RadMessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            Dim id As String = Convert.ToString(gvD.CurrentRow.Cells("fldId").Value)

            If KillSwitch.deleteShiftReqD(id) Then
                loadD()
            End If

        End If

    End Sub

    Private Sub gvH_CommandCellClick(sender As Object, e As GridViewCellEventArgs) Handles gvH.CommandCellClick

        If RadMessageBox.Show("Are you sure you want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, RadMessageIcon.Question) = DialogResult.Yes Then

            Dim id As String = Convert.ToString(gvH.CurrentRow.Cells("fldId").Value)

            If KillSwitch.deleteShiftReqH(id) Then
                loadH()
            End If

        End If

    End Sub

    Private Sub loadH()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblASRH")

        gvH.DataSource = dt

    End Sub

    Private Sub btnAddD_Click(sender As Object, e As EventArgs) Handles btnAddD.Click

        If mcbModel.SelectedIndex = -1 Then
            RadMessageBox.Show("Please select model properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbModel.Select()
            Exit Sub
        End If

        Dim rnd = New Random()
        Dim nextValue = rnd.Next(999999)
        thisRecordID = nextValue.ToString

        If KillSwitch.addShiftReqD(thisRecordID, Convert.ToString(gvH.CurrentRow.Cells("fldId").Value), seCT.Value, seOA.Value) Then
            addModels(thisRecordID)

            loadH()
            gvModels.Rows.Clear()
        End If

    End Sub
End Class
