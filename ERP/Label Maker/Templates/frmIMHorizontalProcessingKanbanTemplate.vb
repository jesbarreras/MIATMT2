Imports System.Web.UI.WebControls.Expressions
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class frmIMHorizontalProcessingKanbanTemplate

    Private titleLabelColor As String = Nothing
    Private titleLabelFontColor As String = Nothing

    'VARIABLES FOR HEADER LABEL BACKGROUND COLOR
    Private partNameLabelColor As String = Nothing
    Private locationLabelColor As String = Nothing
    Private matTypeLabelColor As String = Nothing
    Private stdQtyLabelColor As String = Nothing
    Private cycleTimeLabelColor As String = Nothing
    Private partNoLabelColor As String = Nothing
    Private issueNoLabelColor As String = Nothing
    Private preparedByColor As String = Nothing

    'VARIABLES FOR VALUE BACKGROUND COLOR
    Private partNameValColor As String = Nothing
    Private locationValColor As String = Nothing
    Private matTypeValColor As String = Nothing
    Private stdQtyValColor As String = Nothing
    Private cycleTimeValColor As String = Nothing
    Private partNoValColor As String = Nothing
    Private issueNoValColor As String = Nothing
    Private locationValColor2 As String = Nothing

    'VARIABLES FOR HEADER LABEL BACKGROUND
    Private partNameLabelFontColor As String = Nothing
    Private locationLabelFontColor As String = Nothing
    Private matTypeLabelFontColor As String = Nothing
    Private stdQtyLabelFontColor As String = Nothing
    Private cycleTimeLabelFontColor As String = Nothing
    Private partNoLabelFontColor As String = Nothing
    Private issueNoLabelFontColor As String = Nothing
    Private preparedByFontColor As String = Nothing

    'VARIABLE FOR VALUE BACKGROUND COLOR
    Private partNameValFontColor As String = Nothing
    Private locationValFontColor As String = Nothing
    Private matTypeValFontColor As String = Nothing
    Private stdQtyValFontColor As String = Nothing
    Private cycleTimeValFontColor As String = Nothing
    Private partNoValFontColor As String = Nothing
    Private issueNoValFontColor As String = Nothing
    Private locationValFontColor2 As String = Nothing

    Private qrCodeColor As String = Nothing
    Private qrCodefontColor As String = Nothing

    Private applyTo As Integer = 0

    Private Sub pMatTypeValue_Click(sender As Object, e As EventArgs) Handles pMatTypeValue.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatTypeValue, matTypeValColor)
        Else
            Slipknot.colorPanelFont(pMatTypeValue, matTypeValFontColor)
        End If

    End Sub

    Private Sub pTitleLabel_Click(sender As Object, e As EventArgs) Handles pTitleLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pTitleLabel, titleLabelColor)
        Else
            Slipknot.colorPanelFont(pTitleLabel, titleLabelFontColor)
        End If

    End Sub

    Private Sub pPartNameVal_Click(sender As Object, e As EventArgs) Handles pPartNameVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPartNameVal, partNameValColor)
        Else
            Slipknot.colorPanelFont(pPartNameVal, partNameValFontColor)
        End If

    End Sub

    Private Sub pQRCode_Click(sender As Object, e As EventArgs) Handles pQRCode.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pQRCode, qrCodeColor)
        Else
            Slipknot.colorPanelFont(pQRCode, qrCodefontColor)
        End If

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If txtTemplateName.Text.TrimStart.TrimEnd = String.Empty Then
            txtTemplateName.Focus()
            RadMessageBox.Show("Invalid template name", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If txtId.Text = String.Empty Then

            If KillSwitch.addLabelTemplate(txtTemplateName.Text, FrmTemplates.txtLabelType.Text, titleLabelColor, partNameLabelColor, locationLabelColor, matTypeLabelColor, stdQtyLabelColor, cycleTimeLabelColor, partNoLabelColor, issueNoLabelColor, preparedByColor, Nothing, Nothing, partNameValColor, locationValColor, matTypeValColor, stdQtyValColor, cycleTimeValColor, partNoValColor, issueNoValColor, qrCodeColor, locationValColor2, Nothing, Nothing, titleLabelFontColor, partNameLabelFontColor, locationLabelFontColor, matTypeLabelFontColor, stdQtyLabelFontColor, cycleTimeLabelFontColor, partNoLabelFontColor, issueNoLabelFontColor, preparedByFontColor, Nothing, Nothing, partNameValFontColor, locationValFontColor, matTypeValFontColor, stdQtyValFontColor, cycleTimeValFontColor, partNoValFontColor, issueNoValFontColor, qrCodefontColor, locationValFontColor2, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

                Me.Close()

            End If

        Else

            If KillSwitch.updateLabelTemplate(txtId.Text, txtTemplateName.Text, FrmTemplates.txtLabelType.Text, titleLabelColor, partNameLabelColor, locationLabelColor, matTypeLabelColor, stdQtyLabelColor, cycleTimeLabelColor, partNoLabelColor, issueNoLabelColor, preparedByColor, Nothing, Nothing, partNameValColor, locationValColor, matTypeValColor, stdQtyValColor, cycleTimeValColor, partNoValColor, issueNoValColor, qrCodeColor, locationValColor2, Nothing, Nothing, titleLabelFontColor, partNameLabelFontColor, locationLabelFontColor, matTypeLabelFontColor, stdQtyLabelFontColor, cycleTimeLabelFontColor, partNoLabelFontColor, issueNoLabelFontColor, preparedByFontColor, Nothing, Nothing, partNameValFontColor, locationValFontColor, matTypeValFontColor, stdQtyValFontColor, cycleTimeValFontColor, partNoValFontColor, issueNoValFontColor, qrCodefontColor, locationValFontColor2, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

            End If

        End If

    End Sub

    Private Sub FrmResinInfoLabelTemplate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If txtId.Text <> String.Empty Then
            loadData()
        End If
    End Sub

    Private Sub loadData()
        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblLabelTemplates WHERE fldId = '" & txtId.Text & "'")

        If row IsNot Nothing Then

            txtTemplateName.Text = Convert.ToString(row.Item("fldName"))

            '//
            If IsDBNull(row.Item("fldColorLabel1")) = False Then
                titleLabelColor = Convert.ToString(row.Item("fldColorLabel1"))
                pTitleLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                partNameLabelColor = Convert.ToString(row.Item("fldColorLabel2"))
                pPartNameLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            If IsDBNull(row.Item("fldColorLabel3")) = False Then
                locationLabelColor = Convert.ToString(row.Item("fldColorLabel3"))
                pLocationLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel3"))
            End If

            If IsDBNull(row.Item("fldColorLabel4")) = False Then
                matTypeLabelColor = Convert.ToString(row.Item("fldColorLabel4"))
                pMatTypeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel4"))
            End If

            If IsDBNull(row.Item("fldColorLabel5")) = False Then
                stdQtyLabelColor = Convert.ToString(row.Item("fldColorLabel5"))
                pStdQtyLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel5"))
            End If

            If IsDBNull(row.Item("fldColorLabel6")) = False Then
                cycleTimeLabelColor = Convert.ToString(row.Item("fldColorLabel6"))
                pCycleTimeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel6"))
            End If

            If IsDBNull(row.Item("fldColorLabel7")) = False Then
                partNoLabelColor = Convert.ToString(row.Item("fldColorLabel7"))
                pPartNoLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel7"))
            End If

            If IsDBNull(row.Item("fldColorLabel8")) = False Then
                issueNoLabelColor = Convert.ToString(row.Item("fldColorLabel8"))
                pIssueNoLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel8"))
            End If

            If IsDBNull(row.Item("fldColorLabel9")) = False Then
                preparedByColor = Convert.ToString(row.Item("fldColorLabel9"))
                pPreparedBy.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                partNameValColor = Convert.ToString(row.Item("fldColorVal1"))
                pPartNameVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                locationValColor = Convert.ToString(row.Item("fldColorVal2"))
                pLocationVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                matTypeValColor = Convert.ToString(row.Item("fldColorVal3"))
                pMatTypeValue.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                stdQtyValColor = Convert.ToString(row.Item("fldColorVal4"))
                pStdQtyVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                cycleTimeValColor = Convert.ToString(row.Item("fldColorVal5"))
                pCycleTimeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                partNoValColor = Convert.ToString(row.Item("fldColorVal6"))
                pPartNoVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            If IsDBNull(row.Item("fldColorVal7")) = False Then
                issueNoValColor = Convert.ToString(row.Item("fldColorVal7"))
                pIssueNoVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal7"))
            End If

            If IsDBNull(row.Item("fldColorVal8")) = False Then
                qrCodeColor = Convert.ToString(row.Item("fldColorVal8"))
                pQRCode.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal8"))
            End If

            If IsDBNull(row.Item("fldColorVal9")) = False Then
                locationValColor2 = Convert.ToString(row.Item("fldColorVal9"))
                pLocationVal2.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal9"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                titleLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel1"))
                pTitleLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                partNameLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel2"))
                pPartNameLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel3")) = False Then
                locationLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel3"))
                pLocationLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel3"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel4")) = False Then
                matTypeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel4"))
                pMatTypeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel4"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel5")) = False Then
                stdQtyLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel5"))
                pStdQtyLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel5"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel6")) = False Then
                cycleTimeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel6"))
                pCycleTimeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel6"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel7")) = False Then
                partNoLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel7"))
                pPartNoLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel7"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel8")) = False Then
                issueNoLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel8"))
                pIssueNoLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel8"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel9")) = False Then
                preparedByFontColor = Convert.ToString(row.Item("fldFontColorLabel9"))
                pPreparedBy.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                partNameValFontColor = Convert.ToString(row.Item("fldFontColorVal1"))
                pPartNameVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                locationValFontColor = Convert.ToString(row.Item("fldFontColorVal2"))
                pLocationVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                matTypeValFontColor = Convert.ToString(row.Item("fldFontColorVal3"))
                pMatTypeValue.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                stdQtyValFontColor = Convert.ToString(row.Item("fldFontColorVal4"))
                pStdQtyVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                cycleTimeValFontColor = Convert.ToString(row.Item("fldFontColorVal5"))
                pCycleTimeVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                partNoValFontColor = Convert.ToString(row.Item("fldFontColorVal6"))
                pPartNoVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

            If IsDBNull(row.Item("fldFontColorVal7")) = False Then
                issueNoValFontColor = Convert.ToString(row.Item("fldFontColorVal7"))
                pIssueNoVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal7"))
            End If

            If IsDBNull(row.Item("fldFontColorVal8")) = False Then
                qrCodefontColor = Convert.ToString(row.Item("fldFontColorVal8"))
                pQRCode.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal8"))
            End If

            If IsDBNull(row.Item("fldFontColorVal9")) = False Then
                locationValFontColor2 = Convert.ToString(row.Item("fldFontColorVal9"))
                pLocationVal2.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal9"))
            End If

        End If

    End Sub

    Private Sub ppPartNoVal_Click(sender As Object, e As EventArgs) Handles pPartNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPartNoVal, partNoValColor)
        Else
            Slipknot.colorPanelFont(pPartNoVal, partNoValFontColor)
        End If

    End Sub

    Private Sub pCycleTimeVal_Click(sender As Object, e As EventArgs) Handles pCycleTimeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pCycleTimeVal, cycleTimeValColor)
        Else
            Slipknot.colorPanelFont(pCycleTimeVal, cycleTimeValFontColor)
        End If

    End Sub

    Private Sub ppLocationLabel_Click(sender As Object, e As EventArgs) Handles pLocationLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pLocationLabel, locationLabelColor)
        Else
            Slipknot.colorPanelFont(pLocationLabel, locationLabelFontColor)
        End If

    End Sub

    Private Sub pMatTypeLabel_Click(sender As Object, e As EventArgs) Handles pMatTypeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatTypeLabel, matTypeLabelColor)
        Else
            Slipknot.colorPanelFont(pMatTypeLabel, matTypeLabelFontColor)
        End If

    End Sub

    Private Sub pPartNameLabel_Click(sender As Object, e As EventArgs) Handles pPartNameLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPartNameLabel, partNameLabelColor)
        Else
            Slipknot.colorPanelFont(pPartNameLabel, partNameLabelFontColor)
        End If

    End Sub

    Private Sub pStdQtyLabel_Click(sender As Object, e As EventArgs) Handles pStdQtyLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pStdQtyLabel, stdQtyLabelColor)
        Else
            Slipknot.colorPanelFont(pStdQtyLabel, stdQtyLabelFontColor)
        End If

    End Sub

    Private Sub pStdQtyVal_Click(sender As Object, e As EventArgs) Handles pStdQtyVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pStdQtyVal, stdQtyValColor)
        Else
            Slipknot.colorPanelFont(pStdQtyVal, stdQtyValFontColor)
        End If

    End Sub

    Private Sub pCycleTimeLabel_Click(sender As Object, e As EventArgs) Handles pCycleTimeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pCycleTimeLabel, cycleTimeLabelColor)
        Else
            Slipknot.colorPanelFont(pCycleTimeLabel, cycleTimeLabelFontColor)
        End If

    End Sub

    Private Sub pLocationVal_Click(sender As Object, e As EventArgs) Handles pLocationVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pLocationVal, locationValColor)
        Else
            Slipknot.colorPanelFont(pLocationVal, locationValFontColor)
        End If

    End Sub

    Private Sub pPartNoLabel_Click(sender As Object, e As EventArgs) Handles pPartNoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPartNoLabel, partNoLabelColor)
        Else
            Slipknot.colorPanelFont(pPartNoLabel, partNoLabelFontColor)
        End If

    End Sub

    Private Sub pPreparedBy_Click(sender As Object, e As EventArgs) Handles pPreparedBy.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPreparedBy, preparedByColor)
        Else
            Slipknot.colorPanelFont(pPreparedBy, preparedByFontColor)
        End If

    End Sub

    Private Sub pIssueNoLabel_Click(sender As Object, e As EventArgs) Handles pIssueNoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pIssueNoLabel, issueNoLabelColor)
        Else
            Slipknot.colorPanelFont(pIssueNoLabel, issueNoLabelFontColor)
        End If

    End Sub

    Private Sub pIssueNoVal_Click(sender As Object, e As EventArgs) Handles pIssueNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pIssueNoVal, issueNoValColor)
        Else
            Slipknot.colorPanelFont(pIssueNoVal, issueNoValFontColor)
        End If

    End Sub

    Private Sub rbtnBack_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbtnBack.ToggleStateChanged
        If args.ToggleState = Enumerations.ToggleState.On Then
            applyTo = 0
        Else
            applyTo = 1
        End If
    End Sub

    Private Sub pLocationVal2_Click(sender As Object, e As EventArgs) Handles pLocationVal2.Click
        If applyTo = 0 Then
            Slipknot.colorPanel(pLocationVal2, locationValColor2)
        Else
            Slipknot.colorPanelFont(pLocationVal2, locationValFontColor2)
        End If
    End Sub
End Class
