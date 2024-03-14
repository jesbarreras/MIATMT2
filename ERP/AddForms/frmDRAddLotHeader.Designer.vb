<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmDRAddLotHeader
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
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtColumn1 = New Telerik.WinControls.UI.RadTextBox()
        Me.txtColumn2 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.txtColumn3 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.btnAddEntry = New Telerik.WinControls.UI.RadButton()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtColumn1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtColumn2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtColumn3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddEntry, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(5, 14)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel1.TabIndex = 0
        Me.RadLabel1.Text = "Column 1:"
        '
        'txtColumn1
        '
        Me.txtColumn1.Location = New System.Drawing.Point(69, 11)
        Me.txtColumn1.Name = "txtColumn1"
        Me.txtColumn1.Size = New System.Drawing.Size(299, 24)
        Me.txtColumn1.TabIndex = 1
        '
        'txtColumn2
        '
        Me.txtColumn2.Location = New System.Drawing.Point(69, 41)
        Me.txtColumn2.Name = "txtColumn2"
        Me.txtColumn2.Size = New System.Drawing.Size(299, 24)
        Me.txtColumn2.TabIndex = 3
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(5, 44)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel2.TabIndex = 2
        Me.RadLabel2.Text = "Column 2:"
        '
        'txtColumn3
        '
        Me.txtColumn3.Location = New System.Drawing.Point(69, 71)
        Me.txtColumn3.Name = "txtColumn3"
        Me.txtColumn3.Size = New System.Drawing.Size(299, 24)
        Me.txtColumn3.TabIndex = 5
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(5, 74)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel3.TabIndex = 4
        Me.RadLabel3.Text = "Column 3:"
        '
        'btnAddEntry
        '
        Me.btnAddEntry.Location = New System.Drawing.Point(268, 112)
        Me.btnAddEntry.Name = "btnAddEntry"
        Me.btnAddEntry.Size = New System.Drawing.Size(100, 24)
        Me.btnAddEntry.TabIndex = 31
        Me.btnAddEntry.Text = "Add"
        '
        'FrmDRAddLotHeader
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(383, 157)
        Me.Controls.Add(Me.btnAddEntry)
        Me.Controls.Add(Me.txtColumn3)
        Me.Controls.Add(Me.RadLabel3)
        Me.Controls.Add(Me.txtColumn2)
        Me.Controls.Add(Me.RadLabel2)
        Me.Controls.Add(Me.txtColumn1)
        Me.Controls.Add(Me.RadLabel1)
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(391, 190)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(391, 190)
        Me.Name = "FrmDRAddLotHeader"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.RootElement.MaxSize = New System.Drawing.Size(391, 190)
        Me.RootElement.MinSize = New System.Drawing.Size(391, 190)
        Me.ShowIcon = False
        Me.Text = "Add Entry"
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtColumn1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtColumn2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtColumn3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddEntry, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtColumn1 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtColumn2 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtColumn3 As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnAddEntry As Telerik.WinControls.UI.RadButton
End Class

