Imports System.ComponentModel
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

    'VARIABLES FOR HEADER LABEL FONT STYLE
    Private dryingTempLabelFontStyle As String = Nothing
    Private dryingTimeLabelFontStyle As String = Nothing
    Private partNoValFontStyle As String = Nothing
    Private dryingTempValFontStyle As String = Nothing
    Private dryingTimeValFontStyle As String = Nothing
    Private matTypeValFontStyle As String = Nothing
    Private gradeValFontStyle As String = Nothing

    Private applyTo As Integer = 0
    Private Sub pPartNoVal_Click(sender As Object, e As EventArgs) Handles pPartNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pPartNoVal, partNoValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pPartNoVal, partNoValFontColor)
        Else
            Slipknot.sizePanelFont(pPartNoVal, partNoValFontStyle)
        End If

    End Sub

    Private Sub pDryingTempLabel_Click(sender As Object, e As EventArgs) Handles pDryingTempLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTempLabel, dryingTempLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pDryingTempLabel, dryingTempLabelFontColor)
        Else
            Slipknot.sizePanelFont(pDryingTempLabel, dryingTempLabelFontStyle)
        End If

    End Sub

    Private Sub pMatTypeVal_Click(sender As Object, e As EventArgs) Handles pMatTypeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatTypeVal, matTypeValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMatTypeVal, matTypeValFontColor)
        Else
            Slipknot.sizePanelFont(pMatTypeVal, matTypeValFontStyle)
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

            If KillSwitch.addLabelTemplate(txtTemplateName.Text, FrmTemplates.txtLabelType.Text,
                                           dryingTempLabelColor, dryingTimeLabelColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing,
                                           partNoValColor, dryingTempValColor, dryingTimeValColor, matTypeValColor, gradeValColor, qrCodeColor, Nothing, Nothing, Nothing, Nothing, Nothing,
                                           dryingTempLabelFontColor, dryingTimeLabelFontColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing,
                                           partNoValFontColor, dryingTempValFontColor, dryingTimeValFontColor, matTypeValFontColor, gradeValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing, Nothing, Nothing,
                                           dryingTempLabelFontStyle, dryingTimeLabelFontStyle, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing,
                                           partNoValFontStyle, dryingTempValFontStyle, dryingTimeValFontStyle, matTypeValFontStyle, gradeValFontStyle, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

                Me.Close()

            End If

        Else

            If KillSwitch.updateLabelTemplate(txtId.Text, txtTemplateName.Text, FrmTemplates.txtLabelType.Text,
                                              dryingTempLabelColor, dryingTimeLabelColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing,
                                              partNoValColor, dryingTempValColor, dryingTimeValColor, matTypeValColor, gradeValColor, qrCodeColor, Nothing, Nothing, Nothing, Nothing, Nothing,
                                              dryingTempLabelFontColor, dryingTimeLabelFontColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing,
                                              partNoValFontColor, dryingTempValFontColor, dryingTimeValFontColor, matTypeValFontColor, gradeValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing, Nothing, Nothing,
                                              dryingTempLabelFontStyle, dryingTimeLabelFontStyle, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing,
                                              partNoValFontStyle, dryingTempValFontStyle, dryingTimeValFontStyle, matTypeValFontStyle, gradeValFontStyle, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing) Then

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

            '// 

            Dim tc As TypeConverter = TypeDescriptor.GetConverter(GetType(Font))

            If IsDBNull(row.Item("fldFontSizeLabel1")) = False Then
                dryingTempLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel1"))
                pDryingTempLabel.Font = CType(tc.ConvertFromString(dryingTempLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel2")) = False Then
                dryingTimeLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel2"))
                pDryingTimeLabel.Font = CType(tc.ConvertFromString(dryingTimeLabelFontStyle), Font)
            End If

            '//

            If IsDBNull(row.Item("fldFontSizeVal1")) = False Then
                partNoValFontStyle = Convert.ToString(row.Item("fldFontSizeVal1"))
                pPartNoVal.Font = CType(tc.ConvertFromString(partNoValFontStyle), Font)

            End If

            If IsDBNull(row.Item("fldFontSizeVal2")) = False Then
                dryingTempValFontStyle = Convert.ToString(row.Item("fldFontSizeVal2"))
                pDryingTempVal.Font = CType(tc.ConvertFromString(dryingTempValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal3")) = False Then
                dryingTimeValFontStyle = Convert.ToString(row.Item("fldFontSizeVal3"))
                pDryingTimeVal.Font = CType(tc.ConvertFromString(dryingTimeValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal4")) = False Then
                matTypeValFontStyle = Convert.ToString(row.Item("fldFontSizeVal4"))
                pMatTypeVal.Font = CType(tc.ConvertFromString(matTypeValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal5")) = False Then
                gradeValFontStyle = Convert.ToString(row.Item("fldFontSizeVal5"))
                pGradeVal.Font = CType(tc.ConvertFromString(gradeValFontStyle), Font)
            End If

        End If

    End Sub

    Private Sub pDryingTimeLabel_Click(sender As Object, e As EventArgs) Handles pDryingTimeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTimeLabel, dryingTimeLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pDryingTimeLabel, dryingTimeLabelFontColor)
        Else
            Slipknot.sizePanelFont(pDryingTimeLabel, dryingTimeLabelFontStyle)
        End If

    End Sub

    Private Sub pDryingTempVal_Click(sender As Object, e As EventArgs) Handles pDryingTempVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTempVal, dryingTempValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pDryingTempVal, dryingTempValFontColor)
        Else
            Slipknot.sizePanelFont(pDryingTempVal, dryingTempValFontStyle)
        End If

    End Sub

    Private Sub pDryingTimeVal_Click(sender As Object, e As EventArgs) Handles pDryingTimeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pDryingTimeVal, dryingTimeValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pDryingTimeVal, dryingTimeValFontColor)
        Else
            Slipknot.sizePanelFont(pDryingTimeVal, dryingTimeValFontStyle)
        End If

    End Sub

    Private Sub pGradeVal_Click(sender As Object, e As EventArgs) Handles pGradeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pGradeVal, gradeValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pGradeVal, gradeValFontColor)
        Else
            Slipknot.sizePanelFont(pGradeVal, gradeValFontStyle)
        End If

    End Sub

    Private Sub rbtnBack_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbtnBack.ToggleStateChanged
        If args.ToggleState = Enumerations.ToggleState.On Then
            applyTo = 0
        End If
    End Sub

    Private Sub rbtnFontColor_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbtnFontColor.ToggleStateChanged
        If args.ToggleState = Enumerations.ToggleState.On Then
            applyTo = 1
        End If
    End Sub

    Private Sub rbtnFontSize_ToggleStateChanged(sender As Object, args As StateChangedEventArgs) Handles rbtnFontSize.ToggleStateChanged
        If args.ToggleState = Enumerations.ToggleState.On Then
            applyTo = 2
        End If
    End Sub
End Class
