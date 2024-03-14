<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmFFCKanban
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFFCKanban))
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition3 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        Me.txtCustomerCode = New Telerik.WinControls.UI.RadTextBox()
        Me.qrImage = New Gma.QrCodeNet.Encoding.Windows.Forms.QrCodeImgControl()
        Me.txtCustomer = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel12 = New Telerik.WinControls.UI.RadLabel()
        Me.txtLength = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel13 = New Telerik.WinControls.UI.RadLabel()
        Me.txtColor = New Telerik.WinControls.UI.RadTextBox()
        Me.txtMT2 = New Telerik.WinControls.UI.RadTextBox()
        Me.txtMT1 = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel14 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel15 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPartname = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        Me.txtCustomerPartNo = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.txtModelName = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.mcbItemCode = New Telerik.WinControls.UI.RadMultiColumnComboBox()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadLabelElement3 = New Telerik.WinControls.UI.RadLabelElement()
        Me.lePermission = New Telerik.WinControls.UI.RadLabelElement()
        Me.CommandBarSeparator4 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.RadProgressBarElement1 = New Telerik.WinControls.UI.RadProgressBarElement()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbRefresh = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator1 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbAddRecord = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDelete = New Telerik.WinControls.UI.CommandBarButton()
        Me.CommandBarSeparator3 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbddOptions = New Telerik.WinControls.UI.CommandBarDropDownButton()
        Me.miEnableFiltering = New Telerik.WinControls.UI.RadMenuItem()
        Me.miEnableGrouping = New Telerik.WinControls.UI.RadMenuItem()
        Me.CommandBarSeparator2 = New Telerik.WinControls.UI.CommandBarSeparator()
        Me.cbbClearSelection = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbAddToPrinting = New Telerik.WinControls.UI.CommandBarButton()
        Me.bwLoadData = New System.ComponentModel.BackgroundWorker()
        Me.bwOperation = New System.ComponentModel.BackgroundWorker()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.RadSplitContainer1 = New Telerik.WinControls.UI.RadSplitContainer()
        Me.SplitPanel1 = New Telerik.WinControls.UI.SplitPanel()
        Me.SplitPanel2 = New Telerik.WinControls.UI.SplitPanel()
        Me.gvForPrint = New Telerik.WinControls.UI.RadGridView()
        Me.RadStatusStrip2 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.radLabelElement2 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountForPrint = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadCommandBar2 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.commandBarLabel1 = New Telerik.WinControls.UI.CommandBarLabel()
        Me.cbddReportType = New Telerik.WinControls.UI.CommandBarDropDownList()
        Me.cbbViewReport = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDeleteSelected = New Telerik.WinControls.UI.CommandBarButton()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.qrImage, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLength, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtColor, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMT2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtMT1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartname, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomerPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtModelName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode.EditorControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.mcbItemCode.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadSplitContainer1.SuspendLayout()
        CType(Me.SplitPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitPanel1.SuspendLayout()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitPanel2.SuspendLayout()
        CType(Me.gvForPrint, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvForPrint.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadPanel1
        '
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.txtCustomerCode)
        Me.RadPanel1.Controls.Add(Me.qrImage)
        Me.RadPanel1.Controls.Add(Me.txtCustomer)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.RadLabel12)
        Me.RadPanel1.Controls.Add(Me.txtLength)
        Me.RadPanel1.Controls.Add(Me.RadLabel13)
        Me.RadPanel1.Controls.Add(Me.txtColor)
        Me.RadPanel1.Controls.Add(Me.txtMT2)
        Me.RadPanel1.Controls.Add(Me.txtMT1)
        Me.RadPanel1.Controls.Add(Me.RadLabel14)
        Me.RadPanel1.Controls.Add(Me.RadLabel15)
        Me.RadPanel1.Controls.Add(Me.txtPartname)
        Me.RadPanel1.Controls.Add(Me.RadLabel11)
        Me.RadPanel1.Controls.Add(Me.txtCustomerPartNo)
        Me.RadPanel1.Controls.Add(Me.RadLabel10)
        Me.RadPanel1.Controls.Add(Me.txtModelName)
        Me.RadPanel1.Controls.Add(Me.RadLabel8)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.mcbItemCode)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 0)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(825, 172)
        Me.RadPanel1.TabIndex = 0
        '
        'txtCustomerCode
        '
        Me.txtCustomerCode.Enabled = False
        Me.txtCustomerCode.Location = New System.Drawing.Point(674, 105)
        Me.txtCustomerCode.Name = "txtCustomerCode"
        Me.txtCustomerCode.ReadOnly = True
        Me.txtCustomerCode.Size = New System.Drawing.Size(71, 24)
        Me.txtCustomerCode.TabIndex = 41
        Me.txtCustomerCode.Visible = False
        '
        'qrImage
        '
        Me.qrImage.ErrorCorrectLevel = Gma.QrCodeNet.Encoding.ErrorCorrectionLevel.M
        Me.qrImage.Image = CType(resources.GetObject("qrImage.Image"), System.Drawing.Image)
        Me.qrImage.Location = New System.Drawing.Point(674, 72)
        Me.qrImage.Name = "qrImage"
        Me.qrImage.QuietZoneModule = Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two
        Me.qrImage.Size = New System.Drawing.Size(29, 15)
        Me.qrImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.qrImage.TabIndex = 40
        Me.qrImage.TabStop = False
        Me.qrImage.Visible = False
        '
        'txtCustomer
        '
        Me.txtCustomer.Enabled = False
        Me.txtCustomer.Location = New System.Drawing.Point(120, 130)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.ReadOnly = True
        Me.txtCustomer.Size = New System.Drawing.Size(305, 24)
        Me.txtCustomer.TabIndex = 4
        '
        'RadLabel2
        '
        Me.RadLabel2.Location = New System.Drawing.Point(57, 133)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel2.TabIndex = 39
        Me.RadLabel2.Text = "Customer:"
        '
        'RadLabel12
        '
        Me.RadLabel12.ForeColor = System.Drawing.Color.Black
        Me.RadLabel12.Location = New System.Drawing.Point(482, 106)
        Me.RadLabel12.Name = "RadLabel12"
        Me.RadLabel12.Size = New System.Drawing.Size(43, 18)
        Me.RadLabel12.TabIndex = 37
        Me.RadLabel12.Text = "Length:"
        '
        'txtLength
        '
        Me.txtLength.Location = New System.Drawing.Point(531, 103)
        Me.txtLength.Name = "txtLength"
        Me.txtLength.Size = New System.Drawing.Size(75, 24)
        Me.txtLength.TabIndex = 8
        '
        'RadLabel13
        '
        Me.RadLabel13.ForeColor = System.Drawing.Color.Black
        Me.RadLabel13.Location = New System.Drawing.Point(442, 76)
        Me.RadLabel13.Name = "RadLabel13"
        Me.RadLabel13.Size = New System.Drawing.Size(83, 18)
        Me.RadLabel13.TabIndex = 36
        Me.RadLabel13.Text = "Leadwire Color:"
        '
        'txtColor
        '
        Me.txtColor.Location = New System.Drawing.Point(531, 72)
        Me.txtColor.Name = "txtColor"
        Me.txtColor.Size = New System.Drawing.Size(37, 24)
        Me.txtColor.TabIndex = 7
        '
        'txtMT2
        '
        Me.txtMT2.Location = New System.Drawing.Point(531, 40)
        Me.txtMT2.Name = "txtMT2"
        Me.txtMT2.Size = New System.Drawing.Size(37, 24)
        Me.txtMT2.TabIndex = 6
        '
        'txtMT1
        '
        Me.txtMT1.Location = New System.Drawing.Point(531, 10)
        Me.txtMT1.Name = "txtMT1"
        Me.txtMT1.Size = New System.Drawing.Size(37, 24)
        Me.txtMT1.TabIndex = 5
        '
        'RadLabel14
        '
        Me.RadLabel14.ForeColor = System.Drawing.Color.Black
        Me.RadLabel14.Location = New System.Drawing.Point(494, 44)
        Me.RadLabel14.Name = "RadLabel14"
        Me.RadLabel14.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel14.TabIndex = 35
        Me.RadLabel14.Text = "MT2:"
        '
        'RadLabel15
        '
        Me.RadLabel15.ForeColor = System.Drawing.Color.Black
        Me.RadLabel15.Location = New System.Drawing.Point(494, 13)
        Me.RadLabel15.Name = "RadLabel15"
        Me.RadLabel15.Size = New System.Drawing.Size(31, 18)
        Me.RadLabel15.TabIndex = 34
        Me.RadLabel15.Text = "MT1:"
        '
        'txtPartname
        '
        Me.txtPartname.Enabled = False
        Me.txtPartname.Location = New System.Drawing.Point(120, 100)
        Me.txtPartname.Name = "txtPartname"
        Me.txtPartname.ReadOnly = True
        Me.txtPartname.Size = New System.Drawing.Size(305, 24)
        Me.txtPartname.TabIndex = 3
        '
        'RadLabel11
        '
        Me.RadLabel11.Location = New System.Drawing.Point(52, 104)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(62, 18)
        Me.RadLabel11.TabIndex = 29
        Me.RadLabel11.Text = "Part Name:"
        '
        'txtCustomerPartNo
        '
        Me.txtCustomerPartNo.Enabled = False
        Me.txtCustomerPartNo.Location = New System.Drawing.Point(120, 70)
        Me.txtCustomerPartNo.Name = "txtCustomerPartNo"
        Me.txtCustomerPartNo.ReadOnly = True
        Me.txtCustomerPartNo.Size = New System.Drawing.Size(305, 24)
        Me.txtCustomerPartNo.TabIndex = 2
        '
        'RadLabel10
        '
        Me.RadLabel10.Location = New System.Drawing.Point(13, 73)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(101, 18)
        Me.RadLabel10.TabIndex = 27
        Me.RadLabel10.Text = "Customer Part No.:"
        '
        'txtModelName
        '
        Me.txtModelName.Enabled = False
        Me.txtModelName.Location = New System.Drawing.Point(120, 39)
        Me.txtModelName.Name = "txtModelName"
        Me.txtModelName.ReadOnly = True
        Me.txtModelName.Size = New System.Drawing.Size(305, 24)
        Me.txtModelName.TabIndex = 1
        '
        'RadLabel8
        '
        Me.RadLabel8.Location = New System.Drawing.Point(40, 43)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(74, 18)
        Me.RadLabel8.TabIndex = 25
        Me.RadLabel8.Text = "Model Name:"
        '
        'RadLabel1
        '
        Me.RadLabel1.Location = New System.Drawing.Point(53, 12)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(61, 18)
        Me.RadLabel1.TabIndex = 5
        Me.RadLabel1.Text = "Item Code:"
        '
        'mcbItemCode
        '
        '
        'mcbItemCode.NestedRadGridView
        '
        Me.mcbItemCode.EditorControl.BackColor = System.Drawing.SystemColors.Window
        Me.mcbItemCode.EditorControl.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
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
        Me.mcbItemCode.EditorControl.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.mcbItemCode.EditorControl.Name = "NestedRadGridView"
        Me.mcbItemCode.EditorControl.ReadOnly = True
        Me.mcbItemCode.EditorControl.ShowGroupPanel = False
        Me.mcbItemCode.EditorControl.Size = New System.Drawing.Size(240, 150)
        Me.mcbItemCode.EditorControl.TabIndex = 0
        Me.mcbItemCode.Location = New System.Drawing.Point(120, 10)
        Me.mcbItemCode.Name = "mcbItemCode"
        Me.mcbItemCode.Size = New System.Drawing.Size(305, 24)
        Me.mcbItemCode.TabIndex = 0
        Me.mcbItemCode.TabStop = False
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec, Me.RadLabelElement3, Me.lePermission, Me.CommandBarSeparator4, Me.RadProgressBarElement1})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 759)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(825, 24)
        Me.RadStatusStrip1.TabIndex = 1
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Number of Record(s):"
        Me.RadLabelElement1.TextWrap = True
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, True)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        '
        'RadLabelElement3
        '
        Me.RadLabelElement3.Name = "RadLabelElement3"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement3, False)
        Me.RadLabelElement3.Text = "Permission:"
        Me.RadLabelElement3.TextWrap = True
        '
        'lePermission
        '
        Me.lePermission.Name = "lePermission"
        Me.RadStatusStrip1.SetSpring(Me.lePermission, False)
        Me.lePermission.Text = "lePermission"
        Me.lePermission.TextWrap = True
        '
        'CommandBarSeparator4
        '
        Me.CommandBarSeparator4.Name = "CommandBarSeparator4"
        Me.RadStatusStrip1.SetSpring(Me.CommandBarSeparator4, False)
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
        Me.gvData.Location = New System.Drawing.Point(0, 230)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(825, 529)
        Me.gvData.TabIndex = 2
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 172)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(825, 58)
        Me.RadCommandBar1.TabIndex = 4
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
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbRefresh, Me.CommandBarSeparator1, Me.cbbAddRecord, Me.cbbDelete, Me.CommandBarSeparator3, Me.cbddOptions, Me.CommandBarSeparator2, Me.cbbClearSelection, Me.cbbAddToPrinting})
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
        'cbbAddRecord
        '
        Me.cbbAddRecord.AutoSize = False
        Me.cbbAddRecord.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbAddRecord.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAddRecord.DisplayName = "Add Record"
        Me.cbbAddRecord.DrawText = True
        Me.cbbAddRecord.Image = CType(resources.GetObject("cbbAddRecord.Image"), System.Drawing.Image)
        Me.cbbAddRecord.Name = "cbbAddRecord"
        Me.cbbAddRecord.Text = "Add Record"
        Me.cbbAddRecord.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbAddRecord.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbAddRecord.UseCompatibleTextRendering = False
        '
        'cbbDelete
        '
        Me.cbbDelete.AutoSize = False
        Me.cbbDelete.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbbDelete.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDelete.DisplayName = "Delete Record"
        Me.cbbDelete.DrawText = True
        Me.cbbDelete.Image = CType(resources.GetObject("cbbDelete.Image"), System.Drawing.Image)
        Me.cbbDelete.Name = "cbbDelete"
        Me.cbbDelete.Text = "Delete Record"
        Me.cbbDelete.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbbDelete.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDelete.UseCompatibleTextRendering = False
        '
        'CommandBarSeparator3
        '
        Me.CommandBarSeparator3.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator3.DisplayName = "Separator 2"
        Me.CommandBarSeparator3.Name = "CommandBarSeparator3"
        Me.CommandBarSeparator3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarSeparator3.UseCompatibleTextRendering = False
        Me.CommandBarSeparator3.VisibleInOverflowMenu = False
        '
        'cbddOptions
        '
        Me.cbddOptions.AutoSize = False
        Me.cbddOptions.Bounds = New System.Drawing.Rectangle(0, 0, 79, 52)
        Me.cbddOptions.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbddOptions.DisplayName = "Options"
        Me.cbddOptions.DrawText = True
        Me.cbddOptions.Image = CType(resources.GetObject("cbddOptions.Image"), System.Drawing.Image)
        Me.cbddOptions.Items.AddRange(New Telerik.WinControls.RadItem() {Me.miEnableFiltering, Me.miEnableGrouping})
        Me.cbddOptions.Name = "cbddOptions"
        Me.cbddOptions.Text = "Options"
        Me.cbddOptions.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        Me.cbddOptions.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbddOptions.UseCompatibleTextRendering = False
        '
        'miEnableFiltering
        '
        Me.miEnableFiltering.CheckOnClick = True
        Me.miEnableFiltering.Name = "miEnableFiltering"
        Me.miEnableFiltering.Text = "Enable Filtering"
        '
        'miEnableGrouping
        '
        Me.miEnableGrouping.CheckOnClick = True
        Me.miEnableGrouping.Name = "miEnableGrouping"
        Me.miEnableGrouping.Text = "Enable Grouping"
        '
        'CommandBarSeparator2
        '
        Me.CommandBarSeparator2.DisplayName = "Separator 3"
        Me.CommandBarSeparator2.Name = "CommandBarSeparator2"
        Me.CommandBarSeparator2.VisibleInOverflowMenu = False
        '
        'cbbClearSelection
        '
        Me.cbbClearSelection.DisplayName = "Clear Selection"
        Me.cbbClearSelection.DrawText = True
        Me.cbbClearSelection.Image = CType(resources.GetObject("cbbClearSelection.Image"), System.Drawing.Image)
        Me.cbbClearSelection.Name = "cbbClearSelection"
        Me.cbbClearSelection.Text = "Clear Selection"
        Me.cbbClearSelection.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbAddToPrinting
        '
        Me.cbbAddToPrinting.DisplayName = "Add to Printing"
        Me.cbbAddToPrinting.DrawText = True
        Me.cbbAddToPrinting.Image = CType(resources.GetObject("cbbAddToPrinting.Image"), System.Drawing.Image)
        Me.cbbAddToPrinting.Name = "cbbAddToPrinting"
        Me.cbbAddToPrinting.Text = "Add to Printing"
        Me.cbbAddToPrinting.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'bwLoadData
        '
        Me.bwLoadData.WorkerReportsProgress = True
        '
        'bwOperation
        '
        Me.bwOperation.WorkerReportsProgress = True
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'RadSplitContainer1
        '
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel1)
        Me.RadSplitContainer1.Controls.Add(Me.SplitPanel2)
        Me.RadSplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RadSplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.RadSplitContainer1.Name = "RadSplitContainer1"
        '
        '
        '
        Me.RadSplitContainer1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.RadSplitContainer1.Size = New System.Drawing.Size(1416, 783)
        Me.RadSplitContainer1.SplitterWidth = 8
        Me.RadSplitContainer1.TabIndex = 0
        Me.RadSplitContainer1.TabStop = False
        '
        'SplitPanel1
        '
        Me.SplitPanel1.Controls.Add(Me.gvData)
        Me.SplitPanel1.Controls.Add(Me.RadStatusStrip1)
        Me.SplitPanel1.Controls.Add(Me.RadCommandBar1)
        Me.SplitPanel1.Controls.Add(Me.RadPanel1)
        Me.SplitPanel1.Location = New System.Drawing.Point(0, 0)
        Me.SplitPanel1.Name = "SplitPanel1"
        '
        '
        '
        Me.SplitPanel1.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel1.Size = New System.Drawing.Size(825, 783)
        Me.SplitPanel1.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(0.0859375!, 0!)
        Me.SplitPanel1.SizeInfo.SplitterCorrection = New System.Drawing.Size(-33, 0)
        Me.SplitPanel1.TabIndex = 0
        Me.SplitPanel1.TabStop = False
        Me.SplitPanel1.Text = "SplitPanel1"
        '
        'SplitPanel2
        '
        Me.SplitPanel2.Controls.Add(Me.gvForPrint)
        Me.SplitPanel2.Controls.Add(Me.RadStatusStrip2)
        Me.SplitPanel2.Controls.Add(Me.RadCommandBar2)
        Me.SplitPanel2.Location = New System.Drawing.Point(833, 0)
        Me.SplitPanel2.Name = "SplitPanel2"
        '
        '
        '
        Me.SplitPanel2.RootElement.MinSize = New System.Drawing.Size(25, 25)
        Me.SplitPanel2.Size = New System.Drawing.Size(583, 783)
        Me.SplitPanel2.SizeInfo.AutoSizeScale = New System.Drawing.SizeF(-0.0859375!, 0!)
        Me.SplitPanel2.SizeInfo.SplitterCorrection = New System.Drawing.Size(33, 0)
        Me.SplitPanel2.TabIndex = 1
        Me.SplitPanel2.TabStop = False
        Me.SplitPanel2.Text = "SplitPanel2"
        '
        'gvForPrint
        '
        Me.gvForPrint.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvForPrint.Location = New System.Drawing.Point(0, 31)
        '
        '
        '
        Me.gvForPrint.MasterTemplate.ViewDefinition = TableViewDefinition3
        Me.gvForPrint.Name = "gvForPrint"
        Me.gvForPrint.Size = New System.Drawing.Size(583, 728)
        Me.gvForPrint.TabIndex = 6
        '
        'RadStatusStrip2
        '
        Me.RadStatusStrip2.Items.AddRange(New Telerik.WinControls.RadItem() {Me.radLabelElement2, Me.leCountForPrint})
        Me.RadStatusStrip2.Location = New System.Drawing.Point(0, 759)
        Me.RadStatusStrip2.Name = "RadStatusStrip2"
        Me.RadStatusStrip2.Size = New System.Drawing.Size(583, 24)
        Me.RadStatusStrip2.TabIndex = 5
        '
        'radLabelElement2
        '
        Me.radLabelElement2.Name = "radLabelElement2"
        Me.RadStatusStrip2.SetSpring(Me.radLabelElement2, False)
        Me.radLabelElement2.Text = "Records Found:"
        Me.radLabelElement2.TextWrap = True
        Me.radLabelElement2.UseCompatibleTextRendering = False
        '
        'leCountForPrint
        '
        Me.leCountForPrint.Name = "leCountForPrint"
        Me.RadStatusStrip2.SetSpring(Me.leCountForPrint, False)
        Me.leCountForPrint.Text = "0"
        Me.leCountForPrint.TextWrap = True
        Me.leCountForPrint.UseCompatibleTextRendering = False
        '
        'RadCommandBar2
        '
        Me.RadCommandBar2.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar2.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar2.Name = "RadCommandBar2"
        Me.RadCommandBar2.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement2})
        Me.RadCommandBar2.Size = New System.Drawing.Size(583, 31)
        Me.RadCommandBar2.TabIndex = 4
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement2.Name = "commandBarRowElement1"
        Me.CommandBarRowElement2.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement2})
        Me.CommandBarRowElement2.Text = ""
        Me.CommandBarRowElement2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarRowElement2.UseCompatibleTextRendering = False
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement2.DisplayName = "commandBarStripElement1"
        Me.CommandBarStripElement2.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.commandBarLabel1, Me.cbddReportType, Me.cbbViewReport, Me.cbbDeleteSelected})
        Me.CommandBarStripElement2.Name = "commandBarStripElement1"
        '
        '
        '
        Me.CommandBarStripElement2.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Visible
        Me.CommandBarStripElement2.StretchHorizontally = True
        Me.CommandBarStripElement2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.CommandBarStripElement2.UseCompatibleTextRendering = False
        CType(Me.CommandBarStripElement2.GetChildAt(2), Telerik.WinControls.UI.RadCommandBarOverflowButton).Visibility = Telerik.WinControls.ElementVisibility.Visible
        '
        'commandBarLabel1
        '
        Me.commandBarLabel1.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.commandBarLabel1.DisplayName = "commandBarLabel1"
        Me.commandBarLabel1.Name = "commandBarLabel1"
        Me.commandBarLabel1.Text = "Report Type:"
        Me.commandBarLabel1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.commandBarLabel1.UseCompatibleTextRendering = False
        '
        'cbddReportType
        '
        Me.cbddReportType.AutoSize = False
        Me.cbddReportType.Bounds = New System.Drawing.Rectangle(0, 0, 180, 24)
        Me.cbddReportType.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbddReportType.DisplayName = "commandBarDropDownList1"
        Me.cbddReportType.DropDownAnimationEnabled = True
        Me.cbddReportType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "FFC"
        RadListDataItem2.Text = "EXPORT"
        RadListDataItem3.Text = "TERMINAL CRIMPING"
        Me.cbddReportType.Items.Add(RadListDataItem1)
        Me.cbddReportType.Items.Add(RadListDataItem2)
        Me.cbddReportType.Items.Add(RadListDataItem3)
        Me.cbddReportType.Name = "cbddReportType"
        Me.cbddReportType.Text = "FFC"
        Me.cbddReportType.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbddReportType.UseCompatibleTextRendering = False
        '
        'cbbViewReport
        '
        Me.cbbViewReport.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbViewReport.DisplayName = "commandBarButton1"
        Me.cbbViewReport.DrawText = True
        Me.cbbViewReport.Image = CType(resources.GetObject("cbbViewReport.Image"), System.Drawing.Image)
        Me.cbbViewReport.Name = "cbbViewReport"
        Me.cbbViewReport.Text = "View Report"
        Me.cbbViewReport.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.cbbViewReport.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbViewReport.UseCompatibleTextRendering = False
        '
        'cbbDeleteSelected
        '
        Me.cbbDeleteSelected.DisabledTextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDeleteSelected.DisplayName = "commandBarButton1"
        Me.cbbDeleteSelected.DrawText = True
        Me.cbbDeleteSelected.Image = CType(resources.GetObject("cbbDeleteSelected.Image"), System.Drawing.Image)
        Me.cbbDeleteSelected.Name = "cbbDeleteSelected"
        Me.cbbDeleteSelected.Text = "Delete Selected"
        Me.cbbDeleteSelected.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.cbbDeleteSelected.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SystemDefault
        Me.cbbDeleteSelected.UseCompatibleTextRendering = False
        '
        'frmFFCKanban
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1416, 783)
        Me.Controls.Add(Me.RadSplitContainer1)
        Me.Name = "frmFFCKanban"
        Me.ShowIcon = False
        Me.Text = "FFC Lot Control"
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.qrImage, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel12, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLength, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel13, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtColor, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMT2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtMT1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel14, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartname, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomerPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtModelName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode.EditorControl.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode.EditorControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.mcbItemCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadSplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadSplitContainer1.ResumeLayout(False)
        CType(Me.SplitPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitPanel1.ResumeLayout(False)
        Me.SplitPanel1.PerformLayout()
        CType(Me.SplitPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitPanel2.ResumeLayout(False)
        Me.SplitPanel2.PerformLayout()
        CType(Me.gvForPrint.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvForPrint, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents mcbItemCode As Telerik.WinControls.UI.RadMultiColumnComboBox
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbRefresh As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator1 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbAddRecord As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDelete As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents CommandBarSeparator3 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbddOptions As Telerik.WinControls.UI.CommandBarDropDownButton
    Friend WithEvents bwLoadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents bwOperation As System.ComponentModel.BackgroundWorker
    Friend WithEvents RadLabelElement3 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents lePermission As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents CommandBarSeparator4 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents RadProgressBarElement1 As Telerik.WinControls.UI.RadProgressBarElement
    Friend WithEvents miEnableFiltering As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents miEnableGrouping As Telerik.WinControls.UI.RadMenuItem
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents txtPartname As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtCustomerPartNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtModelName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Private WithEvents RadLabel12 As Telerik.WinControls.UI.RadLabel
    Private WithEvents txtLength As Telerik.WinControls.UI.RadTextBox
    Private WithEvents RadLabel13 As Telerik.WinControls.UI.RadLabel
    Private WithEvents txtColor As Telerik.WinControls.UI.RadTextBox
    Private WithEvents txtMT2 As Telerik.WinControls.UI.RadTextBox
    Private WithEvents txtMT1 As Telerik.WinControls.UI.RadTextBox
    Private WithEvents RadLabel14 As Telerik.WinControls.UI.RadLabel
    Private WithEvents RadLabel15 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadSplitContainer1 As Telerik.WinControls.UI.RadSplitContainer
    Friend WithEvents SplitPanel1 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents SplitPanel2 As Telerik.WinControls.UI.SplitPanel
    Friend WithEvents txtCustomer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents CommandBarSeparator2 As Telerik.WinControls.UI.CommandBarSeparator
    Friend WithEvents cbbClearSelection As Telerik.WinControls.UI.CommandBarButton
    Private WithEvents RadStatusStrip2 As Telerik.WinControls.UI.RadStatusStrip
    Private WithEvents radLabelElement2 As Telerik.WinControls.UI.RadLabelElement
    Private WithEvents leCountForPrint As Telerik.WinControls.UI.RadLabelElement
    Private WithEvents RadCommandBar2 As Telerik.WinControls.UI.RadCommandBar
    Private WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Private WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Private WithEvents commandBarLabel1 As Telerik.WinControls.UI.CommandBarLabel
    Private WithEvents cbddReportType As Telerik.WinControls.UI.CommandBarDropDownList
    Private WithEvents cbbViewReport As Telerik.WinControls.UI.CommandBarButton
    Private WithEvents cbbDeleteSelected As Telerik.WinControls.UI.CommandBarButton
    Private WithEvents gvForPrint As Telerik.WinControls.UI.RadGridView
    Friend WithEvents cbbAddToPrinting As Telerik.WinControls.UI.CommandBarButton
    Private WithEvents qrImage As Gma.QrCodeNet.Encoding.Windows.Forms.QrCodeImgControl
    Friend WithEvents txtCustomerCode As Telerik.WinControls.UI.RadTextBox
End Class

