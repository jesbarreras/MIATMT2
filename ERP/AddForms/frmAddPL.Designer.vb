<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddPL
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
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddPL))
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadCollapsiblePanel1 = New Telerik.WinControls.UI.RadCollapsiblePanel()
        Me.chkClosed = New Telerik.WinControls.UI.RadCheckBox()
        Me.txtInspector = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel9 = New Telerik.WinControls.UI.RadLabel()
        Me.ddShippedVia = New Telerik.WinControls.UI.RadDropDownList()
        Me.txtETADestination = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpETD = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        Me.dtpDate = New Telerik.WinControls.UI.RadDateTimePicker()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.txtContainer = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPLName = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbCustomer = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.txtDestination = New Telerik.WinControls.UI.RadTextBox()
        Me.txtID = New Telerik.WinControls.UI.RadTextBox()
        Me.lblLabel = New Telerik.WinControls.UI.RadLabel()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbAddNormalItems = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbAddNVC = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDeleteRow = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbEdit = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbExportData = New Telerik.WinControls.UI.CommandBarButton()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.bwSave = New System.ComponentModel.BackgroundWorker()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.bwLoadData = New System.ComponentModel.BackgroundWorker()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadCollapsiblePanel1.PanelContainer.SuspendLayout()
        Me.RadCollapsiblePanel1.SuspendLayout()
        CType(Me.chkClosed, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtInspector, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddShippedVia, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtETADestination, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpETD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtContainer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPLName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCustomer.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbCustomer.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtDestination, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadCollapsiblePanel1
        '
        Me.RadCollapsiblePanel1.AnimationFrames = 1
        Me.RadCollapsiblePanel1.AnimationInterval = 5
        Me.RadCollapsiblePanel1.AnimationType = Telerik.WinControls.UI.CollapsiblePanelAnimationType.Slide
        Me.RadCollapsiblePanel1.AutoScroll = True
        Me.RadCollapsiblePanel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.RadCollapsiblePanel1.ExpandDirection = Telerik.WinControls.UI.RadDirection.Right
        Me.RadCollapsiblePanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadCollapsiblePanel1.Name = "RadCollapsiblePanel1"
        Me.RadCollapsiblePanel1.OwnerBoundsCache = New System.Drawing.Rectangle(0, 0, 398, 919)
        '
        'RadCollapsiblePanel1.PanelContainer
        '
        Me.RadCollapsiblePanel1.PanelContainer.BackColor = System.Drawing.Color.WhiteSmoke
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.chkClosed)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtInspector)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel10)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel9)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.ddShippedVia)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtETADestination)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel7)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtpETD)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel11)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.dtpDate)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel3)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel4)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtContainer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtPLName)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel5)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbCustomer)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel8)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel2)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtDestination)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtID)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblLabel)
        Me.RadCollapsiblePanel1.PanelContainer.Size = New System.Drawing.Size(369, 938)
        Me.RadCollapsiblePanel1.Size = New System.Drawing.Size(394, 940)
        Me.RadCollapsiblePanel1.TabIndex = 30
        '
        'chkClosed
        '
        Me.chkClosed.BackColor = System.Drawing.Color.Black
        Me.chkClosed.ForeColor = System.Drawing.Color.White
        Me.chkClosed.Location = New System.Drawing.Point(109, 296)
        Me.chkClosed.Name = "chkClosed"
        Me.chkClosed.Size = New System.Drawing.Size(57, 18)
        Me.chkClosed.TabIndex = 9
        Me.chkClosed.Text = "Closed"
        '
        'txtInspector
        '
        Me.txtInspector.Location = New System.Drawing.Point(109, 266)
        Me.txtInspector.Name = "txtInspector"
        Me.txtInspector.Size = New System.Drawing.Size(241, 24)
        Me.txtInspector.TabIndex = 8
        '
        'RadLabel10
        '
        Me.RadLabel10.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel10.Location = New System.Drawing.Point(48, 269)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(55, 18)
        Me.RadLabel10.TabIndex = 63
        Me.RadLabel10.Text = "Inspector:"
        '
        'RadLabel9
        '
        Me.RadLabel9.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel9.Location = New System.Drawing.Point(36, 243)
        Me.RadLabel9.Name = "RadLabel9"
        Me.RadLabel9.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel9.TabIndex = 62
        Me.RadLabel9.Text = "Shipped Via:"
        '
        'ddShippedVia
        '
        Me.ddShippedVia.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "SEA"
        RadListDataItem2.Text = "AIR"
        RadListDataItem3.Text = "FEDEX"
        RadListDataItem4.Text = "DHL"
        Me.ddShippedVia.Items.Add(RadListDataItem1)
        Me.ddShippedVia.Items.Add(RadListDataItem2)
        Me.ddShippedVia.Items.Add(RadListDataItem3)
        Me.ddShippedVia.Items.Add(RadListDataItem4)
        Me.ddShippedVia.Location = New System.Drawing.Point(109, 240)
        Me.ddShippedVia.Name = "ddShippedVia"
        Me.ddShippedVia.Size = New System.Drawing.Size(241, 24)
        Me.ddShippedVia.TabIndex = 7
        '
        'txtETADestination
        '
        Me.txtETADestination.Location = New System.Drawing.Point(109, 215)
        Me.txtETADestination.Name = "txtETADestination"
        Me.txtETADestination.Size = New System.Drawing.Size(241, 24)
        Me.txtETADestination.TabIndex = 6
        '
        'RadLabel7
        '
        Me.RadLabel7.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel7.Location = New System.Drawing.Point(20, 218)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(88, 18)
        Me.RadLabel7.TabIndex = 61
        Me.RadLabel7.Text = "ETA Destination:"
        '
        'dtpETD
        '
        Me.dtpETD.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpETD.Location = New System.Drawing.Point(109, 190)
        Me.dtpETD.Name = "dtpETD"
        Me.dtpETD.Size = New System.Drawing.Size(241, 24)
        Me.dtpETD.TabIndex = 5
        Me.dtpETD.TabStop = False
        Me.dtpETD.Text = "Wednesday, June 26, 2024"
        Me.dtpETD.Value = New Date(2024, 6, 26, 14, 57, 20, 106)
        '
        'RadLabel11
        '
        Me.RadLabel11.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel11.Location = New System.Drawing.Point(76, 193)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(28, 18)
        Me.RadLabel11.TabIndex = 57
        Me.RadLabel11.Text = "ETD:"
        '
        'dtpDate
        '
        Me.dtpDate.CalendarSize = New System.Drawing.Size(290, 320)
        Me.dtpDate.Location = New System.Drawing.Point(109, 165)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(241, 24)
        Me.dtpDate.TabIndex = 4
        Me.dtpDate.TabStop = False
        Me.dtpDate.Text = "Wednesday, June 26, 2024"
        Me.dtpDate.Value = New Date(2024, 6, 26, 14, 57, 20, 106)
        '
        'RadLabel3
        '
        Me.RadLabel3.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel3.Location = New System.Drawing.Point(75, 169)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(32, 18)
        Me.RadLabel3.TabIndex = 55
        Me.RadLabel3.Text = "Date:"
        '
        'RadLabel4
        '
        Me.RadLabel4.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel4.Location = New System.Drawing.Point(26, 143)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(78, 18)
        Me.RadLabel4.TabIndex = 56
        Me.RadLabel4.Text = "Container No.:"
        '
        'txtContainer
        '
        Me.txtContainer.Location = New System.Drawing.Point(109, 140)
        Me.txtContainer.Name = "txtContainer"
        Me.txtContainer.Size = New System.Drawing.Size(241, 24)
        Me.txtContainer.TabIndex = 3
        '
        'txtPLName
        '
        Me.txtPLName.Location = New System.Drawing.Point(109, 62)
        Me.txtPLName.Name = "txtPLName"
        Me.txtPLName.Size = New System.Drawing.Size(241, 24)
        Me.txtPLName.TabIndex = 0
        '
        'RadLabel5
        '
        Me.RadLabel5.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel5.Location = New System.Drawing.Point(4, 66)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(100, 18)
        Me.RadLabel5.TabIndex = 48
        Me.RadLabel5.Text = "Packing List Name:"
        '
        'mcbCustomer
        '
        '
        'mcbCustomer.NestedRadGridView
        '
        Me.mcbCustomer.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbCustomer.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbCustomer.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbCustomer.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbCustomer.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbCustomer.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbCustomer.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbCustomer.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbCustomer.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbCustomer.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbCustomer.EditorControl.Name = "NestedRadGridView"
        Me.mcbCustomer.EditorControl.ReadOnly = True
        Me.mcbCustomer.EditorControl.ShowGroupPanel = False
        Me.mcbCustomer.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbCustomer.EditorControl.TabIndex = 0
        Me.mcbCustomer.Location = New System.Drawing.Point(109, 88)
        Me.mcbCustomer.Name = "mcbCustomer"
        Me.mcbCustomer.Size = New System.Drawing.Size(241, 24)
        Me.mcbCustomer.TabIndex = 1
        Me.mcbCustomer.TabStop = False
        '
        'RadLabel8
        '
        Me.RadLabel8.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel8.Location = New System.Drawing.Point(46, 94)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel8.TabIndex = 49
        Me.RadLabel8.Text = "Customer:"
        '
        'RadLabel2
        '
        Me.RadLabel2.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel2.Location = New System.Drawing.Point(37, 116)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(66, 18)
        Me.RadLabel2.TabIndex = 50
        Me.RadLabel2.Text = "Destination:"
        '
        'txtDestination
        '
        Me.txtDestination.Location = New System.Drawing.Point(109, 114)
        Me.txtDestination.Name = "txtDestination"
        Me.txtDestination.Size = New System.Drawing.Size(241, 24)
        Me.txtDestination.TabIndex = 2
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(251, 11)
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(52, 24)
        Me.txtID.TabIndex = 0
        Me.txtID.Visible = False
        '
        'lblLabel
        '
        Me.lblLabel.BackColor = System.Drawing.Color.Transparent
        Me.lblLabel.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblLabel.Location = New System.Drawing.Point(3, 4)
        Me.lblLabel.Name = "lblLabel"
        Me.lblLabel.Size = New System.Drawing.Size(185, 33)
        Me.lblLabel.TabIndex = 29
        Me.lblLabel.Text = "Edit Packing List:"
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(394, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1022, 83)
        Me.RadCommandBar1.TabIndex = 31
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        Me.CommandBarRowElement1.Text = ""
        Me.CommandBarRowElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement1.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.DisplayName = "Tool Bar"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator1, Me.cbbAddNormalItems, Me.cbbAddNVC, Me.cbbDeleteRow, Me.cbbEdit, Me.CommandBarSeparator2, Me.cbbExportData})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.UseCompatibleTextRendering = False
        '
        'cbbRefresh
        '
        Me.cbbRefresh.AutoSize = False
        Me.cbbRefresh.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbRefresh.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbRefresh.DisplayName = "Refresh"
        Me.cbbRefresh.DrawText = True
        Me.cbbRefresh.Image = CType(resources.GetObject("cbbRefresh.Image"), System.Drawing.Image)
        Me.cbbRefresh.Name = "cbbRefresh"
        Me.cbbRefresh.Text = "Refresh"
        Me.cbbRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbRefresh.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbRefresh.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator1
        '
        Me.CommandBarSeparator1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator1.DisplayName = "Separator 1"
        Me.CommandBarSeparator1.Name = "CommandBarSeparator1"
        Me.CommandBarSeparator1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator1.UseCompatibleTextRendering = False
        Me.CommandBarSeparator1.VisibleInOverflowMenu = False
        '
        'cbbAddNormalItems
        '
        Me.cbbAddNormalItems.AutoSize = True
        Me.cbbAddNormalItems.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAddNormalItems.DisplayName = "Add Items"
        Me.cbbAddNormalItems.DrawText = True
        Me.cbbAddNormalItems.Image = CType(resources.GetObject("cbbAddNormalItems.Image"), System.Drawing.Image)
        Me.cbbAddNormalItems.Name = "cbbAddNormalItems"
        Me.cbbAddNormalItems.Text = "Add Normal Items"
        Me.cbbAddNormalItems.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbAddNormalItems.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAddNormalItems.UseCompatibleTextRendering = False
        '
        'cbbAddNVC
        '
        Me.cbbAddNVC.DisplayName = "Add NCV"
        Me.cbbAddNVC.DrawText = True
        Me.cbbAddNVC.Image = CType(resources.GetObject("cbbAddNVC.Image"), System.Drawing.Image)
        Me.cbbAddNVC.Name = "cbbAddNVC"
        Me.cbbAddNVC.Text = "Add NCV"
        Me.cbbAddNVC.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbDeleteRow
        '
        Me.cbbDeleteRow.AutoSize = False
        Me.cbbDeleteRow.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbDeleteRow.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDeleteRow.DisplayName = "Delete Row"
        Me.cbbDeleteRow.DrawText = True
        Me.cbbDeleteRow.Image = CType(resources.GetObject("cbbDeleteRow.Image"), System.Drawing.Image)
        Me.cbbDeleteRow.Name = "cbbDeleteRow"
        Me.cbbDeleteRow.Text = "Delete Row"
        Me.cbbDeleteRow.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbDeleteRow.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDeleteRow.UseCompatibleTextRendering = False
        '
        'cbbEdit
        '
        Me.cbbEdit.DisplayName = "Edit"
        Me.cbbEdit.DrawText = True
        Me.cbbEdit.Image = Global.MIA.My.Resources.Resources.sketch
        Me.cbbEdit.Name = "cbbEdit"
        Me.cbbEdit.Text = "Edit"
        Me.cbbEdit.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisplayName = "Separator 2"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'cbbExportData
        '
        Me.cbbExportData.DisplayName = "Export Data"
        Me.cbbExportData.DrawText = True
        Me.cbbExportData.Image = CType(resources.GetObject("cbbExportData.Image"), System.Drawing.Image)
        Me.cbbExportData.Name = "cbbExportData"
        Me.cbbExportData.Text = "Export Data"
        Me.cbbExportData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.CommandBarSeparator4, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(394, 916)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(1022, 24)
        Me.RadStatusStrip1.TabIndex = 32
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Number of Item(s):"
        Me.RadLabelElement1.TextWrap = True
        Me.RadLabelElement1.UseCompatibleTextRendering = False
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, True)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        Me.leCountRec.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.RadStatusStrip1.SetSpring(Me.CommandBarSeparator4, False)
        Me.CommandBarSeparator4.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator4.UseCompatibleTextRendering = False
        Me.CommandBarSeparator4.VisibleInOverflowMenu = False
        '
        'RadProgressBarElement1
        '
        Me.RadProgressBarElement1.AutoSize = False
        Me.RadProgressBarElement1.Bounds = New System.Drawing.Rectangle(0, 0, 100, 18)
        Me.RadProgressBarElement1.Name = "RadProgressBarElement1"
        Me.RadProgressBarElement1.SeparatorColor1 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor2 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor3 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorColor4 = System.Drawing.Color.White
        Me.RadProgressBarElement1.SeparatorGradientAngle = 0
        Me.RadProgressBarElement1.SeparatorGradientPercentage1 = 0.4!
        Me.RadProgressBarElement1.SeparatorGradientPercentage2 = 0.6!
        Me.RadProgressBarElement1.SeparatorNumberOfColors = 2
        Me.RadStatusStrip1.SetSpring(Me.RadProgressBarElement1, False)
        Me.RadProgressBarElement1.StepWidth = 14
        Me.RadProgressBarElement1.SweepAngle = 90
        Me.RadProgressBarElement1.Text = ""
        '
        'gvData
        '
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvData.Location = New System.Drawing.Point(394, 83)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(1022, 833)
        Me.gvData.TabIndex = 33
        '
        'bwSave
        '
        Me.bwSave.WorkerReportsProgress = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'bwLoadData
        '
        '
        'frmAddPL
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1416, 940)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadCollapsiblePanel1)
        Me.Name = "frmAddPL"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Packing List"
        Me.RadCollapsiblePanel1.PanelContainer.ResumeLayout(False)
        Me.RadCollapsiblePanel1.PanelContainer.PerformLayout()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadCollapsiblePanel1.ResumeLayout(False)
        CType(Me.chkClosed, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtInspector, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddShippedVia, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtETADestination, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpETD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtContainer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPLName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCustomer.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCustomer.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtDestination, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadCollapsiblePanel1 As Telerik.WinControls.UI.RadCollapsiblePanel
    Friend WithEvents lblLabel As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbDeleteRow As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbAddNormalItems As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents cbbEdit As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents bwSave As System.ComponentModel.BackgroundWorker
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents txtID As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents txtPLName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbCustomer As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtDestination As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents dtpETD As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents dtpDate As Telerik.WinControls.UI.RadDateTimePicker
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtContainer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtInspector As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel9 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddShippedVia As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents txtETADestination As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents bwLoadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbExportData As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents cbbAddNVC As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents chkClosed As Telerik.WinControls.UI.RadCheckBox
End Class

