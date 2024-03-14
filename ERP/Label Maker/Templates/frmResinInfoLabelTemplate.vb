Imports System.Web.UI.WebControls.Expressions
Imports Telerik.WinControls
Imports Telerik.WinControls.UI
Public Class FrmResinInfoLabelTemplate

    'VARIABLES FOR HEADER BACKGROUND COLOR
    Private gradeLabelColor As String = Nothing
    Private madeLabelColor As String = Nothing
    Private receivedDateLabelColor As String = Nothing

    'VARIABLES FOR VALUES BACKGROUND COLOR
    Private partNoValColor As String = Nothing
    Private matNameValColor As String = Nothing
    Private gradeValColor As String = Nothing
    Private madeValColor As String = Nothing
    Private receivedDateValColor As String = Nothing

    'VARIABLES FOR HEADER FONT COLOR
    Private gradeLabelFontColor As String = Nothing
    Private madeLabelFontColor As String = Nothing
    Private receivedDateLabelFontColor As String = Nothing

    'VARIABLES FOR VALUES BACKGROUND COLOR
    Private partNoValFontColor As String = Nothing
    Private matNameValFontColor As String = Nothing
    Private gradeValFontColor As String = Nothing
    Private madeValFontColor As String = Nothing
    Private receivedDateValFontColor As String = Nothing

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

    Private Sub pMatNameVal_Click(sender As Object, e As EventArgs) Handles pMatNameVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMatNameVal, matNameValColor)
        Else
            Slipknot.colorPanelFont(pMatNameVal, matNameValFontColor)
        End If

    End Sub

    Private Sub pGradeLabel_Click(sender As Object, e As EventArgs) Handles pGradeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pGradeLabel, gradeLabelColor)
        Else
            Slipknot.colorPanelFont(pGradeLabel, gradeLabelFontColor)
        End If

    End Sub

    Private Sub pMadeLabel_Click(sender As Object, e As EventArgs) Handles pMadeLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMadeLabel, madeLabelColor)
        Else
            Slipknot.colorPanelFont(pMadeLabel, madeLabelFontColor)
        End If

    End Sub

    Private Sub pReceivedDateLabel_Click(sender As Object, e As EventArgs) Handles pReceivedDateLabel.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pReceivedDateLabel, receivedDateLabelColor)
        Else
            Slipknot.colorPanelFont(pReceivedDateLabel, receivedDateLabelFontColor)
        End If

    End Sub

    Private Sub pGradeVal_Click(sender As Object, e As EventArgs) Handles pGradeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pGradeVal, gradeValColor)
        Else
            Slipknot.colorPanelFont(pGradeVal, gradeValFontColor)
        End If

    End Sub

    Private Sub pMadeVal_Click(sender As Object, e As EventArgs) Handles pMadeVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pMadeVal, madeValColor)
        Else
            Slipknot.colorPanelFont(pMadeVal, madeValFontColor)
        End If

    End Sub

    Private Sub pReceivedDateVal_Click(sender As Object, e As EventArgs) Handles pReceivedDateVal.Click

        If applyTo = 0 Then
            Slipknot.colorPanel(pReceivedDateVal, receivedDateValColor)
        Else
            Slipknot.colorPanelFont(pReceivedDateVal, receivedDateValFontColor)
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

            If KillSwitch.addLabelTemplate(txtTemplateName.Text, FrmTemplates.txtLabelType.Text, gradeLabelColor, madeLabelColor, receivedDateLabelColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValColor, matNameValColor, gradeValColor, madeValColor, receivedDateValColor, qrCodeColor, Nothing, Nothing, Nothing, Nothing, Nothing, gradeLabelFontColor, madeLabelFontColor, receivedDateLabelFontColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValFontColor, matNameValFontColor, gradeValFontColor, madeValFontColor, receivedDateValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing, Nothing, Nothing) Then

                If FrmTemplates.bwLoadData.IsBusy = False Then
                    FrmTemplates.bwLoadData.RunWorkerAsync()
                End If

                RadMessageBox.Show("Template successfully saved!", "Information", MessageBoxButtons.OK, RadMessageIcon.Info)

                Me.Close()

            End If

        Else

            If KillSwitch.updateLabelTemplate(txtId.Text, txtTemplateName.Text, FrmTemplates.txtLabelType.Text, gradeLabelColor, madeLabelColor, receivedDateLabelColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValColor, matNameValColor, gradeValColor, madeValColor, receivedDateValColor, qrCodeColor, Nothing, Nothing, Nothing, Nothing, Nothing, gradeLabelFontColor, madeLabelFontColor, receivedDateLabelFontColor, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, Nothing, partNoValFontColor, matNameValFontColor, gradeValFontColor, madeValFontColor, receivedDateValFontColor, qrCodeFontColor, Nothing, Nothing, Nothing, Nothing, Nothing) Then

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
                gradeLabelColor = Convert.ToString(row.Item("fldColorLabel1"))
                pGradeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                madeLabelColor = Convert.ToString(row.Item("fldColorLabel2"))
                pMadeLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            If IsDBNull(row.Item("fldColorLabel3")) = False Then
                receivedDateLabelColor = Convert.ToString(row.Item("fldColorLabel3"))
                pReceivedDateLabel.BackColor = ColorTranslator.FromHtml(row.Item("fldColorLabel3"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                partNoValColor = Convert.ToString(row.Item("fldColorVal1"))
                pPartNoVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                matNameValColor = Convert.ToString(row.Item("fldColorVal2"))
                pMatNameVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                gradeValColor = Convert.ToString(row.Item("fldColorVal3"))
                pGradeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                madeValColor = Convert.ToString(row.Item("fldColorVal4"))
                pMadeVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                receivedDateValColor = Convert.ToString(row.Item("fldColorVal5"))
                pReceivedDateVal.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                qrCodeColor = Convert.ToString(row.Item("fldColorVal6"))
                pQRCode.BackColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                gradeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel1"))
                pGradeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                madeLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel2"))
                pMadeLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel3")) = False Then
                receivedDateLabelFontColor = Convert.ToString(row.Item("fldFontColorLabel3"))
                pReceivedDateLabel.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorLabel3"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                partNoValFontColor = Convert.ToString(row.Item("fldFontColorVal1"))
                pPartNoVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                matNameValFontColor = Convert.ToString(row.Item("fldFontColorVal2"))
                pMatNameVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                gradeValFontColor = Convert.ToString(row.Item("fldFontColorVal3"))
                pGradeVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                madeValFontColor = Convert.ToString(row.Item("fldFontColorVal4"))
                pMadeVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                receivedDateValFontColor = Convert.ToString(row.Item("fldFontColorVal5"))
                pReceivedDateVal.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                qrCodeFontColor = Convert.ToString(row.Item("fldFontColorVal6"))
                pQRCode.ForeColor = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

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
