<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmIMMachineLabelTemplate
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmIMMachineLabelTemplate))
        Me.pPartNoVal = New Telerik.WinControls.UI.RadPanel()
        Me.pDryingTempLabel = New Telerik.WinControls.UI.RadPanel()
        Me.pMatTypeVal = New Telerik.WinControls.UI.RadPanel()
        Me.txtTemplateName = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.pQRCode = New Telerik.WinControls.UI.RadPanel()
        Me.btnSave = New Telerik.WinControls.UI.RadButton()
        Me.RadColorDialog1 = New Telerik.WinControls.RadColorDialog()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.pDryingTimeLabel = New Telerik.WinControls.UI.RadPanel()
        Me.pDryingTimeVal = New Telerik.WinControls.UI.RadPanel()
        Me.pDryingTempVal = New Telerik.WinControls.UI.RadPanel()
        Me.pGradeVal = New Telerik.WinControls.UI.RadPanel()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.rbtnFontSize = New Telerik.WinControls.UI.RadRadioButton()
        Me.rbtnBack = New Telerik.WinControls.UI.RadRadioButton()
        Me.rbtnFontColor = New Telerik.WinControls.UI.RadRadioButton()
        CType(Me.pPartNoVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pDryingTempLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pMatTypeVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtTemplateName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pQRCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSave, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pDryingTimeLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pDryingTimeVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pDryingTempVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pGradeVal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.rbtnFontSize, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbtnBack, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbtnFontColor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pPartNoVal
        '
        Me.pPartNoVal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pPartNoVal.Location = New System.Drawing.Point(12, 142)
        Me.pPartNoVal.Name = "pPartNoVal"
        Me.pPartNoVal.Size = New System.Drawing.Size(139, 72)
        Me.pPartNoVal.TabIndex = 0
        Me.pPartNoVal.Text = "Part No. (Value)"
        Me.pPartNoVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pPartNoVal.ThemeName = "ControlDefault"
        '
        'pDryingTempLabel
        '
        Me.pDryingTempLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pDryingTempLabel.Location = New System.Drawing.Point(151, 142)
        Me.pDryingTempLabel.Name = "pDryingTempLabel"
        Me.pDryingTempLabel.Size = New System.Drawing.Size(233, 36)
        Me.pDryingTempLabel.TabIndex = 2
        Me.pDryingTempLabel.Text = "Drying Temp (Label)"
        Me.pDryingTempLabel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pDryingTempLabel.ThemeName = "ControlDefault"
        '
        'pMatTypeVal
        '
        Me.pMatTypeVal.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.pMatTypeVal.Location = New System.Drawing.Point(12, 214)
        Me.pMatTypeVal.Name = "pMatTypeVal"
        Me.pMatTypeVal.Size = New System.Drawing.Size(554, 94)
        Me.pMatTypeVal.TabIndex = 4
        Me.pMatTypeVal.Text = "Material Type (Value)"
        Me.pMatTypeVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pMatTypeVal.ThemeName = "ControlDefault"
        '
        'txtTemplateName
        '
        Me.txtTemplateName.Location = New System.Drawing.Point(104, 11)
        Me.txtTemplateName.Name = "txtTemplateName"
        Me.txtTemplateName.Size = New System.Drawing.Size(442, 24)
        Me.txtTemplateName.TabIndex = 9
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(10, 14)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(88, 18)
        Me.RadLabel1.TabIndex = 10
        Me.RadLabel1.Text = "Template Name:"
        '
        'pQRCode
        '
        Me.pQRCode.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pQRCode.Location = New System.Drawing.Point(480, 142)
        Me.pQRCode.Name = "pQRCode"
        Me.pQRCode.Size = New System.Drawing.Size(86, 72)
        Me.pQRCode.TabIndex = 11
        Me.pQRCode.Text = "QR Code"
        Me.pQRCode.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pQRCode.ThemeName = "ControlDefault"
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(456, 422)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(110, 52)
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
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(10, 5)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(20, 24)
        Me.txtId.TabIndex = 13
        Me.txtId.Visible = False
        '
        'pDryingTimeLabel
        '
        Me.pDryingTimeLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pDryingTimeLabel.Location = New System.Drawing.Point(151, 178)
        Me.pDryingTimeLabel.Name = "pDryingTimeLabel"
        Me.pDryingTimeLabel.Size = New System.Drawing.Size(233, 36)
        Me.pDryingTimeLabel.TabIndex = 14
        Me.pDryingTimeLabel.Text = "Drying Time (Label)"
        Me.pDryingTimeLabel.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pDryingTimeLabel.ThemeName = "ControlDefault"
        '
        'pDryingTimeVal
        '
        Me.pDryingTimeVal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pDryingTimeVal.Location = New System.Drawing.Point(384, 178)
        Me.pDryingTimeVal.Name = "pDryingTimeVal"
        Me.pDryingTimeVal.Size = New System.Drawing.Size(97, 36)
        Me.pDryingTimeVal.TabIndex = 15
        Me.pDryingTimeVal.Text = "Drying Time" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(Value)"
        Me.pDryingTimeVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pDryingTimeVal.ThemeName = "ControlDefault"
        '
        'pDryingTempVal
        '
        Me.pDryingTempVal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.pDryingTempVal.Location = New System.Drawing.Point(384, 142)
        Me.pDryingTempVal.Name = "pDryingTempVal"
        Me.pDryingTempVal.Size = New System.Drawing.Size(97, 36)
        Me.pDryingTempVal.TabIndex = 16
        Me.pDryingTempVal.Text = "Drying Temp " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "(Value)"
        Me.pDryingTempVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pDryingTempVal.ThemeName = "ControlDefault"
        '
        'pGradeVal
        '
        Me.pGradeVal.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.pGradeVal.Location = New System.Drawing.Point(12, 308)
        Me.pGradeVal.Name = "pGradeVal"
        Me.pGradeVal.Size = New System.Drawing.Size(554, 94)
        Me.pGradeVal.TabIndex = 17
        Me.pGradeVal.Text = "Grade (Value)"
        Me.pGradeVal.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.pGradeVal.ThemeName = "ControlDefault"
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
        Me.RadGroupBox1.Size = New System.Drawing.Size(442, 69)
        Me.RadGroupBox1.TabIndex = 31
        Me.RadGroupBox1.Text = "Apply to:"
        '
        'rbtnFontSize
        '
        Me.rbtnFontSize.Location = New System.Drawing.Point(295, 29)
        Me.rbtnFontSize.Name = "rbtnFontSize"
        Me.rbtnFontSize.Size = New System.Drawing.Size(67, 18)
        Me.rbtnFontSize.TabIndex = 30
        Me.rbtnFontSize.TabStop = False
        Me.rbtnFontSize.Text = "Font Size"
        '
        'rbtnBack
        '
        Me.rbtnBack.CheckState = System.Windows.Forms.CheckState.Checked
        Me.rbtnBack.Location = New System.Drawing.Point(69, 29)
        Me.rbtnBack.Name = "rbtnBack"
        Me.rbtnBack.Size = New System.Drawing.Size(81, 18)
        Me.rbtnBack.TabIndex = 28
        Me.rbtnBack.Text = "Background"
        '
        'rbtnFontColor
        '
        Me.rbtnFontColor.Location = New System.Drawing.Point(180, 29)
        Me.rbtnFontColor.Name = "rbtnFontColor"
        Me.rbtnFontColor.Size = New System.Drawing.Size(74, 18)
        Me.rbtnFontColor.TabIndex = 29
        Me.rbtnFontColor.TabStop = False
        Me.rbtnFontColor.Text = "Font Color"
        '
        'frmIMMachineLabelTemplate
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoScroll = True
        Me.ClientSize = New System.Drawing.Size(584, 519)
        Me.Controls.Add(Me.RadGroupBox1)
        Me.Controls.Add(Me.pGradeVal)
        Me.Controls.Add(Me.pMatTypeVal)
        Me.Controls.Add(Me.pDryingTempVal)
        Me.Controls.Add(Me.pDryingTimeVal)
        Me.Controls.Add(Me.pDryingTimeLabel)
        Me.Controls.Add(Me.txtId)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.pQRCode)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.txtTemplateName)
        Me.Controls.Add(Me.pDryingTempLabel)
        Me.Controls.Add(Me.pPartNoVal)
        Me.Name = "frmIMMachineLabelTemplate"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "IM Machine Label Template (Color Coding)"
        CType(Me.pPartNoVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pDryingTempLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pMatTypeVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtTemplateName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pQRCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSave, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pDryingTimeLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pDryingTimeVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pDryingTempVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pGradeVal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.rbtnFontSize, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbtnBack, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbtnFontColor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pPartNoVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pDryingTempLabel As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pMatTypeVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents txtTemplateName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents pQRCode As Telerik.WinControls.UI.RadPanel
    Friend WithEvents btnSave As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadColorDialog1 As Telerik.WinControls.RadColorDialog
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents pDryingTimeLabel As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pDryingTimeVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pDryingTempVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pGradeVal As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents rbtnBack As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents rbtnFontColor As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents rbtnFontSize As Telerik.WinControls.UI.RadRadioButton
End Class

