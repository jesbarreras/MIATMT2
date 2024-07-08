<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCSVPathSettings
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
        Me.seThreshold = New Telerik.WinControls.UI.RadSpinEditor()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.btnSaveSettings = New Telerik.WinControls.UI.RadButton()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.beCopyPath = New Telerik.WinControls.UI.RadBrowseEditor()
        Me.lbl = New Telerik.WinControls.UI.RadLabel()
        Me.beSourcePath = New Telerik.WinControls.UI.RadBrowseEditor()
        CType(Me.seThreshold, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSaveSettings, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.beCopyPath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lbl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.beSourcePath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'seThreshold
        '
        Me.seThreshold.AutoSize = False
        Me.seThreshold.Location = New System.Drawing.Point(280, 95)
        Me.seThreshold.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seThreshold.Name = "seThreshold"
        Me.seThreshold.ShowUpDownButtons = False
        Me.seThreshold.Size = New System.Drawing.Size(87, 28)
        Me.seThreshold.TabIndex = 17
        Me.seThreshold.ThemeName = "Office2013Light"
        '
        'RadLabel4
        '
        Me.RadLabel4.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel4.Location = New System.Drawing.Point(11, 98)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(278, 25)
        Me.RadLabel4.TabIndex = 16
        Me.RadLabel4.Text = "Maximum boxes per pallet threshold:"
        Me.RadLabel4.ThemeName = "Office2013Light"
        '
        'btnSaveSettings
        '
        Me.btnSaveSettings.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSaveSettings.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSaveSettings.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnSaveSettings.Location = New System.Drawing.Point(801, 166)
        Me.btnSaveSettings.Name = "btnSaveSettings"
        Me.btnSaveSettings.Size = New System.Drawing.Size(128, 50)
        Me.btnSaveSettings.TabIndex = 15
        Me.btnSaveSettings.Text = "Save"
        Me.btnSaveSettings.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnSaveSettings.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnSaveSettings.ThemeName = "Office2013Light"
        '
        'RadLabel3
        '
        Me.RadLabel3.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel3.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel3.Location = New System.Drawing.Point(116, 64)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(158, 25)
        Me.RadLabel3.TabIndex = 14
        Me.RadLabel3.Text = "Where to Copy path:"
        Me.RadLabel3.ThemeName = "Office2013Light"
        '
        'beCopyPath
        '
        Me.beCopyPath.AutoSize = False
        Me.beCopyPath.DialogType = Telerik.WinControls.UI.BrowseEditorDialogType.FolderBrowseDialog
        Me.beCopyPath.Location = New System.Drawing.Point(280, 62)
        Me.beCopyPath.Name = "beCopyPath"
        Me.beCopyPath.ReadOnly = False
        Me.beCopyPath.Size = New System.Drawing.Size(649, 27)
        Me.beCopyPath.TabIndex = 13
        Me.beCopyPath.ThemeName = "Office2013Light"
        '
        'lbl
        '
        Me.lbl.BackColor = System.Drawing.Color.Transparent
        Me.lbl.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl.Location = New System.Drawing.Point(142, 30)
        Me.lbl.Name = "lbl"
        Me.lbl.Size = New System.Drawing.Size(132, 25)
        Me.lbl.TabIndex = 12
        Me.lbl.Text = "Source CSV path:"
        Me.lbl.ThemeName = "Office2013Light"
        '
        'beSourcePath
        '
        Me.beSourcePath.AutoSize = False
        Me.beSourcePath.DialogType = Telerik.WinControls.UI.BrowseEditorDialogType.FolderBrowseDialog
        Me.beSourcePath.Location = New System.Drawing.Point(280, 28)
        Me.beSourcePath.Name = "beSourcePath"
        Me.beSourcePath.ReadOnly = False
        Me.beSourcePath.Size = New System.Drawing.Size(649, 27)
        Me.beSourcePath.TabIndex = 11
        Me.beSourcePath.ThemeName = "Office2013Light"
        '
        'frmCSVPathSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(957, 238)
        Me.Controls.Add(Me.btnSaveSettings)
        Me.Controls.Add(Me.seThreshold)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.beSourcePath)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.lbl)
        Me.Controls.Add(Me.beCopyPath)
        Me.Name = "frmCSVPathSettings"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Path Settings"
        Me.ThemeName = "MaterialBlueGrey"
        CType(Me.seThreshold, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSaveSettings, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.beCopyPath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lbl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.beSourcePath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents beCopyPath As Telerik.WinControls.UI.RadBrowseEditor
    Friend WithEvents lbl As Telerik.WinControls.UI.RadLabel
    Friend WithEvents beSourcePath As Telerik.WinControls.UI.RadBrowseEditor
    Friend WithEvents btnSaveSettings As Telerik.WinControls.UI.RadButton
    Friend WithEvents seThreshold As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
End Class

