Imports System.Web.UI.WebControls.Expressions
Imports Telerik.WinControls
Imports Telerik.WinControls.UI

Public Class frmIMMachineLabelTemplate

    'VARIABLES FOR HEADER LABEL BACKGROUND COLOR
    Private dryingTempLabelColor As String = Nothing
    Private dryingTimeLabelColor As String = Nothing

    'VARIABLES FOR VALUES BACKGROUND COLOR
    Private partNoValColor As String = Nothing
    Private dryingTempValColor As String = Nothing
    Private dryingTimeValColor As String = Nothing
    Private matTypeValColor As String = Nothing
    Private gradeValColor As String = Nothing

    'VARIABLES FOR HEADER LABEL FONT COLOR
    Private dryingTempLabelFontColor As String = Nothing
    Private dryingTimeLabelFontColor As String = Nothing

    'VARIABLES FOR VALUES FONT COLOR
    Private partNoValFontColor As String = Nothing
    Private dryingTempValFontColor As String = Nothing
    Private dryingTimeValFontColor As String = Nothing
    Private matTypeValFontColor As String = Nothing
    Private gradeValFontColor As String = Nothing

    Private qrCodeColor As String = Nothing
    Private qrCodeFontColor As String = Nothing

    Private applyTo As Integer = 0
    Private Sub pPartNoVal_Click(sender As Object, e As EventArgs) Handles pPartNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPartNoVal, partNoValColor)
        Else
            Slipknot.colorPanelFont(pPartNoVal, partNoValFontColor)
        End If

    End Sub

    Private Sub pDryingTempLabel_Click(sender As Object, e As EventArgs) Handles pDryingTempLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTempLabel, dryingTempLabelColor)
        Else
            Slipknot.colorPanelFont(pDryingTempLabel, dryingTempLabelFontColor)
        End If

    End Sub

    Private Sub pMatTypeVal_Click(sender As Object, e As EventArgs) Handles pMatTypeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatTypeVal, matTypeValColor)
        Else
            Slipknot.colorPanelFont(pMatTypeVal, matTypeValFontColor)
        End If

    End Sub

    Private Sub pQRCode_Click(sender As Object, e As EventArgs) Handles pQRCode.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pQRCode, qrCodeColor)
        Else
            Slipknot.colorPanelFont(pQRCode, qrCodeFontColor)
        End If

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        If txtTemplateName.Text.TrimStart.TrimEnd = String.Empty Then
            txtTemplateName.Focus()
            RadMessageBox.Show("Invalid template name", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            Exit Sub
        End If

        If txtId.Text = String.Empty Then

            If KillSwitch.addLabelTemplate(txtTemplateName.Text, FrmTemplates.txtLabelType.Text, dryingTempLabelColor, dryingTimeLabelColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValColor, dryingTempValColor, dryingTimeValColor, matTypeValColor, gradeValColor, qrCodeColor, Nothing, Nothing, Nothing, Nothing, Nothing, dryingTempLabelFontColor, dryingTimeLabelFontColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValFontColor, dryingTempValFontColor, dryingTimeValFontColor, matTypeValFontColor, gradeValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

                Me.Close()

            End If

        Else

            If KillSwitch.updateLabelTemplate(txtId.Text, txtTemplateName.Text, FrmTemplates.txtLabelType.Text, dryingTempLabelColor, dryingTimeLabelColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValColor, dryingTempValColor, dryingTimeValColor, matTypeValColor, gradeValColor, qrCodeColor, Nothing, Nothing, Nothing, Nothing, Nothing, dryingTempLabelFontColor, dryingTimeLabelFontColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValFontColor, dryingTempValFontColor, dryingTimeValFontColor, matTypeValFontColor, gradeValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing, Nothing, Nothing) Then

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

            If IsDBNull(row.Item("fldColorLabel1")) = False Then
                dryingTempLabelColor = Convert.ToString(row.Item("fldColorLabel1"))
                pDryingTempLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                dryingTimeLabelColor = Convert.ToString(row.Item("fldColorLabel2"))
                pDryingTimeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            '// 

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                partNoValColor = Convert.ToString(row.Item("fldColorVal1"))
                pPartNoVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                dryingTempValColor = Convert.ToString(row.Item("fldColorVal2"))
                pDryingTempVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                dryingTimeValColor = Convert.ToString(row.Item("fldColorVal3"))
                pDryingTimeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                matTypeValColor = Convert.ToString(row.Item("fldColorVal4"))
                pMatTypeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                gradeValColor = Convert.ToString(row.Item("fldColorVal5"))
                pGradeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                qrCodeColor = Convert.ToString(row.Item("fldColorVal6"))
                pQRCode.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                dryingTempLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel1"))
                pDryingTempLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                dryingTimeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel2"))
                pDryingTimeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                partNoValFontColor = Convert.ToString(row.Item("fldFontColorVal1"))
                pPartNoVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                dryingTempValFontColor = Convert.ToString(row.Item("fldFontColorVal2"))
                pDryingTempVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                dryingTimeValFontColor = Convert.ToString(row.Item("fldFontColorVal3"))
                pDryingTimeVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                matTypeValFontColor = Convert.ToString(row.Item("fldFontColorVal4"))
                pMatTypeVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                gradeValFontColor = Convert.ToString(row.Item("fldFontColorVal5"))
                pGradeVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                qrCodeFontColor = Convert.ToString(row.Item("fldFontColorVal6"))
                pQRCode.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

        End If

    End Sub

    Private Sub pDryingTimeLabel_Click(sender As Object, e As EventArgs) Handles pDryingTimeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTimeLabel, dryingTimeLabelColor)
        Else
            Slipknot.colorPanelFont(pDryingTimeLabel, dryingTimeLabelFontColor)
        End If

    End Sub

    Private Sub pDryingTempVal_Click(sender As Object, e As EventArgs) Handles pDryingTempVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTempVal, dryingTempValColor)
        Else
            Slipknot.colorPanelFont(pDryingTempVal, dryingTempValFontColor)
        End If

    End Sub

    Private Sub pDryingTimeVal_Click(sender As Object, e As EventArgs) Handles pDryingTimeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTimeVal, dryingTimeValColor)
        Else
            Slipknot.colorPanelFont(pDryingTimeVal, dryingTimeValFontColor)
        End If

    End Sub

    Private Sub pGradeVal_Click(sender As Object, e As EventArgs) Handles pGradeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pGradeVal, gradeValColor)
        Else
            Slipknot.colorPanelFont(pGradeVal, gradeValFontColor)
        End If

    End Sub

    Private Sub rbtnBack_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbtnBack.ToggleStateChanged
        If args.ToggleState = Enumerations.ToggleState.On Then
            applyTo = 0
        Else
            applyTo = 1
        End If
    End Sub
End Class
