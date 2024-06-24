<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmProdProcessRemarks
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
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.CrystalDarkTheme1 = New Telerik.WinControls.Themes.CrystalDarkTheme()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtBarcode = New Telerik.WinControls.UI.RadTextBox()
        Me.ddlDefect = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadPanel3 = New Telerik.WinControls.UI.RadPanel()
        Me.rgvRemarks = New Telerik.WinControls.UI.RadGridView()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.txtBeginning = New Telerik.WinControls.UI.RadTextBox()
        Me.txtEnd = New Telerik.WinControls.UI.RadTextBox()
        Me.btnRemarks = New Telerik.WinControls.UI.RadButton()
        Me.txtIdRemarks = New Telerik.WinControls.UI.RadTextBox()
        Me.txtDefaultBarcode = New Telerik.WinControls.UI.RadTextBox()
        Me.txtRemarks = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.btnSubmitComment = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBarcode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddlDefect, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel3.SuspendLayout()
        CType(Me.rgvRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvRemarks.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBeginning, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtEnd, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtIdRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDefaultBarcode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnSubmitComment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel8
        '
        Me.RadLabel8.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel8.ForeColor = System.Drawing.Color.White
        Me.RadLabel8.Location = New System.Drawing.Point(35, 12)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(85, 25)
        Me.RadLabel8.TabIndex = 126
        Me.RadLabel8.Text = "REMARKS"
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel1.Location = New System.Drawing.Point(35, 42)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(57, 21)
        Me.RadLabel1.TabIndex = 164
        Me.RadLabel1.Text = "Barcode"
        Me.RadLabel1.ThemeName = "CrystalDark"
        '
        'txtBarcode
        '
        Me.txtBarcode.Location = New System.Drawing.Point(35, 64)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(57, 24)
        Me.txtBarcode.TabIndex = 0
        Me.txtBarcode.ThemeName = "CrystalDark"
        '
        'ddlDefect
        '
        Me.ddlDefect.DropDownAnimationEnabled = True
        Me.ddlDefect.Location = New System.Drawing.Point(219, 64)
        Me.ddlDefect.Name = "ddlDefect"
        Me.ddlDefect.Size = New System.Drawing.Size(178, 24)
        Me.ddlDefect.TabIndex = 2
        Me.ddlDefect.ThemeName = "CrystalDark"
        '
        'RadLabel2
        '
        Me.RadLabel2.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel2.Location = New System.Drawing.Point(219, 42)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(53, 21)
        Me.RadLabel2.TabIndex = 166
        Me.RadLabel2.Text = "Defects"
        Me.RadLabel2.ThemeName = "CrystalDark"
        '
        'RadLabel7
        '
        Me.RadLabel7.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel7.ForeColor = System.Drawing.Color.White
        Me.RadLabel7.Location = New System.Drawing.Point(29, 105)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(192, 21)
        Me.RadLabel7.TabIndex = 168
        Me.RadLabel7.Text = "Other Details: Middle Process"
        '
        'RadPanel3
        '
        Me.RadPanel3.Controls.Add(Me.rgvRemarks)
        Me.RadPanel3.Location = New System.Drawing.Point(29, 135)
        Me.RadPanel3.Name = "RadPanel3"
        Me.RadPanel3.Size = New System.Drawing.Size(409, 155)
        Me.RadPanel3.TabIndex = 167
        Me.RadPanel3.ThemeName = "CrystalDark"
        '
        'rgvRemarks
        '
        Me.rgvRemarks.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rgvRemarks.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.rgvRemarks.MasterTemplate.AllowAddNewRow = False
        Me.rgvRemarks.MasterTemplate.AllowColumnHeaderContextMenu = False
        Me.rgvRemarks.MasterTemplate.AllowDragToGroup = False
        Me.rgvRemarks.MasterTemplate.AllowRowHeaderContextMenu = False
        Me.rgvRemarks.MasterTemplate.AllowRowResize = False
        Me.rgvRemarks.MasterTemplate.EnableSorting = False
        Me.rgvRemarks.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.rgvRemarks.Name = "rgvRemarks"
        Me.rgvRemarks.Size = New System.Drawing.Size(409, 155)
        Me.rgvRemarks.TabIndex = 2
        Me.rgvRemarks.ThemeName = "CrystalDark"
        '
        'RadLabel3
        '
        Me.RadLabel3.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel3.Location = New System.Drawing.Point(242, 503)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(30, 21)
        Me.RadLabel3.TabIndex = 172
        Me.RadLabel3.Text = "End"
        Me.RadLabel3.ThemeName = "CrystalDark"
        '
        'RadLabel4
        '
        Me.RadLabel4.Font = New System.Drawing.Font("Segoe UI Symbol", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel4.Location = New System.Drawing.Point(58, 503)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(69, 21)
        Me.RadLabel4.TabIndex = 170
        Me.RadLabel4.Text = "Beginning"
        Me.RadLabel4.ThemeName = "CrystalDark"
        '
        'txtBeginning
        '
        Me.txtBeginning.Location = New System.Drawing.Point(58, 525)
        Me.txtBeginning.Name = "txtBeginning"
        Me.txtBeginning.Size = New System.Drawing.Size(178, 24)
        Me.txtBeginning.TabIndex = 4
        Me.txtBeginning.ThemeName = "CrystalDark"
        '
        'txtEnd
        '
        Me.txtEnd.Location = New System.Drawing.Point(242, 525)
        Me.txtEnd.Name = "txtEnd"
        Me.txtEnd.Size = New System.Drawing.Size(178, 24)
        Me.txtEnd.TabIndex = 5
        Me.txtEnd.ThemeName = "CrystalDark"
        '
        'btnRemarks
        '
        Me.btnRemarks.Location = New System.Drawing.Point(403, 60)
        Me.btnRemarks.Name = "btnRemarks"
        Me.btnRemarks.Size = New System.Drawing.Size(35, 33)
        Me.btnRemarks.TabIndex = 3
        Me.btnRemarks.Text = ">"
        Me.btnRemarks.ThemeName = "CrystalDark"
        '
        'txtIdRemarks
        '
        Me.txtIdRemarks.Location = New System.Drawing.Point(360, 18)
        Me.txtIdRemarks.Name = "txtIdRemarks"
        Me.txtIdRemarks.Size = New System.Drawing.Size(100, 24)
        Me.txtIdRemarks.TabIndex = 173
        Me.txtIdRemarks.Visible = False
        '
        'txtDefaultBarcode
        '
        Me.txtDefaultBarcode.Location = New System.Drawing.Point(98, 64)
        Me.txtDefaultBarcode.Name = "txtDefaultBarcode"
        Me.txtDefaultBarcode.Size = New System.Drawing.Size(115, 24)
        Me.txtDefaultBarcode.TabIndex = 1
        Me.txtDefaultBarcode.ThemeName = "CrystalDark"
        '
        'txtRemarks
        '
        Me.txtRemarks.AutoSize = False
        Me.txtRemarks.Location = New System.Drawing.Point(29, 326)
        Me.txtRemarks.Multiline = True
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(409, 153)
        Me.txtRemarks.TabIndex = 174
        Me.txtRemarks.ThemeName = "CrystalDark"
        '
        'RadLabel5
        '
        Me.RadLabel5.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel5.ForeColor = System.Drawing.Color.White
        Me.RadLabel5.Location = New System.Drawing.Point(29, 299)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(142, 21)
        Me.RadLabel5.TabIndex = 175
        Me.RadLabel5.Text = "Comments / Remarks"
        '
        'btnSubmitComment
        '
        Me.btnSubmitComment.Location = New System.Drawing.Point(29, 568)
        Me.btnSubmitComment.Name = "btnSubmitComment"
        Me.btnSubmitComment.Size = New System.Drawing.Size(409, 33)
        Me.btnSubmitComment.TabIndex = 176
        Me.btnSubmitComment.Text = "SUBMIT COMMENT"
        Me.btnSubmitComment.ThemeName = "CrystalDark"
        '
        'FrmProdProcessRemarks
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(474, 624)
        Me.Controls.Add(Me.btnSubmitComment)
        Me.Controls.Add(Me.RadLabel5)
        Me.Controls.Add(Me.txtRemarks)
        Me.Controls.Add(Me.txtDefaultBarcode)
        Me.Controls.Add(Me.txtIdRemarks)
        Me.Controls.Add(Me.btnRemarks)
        Me.Controls.Add(Me.txtEnd)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.RadLabel4)
        Me.Controls.Add(Me.txtBeginning)
        Me.Controls.Add(Me.RadLabel7)
        Me.Controls.Add(Me.RadPanel3)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.ddlDefect)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.txtBarcode)
        Me.Controls.Add(Me.RadLabel8)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmProdProcessRemarks"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FrmProdProcessRemarks"
        Me.ThemeName = "CrystalDark"
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBarcode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddlDefect, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel3.ResumeLayout(False)
        CType(Me.rgvRemarks.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBeginning, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtEnd, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtIdRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDefaultBarcode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnSubmitComment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CrystalDarkTheme1 As Telerik.WinControls.Themes.CrystalDarkTheme
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtBarcode As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents ddlDefect As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadPanel3 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents rgvRemarks As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtBeginning As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtEnd As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnRemarks As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtIdRemarks As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtDefaultBarcode As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtRemarks As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnSubmitComment As Telerik.WinControls.UI.RadButton
End Class

