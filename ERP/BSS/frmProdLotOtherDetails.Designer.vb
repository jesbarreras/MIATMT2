<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdLotOtherDetails
    Inherits Telerik.WinControls.UI.RadForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.ButtonBar = New Telerik.WinControls.UI.RadCommandBar()
        Me.txtId = New Telerik.WinControls.UI.RadTextBox()
        Me.ddlColumnName = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.txtScrapQty = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtQANormal = New Telerik.WinControls.UI.RadTextBox()
        Me.txtEngStartUp = New Telerik.WinControls.UI.RadTextBox()
        Me.txtQAAdditional = New Telerik.WinControls.UI.RadTextBox()
        Me.txtEngAdjust = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.btnSubmit = New Telerik.WinControls.UI.RadButton()
        CType(Me.ButtonBar, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.ButtonBar.SuspendLayout()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlColumnName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtScrapQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtQANormal, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEngStartUp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtQAAdditional, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEngAdjust, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ButtonBar
        '
        Me.ButtonBar.Controls.Add(Me.txtId)
        Me.ButtonBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.ButtonBar.Location = New System.Drawing.Point(0, 0)
        Me.ButtonBar.Name = "ButtonBar"
        Me.ButtonBar.Size = New System.Drawing.Size(368, 30)
        Me.ButtonBar.TabIndex = 121
        Me.ButtonBar.ThemeName = "CrystalDark"
        '
        'txtId
        '
        Me.txtId.Location = New System.Drawing.Point(248, 12)
        Me.txtId.Name = "txtId"
        Me.txtId.Size = New System.Drawing.Size(108, 24)
        Me.txtId.TabIndex = 137
        Me.txtId.ThemeName = "CrystalDark"
        Me.txtId.Visible = False
        '
        'ddlColumnName
        '
        Me.ddlColumnName.DropDownAnimationEnabled = True
        Me.ddlColumnName.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "PCB ASSY B"
        RadListDataItem2.Text = "SERIAL LABEL"
        RadListDataItem3.Text = "PCB Cut Assy B"
        Me.ddlColumnName.Items.Add(RadListDataItem1)
        Me.ddlColumnName.Items.Add(RadListDataItem2)
        Me.ddlColumnName.Items.Add(RadListDataItem3)
        Me.ddlColumnName.Location = New System.Drawing.Point(44, 63)
        Me.ddlColumnName.Name = "ddlColumnName"
        Me.ddlColumnName.NullText = "--- Choose Column Name ---"
        Me.ddlColumnName.Size = New System.Drawing.Size(295, 24)
        Me.ddlColumnName.TabIndex = 1
        Me.ddlColumnName.ThemeName = "CrystalDark"
        '
        'RadLabel2
        '
        Me.RadLabel2.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel2.Location = New System.Drawing.Point(44, 36)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(95, 21)
        Me.RadLabel2.TabIndex = 123
        Me.RadLabel2.Text = "Column Name"
        Me.RadLabel2.ThemeName = "CrystalDark"
        '
        'txtScrapQty
        '
        Me.txtScrapQty.Location = New System.Drawing.Point(145, 116)
        Me.txtScrapQty.Name = "txtScrapQty"
        Me.txtScrapQty.Size = New System.Drawing.Size(191, 24)
        Me.txtScrapQty.TabIndex = 2
        Me.txtScrapQty.ThemeName = "CrystalDark"
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel1.Location = New System.Drawing.Point(63, 115)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(76, 21)
        Me.RadLabel1.TabIndex = 125
        Me.RadLabel1.Text = "Scrap Qty. :"
        Me.RadLabel1.ThemeName = "CrystalDark"
        '
        'txtQANormal
        '
        Me.txtQANormal.Location = New System.Drawing.Point(145, 185)
        Me.txtQANormal.Name = "txtQANormal"
        Me.txtQANormal.ShowNullText = True
        Me.txtQANormal.Size = New System.Drawing.Size(191, 24)
        Me.txtQANormal.TabIndex = 3
        Me.txtQANormal.ThemeName = "CrystalDark"
        '
        'txtEngStartUp
        '
        Me.txtEngStartUp.Location = New System.Drawing.Point(148, 281)
        Me.txtEngStartUp.Name = "txtEngStartUp"
        Me.txtEngStartUp.Size = New System.Drawing.Size(191, 24)
        Me.txtEngStartUp.TabIndex = 5
        Me.txtEngStartUp.ThemeName = "CrystalDark"
        '
        'txtQAAdditional
        '
        Me.txtQAAdditional.Location = New System.Drawing.Point(145, 215)
        Me.txtQAAdditional.Name = "txtQAAdditional"
        Me.txtQAAdditional.Size = New System.Drawing.Size(191, 24)
        Me.txtQAAdditional.TabIndex = 4
        Me.txtQAAdditional.ThemeName = "CrystalDark"
        '
        'txtEngAdjust
        '
        Me.txtEngAdjust.Location = New System.Drawing.Point(148, 311)
        Me.txtEngAdjust.Name = "txtEngAdjust"
        Me.txtEngAdjust.Size = New System.Drawing.Size(191, 24)
        Me.txtEngAdjust.TabIndex = 6
        Me.txtEngAdjust.ThemeName = "CrystalDark"
        '
        'RadLabel3
        '
        Me.RadLabel3.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel3.Location = New System.Drawing.Point(80, 185)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(59, 21)
        Me.RadLabel3.TabIndex = 130
        Me.RadLabel3.Text = "Normal :"
        Me.RadLabel3.ThemeName = "CrystalDark"
        '
        'RadLabel4
        '
        Me.RadLabel4.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel4.Location = New System.Drawing.Point(63, 158)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(106, 21)
        Me.RadLabel4.TabIndex = 131
        Me.RadLabel4.Text = "QA (QC) Sample"
        Me.RadLabel4.ThemeName = "CrystalDark"
        '
        'RadLabel5
        '
        Me.RadLabel5.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel5.Location = New System.Drawing.Point(63, 215)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(77, 21)
        Me.RadLabel5.TabIndex = 132
        Me.RadLabel5.Text = "Additional :"
        Me.RadLabel5.ThemeName = "CrystalDark"
        '
        'RadLabel6
        '
        Me.RadLabel6.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel6.Location = New System.Drawing.Point(63, 254)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(87, 21)
        Me.RadLabel6.TabIndex = 133
        Me.RadLabel6.Text = "Eng'r Sample"
        Me.RadLabel6.ThemeName = "CrystalDark"
        '
        'RadLabel7
        '
        Me.RadLabel7.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel7.Location = New System.Drawing.Point(54, 311)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(85, 21)
        Me.RadLabel7.TabIndex = 135
        Me.RadLabel7.Text = "Adjustment :"
        Me.RadLabel7.ThemeName = "CrystalDark"
        '
        'RadLabel8
        '
        Me.RadLabel8.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel8.Location = New System.Drawing.Point(25, 284)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(114, 21)
        Me.RadLabel8.TabIndex = 134
        Me.RadLabel8.Text = "Start-Up/Set-Up :"
        Me.RadLabel8.ThemeName = "CrystalDark"
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(54, 364)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(270, 28)
        Me.btnSubmit.TabIndex = 7
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.ThemeName = "CrystalDark"
        '
        'FrmProdLotOtherDetails
        '
        Me.AcceptButton = Me.btnSubmit
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(368, 413)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.RadLabel7)
        Me.Controls.Add(Me.RadLabel8)
        Me.Controls.Add(Me.RadLabel6)
        Me.Controls.Add(Me.RadLabel5)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.txtEngAdjust)
        Me.Controls.Add(Me.txtEngStartUp)
        Me.Controls.Add(Me.txtQAAdditional)
        Me.Controls.Add(Me.txtQANormal)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.txtScrapQty)
        Me.Controls.Add(Me.ddlColumnName)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.ButtonBar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdLotOtherDetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = " FOR OTHER DETAILS"
        Me.ThemeName = "CrystalDark"
        CType(Me.ButtonBar, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ButtonBar.ResumeLayout(False)
        Me.ButtonBar.PerformLayout()
        CType(Me.txtId, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlColumnName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtScrapQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtQANormal, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEngStartUp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtQAAdditional, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEngAdjust, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSubmit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents ButtonBar As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents ddlColumnName As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtScrapQty As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtQANormal As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtEngStartUp As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtQAAdditional As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtEngAdjust As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnSubmit As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtId As Telerik.WinControls.UI.RadTextBox
End Class

