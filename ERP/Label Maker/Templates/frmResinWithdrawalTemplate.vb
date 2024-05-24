Imports System.ComponentModel
Imports System.Web.UI.WebControls.Expressions
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class frmResinWithdrawalTemplate

    Private titleColor As String = Nothing
    Private titleFontColor As String = Nothing

    'VARIABLES FOR HEADER BACKGROUND COLOR
    Private machineNoLabelColor As String = Nothing
    Private partNoLabelColor As String = Nothing
    Private matTypeLabelColor As String = Nothing
    Private matGradeLabelColor As String = Nothing
    Private makerLabelColor As String = Nothing
    Private useForLabelColor As String = Nothing
    Private stdQtyLabelCOlor As String = Nothing
    Private matInfoLabelColor As String = Nothing

    'VARIALES FOR VALUES BACKGROUND COLOR
    Private machineNoValColor As String = Nothing
    Private partNoValColor As String = Nothing
    Private matTypeValColor As String = Nothing
    Private matGradeValColor As String = Nothing
    Private makerValColor As String = Nothing
    Private useForValColor As String = Nothing
    Private stdQtyValColor As String = Nothing

    'VARIABLES FOR HEADER FONT COLOR
    Private machineNoLabelFontColor As String = Nothing
    Private partNoLabelFontColor As String = Nothing
    Private matTypeLabelFontColor As String = Nothing
    Private matGradeLabelFontColor As String = Nothing
    Private makerLabelFontColor As String = Nothing
    Private useForLabelFontColor As String = Nothing
    Private stdQtyLabelFontCOlor As String = Nothing
    Private matInfoLabelFontColor As String = Nothing

    'VARIALES FOR VALUES BACKGROUND COLOR
    Private machineNoValFontColor As String = Nothing
    Private partNoValFontColor As String = Nothing
    Private matTypeValFontColor As String = Nothing
    Private matGradeValFontColor As String = Nothing
    Private makerValFontColor As String = Nothing
    Private useForValFontColor As String = Nothing
    Private stdQtyValFontColor As String = Nothing

    Private qrCodeColor As String = Nothing
    Private qrCodeFontColor As String = Nothing

    'VARIABLES FOR HEADER FONT STYLE
    Private titleFontStyle As String = Nothing
    Private machineNoLabelFontStyle As String = Nothing
    Private partNoLabelFontStyle As String = Nothing
    Private matTypeLabelFontStyle As String = Nothing
    Private matGradeLabelFontStyle As String = Nothing
    Private makerLabelFontStyle As String = Nothing
    Private useForLabelFontStyle As String = Nothing
    Private stdQtyLabelFontStyle As String = Nothing
    Private matInfoLabelFontStyle As String = Nothing

    'VARIALES FOR VALUES FONT STYLE
    Private machineNoValFontStyle As String = Nothing
    Private partNoValFontStyle As String = Nothing
    Private matTypeValFontStyle As String = Nothing
    Private matGradeValFontStyle As String = Nothing
    Private makerValFontStyle As String = Nothing
    Private useForValFontStyle As String = Nothing
    Private stdQtyValFontStyle As String = Nothing

    Private applyTo As Integer = 0
    Private Sub pMachineNoLabel_Click(sender As Object, e As EventArgs) Handles pMachineNoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMachineNoLabel, machineNoLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMachineNoLabel, machineNoLabelFontColor)
        Else
            Slipknot.sizePanelFont(pMachineNoLabel, machineNoLabelFontStyle)
        End If

    End Sub

    Private Sub pTitle_Click(sender As Object, e As EventArgs) Handles pTitle.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pTitle, titleColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pTitle, titleFontColor)
        Else
            Slipknot.sizePanelFont(pTitle, titleFontStyle)
        End If

    End Sub

    Private Sub pMachineNoVal_Click(sender As Object, e As EventArgs) Handles pMachineNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMachineNoVal, machineNoValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMachineNoVal, machineNoValFontColor)
        Else
            Slipknot.sizePanelFont(pMachineNoVal, machineNoLabelFontStyle)
        End If

    End Sub

    Private Sub ppartNoLabel_Click(sender As Object, e As EventArgs) Handles ppartNoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(ppartNoLabel, partNoLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(ppartNoLabel, partNoLabelFontColor)
        Else
            Slipknot.sizePanelFont(ppartNoLabel, partNoLabelFontStyle)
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
                                           titleColor, machineNoLabelColor, partNoLabelColor, matTypeLabelColor, matGradeLabelColor, makerLabelColor, useForLabelColor, stdQtyLabelCOlor, matInfoLabelColor, Nothing, Nothing,
                                           machineNoValColor, partNoValColor, matTypeValColor, matGradeValColor, makerValColor, useForValColor, stdQtyValColor, qrCodeColor, Nothing, Nothing, Nothing,
                                           titleFontColor, machineNoLabelFontColor, partNoLabelFontColor, matTypeLabelFontColor, matGradeLabelFontColor, makerLabelFontColor, useForLabelFontColor, stdQtyLabelFontCOlor, matInfoLabelFontColor, Nothing, Nothing,
                                           machineNoValFontColor, partNoValFontColor, matTypeValFontColor, matGradeValFontColor, makerValFontColor, useForValFontColor, stdQtyValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing,
                                           titleFontStyle, machineNoLabelFontStyle, partNoLabelFontStyle, matTypeLabelFontStyle, matGradeLabelFontStyle, makerLabelFontStyle, useForLabelFontStyle, stdQtyLabelFontStyle, matInfoLabelFontStyle, Nothing, Nothing,
                                           machineNoValFontStyle, partNoValFontStyle, matTypeValFontStyle, matGradeValFontStyle, makerValFontStyle, useForValFontStyle, stdQtyValFontStyle, Nothing, Nothing, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

                Me.Close()
            End If

        Else

            If KillSwitch.updateLabelTemplate(txtId.Text, txtTemplateName.Text, FrmTemplates.txtLabelType.Text,
                                              titleColor, machineNoLabelColor, partNoLabelColor, matTypeLabelColor, matGradeLabelColor, makerLabelColor, useForLabelColor, stdQtyLabelCOlor, matInfoLabelColor, Nothing, Nothing,
                                              machineNoValColor, partNoValColor, matTypeValColor, matGradeValColor, makerValColor, useForValColor, stdQtyValColor, qrCodeColor, Nothing, Nothing, Nothing,
                                              titleFontColor, machineNoLabelFontColor, partNoLabelFontColor, matTypeLabelFontColor, matGradeLabelFontColor, makerLabelFontColor, useForLabelFontColor, stdQtyLabelFontCOlor, matInfoLabelFontColor, Nothing, Nothing,
                                              machineNoValFontColor, partNoValFontColor, matTypeValFontColor, matGradeValFontColor, makerValFontColor, useForValFontColor, stdQtyValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing,
                                              titleFontStyle, machineNoLabelFontStyle, partNoLabelFontStyle, matTypeLabelFontStyle, matGradeLabelFontStyle, makerLabelFontStyle, useForLabelFontStyle, stdQtyLabelFontStyle, matInfoLabelFontStyle, Nothing, Nothing,
                                              machineNoValFontStyle, partNoValFontStyle, matTypeValFontStyle, matGradeValFontStyle, makerValFontStyle, useForValFontStyle, stdQtyValFontStyle, Nothing, Nothing, Nothing, Nothing) Then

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
                titleColor = Convert.ToString(row.Item("fldColorLabel1"))
                pTitle.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                machineNoLabelColor = Convert.ToString(row.Item("fldColorLabel2"))
                pMachineNoLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            If IsDBNull(row.Item("fldColorLabel3")) = False Then
                partNoLabelColor = Convert.ToString(row.Item("fldColorLabel3"))
                ppartNoLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel3"))
            End If

            If IsDBNull(row.Item("fldColorLabel4")) = False Then
                matTypeLabelColor = Convert.ToString(row.Item("fldColorLabel4"))
                pMaterialTypeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel4"))
            End If

            If IsDBNull(row.Item("fldColorLabel5")) = False Then
                matGradeLabelColor = Convert.ToString(row.Item("fldColorLabel5"))
                pMatGradeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel5"))
            End If

            If IsDBNull(row.Item("fldColorLabel6")) = False Then
                makerLabelColor = Convert.ToString(row.Item("fldColorLabel6"))
                pMakerLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel6"))
            End If

            If IsDBNull(row.Item("fldColorLabel7")) = False Then
                useForLabelColor = Convert.ToString(row.Item("fldColorLabel7"))
                pUserForLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel7"))
            End If

            If IsDBNull(row.Item("fldColorLabel8")) = False Then
                stdQtyLabelCOlor = Convert.ToString(row.Item("fldColorLabel8"))
                pStdQtyLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel8"))
            End If

            If IsDBNull(row.Item("fldColorLabel9")) = False Then
                matInfoLabelColor = Convert.ToString(row.Item("fldColorLabel9"))
                pMatInfoLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                machineNoValColor = Convert.ToString(row.Item("fldColorVal1"))
                pMachineNoVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                partNoValColor = Convert.ToString(row.Item("fldColorVal2"))
                ppartNoVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                matTypeValColor = Convert.ToString(row.Item("fldColorVal3"))
                pMaterialTypeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                matGradeValColor = Convert.ToString(row.Item("fldColorVal4"))
                pMatGradeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                makerValColor = Convert.ToString(row.Item("fldColorVal5"))
                pMakerVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                useForValColor = Convert.ToString(row.Item("fldColorVal6"))
                pUserForVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            If IsDBNull(row.Item("fldColorVal7")) = False Then
                stdQtyValColor = Convert.ToString(row.Item("fldColorVal7"))
                pStdQtyVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal7"))
            End If

            If IsDBNull(row.Item("fldColorVal8")) = False Then
                qrCodeColor = Convert.ToString(row.Item("fldColorVal8"))
                pQRCode.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal8"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                titleFontColor = Convert.ToString(row.Item("fldFontColorLabel1"))
                pTitle.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                machineNoLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel2"))
                pMachineNoLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel3")) = False Then
                partNoLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel3"))
                ppartNoLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel3"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel4")) = False Then
                matTypeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel4"))
                pMaterialTypeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel4"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel5")) = False Then
                matGradeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel5"))
                pMatGradeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel5"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel6")) = False Then
                makerLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel6"))
                pMakerLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel6"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel7")) = False Then
                useForLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel7"))
                pUserForLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel7"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel8")) = False Then
                stdQtyLabelFontCOlor = Convert.ToString(row.Item("fldFontColorLabel8"))
                pStdQtyLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel8"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel9")) = False Then
                matInfoLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel9"))
                pMatInfoLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel9"))
            End If

            '//

            Dim tc As TypeConverter = TypeDescriptor.GetConverter(GetType(Font))

            If IsDBNull(row.Item("fldFontSizeLabel1")) = False Then
                titleFontStyle = Convert.ToString(row.Item("fldFontSizeLabel1"))
                pTitle.Font = CType(tc.ConvertFromString(titleFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel2")) = False Then
                machineNoLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel2"))
                pMachineNoLabel.Font = CType(tc.ConvertFromString(machineNoLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel3")) = False Then
                partNoLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel3"))
                ppartNoLabel.Font = CType(tc.ConvertFromString(partNoLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel4")) = False Then
                matTypeLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel4"))
                pMaterialTypeLabel.Font = CType(tc.ConvertFromString(matTypeLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel5")) = False Then
                matGradeLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel5"))
                pMatGradeLabel.Font = CType(tc.ConvertFromString(matGradeLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel6")) = False Then
                makerLabelFontStyle = Convert.ToString(row.Item("fldColorLabel6"))
                pMakerLabel.Font = CType(tc.ConvertFromString(makerLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel7")) = False Then
                useForLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel7"))
                pUserForLabel.Font = CType(tc.ConvertFromString(useForLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel8")) = False Then
                stdQtyLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel8"))
                pStdQtyLabel.Font = CType(tc.ConvertFromString(stdQtyLabelFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeLabel9")) = False Then
                matInfoLabelFontStyle = Convert.ToString(row.Item("fldFontSizeLabel9"))
                pMatInfoLabel.Font = CType(tc.ConvertFromString(matInfoLabelFontStyle), Font)
            End If

            '//

            If IsDBNull(row.Item("fldFontSizeVal1")) = False Then
                machineNoValFontStyle = Convert.ToString(row.Item("fldFontSizeVal1"))
                pMachineNoVal.Font = CType(tc.ConvertFromString(machineNoValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal2")) = False Then
                partNoValFontStyle = Convert.ToString(row.Item("fldFontSizeVal2"))
                ppartNoVal.Font = CType(tc.ConvertFromString(partNoValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal3")) = False Then
                matTypeValFontStyle = Convert.ToString(row.Item("fldFontSizeVal3"))
                pMaterialTypeVal.Font = CType(tc.ConvertFromString(matTypeValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal4")) = False Then
                matGradeValFontStyle = Convert.ToString(row.Item("fldFontSizeVal4"))
                pMatGradeVal.Font = CType(tc.ConvertFromString(matGradeValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal5")) = False Then
                makerValFontStyle = Convert.ToString(row.Item("fldFontSizeVal5"))
                pMakerVal.Font = CType(tc.ConvertFromString(makerValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal6")) = False Then
                useForValFontStyle = Convert.ToString(row.Item("fldFontSizeVal6"))
                pUserForVal.Font = CType(tc.ConvertFromString(useForValFontStyle), Font)
            End If

            If IsDBNull(row.Item("fldFontSizeVal7")) = False Then
                stdQtyValFontStyle = Convert.ToString(row.Item("fldFontSizeVal7"))
                pStdQtyVal.Font = CType(tc.ConvertFromString(stdQtyValFontStyle), Font)
            End If

        End If
    End Sub

    Private Sub pMaterialTypeLabel_Click(sender As Object, e As EventArgs) Handles pMaterialTypeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMaterialTypeLabel, matTypeLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMaterialTypeLabel, matTypeLabelFontColor)
        Else
            Slipknot.sizePanelFont(pMaterialTypeLabel, matTypeLabelFontStyle)
        End If

    End Sub

    Private Sub pMatGradeLabel_Click(sender As Object, e As EventArgs) Handles pMatGradeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatGradeLabel, matGradeLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMatGradeLabel, matGradeLabelFontColor)
        Else
            Slipknot.sizePanelFont(pMatGradeLabel, matGradeLabelFontStyle)
        End If

    End Sub

    Private Sub pMakerLabel_Click(sender As Object, e As EventArgs) Handles pMakerLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMakerLabel, makerLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMakerLabel, makerLabelFontColor)
        Else
            Slipknot.sizePanelFont(pMakerLabel, makerLabelFontStyle)
        End If

    End Sub

    Private Sub pUserForLabel_Click(sender As Object, e As EventArgs) Handles pUserForLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pUserForLabel, useForLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pUserForLabel, useForLabelFontColor)
        Else
            Slipknot.sizePanelFont(pUserForLabel, useForLabelFontStyle)
        End If

    End Sub

    Private Sub pStdQtyLabel_Click(sender As Object, e As EventArgs) Handles pStdQtyLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pStdQtyLabel, stdQtyLabelCOlor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pStdQtyLabel, stdQtyLabelFontCOlor)
        Else
            Slipknot.colorPanelFont(pStdQtyLabel, stdQtyLabelFontStyle)
        End If

    End Sub

    Private Sub pMatInfoLabel_Click(sender As Object, e As EventArgs) Handles pMatInfoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatInfoLabel, matInfoLabelColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMatInfoLabel, matInfoLabelFontColor)
        Else
            Slipknot.sizePanelFont(pMatInfoLabel, matInfoLabelFontStyle)
        End If

    End Sub

    Private Sub ppartNoVal_Click(sender As Object, e As EventArgs) Handles ppartNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(ppartNoVal, partNoValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(ppartNoVal, partNoValFontColor)
        Else
            Slipknot.sizePanelFont(ppartNoVal, partNoValFontStyle)
        End If

    End Sub

    Private Sub pMaterialTypeVal_Click(sender As Object, e As EventArgs) Handles pMaterialTypeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMaterialTypeVal, matTypeValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMaterialTypeVal, matTypeValFontColor)
        Else
            Slipknot.sizePanelFont(pMaterialTypeVal, matTypeValFontStyle)
        End If

    End Sub

    Private Sub pMatGradeVal_Click(sender As Object, e As EventArgs) Handles pMatGradeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatGradeVal, matGradeValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMatGradeVal, matGradeValFontColor)
        Else
            Slipknot.sizePanelFont(pMatGradeVal, matGradeValFontStyle)
        End If

    End Sub

    Private Sub pMakerVal_Click(sender As Object, e As EventArgs) Handles pMakerVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMakerVal, makerValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pMakerVal, makerValFontColor)
        Else
            Slipknot.sizePanelFont(pMakerVal, makerValFontStyle)
        End If

    End Sub

    Private Sub pUserForVal_Click(sender As Object, e As EventArgs) Handles pUserForVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pUserForVal, useForValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pUserForVal, useForValFontColor)
        Else
            Slipknot.sizePanelFont(pUserForVal, useForValFontStyle)
        End If

    End Sub

    Private Sub pStdQtyVal_Click(sender As Object, e As EventArgs) Handles pStdQtyVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pStdQtyVal, stdQtyValColor)
        ElseIf applyTo = 1 Then
            Slipknot.colorPanelFont(pStdQtyVal, stdQtyValFontColor)
        Else
            Slipknot.sizePanelFont(pStdQtyVal, stdQtyValFontStyle)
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
