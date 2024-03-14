<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAndonViewReport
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
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.ddModelType = New Telerik.WinControls.UI.RadDropDownList()
        Me.rgvViewReport = New Telerik.WinControls.UI.RadGridView()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddModelType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvViewReport, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rgvViewReport.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel1
        '
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.ddModelType)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(1382, 153)
        Me.RadPanel1.TabIndex = 2
        '
        'RadLabel1
        '
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.RadLabel1.Location = New System.Drawing.Point(445, 56)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(555, 31)
        Me.RadLabel1.TabIndex = 28
        Me.RadLabel1.Text = "Engineer Action - (No verification by LL or QC, NO ACTION) "
        '
        'RadLabel2
        '
        Me.RadLabel2.Font = New System.Drawing.Font("Segoe UI", 15.0!)
        Me.RadLabel2.Location = New System.Drawing.Point(12, 110)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(78, 31)
        Me.RadLabel2.TabIndex = 29
        Me.RadLabel2.Text = "MODEL"
        '
        'ddModelType
        '
        Me.ddModelType.DropDownAnimationEnabled = True
        Me.ddModelType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "PREPROCESS"
        RadListDataItem2.Text = "LOWERCASE"
        Me.ddModelType.Items.Add(RadListDataItem1)
        Me.ddModelType.Items.Add(RadListDataItem2)
        Me.ddModelType.Location = New System.Drawing.Point(96, 115)
        Me.ddModelType.Name = "ddModelType"
        Me.ddModelType.Size = New System.Drawing.Size(231, 24)
        Me.ddModelType.TabIndex = 3
        Me.ddModelType.Tag = "1"
        '
        'rgvViewReport
        '
        Me.rgvViewReport.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rgvViewReport.Location = New System.Drawing.Point(0, 153)
        '
        '
        '
        Me.rgvViewReport.MasterTemplate.AllowAddNewRow = False
        Me.rgvViewReport.MasterTemplate.AllowColumnReorder = False
        Me.rgvViewReport.MasterTemplate.AllowDeleteRow = False
        Me.rgvViewReport.MasterTemplate.AllowEditRow = False
        Me.rgvViewReport.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.rgvViewReport.Name = "rgvViewReport"
        Me.rgvViewReport.Size = New System.Drawing.Size(1382, 533)
        Me.rgvViewReport.TabIndex = 3
        '
        'frmAndonViewReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1382, 686)
        Me.Controls.Add(Me.rgvViewReport)
        Me.Controls.Add(Me.RadPanel1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmAndonViewReport"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Andon Report"
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddModelType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvViewReport.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rgvViewReport, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddModelType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents rgvViewReport As Telerik.WinControls.UI.RadGridView
End Class

