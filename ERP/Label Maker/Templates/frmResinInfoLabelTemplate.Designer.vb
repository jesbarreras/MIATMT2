<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmResinInfoLabelTemplate
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmResinInfoLabelTemplate))
        Me.pPartNoVal = New Telerik.WinControls.UI.RadPanel()
        Me.pMatNameVal = New Telerik.WinControls.UI.RadPanel()
        Me.pGradeLabel = New Telerik.WinControls.UI.RadPanel()
        Me.pGradeVal = New Telerik.WinControls.UI.RadPanel()
        Me.pMadeLabel = New Telerik.WinControls.UI.RadPanel()
        Me.pMadeVal = New Telerik.WinControls.UI.RadPanel()
        Me.pReceivedDateLabel = New Telerik.WinControls.UI.RadPanel()
        Me.pReceivedDateVal = New Telerik.WinControls.UI.RadPanel()
        Me.txtTemplateName = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.pQRCode = New Telerik.WinControls.UI.RadPanel()
        Me.btnSave = New Telerik.WinControls.UI.RadButton()
        Me.RadColorDialog1 = New Telerik.WinControls.RadColorDialog()
        Me.Windows8Theme1 = New Telerik.WinControls.Themes.Windows8Theme()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.rbtnBack = New Telerik.WinControls.UI.RadRadioButton()
        Me.rbtnFontColor = New Telerik.WinControls.UI.RadRadioButton()
        Me.rbtnFontSize = New Telerik.WinControls.UI.RadRadioButton()
        CType(Me.pPartNoVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pMatNameVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pGradeLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pGradeVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pMadeLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pMadeVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pReceivedDateLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pReceivedDateVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTemplateName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadLabel1.SuspendLayout()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pQRCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.rbtnBack, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbtnFontColor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbtnFontSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pPartNoVal
        '
        Me.pPartNoVal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pPartNoVal.Location = New System.Drawing.Point(12, 140)
        Me.pPartNoVal.Name = "pPartNoVal"
        Me.pPartNoVal.Size = New System.Drawing.Size(118, 42)
        Me.pPartNoVal.TabIndex = 0
        Me.pPartNoVal.Text = "Part No. (Value)"
        Me.pPartNoVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pPartNoVal.ThemeName = "ControlDefault"
        '
        'pMatNameVal
        '
        Me.pMatNameVal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.pMatNameVal.Location = New System.Drawing.Point(130, 140)
        Me.pMatNameVal.Name = "pMatNameVal"
        Me.pMatNameVal.Size = New System.Drawing.Size(233, 42)
        Me.pMatNameVal.TabIndex = 2
        Me.pMatNameVal.Text = "Material Name (Value)"
        Me.pMatNameVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pMatNameVal.ThemeName = "ControlDefault"
        '
        'pGradeLabel
        '
        Me.pGradeLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pGradeLabel.Location = New System.Drawing.Point(12, 182)
        Me.pGradeLabel.Name = "pGradeLabel"
        Me.pGradeLabel.Size = New System.Drawing.Size(118, 42)
        Me.pGradeLabel.TabIndex = 3
        Me.pGradeLabel.Text = "Grade (Label)"
        Me.pGradeLabel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pGradeLabel.ThemeName = "ControlDefault"
        '
        'pGradeVal
        '
        Me.pGradeVal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.pGradeVal.Location = New System.Drawing.Point(130, 182)
        Me.pGradeVal.Name = "pGradeVal"
        Me.pGradeVal.Size = New System.Drawing.Size(233, 42)
        Me.pGradeVal.TabIndex = 4
        Me.pGradeVal.Text = "Grade (Value)"
        Me.pGradeVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pGradeVal.ThemeName = "ControlDefault"
        '
        'pMadeLabel
        '
        Me.pMadeLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pMadeLabel.Location = New System.Drawing.Point(12, 224)
        Me.pMadeLabel.Name = "pMadeLabel"
        Me.pMadeLabel.Size = New System.Drawing.Size(118, 42)
        Me.pMadeLabel.TabIndex = 5
        Me.pMadeLabel.Text = "Made (Label)"
        Me.pMadeLabel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pMadeLabel.ThemeName = "ControlDefault"
        '
        'pMadeVal
        '
        Me.pMadeVal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.pMadeVal.Location = New System.Drawing.Point(130, 224)
        Me.pMadeVal.Name = "pMadeVal"
        Me.pMadeVal.Size = New System.Drawing.Size(319, 42)
        Me.pMadeVal.TabIndex = 6
        Me.pMadeVal.Text = "Made (Value)"
        Me.pMadeVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pMadeVal.ThemeName = "ControlDefault"
        '
        'pReceivedDateLabel
        '
        Me.pReceivedDateLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pReceivedDateLabel.Location = New System.Drawing.Point(12, 266)
        Me.pReceivedDateLabel.Name = "pReceivedDateLabel"
        Me.pReceivedDateLabel.Size = New System.Drawing.Size(118, 42)
        Me.pReceivedDateLabel.TabIndex = 7
        Me.pReceivedDateLabel.Text = "Received Date (Label)"
        Me.pReceivedDateLabel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pReceivedDateLabel.ThemeName = "ControlDefault"
        '
        'pReceivedDateVal
        '
        Me.pReceivedDateVal.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.pReceivedDateVal.Location = New System.Drawing.Point(130, 266)
        Me.pReceivedDateVal.Name = "pReceivedDateVal"
        Me.pReceivedDateVal.Size = New System.Drawing.Size(319, 42)
        Me.pReceivedDateVal.TabIndex = 8
        Me.pReceivedDateVal.Text = "Received Date (Value)"
        Me.pReceivedDateVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pReceivedDateVal.ThemeName = "ControlDefault"
        '
        'txtTemplateName
        '
        Me.txtTemplateName.Location = New System.Drawing.Point(104, 11)
        Me.txtTemplateName.Name = "txtTemplateName"
        Me.txtTemplateName.Size = New System.Drawing.Size(345, 24)
        Me.txtTemplateName.TabIndex = 9
        '
        'RadLabel1
        '
        Me.RadLabel1.Controls.Add(Me.txtId)
        Me.RadLabel1.Location = New System.Drawing.Point(10, 14)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(88, 18)
        Me.RadLabel1.TabIndex = 10
        Me.RadLabel1.Text = "Template Name:"
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(15, 16)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(20, 24)
        Me.txtId.TabIndex = 13
        Me.txtId.Visible = False
        '
        'pQRCode
        '
        Me.pQRCode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pQRCode.Location = New System.Drawing.Point(363, 140)
        Me.pQRCode.Name = "pQRCode"
        Me.pQRCode.Size = New System.Drawing.Size(86, 84)
        Me.pQRCode.TabIndex = 11
        Me.pQRCode.Text = "QR Code"
        Me.pQRCode.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pQRCode.ThemeName = "ControlDefault"
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(339, 329)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(110, 55)
        Me.btnSave.TabIndex = 12
        Me.btnSave.Text = "Save"
        '
        'RadColorDialog1
        '
        Me.RadColorDialog1.Icon = CType(resources.GetObject("RadColorDialog1.Icon"), System.Drawing.Icon)
        Me.RadColorDialog1.OldColor = System.Drawing.Color.Transparent
        Me.RadColorDialog1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.RadColorDialog1.SelectedColor = System.Drawing.Color.Red
        Me.RadColorDialog1.SelectedHslColor = Telerik.WinControls.HslColor.FromAhsl(0R, 1.0R, 1.0R)
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.rbtnFontSize)
        Me.RadGroupBox1.Controls.Add(Me.rbtnBack)
        Me.RadGroupBox1.Controls.Add(Me.rbtnFontColor)
        Me.RadGroupBox1.HeaderMargin = New System.Windows.Forms.Padding(1)
        Me.RadGroupBox1.HeaderText = "Apply to:"
        Me.RadGroupBox1.Location = New System.Drawing.Point(104, 41)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(345, 69)
        Me.RadGroupBox1.TabIndex = 33
        Me.RadGroupBox1.Text = "Apply to:"
        '
        'rbtnBack
        '
        Me.rbtnBack.CheckState = System.Windows.Forms.CheckState.Checked
        Me.rbtnBack.Location = New System.Drawing.Point(27, 31)
        Me.rbtnBack.Name = "rbtnBack"
        Me.rbtnBack.Size = New System.Drawing.Size(81, 18)
        Me.rbtnBack.TabIndex = 28
        Me.rbtnBack.Text = "Background"
        '
        'rbtnFontColor
        '
        Me.rbtnFontColor.Location = New System.Drawing.Point(138, 31)
        Me.rbtnFontColor.Name = "rbtnFontColor"
        Me.rbtnFontColor.Size = New System.Drawing.Size(71, 18)
        Me.rbtnFontColor.TabIndex = 29
        Me.rbtnFontColor.TabStop = False
        Me.rbtnFontColor.Text = "FontColor"
        '
        'rbtnFontSize
        '
        Me.rbtnFontSize.Location = New System.Drawing.Point(233, 31)
        Me.rbtnFontSize.Name = "rbtnFontSize"
        Me.rbtnFontSize.Size = New System.Drawing.Size(67, 18)
        Me.rbtnFontSize.TabIndex = 31
        Me.rbtnFontSize.TabStop = False
        Me.rbtnFontSize.Text = "Font Size"
        '
        'FrmResinInfoLabelTemplate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(501, 426)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.pQRCode)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.txtTemplateName)
        Me.Controls.Add(Me.pReceivedDateVal)
        Me.Controls.Add(Me.pReceivedDateLabel)
        Me.Controls.Add(Me.pMadeVal)
        Me.Controls.Add(Me.pMadeLabel)
        Me.Controls.Add(Me.pGradeVal)
        Me.Controls.Add(Me.pGradeLabel)
        Me.Controls.Add(Me.pMatNameVal)
        Me.Controls.Add(Me.pPartNoVal)
        Me.Name = "FrmResinInfoLabelTemplate"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Resin Info Label (Color Coding)"
        CType(Me.pPartNoVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pMatNameVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pGradeLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pGradeVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pMadeLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pMadeVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pReceivedDateLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pReceivedDateVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTemplateName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadLabel1.ResumeLayout(False)
        Me.RadLabel1.PerformLayout()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pQRCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.rbtnBack, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbtnFontColor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbtnFontSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pPartNoVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pMatNameVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pGradeLabel As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pGradeVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pMadeLabel As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pMadeVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pReceivedDateLabel As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pReceivedDateVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents txtTemplateName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents pQRCode As Telerik.WinControls.UI.RadPanel
    Friend WithEvents btnSave As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadColorDialog1 As Telerik.WinControls.RadColorDialog
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents Windows8Theme1 As Telerik.WinControls.Themes.Windows8Theme
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents rbtnBack As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents rbtnFontColor As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents rbtnFontSize As Telerik.WinControls.UI.RadRadioButton
End Class

