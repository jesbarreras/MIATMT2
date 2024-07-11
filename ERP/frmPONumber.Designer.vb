<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmPONumber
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
        Dim TableViewDefinition5 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.txtCustomer = New Telerik.WinControls.UI.RadTextBox()
        Me.mcbPONo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.btnPutPONumber = New Telerik.WinControls.UI.RadButton()
        Me.txtCustomerCode = New Telerik.WinControls.UI.RadTextBox()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPONo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPONo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPONo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnPutPONumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadLabel5
        '
        Me.RadLabel5.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel5.Location = New System.Drawing.Point(15, 31)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(82, 25)
        Me.RadLabel5.TabIndex = 16
        Me.RadLabel5.Text = "Customer:"
        Me.RadLabel5.ThemeName = "Office2013Light"
        '
        'txtCustomer
        '
        Me.txtCustomer.Enabled = False
        Me.txtCustomer.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomer.Location = New System.Drawing.Point(103, 29)
        Me.txtCustomer.MaxLength = 255
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(125, 27)
        Me.txtCustomer.TabIndex = 17
        Me.txtCustomer.ThemeName = "Office2013Light"
        '
        'mcbPONo
        '
        Me.mcbPONo.AutoSize = False
        '
        'mcbPONo.NestedRadGridView
        '
        Me.mcbPONo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPONo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPONo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPONo.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPONo.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPONo.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPONo.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPONo.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPONo.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPONo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition5
        Me.mcbPONo.EditorControl.Name = "NestedRadGridView"
        Me.mcbPONo.EditorControl.ReadOnly = True
        Me.mcbPONo.EditorControl.ShowGroupPanel = False
        Me.mcbPONo.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPONo.EditorControl.TabIndex = 0
        Me.mcbPONo.Location = New System.Drawing.Point(103, 71)
        Me.mcbPONo.Name = "mcbPONo"
        Me.mcbPONo.NullText = "-- Select Pallet No. --"
        Me.mcbPONo.Size = New System.Drawing.Size(196, 27)
        Me.mcbPONo.TabIndex = 18
        Me.mcbPONo.TabStop = False
        Me.mcbPONo.Text = "-- Select PO Number --"
        Me.mcbPONo.ThemeName = "Office2013Light"
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RadLabel1.Location = New System.Drawing.Point(2, 73)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(97, 25)
        Me.RadLabel1.TabIndex = 19
        Me.RadLabel1.Text = "PO Number:"
        Me.RadLabel1.ThemeName = "Office2013Light"
        '
        'btnPutPONumber
        '
        Me.btnPutPONumber.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPutPONumber.Font = New System.Drawing.Font("Segoe UI Semibold", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPutPONumber.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter
        Me.btnPutPONumber.Location = New System.Drawing.Point(103, 126)
        Me.btnPutPONumber.Name = "btnPutPONumber"
        Me.btnPutPONumber.Size = New System.Drawing.Size(123, 39)
        Me.btnPutPONumber.TabIndex = 20
        Me.btnPutPONumber.Text = "Choose"
        Me.btnPutPONumber.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPutPONumber.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnPutPONumber.ThemeName = "Office2013Light"
        '
        'txtCustomerCode
        '
        Me.txtCustomerCode.Enabled = False
        Me.txtCustomerCode.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtCustomerCode.Location = New System.Drawing.Point(29, -2)
        Me.txtCustomerCode.MaxLength = 255
        Me.txtCustomerCode.Name = "txtCustomerCode"
        Me.txtCustomerCode.Size = New System.Drawing.Size(45, 27)
        Me.txtCustomerCode.TabIndex = 21
        Me.txtCustomerCode.ThemeName = "Office2013Light"
        Me.txtCustomerCode.Visible = False
        '
        'FrmPONumber
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(332, 175)
        Me.Controls.Add(Me.txtCustomerCode)
        Me.Controls.Add(Me.btnPutPONumber)
        Me.Controls.Add(Me.RadLabel1)
        Me.Controls.Add(Me.mcbPONo)
        Me.Controls.Add(Me.txtCustomer)
        Me.Controls.Add(Me.RadLabel5)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximumSize = New System.Drawing.Size(336, 214)
        Me.MinimumSize = New System.Drawing.Size(336, 214)
        Me.Name = "FrmPONumber"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "PO Number"
        Me.ThemeName = "MaterialBlueGrey"
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPONo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPONo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPONo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnPutPONumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtCustomer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents mcbPONo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents btnPutPONumber As Telerik.WinControls.UI.RadButton
    Friend WithEvents txtCustomerCode As Telerik.WinControls.UI.RadTextBox
End Class

