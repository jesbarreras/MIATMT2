<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmAddPackingList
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
        Dim TableViewDefinition4 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddPackingList))
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Me.RadCollapsiblePanel1 = New Telerik.WinControls.UI.RadCollapsiblePanel()
        Me.txtID = New Telerik.WinControls.UI.RadTextBox()
        Me.lblLabel = New Telerik.WinControls.UI.RadLabel()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.bwSave = New System.ComponentModel.BackgroundWorker()
        Me.panelPath = New Telerik.WinControls.UI.RadPanel()
        Me.lblPath = New Telerik.WinControls.UI.RadLabel()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbLoad = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDeleteRow = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbUpload = New Telerik.WinControls.UI.CommandBarButton()
        Me.bePath = New Telerik.WinControls.UI.RadBrowseEditor()
        Me.mcbPalletSizePreset = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbBoxSizePreset = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel12 = New Telerik.WinControls.UI.RadLabel()
        Me.ddPalletType = New Telerik.WinControls.UI.RadDropDownList()
        Me.ddBoxType = New Telerik.WinControls.UI.RadDropDownList()
        Me.RadLabel13 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel14 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbPalletNo = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadLabel15 = New Telerik.WinControls.UI.RadLabel()
        Me.chkEnablePalletNo = New Telerik.WinControls.UI.RadCheckBox()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadCollapsiblePanel1.PanelContainer.SuspendLayout()
        Me.RadCollapsiblePanel1.SuspendLayout()
        CType(Me.txtID, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.lblLabel, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.panelPath, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelPath.SuspendLayout()
        CType(Me.lblPath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bePath, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletSizePreset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBoxSizePreset, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBoxSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbBoxSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddPalletType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ddBoxType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbPalletNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkEnablePalletNo, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.chkEnablePalletNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbPalletSizePreset)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel1)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbBoxSizePreset)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel12)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.ddPalletType)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.ddBoxType)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel13)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel14)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.mcbPalletNo)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.RadLabel15)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.txtID)
        Me.RadCollapsiblePanel1.PanelContainer.Controls.Add(Me.lblLabel)
        Me.RadCollapsiblePanel1.PanelContainer.Size = New System.Drawing.Size(355, 938)
        Me.RadCollapsiblePanel1.Size = New System.Drawing.Size(380, 940)
        Me.RadCollapsiblePanel1.TabIndex = 30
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
        Me.lblLabel.Size = New System.Drawing.Size(251, 33)
        Me.lblLabel.TabIndex = 29
        Me.lblLabel.Text = "Add Packing List Items:"
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(380, 0)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(855, 58)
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator1, Me.cbbLoad, Me.cbbDeleteRow, Me.cbbUpload})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        Me.CommandBarStripElement1.StretchHorizontally = True
        Me.CommandBarStripElement1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement1.UseCompatibleTextRendering = False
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
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.CommandBarSeparator4, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(380, 916)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(855, 24)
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
        Me.gvData.Location = New System.Drawing.Point(380, 101)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition4
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(855, 815)
        Me.gvData.TabIndex = 33
        '
        'bwSave
        '
        Me.bwSave.WorkerReportsProgress = True
        '
        'panelPath
        '
        Me.panelPath.BackColor = System.Drawing.Color.Silver
        Me.panelPath.Controls.Add(Me.bePath)
        Me.panelPath.Controls.Add(Me.lblPath)
        Me.panelPath.Dock = System.Windows.Forms.DockStyle.Top
        Me.panelPath.Location = New System.Drawing.Point(380, 58)
        Me.panelPath.Name = "panelPath"
        Me.panelPath.Size = New System.Drawing.Size(855, 43)
        Me.panelPath.TabIndex = 34
        Me.panelPath.Visible = False
        '
        'lblPath
        '
        Me.lblPath.Location = New System.Drawing.Point(11, 12)
        Me.lblPath.Name = "lblPath"
        Me.lblPath.Size = New System.Drawing.Size(51, 18)
        Me.lblPath.TabIndex = 1
        Me.lblPath.Text = "File Path:"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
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
        'cbbLoad
        '
        Me.cbbLoad.AutoSize = True
        Me.cbbLoad.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbLoad.DisplayName = "Load CSV Data"
        Me.cbbLoad.DrawText = True
        Me.cbbLoad.Image = CType(resources.GetObject("cbbLoad.Image"), System.Drawing.Image)
        Me.cbbLoad.Name = "cbbLoad"
        Me.cbbLoad.Text = "Load CSV Data"
        Me.cbbLoad.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbLoad.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbLoad.UseCompatibleTextRendering = False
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
        'cbbUpload
        '
        Me.cbbUpload.DisplayName = "Submit"
        Me.cbbUpload.DrawText = True
        Me.cbbUpload.Enabled = False
        Me.cbbUpload.Image = CType(resources.GetObject("cbbUpload.Image"), System.Drawing.Image)
        Me.cbbUpload.Name = "cbbUpload"
        Me.cbbUpload.Text = "Submit"
        Me.cbbUpload.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'bePath
        '
        Me.bePath.Location = New System.Drawing.Point(68, 9)
        Me.bePath.Name = "bePath"
        Me.bePath.Size = New System.Drawing.Size(758, 24)
        Me.bePath.TabIndex = 2
        '
        'mcbPalletSizePreset
        '
        Me.mcbPalletSizePreset.AutoSize = False
        Me.mcbPalletSizePreset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbPalletSizePreset.NestedRadGridView
        '
        Me.mcbPalletSizePreset.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPalletSizePreset.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPalletSizePreset.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPalletSizePreset.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPalletSizePreset.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbPalletSizePreset.EditorControl.Name = "NestedRadGridView"
        Me.mcbPalletSizePreset.EditorControl.ReadOnly = True
        Me.mcbPalletSizePreset.EditorControl.ShowGroupPanel = False
        Me.mcbPalletSizePreset.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPalletSizePreset.EditorControl.TabIndex = 0
        Me.mcbPalletSizePreset.Location = New System.Drawing.Point(105, 219)
        Me.mcbPalletSizePreset.Name = "mcbPalletSizePreset"
        Me.mcbPalletSizePreset.NullText = "-- Select Pallet No. --"
        Me.mcbPalletSizePreset.Size = New System.Drawing.Size(241, 27)
        Me.mcbPalletSizePreset.TabIndex = 37
        Me.mcbPalletSizePreset.TabStop = False
        Me.mcbPalletSizePreset.Text = "-- Select Preset --"
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel1.Location = New System.Drawing.Point(6, 224)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(93, 18)
        Me.RadLabel1.TabIndex = 42
        Me.RadLabel1.Text = "Pallet Size Preset:"
        Me.RadLabel1.ThemeName = "Office2013Light"
        '
        'mcbBoxSizePreset
        '
        Me.mcbBoxSizePreset.AutoSize = False
        Me.mcbBoxSizePreset.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbBoxSizePreset.NestedRadGridView
        '
        Me.mcbBoxSizePreset.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbBoxSizePreset.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbBoxSizePreset.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbBoxSizePreset.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbBoxSizePreset.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.mcbBoxSizePreset.EditorControl.Name = "NestedRadGridView"
        Me.mcbBoxSizePreset.EditorControl.ReadOnly = True
        Me.mcbBoxSizePreset.EditorControl.ShowGroupPanel = False
        Me.mcbBoxSizePreset.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbBoxSizePreset.EditorControl.TabIndex = 0
        Me.mcbBoxSizePreset.Enabled = False
        Me.mcbBoxSizePreset.Location = New System.Drawing.Point(105, 156)
        Me.mcbBoxSizePreset.Name = "mcbBoxSizePreset"
        Me.mcbBoxSizePreset.NullText = "-- Select Pallet No. --"
        Me.mcbBoxSizePreset.Size = New System.Drawing.Size(241, 27)
        Me.mcbBoxSizePreset.TabIndex = 35
        Me.mcbBoxSizePreset.TabStop = False
        Me.mcbBoxSizePreset.Text = "-- Select Preset --"
        '
        'RadLabel12
        '
        Me.RadLabel12.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel12.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel12.Location = New System.Drawing.Point(16, 160)
        Me.RadLabel12.Name = "RadLabel12"
        Me.RadLabel12.Size = New System.Drawing.Size(84, 18)
        Me.RadLabel12.TabIndex = 41
        Me.RadLabel12.Text = "Box Size Preset:"
        Me.RadLabel12.ThemeName = "Office2013Light"
        '
        'ddPalletType
        '
        Me.ddPalletType.AutoSize = False
        Me.ddPalletType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddPalletType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ddPalletType.Location = New System.Drawing.Point(105, 189)
        Me.ddPalletType.Name = "ddPalletType"
        Me.ddPalletType.Size = New System.Drawing.Size(148, 24)
        Me.ddPalletType.TabIndex = 36
        '
        'ddBoxType
        '
        Me.ddBoxType.AutoSize = False
        Me.ddBoxType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        Me.ddBoxType.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.ddBoxType.Location = New System.Drawing.Point(105, 126)
        Me.ddBoxType.Name = "ddBoxType"
        Me.ddBoxType.Size = New System.Drawing.Size(148, 24)
        Me.ddBoxType.TabIndex = 34
        '
        'RadLabel13
        '
        Me.RadLabel13.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel13.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel13.Location = New System.Drawing.Point(36, 192)
        Me.RadLabel13.Name = "RadLabel13"
        Me.RadLabel13.Size = New System.Drawing.Size(63, 18)
        Me.RadLabel13.TabIndex = 40
        Me.RadLabel13.Text = "Pallet Type:"
        Me.RadLabel13.ThemeName = "Office2013Light"
        '
        'RadLabel14
        '
        Me.RadLabel14.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel14.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel14.Location = New System.Drawing.Point(46, 129)
        Me.RadLabel14.Name = "RadLabel14"
        Me.RadLabel14.Size = New System.Drawing.Size(54, 18)
        Me.RadLabel14.TabIndex = 39
        Me.RadLabel14.Text = "Box Type:"
        Me.RadLabel14.ThemeName = "Office2013Light"
        '
        'mcbPalletNo
        '
        Me.mcbPalletNo.AutoSize = False
        Me.mcbPalletNo.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        '
        'mcbPalletNo.NestedRadGridView
        '
        Me.mcbPalletNo.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbPalletNo.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.mcbPalletNo.EditorControl.ForeColor = System.Drawing.SystemColors.ControlText
        Me.mcbPalletNo.EditorControl.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.mcbPalletNo.EditorControl.MasterTemplate.AllowAddNewRow = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.AllowCellContextMenu = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.AllowColumnChooser = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.EnableGrouping = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.ShowFilteringRow = False
        Me.mcbPalletNo.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.mcbPalletNo.EditorControl.Name = "NestedRadGridView"
        Me.mcbPalletNo.EditorControl.ReadOnly = True
        Me.mcbPalletNo.EditorControl.ShowGroupPanel = False
        Me.mcbPalletNo.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbPalletNo.EditorControl.TabIndex = 0
        Me.mcbPalletNo.Location = New System.Drawing.Point(105, 96)
        Me.mcbPalletNo.Name = "mcbPalletNo"
        Me.mcbPalletNo.NullText = "-- Select Pallet No. --"
        Me.mcbPalletNo.Size = New System.Drawing.Size(148, 24)
        Me.mcbPalletNo.TabIndex = 33
        Me.mcbPalletNo.TabStop = False
        Me.mcbPalletNo.Text = "-- Select Pallet No. --"
        '
        'RadLabel15
        '
        Me.RadLabel15.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel15.Font = New System.Drawing.Font("Segoe UI", 8.25!)
        Me.RadLabel15.Location = New System.Drawing.Point(19, 99)
        Me.RadLabel15.Name = "RadLabel15"
        Me.RadLabel15.Size = New System.Drawing.Size(80, 18)
        Me.RadLabel15.TabIndex = 38
        Me.RadLabel15.Text = "Pallet Number:"
        Me.RadLabel15.ThemeName = "Office2013Light"
        '
        'chkEnablePalletNo
        '
        Me.chkEnablePalletNo.Location = New System.Drawing.Point(105, 72)
        Me.chkEnablePalletNo.Name = "chkEnablePalletNo"
        Me.chkEnablePalletNo.Size = New System.Drawing.Size(108, 18)
        Me.chkEnablePalletNo.TabIndex = 43
        Me.chkEnablePalletNo.Text = "Enable Pallet No."
        '
        'frmAddPackingList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1235, 940)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.panelPath)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadCollapsiblePanel1)
        Me.Name = "frmAddPackingList"
        Me.ShowIcon = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Packing List"
        Me.RadCollapsiblePanel1.PanelContainer.ResumeLayout(False)
        Me.RadCollapsiblePanel1.PanelContainer.PerformLayout()
        CType(Me.RadCollapsiblePanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadCollapsiblePanel1.ResumeLayout(False)
        CType(Me.txtID, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.lblLabel, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.panelPath, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelPath.ResumeLayout(False)
        Me.panelPath.PerformLayout()
        CType(Me.lblPath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bePath, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletSizePreset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBoxSizePreset.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBoxSizePreset.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbBoxSizePreset, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddPalletType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ddBoxType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbPalletNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkEnablePalletNo, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents cbbLoad As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents cbbUpload As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents bwSave As System.ComponentModel.BackgroundWorker
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents txtID As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents panelPath As Telerik.WinControls.UI.RadPanel
    Friend WithEvents lblPath As Telerik.WinControls.UI.RadLabel
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents bePath As Telerik.WinControls.UI.RadBrowseEditor
    Friend WithEvents mcbPalletSizePreset As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbBoxSizePreset As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel12 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents ddPalletType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents ddBoxType As Telerik.WinControls.UI.RadDropDownList
    Friend WithEvents RadLabel13 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel14 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbPalletNo As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadLabel15 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents chkEnablePalletNo As Telerik.WinControls.UI.RadCheckBox
End Class

