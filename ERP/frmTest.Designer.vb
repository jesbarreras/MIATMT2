<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmTest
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
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadPivotGrid1 = New Telerik.WinControls.UI.RadPivotGrid()
        Me.RadGridView1 = New Telerik.WinControls.UI.RadGridView()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        CType(Me.RadPivotGrid1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGridView1.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPivotGrid1
        '
        Me.RadPivotGrid1.ColumnHeaderHeight = 28
        Me.RadPivotGrid1.Location = New System.Drawing.Point(0, 0)
        Me.RadPivotGrid1.Name = "RadPivotGrid1"
        Me.RadPivotGrid1.RowHeight = 28
        Me.RadPivotGrid1.Size = New System.Drawing.Size(131, 76)
        Me.RadPivotGrid1.TabIndex = 0
        Me.RadPivotGrid1.Visible = False
        '
        'RadGridView1
        '
        Me.RadGridView1.Location = New System.Drawing.Point(158, 0)
        '
        '
        '
        Me.RadGridView1.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.RadGridView1.Name = "RadGridView1"
        Me.RadGridView1.Size = New System.Drawing.Size(95, 76)
        Me.RadGridView1.TabIndex = 1
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataGridView1.Location = New System.Drawing.Point(0, 0)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.Size = New System.Drawing.Size(628, 220)
        Me.DataGridView1.TabIndex = 2
        '
        'FrmTest
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(628, 220)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.RadPivotGrid1)
        Me.Controls.Add(Me.RadGridView1)
        Me.Name = "FrmTest"
        Me.Text = "FrmTest"
        Me.ThemeName = "Windows11"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RadPivotGrid1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGridView1.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadPivotGrid1 As Telerik.WinControls.UI.RadPivotGrid
    Friend WithEvents RadGridView1 As Telerik.WinControls.UI.RadGridView
    Friend WithEvents DataGridView1 As DataGridView
End Class

