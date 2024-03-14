<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmEKanban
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
        Dim TableViewDefinition13 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition15 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition16 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition17 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition18 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition14 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadPageView1 = New Telerik.WinControls.UI.RadPageView()
        Me.pvpRequesition = New Telerik.WinControls.UI.RadPageViewPage()
        Me.gvRequest = New Telerik.WinControls.UI.RadGridView()
        Me.RadStatusStrip3 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRecRequest = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadGroupBox1 = New Telerik.WinControls.UI.RadGroupBox()
        Me.btnSubmitRequest = New Telerik.WinControls.UI.RadButton()
        Me.btnAddToList = New Telerik.WinControls.UI.RadButton()
        Me.lblQty = New Telerik.WinControls.UI.RadLabel()
        Me.seQty = New Telerik.WinControls.UI.RadSpinEditor()
        Me.lblPartNo = New Telerik.WinControls.UI.RadLabel()
        Me.mcbItemCode = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.txtBarcode = New Telerik.WinControls.UI.RadTextBox()
        Me.rbManual = New Telerik.WinControls.UI.RadRadioButton()
        Me.rbBarcode = New Telerik.WinControls.UI.RadRadioButton()
        Me.mcbFrom = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.txtRequestName = New Telerik.WinControls.UI.RadTextBox()
        Me.pvpOngoingPending = New Telerik.WinControls.UI.RadPageViewPage()
        Me.gvOngoing = New Telerik.WinControls.UI.RadGridView()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.pvpCompleted = New Telerik.WinControls.UI.RadPageViewPage()
        Me.gvCompleted = New Telerik.WinControls.UI.RadGridView()
        Me.RadStatusStrip2 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadPanel2 = New Telerik.WinControls.UI.RadPanel()
        Me.mcbTo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPageView1.SuspendLayout()
        Me.pvpRequesition.SuspendLayout()
        CType(Me.gvRequest, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvRequest.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadGroupBox1.SuspendLayout()
        CType(Me.btnSubmitRequest, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddToList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.seQty, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtBarcode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbManual, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.rbBarcode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFrom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFrom.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbFrom.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRequestName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pvpOngoingPending.SuspendLayout()
        CType(Me.gvOngoing, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvOngoing.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pvpCompleted.SuspendLayout()
        CType(Me.gvCompleted, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvCompleted.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbTo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPageView1
        '
        Me.RadPageView1.Controls.Add(Me.pvpRequesition)
        Me.RadPageView1.Controls.Add(Me.pvpOngoingPending)
        Me.RadPageView1.Controls.Add(Me.pvpCompleted)
        Me.RadPageView1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadPageView1.Location = New System.Drawing.Point(0, 0)
        Me.RadPageView1.Name = "RadPageView1"
        Me.RadPageView1.SelectedPage = Me.pvpRequesition
        Me.RadPageView1.Size = New System.Drawing.Size(1169, 688)
        Me.RadPageView1.TabIndex = 0
        Me.RadPageView1.ViewMode = Telerik.WinControls.UI.PageViewMode.Backstage
        '
        'pvpRequesition
        '
        Me.pvpRequesition.Controls.Add(Me.gvRequest)
        Me.pvpRequesition.Controls.Add(Me.RadStatusStrip3)
        Me.pvpRequesition.Controls.Add(Me.RadGroupBox1)
        Me.pvpRequesition.ItemSize = New System.Drawing.SizeF(119.0!, 45.0!)
        Me.pvpRequesition.Location = New System.Drawing.Point(305, 4)
        Me.pvpRequesition.Name = "pvpRequesition"
        Me.pvpRequesition.Size = New System.Drawing.Size(860, 680)
        Me.pvpRequesition.Text = "Requesition"
        '
        'gvRequest
        '
        Me.gvRequest.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvRequest.Location = New System.Drawing.Point(0, 295)
        '
        '
        '
        Me.gvRequest.MasterTemplate.ViewDefinition = TableViewDefinition13
        Me.gvRequest.Name = "gvRequest"
        Me.gvRequest.Size = New System.Drawing.Size(860, 359)
        Me.gvRequest.TabIndex = 1
        '
        'RadStatusStrip3
        '
        Me.RadStatusStrip3.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRecRequest})
        Me.RadStatusStrip3.Location = New System.Drawing.Point(0, 654)
        Me.RadStatusStrip3.Name = "RadStatusStrip3"
        Me.RadStatusStrip3.Size = New System.Drawing.Size(860, 26)
        Me.RadStatusStrip3.TabIndex = 2
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip3.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Numner of Item(s):"
        Me.RadLabelElement1.TextWrap = True
        '
        'leCountRecRequest
        '
        Me.leCountRecRequest.Name = "leCountRecRequest"
        Me.RadStatusStrip3.SetSpring(Me.leCountRecRequest, False)
        Me.leCountRecRequest.Text = "0"
        Me.leCountRecRequest.TextWrap = True
        '
        'RadGroupBox1
        '
        Me.RadGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping
        Me.RadGroupBox1.Controls.Add(Me.mcbTo)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel3)
        Me.RadGroupBox1.Controls.Add(Me.btnSubmitRequest)
        Me.RadGroupBox1.Controls.Add(Me.btnAddToList)
        Me.RadGroupBox1.Controls.Add(Me.lblQty)
        Me.RadGroupBox1.Controls.Add(Me.seQty)
        Me.RadGroupBox1.Controls.Add(Me.lblPartNo)
        Me.RadGroupBox1.Controls.Add(Me.mcbItemCode)
        Me.RadGroupBox1.Controls.Add(Me.txtBarcode)
        Me.RadGroupBox1.Controls.Add(Me.rbManual)
        Me.RadGroupBox1.Controls.Add(Me.rbBarcode)
        Me.RadGroupBox1.Controls.Add(Me.mcbFrom)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel2)
        Me.RadGroupBox1.Controls.Add(Me.RadLabel1)
        Me.RadGroupBox1.Controls.Add(Me.txtRequestName)
        Me.RadGroupBox1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadGroupBox1.HeaderText = "Request Details"
        Me.RadGroupBox1.Location = New System.Drawing.Point(0, 0)
        Me.RadGroupBox1.Name = "RadGroupBox1"
        Me.RadGroupBox1.Size = New System.Drawing.Size(860, 295)
        Me.RadGroupBox1.TabIndex = 0
        Me.RadGroupBox1.Text = "Request Details"
        '
        'btnSubmitRequest
        '
        Me.btnSubmitRequest.Location = New System.Drawing.Point(726, 237)
        Me.btnSubmitRequest.Name = "btnSubmitRequest"
        Me.btnSubmitRequest.Size = New System.Drawing.Size(97, 30)
        Me.btnSubmitRequest.TabIndex = 9
        Me.btnSubmitRequest.Text = "Submit Request"
        '
        'btnAddToList
        '
        Me.btnAddToList.Location = New System.Drawing.Point(424, 235)
        Me.btnAddToList.Name = "btnAddToList"
        Me.btnAddToList.Size = New System.Drawing.Size(109, 30)
        Me.btnAddToList.TabIndex = 8
        Me.btnAddToList.Text = "Add to List"
        '
        'lblQty
        '
        Me.lblQty.Enabled = False
        Me.lblQty.Location = New System.Drawing.Point(59, 247)
        Me.lblQty.Name = "lblQty"
        Me.lblQty.Size = New System.Drawing.Size(52, 18)
        Me.lblQty.TabIndex = 10
        Me.lblQty.Text = "Quantity:"
        '
        'seQty
        '
        Me.seQty.Enabled = False
        Me.seQty.Location = New System.Drawing.Point(117, 243)
        Me.seQty.Maximum = New Decimal(New Integer() {999999, 0, 0, 0})
        Me.seQty.Name = "seQty"
        Me.seQty.Size = New System.Drawing.Size(125, 24)
        Me.seQty.TabIndex = 7
        '
        'lblPartNo
        '
        Me.lblPartNo.Enabled = False
        Me.lblPartNo.Location = New System.Drawing.Point(62, 216)
        Me.lblPartNo.Name = "lblPartNo"
        Me.lblPartNo.Size = New System.Drawing.Size(49, 18)
        Me.lblPartNo.TabIndex = 8
        Me.lblPartNo.Text = "Part No.:"
        '
        'mcbItemCode
        '
        '
        'mcbItemCode.NestedRadGridView
        '
        Me.mcbItemCode.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbItemCode.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbItemCode.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbItemCode.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbItemCode.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbItemCode.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbItemCode.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbItemCode.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbItemCode.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbItemCode.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition15
        Me.mcbItemCode.EditorControl.Name = "NestedRadGridView"
        Me.mcbItemCode.EditorControl.ReadOnly = True
        Me.mcbItemCode.EditorControl.ShowGroupPanel = False
        Me.mcbItemCode.EditorControl.Size = New System.Drawing.Size(300, 187)
        Me.mcbItemCode.EditorControl.TabIndex = 0
        Me.mcbItemCode.Enabled = False
        Me.mcbItemCode.Location = New System.Drawing.Point(117, 213)
        Me.mcbItemCode.Name = "mcbItemCode"
        Me.mcbItemCode.Size = New System.Drawing.Size(237, 24)
        Me.mcbItemCode.TabIndex = 6
        Me.mcbItemCode.TabStop = False
        '
        'txtBarcode
        '
        Me.txtBarcode.Location = New System.Drawing.Point(117, 151)
        Me.txtBarcode.Name = "txtBarcode"
        Me.txtBarcode.Size = New System.Drawing.Size(532, 24)
        Me.txtBarcode.TabIndex = 4
        '
        'rbManual
        '
        Me.rbManual.Location = New System.Drawing.Point(50, 190)
        Me.rbManual.Name = "rbManual"
        Me.rbManual.Size = New System.Drawing.Size(57, 18)
        Me.rbManual.TabIndex = 5
        Me.rbManual.TabStop = False
        Me.rbManual.Text = "Manual"
        '
        'rbBarcode
        '
        Me.rbBarcode.CheckState = System.Windows.Forms.CheckState.Checked
        Me.rbBarcode.Location = New System.Drawing.Point(50, 154)
        Me.rbBarcode.Name = "rbBarcode"
        Me.rbBarcode.Size = New System.Drawing.Size(61, 18)
        Me.rbBarcode.TabIndex = 3
        Me.rbBarcode.Text = "Barcode"
        Me.rbBarcode.ToggleState = Telerik.WinControls.Enumerations.ToggleState.[On]
        '
        'mcbFrom
        '
        '
        'mcbFrom.NestedRadGridView
        '
        Me.mcbFrom.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbFrom.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbFrom.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbFrom.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbFrom.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbFrom.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbFrom.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbFrom.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbFrom.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbFrom.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition16
        Me.mcbFrom.EditorControl.Name = "NestedRadGridView"
        Me.mcbFrom.EditorControl.ReadOnly = True
        Me.mcbFrom.EditorControl.ShowGroupPanel = False
        Me.mcbFrom.EditorControl.Size = New System.Drawing.Size(300, 187)
        Me.mcbFrom.EditorControl.TabIndex = 0
        Me.mcbFrom.Location = New System.Drawing.Point(115, 64)
        Me.mcbFrom.Name = "mcbFrom"
        Me.mcbFrom.Size = New System.Drawing.Size(352, 24)
        Me.mcbFrom.TabIndex = 1
        Me.mcbFrom.TabStop = False
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(75, 68)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(34, 18)
        Me.RadLabel2.TabIndex = 2
        Me.RadLabel2.Text = "From:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(27, 37)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(82, 18)
        Me.RadLabel1.TabIndex = 1
        Me.RadLabel1.Text = "Request Name:"
        '
        'txtRequestName
        '
        Me.txtRequestName.Location = New System.Drawing.Point(115, 34)
        Me.txtRequestName.Name = "txtRequestName"
        Me.txtRequestName.Size = New System.Drawing.Size(532, 24)
        Me.txtRequestName.TabIndex = 0
        '
        'pvpOngoingPending
        '
        Me.pvpOngoingPending.Controls.Add(Me.gvOngoing)
        Me.pvpOngoingPending.Controls.Add(Me.RadStatusStrip1)
        Me.pvpOngoingPending.Controls.Add(Me.RadPanel1)
        Me.pvpOngoingPending.ItemSize = New System.Drawing.SizeF(119.0!, 45.0!)
        Me.pvpOngoingPending.Location = New System.Drawing.Point(305, 4)
        Me.pvpOngoingPending.Name = "pvpOngoingPending"
        Me.pvpOngoingPending.Size = New System.Drawing.Size(889, 652)
        Me.pvpOngoingPending.Text = "Ongoing / Pending"
        '
        'gvOngoing
        '
        Me.gvOngoing.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvOngoing.Location = New System.Drawing.Point(0, 111)
        '
        '
        '
        Me.gvOngoing.MasterTemplate.ViewDefinition = TableViewDefinition17
        Me.gvOngoing.Name = "gvOngoing"
        Me.gvOngoing.Size = New System.Drawing.Size(889, 541)
        Me.gvOngoing.TabIndex = 1
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 652)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(889, 0)
        Me.RadStatusStrip1.TabIndex = 2
        '
        'RadPanel1
        '
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(889, 111)
        Me.RadPanel1.TabIndex = 0
        CType(Me.RadPanel1.GetChildAt(0).GetChildAt(1), Telerik.WinControls.Primitives.BorderPrimitive).Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'pvpCompleted
        '
        Me.pvpCompleted.Controls.Add(Me.gvCompleted)
        Me.pvpCompleted.Controls.Add(Me.RadStatusStrip2)
        Me.pvpCompleted.Controls.Add(Me.RadPanel2)
        Me.pvpCompleted.ItemSize = New System.Drawing.SizeF(119.0!, 45.0!)
        Me.pvpCompleted.Location = New System.Drawing.Point(305, 4)
        Me.pvpCompleted.Name = "pvpCompleted"
        Me.pvpCompleted.Size = New System.Drawing.Size(889, 652)
        Me.pvpCompleted.Text = "Completed"
        '
        'gvCompleted
        '
        Me.gvCompleted.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvCompleted.Location = New System.Drawing.Point(0, 111)
        '
        '
        '
        Me.gvCompleted.MasterTemplate.ViewDefinition = TableViewDefinition18
        Me.gvCompleted.Name = "gvCompleted"
        Me.gvCompleted.Size = New System.Drawing.Size(889, 541)
        Me.gvCompleted.TabIndex = 4
        '
        'RadStatusStrip2
        '
        Me.RadStatusStrip2.Location = New System.Drawing.Point(0, 652)
        Me.RadStatusStrip2.Name = "RadStatusStrip2"
        Me.RadStatusStrip2.Size = New System.Drawing.Size(889, 0)
        Me.RadStatusStrip2.TabIndex = 3
        '
        'RadPanel2
        '
        Me.RadPanel2.BackColor = System.Drawing.Color.Silver
        Me.RadPanel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel2.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel2.Name = "RadPanel2"
        Me.RadPanel2.Size = New System.Drawing.Size(889, 111)
        Me.RadPanel2.TabIndex = 1
        CType(Me.RadPanel2.GetChildAt(0).GetChildAt(1), Telerik.WinControls.Primitives.BorderPrimitive).Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'mcbTo
        '
        '
        'mcbTo.NestedRadGridView
        '
        Me.mcbTo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbTo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 7.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbTo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbTo.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbTo.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbTo.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbTo.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbTo.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbTo.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbTo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition14
        Me.mcbTo.EditorControl.Name = "NestedRadGridView"
        Me.mcbTo.EditorControl.ReadOnly = True
        Me.mcbTo.EditorControl.ShowGroupPanel = False
        Me.mcbTo.EditorControl.Size = New System.Drawing.Size(300, 187)
        Me.mcbTo.EditorControl.TabIndex = 0
        Me.mcbTo.Location = New System.Drawing.Point(115, 94)
        Me.mcbTo.Name = "mcbTo"
        Me.mcbTo.Size = New System.Drawing.Size(352, 24)
        Me.mcbTo.TabIndex = 2
        Me.mcbTo.TabStop = False
        '
        'RadLabel3
        '
        Me.RadLabel3.Location = New System.Drawing.Point(88, 100)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(21, 18)
        Me.RadLabel3.TabIndex = 13
        Me.RadLabel3.Text = "To:"
        '
        'FrmEKanban
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1169, 688)
        Me.Controls.Add(Me.RadPageView1)
        Me.KeyPreview = True
        Me.Name = "FrmEKanban"
        '
        '
        '
        Me.RootElement.ApplyShapeToControl = True
        Me.Text = "E-Kanban"
        CType(Me.RadPageView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPageView1.ResumeLayout(False)
        Me.pvpRequesition.ResumeLayout(False)
        Me.pvpRequesition.PerformLayout()
        CType(Me.gvRequest.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvRequest, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadGroupBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadGroupBox1.ResumeLayout(False)
        Me.RadGroupBox1.PerformLayout()
        CType(Me.btnSubmitRequest, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddToList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.seQty, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtBarcode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbManual, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.rbBarcode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFrom.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFrom.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbFrom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRequestName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pvpOngoingPending.ResumeLayout(False)
        Me.pvpOngoingPending.PerformLayout()
        CType(Me.gvOngoing.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvOngoing, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pvpCompleted.ResumeLayout(False)
        Me.pvpCompleted.PerformLayout()
        CType(Me.gvCompleted.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvCompleted, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbTo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadPageView1 As Telerik.WinControls.UI.RadPageView
    Friend WithEvents pvpRequesition As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents pvpOngoingPending As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents pvpCompleted As Telerik.WinControls.UI.RadPageViewPage
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents gvOngoing As Telerik.WinControls.UI.RadGridView
    Friend WithEvents gvCompleted As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadStatusStrip2 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadPanel2 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents gvRequest As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadStatusStrip3 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadGroupBox1 As Telerik.WinControls.UI.RadGroupBox
    Friend WithEvents rbManual As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents rbBarcode As Telerik.WinControls.UI.RadRadioButton
    Friend WithEvents mcbFrom As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtRequestName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents lblQty As Telerik.WinControls.UI.RadLabel
    Friend WithEvents seQty As Telerik.WinControls.UI.RadSpinEditor
    Friend WithEvents lblPartNo As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbItemCode As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents txtBarcode As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents btnAddToList As Telerik.WinControls.UI.RadButton
    Friend WithEvents btnSubmitRequest As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRecRequest As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents mcbTo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
End Class

