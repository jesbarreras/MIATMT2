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

    Private applyTo As Integer = 0
    Private Sub pMachineNoLabel_Click(sender As Object, e As EventArgs) Handles pMachineNoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMachineNoLabel, machineNoLabelColor)
        Else
            Slipknot.colorPanelFont(pMachineNoLabel, machineNoLabelFontColor)
        End If

    End Sub

    Private Sub pTitle_Click(sender As Object, e As EventArgs) Handles pTitle.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pTitle, titleColor)
        Else
            Slipknot.colorPanelFont(pTitle, titleFontColor)
        End If

    End Sub

    Private Sub pMachineNoVal_Click(sender As Object, e As EventArgs) Handles pMachineNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMachineNoVal, machineNoValColor)
        Else
            Slipknot.colorPanelFont(pMachineNoVal, machineNoValFontColor)
        End If

    End Sub

    Private Sub ppartNoLabel_Click(sender As Object, e As EventArgs) Handles ppartNoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(ppartNoLabel, partNoLabelColor)
        Else
            Slipknot.colorPanelFont(ppartNoLabel, partNoLabelFontColor)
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

            If KillSwitch.addLabelTemplate(txtTemplateName.Text, FrmTemplates.txtLabelType.Text, titleColor, machineNoLabelColor, partNoLabelColor, matTypeLabelColor, matGradeLabelColor, makerLabelColor, useForLabelColor, stdQtyLabelCOlor, matInfoLabelColor, Nothing, Nothing, machineNoValColor, partNoValColor, matTypeValColor, matGradeValColor, makerValColor, useForValColor, stdQtyValColor, qrCodeColor, Nothing, Nothing, Nothing, titleFontColor, machineNoLabelFontColor, partNoLabelFontColor, matTypeLabelFontColor, matGradeLabelFontColor, makerLabelFontColor, useForLabelFontColor, stdQtyLabelFontCOlor, matInfoLabelFontColor, Nothing, Nothing, machineNoValFontColor, partNoValFontColor, matTypeValFontColor, matGradeValFontColor, makerValFontColor, useForValFontColor, stdQtyValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

                Me.Close()
            End If

        Else

            If KillSwitch.updateLabelTemplate(txtId.Text, txtTemplateName.Text, FrmTemplates.txtLabelType.Text, titleColor, machineNoLabelColor, partNoLabelColor, matTypeLabelColor, matGradeLabelColor, makerLabelColor, useForLabelColor, stdQtyLabelCOlor, matInfoLabelColor, Nothing, Nothing, machineNoValColor, partNoValColor, matTypeValColor, matGradeValColor, makerValColor, useForValColor, stdQtyValColor, qrCodeColor, Nothing, Nothing, Nothing, titleFontColor, machineNoLabelFontColor, partNoLabelFontColor, matTypeLabelFontColor, matGradeLabelFontColor, makerLabelFontColor, useForLabelFontColor, stdQtyLabelFontCOlor, matInfoLabelFontColor, Nothing, Nothing, machineNoValFontColor, partNoValFontColor, matTypeValFontColor, matGradeValFontColor, makerValFontColor, useForValFontColor, stdQtyValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing) Then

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

        End If
    End Sub

    Private Sub pMaterialTypeLabel_Click(sender As Object, e As EventArgs) Handles pMaterialTypeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMaterialTypeLabel, matTypeLabelColor)
        Else
            Slipknot.colorPanelFont(pMaterialTypeLabel, matTypeLabelFontColor)
        End If

    End Sub

    Private Sub pMatGradeLabel_Click(sender As Object, e As EventArgs) Handles pMatGradeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatGradeLabel, matGradeLabelColor)
        Else
            Slipknot.colorPanelFont(pMatGradeLabel, matGradeLabelFontColor)
        End If

    End Sub

    Private Sub pMakerLabel_Click(sender As Object, e As EventArgs) Handles pMakerLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMakerLabel, makerLabelColor)
        Else
            Slipknot.colorPanelFont(pMakerLabel, makerLabelFontColor)
        End If

    End Sub

    Private Sub pUserForLabel_Click(sender As Object, e As EventArgs) Handles pUserForLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pUserForLabel, useForLabelColor)
        Else
            Slipknot.colorPanelFont(pUserForLabel, useForLabelFontColor)
        End If

    End Sub

    Private Sub pStdQtyLabel_Click(sender As Object, e As EventArgs) Handles pStdQtyLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pStdQtyLabel, stdQtyLabelCOlor)
        Else
            Slipknot.colorPanelFont(pStdQtyLabel, stdQtyLabelFontCOlor)
        End If

    End Sub

    Private Sub pMatInfoLabel_Click(sender As Object, e As EventArgs) Handles pMatInfoLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatInfoLabel, matInfoLabelColor)
        Else
            Slipknot.colorPanelFont(pMatInfoLabel, matInfoLabelFontColor)
        End If

    End Sub

    Private Sub ppartNoVal_Click(sender As Object, e As EventArgs) Handles ppartNoVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(ppartNoVal, partNoValColor)
        Else
            Slipknot.colorPanelFont(ppartNoVal, partNoValFontColor)
        End If

    End Sub

    Private Sub pMaterialTypeVal_Click(sender As Object, e As EventArgs) Handles pMaterialTypeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMaterialTypeVal, matTypeValColor)
        Else
            Slipknot.colorPanelFont(pMaterialTypeVal, matTypeValFontColor)
        End If

    End Sub

    Private Sub pMatGradeVal_Click(sender As Object, e As EventArgs) Handles pMatGradeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatGradeVal, matGradeValColor)
        Else
            Slipknot.colorPanelFont(pMatGradeVal, matGradeValFontColor)
        End If

    End Sub

    Private Sub pMakerVal_Click(sender As Object, e As EventArgs) Handles pMakerVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMakerVal, makerValColor)
        Else
            Slipknot.colorPanelFont(pMakerVal, makerValFontColor)
        End If

    End Sub

    Private Sub pUserForVal_Click(sender As Object, e As EventArgs) Handles pUserForVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pUserForVal, useForValColor)
        Else
            Slipknot.colorPanelFont(pUserForVal, useForValFontColor)
        End If

    End Sub

    Private Sub pStdQtyVal_Click(sender As Object, e As EventArgs) Handles pStdQtyVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pStdQtyVal, stdQtyValColor)
        Else
            Slipknot.colorPanelFont(pStdQtyVal, stdQtyValFontColor)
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
