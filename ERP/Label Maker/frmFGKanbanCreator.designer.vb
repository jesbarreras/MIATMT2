<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmFGKanbanCreator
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmFGKanbanCreator))
        Dim TableViewDefinition1 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim TableViewDefinition2 As Telerik.WinControls.UI.TableViewDefinition = New Telerik.WinControls.UI.TableViewDefinition()
        Dim RadListDataItem1 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem2 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem3 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem4 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem5 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Dim RadListDataItem6 As Telerik.WinControls.UI.RadListDataItem = New Telerik.WinControls.UI.RadListDataItem()
        Me.RadCommandBar2 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement2 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement2 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.cbbAdd = New Telerik.WinControls.UI.CommandBarButton()
        Me.txtFSIBCustomerCode = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel11 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel8 = New Telerik.WinControls.UI.RadLabel()
        Me.txtFeapPartNo = New Telerik.WinControls.UI.RadTextBox()
        Me.txtRemarks = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel10 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPurpose = New Telerik.WinControls.UI.RadTextBox()
        Me.txtQuantity = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPONumber = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel7 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel9 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel6 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel5 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPartition = New Telerik.WinControls.UI.RadTextBox()
        Me.txtSRCLine = New Telerik.WinControls.UI.RadTextBox()
        Me.txtLocation = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel4 = New Telerik.WinControls.UI.RadLabel()
        Me.txtPartName = New Telerik.WinControls.UI.RadTextBox()
        Me.btnAddToList = New Telerik.WinControls.UI.RadButton()
        Me.txtCustomerCode = New Telerik.WinControls.UI.RadTextBox()
        Me.txtCustomer = New Telerik.WinControls.UI.RadTextBox()
        Me.txtPartNo = New Telerik.WinControls.UI.RadTextBox()
        Me.RadLabel3 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel2 = New Telerik.WinControls.UI.RadLabel()
        Me.RadLabel1 = New Telerik.WinControls.UI.RadLabel()
        Me.gvMasterlist = New Telerik.WinControls.UI.RadGridView()
        Me.gvData = New Telerik.WinControls.UI.RadGridView()
        Me.RadStatusStrip1 = New Telerik.WinControls.UI.RadStatusStrip()
        Me.RadLabelElement1 = New Telerik.WinControls.UI.RadLabelElement()
        Me.leCountRec = New Telerik.WinControls.UI.RadLabelElement()
        Me.RadCommandBar1 = New Telerik.WinControls.UI.RadCommandBar()
        Me.CommandBarRowElement1 = New Telerik.WinControls.UI.CommandBarRowElement()
        Me.CommandBarStripElement1 = New Telerik.WinControls.UI.CommandBarStripElement()
        Me.CommandBarLabel1 = New Telerik.WinControls.UI.CommandBarLabel()
        Me.cbddKanbanType = New Telerik.WinControls.UI.CommandBarDropDownList()
        Me.cbhPOBase = New Telerik.WinControls.UI.CommandBarHostItem()
        Me.CommandBarLabel2 = New Telerik.WinControls.UI.CommandBarLabel()
        Me.cbbCreateQr = New Telerik.WinControls.UI.CommandBarButton()
        Me.cbbDeleteRow = New Telerik.WinControls.UI.CommandBarButton()
        Me.bwLoadData = New System.ComponentModel.BackgroundWorker()
        Me.qrCode = New Gma.QrCodeNet.Encoding.Windows.Forms.QrCodeImgControl()
        Me.RadPanel1 = New Telerik.WinControls.UI.RadPanel()
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFSIBCustomerCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtFeapPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPurpose, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPONumber, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartition, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtSRCLine, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtLocation, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAddToList, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPartNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvMasterlist, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvMasterlist.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.qrCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.RadPanel1.SuspendLayout()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadCommandBar2
        '
        Me.RadCommandBar2.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar2.Location = New System.Drawing.Point(0, 0)
        Me.RadCommandBar2.Name = "RadCommandBar2"
        Me.RadCommandBar2.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement2})
        Me.RadCommandBar2.Size = New System.Drawing.Size(1197, 56)
        Me.RadCommandBar2.TabIndex = 18
        '
        'CommandBarRowElement2
        '
        Me.CommandBarRowElement2.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement2.Name = "CommandBarRowElement2"
        Me.CommandBarRowElement2.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement2})
        '
        'CommandBarStripElement2
        '
        Me.CommandBarStripElement2.DisplayName = "CommandBarStripElement2"
        Me.CommandBarStripElement2.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.cbbAdd})
        Me.CommandBarStripElement2.Name = "CommandBarStripElement2"
        '
        '
        '
        Me.CommandBarStripElement2.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Hidden
        Me.CommandBarStripElement2.StretchHorizontally = True
        CType(Me.CommandBarStripElement2.GetChildAt(2), Telerik.WinControls.UI.RadCommandBarOverflowButton).Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'cbbAdd
        '
        Me.cbbAdd.DisplayName = "CommandBarButton1"
        Me.cbbAdd.DrawText = True
        Me.cbbAdd.Image = CType(resources.GetObject("cbbAdd.Image"), System.Drawing.Image)
        Me.cbbAdd.Name = "cbbAdd"
        Me.cbbAdd.Text = "Add Record"
        Me.cbbAdd.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        '
        'txtFSIBCustomerCode
        '
        Me.txtFSIBCustomerCode.Location = New System.Drawing.Point(919, 318)
        Me.txtFSIBCustomerCode.Name = "txtFSIBCustomerCode"
        Me.txtFSIBCustomerCode.Size = New System.Drawing.Size(37, 24)
        Me.txtFSIBCustomerCode.TabIndex = 48
        Me.txtFSIBCustomerCode.Visible = False
        '
        'RadLabel11
        '
        Me.RadLabel11.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel11.Location = New System.Drawing.Point(871, 282)
        Me.RadLabel11.Name = "RadLabel11"
        Me.RadLabel11.Size = New System.Drawing.Size(51, 18)
        Me.RadLabel11.TabIndex = 47
        Me.RadLabel11.Text = "Remarks:"
        '
        'RadLabel8
        '
        Me.RadLabel8.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel8.Location = New System.Drawing.Point(846, 48)
        Me.RadLabel8.Name = "RadLabel8"
        Me.RadLabel8.Size = New System.Drawing.Size(75, 18)
        Me.RadLabel8.TabIndex = 20
        Me.RadLabel8.Text = "FEAP Part No:"
        '
        'txtFeapPartNo
        '
        Me.txtFeapPartNo.Enabled = False
        Me.txtFeapPartNo.Location = New System.Drawing.Point(928, 46)
        Me.txtFeapPartNo.Name = "txtFeapPartNo"
        Me.txtFeapPartNo.Size = New System.Drawing.Size(231, 24)
        Me.txtFeapPartNo.TabIndex = 1
        '
        'txtRemarks
        '
        Me.txtRemarks.Enabled = False
        Me.txtRemarks.Location = New System.Drawing.Point(928, 280)
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New System.Drawing.Size(231, 24)
        Me.txtRemarks.TabIndex = 44
        '
        'RadLabel10
        '
        Me.RadLabel10.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel10.Location = New System.Drawing.Point(854, 256)
        Me.RadLabel10.Name = "RadLabel10"
        Me.RadLabel10.Size = New System.Drawing.Size(68, 18)
        Me.RadLabel10.TabIndex = 46
        Me.RadLabel10.Text = "PO Number:"
        '
        'txtPurpose
        '
        Me.txtPurpose.Enabled = False
        Me.txtPurpose.Location = New System.Drawing.Point(928, 228)
        Me.txtPurpose.Name = "txtPurpose"
        Me.txtPurpose.Size = New System.Drawing.Size(231, 24)
        Me.txtPurpose.TabIndex = 42
        '
        'txtQuantity
        '
        Me.txtQuantity.Location = New System.Drawing.Point(928, 124)
        Me.txtQuantity.Name = "txtQuantity"
        Me.txtQuantity.Size = New System.Drawing.Size(231, 24)
        Me.txtQuantity.TabIndex = 4
        '
        'txtPONumber
        '
        Me.txtPONumber.Enabled = False
        Me.txtPONumber.Location = New System.Drawing.Point(928, 254)
        Me.txtPONumber.Name = "txtPONumber"
        Me.txtPONumber.Size = New System.Drawing.Size(231, 24)
        Me.txtPONumber.TabIndex = 43
        '
        'RadLabel7
        '
        Me.RadLabel7.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel7.Location = New System.Drawing.Point(800, 204)
        Me.RadLabel7.Name = "RadLabel7"
        Me.RadLabel7.Size = New System.Drawing.Size(122, 18)
        Me.RadLabel7.TabIndex = 17
        Me.RadLabel7.Text = "Partition / Machine No:"
        '
        'RadLabel9
        '
        Me.RadLabel9.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel9.Location = New System.Drawing.Point(873, 230)
        Me.RadLabel9.Name = "RadLabel9"
        Me.RadLabel9.Size = New System.Drawing.Size(49, 18)
        Me.RadLabel9.TabIndex = 45
        Me.RadLabel9.Text = "Purpose:"
        '
        'RadLabel6
        '
        Me.RadLabel6.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel6.Location = New System.Drawing.Point(818, 178)
        Me.RadLabel6.Name = "RadLabel6"
        Me.RadLabel6.Size = New System.Drawing.Size(104, 18)
        Me.RadLabel6.TabIndex = 16
        Me.RadLabel6.Text = "SRC Line / FFC Line:"
        '
        'RadLabel5
        '
        Me.RadLabel5.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel5.Location = New System.Drawing.Point(869, 152)
        Me.RadLabel5.Name = "RadLabel5"
        Me.RadLabel5.Size = New System.Drawing.Size(51, 18)
        Me.RadLabel5.TabIndex = 15
        Me.RadLabel5.Text = "Location:"
        '
        'txtPartition
        '
        Me.txtPartition.Enabled = False
        Me.txtPartition.Location = New System.Drawing.Point(928, 202)
        Me.txtPartition.Name = "txtPartition"
        Me.txtPartition.Size = New System.Drawing.Size(231, 24)
        Me.txtPartition.TabIndex = 7
        '
        'txtSRCLine
        '
        Me.txtSRCLine.Enabled = False
        Me.txtSRCLine.Location = New System.Drawing.Point(928, 176)
        Me.txtSRCLine.Name = "txtSRCLine"
        Me.txtSRCLine.Size = New System.Drawing.Size(231, 24)
        Me.txtSRCLine.TabIndex = 6
        '
        'txtLocation
        '
        Me.txtLocation.Enabled = False
        Me.txtLocation.Location = New System.Drawing.Point(928, 150)
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New System.Drawing.Size(231, 24)
        Me.txtLocation.TabIndex = 5
        '
        'RadLabel4
        '
        Me.RadLabel4.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel4.Location = New System.Drawing.Point(864, 73)
        Me.RadLabel4.Name = "RadLabel4"
        Me.RadLabel4.Size = New System.Drawing.Size(56, 18)
        Me.RadLabel4.TabIndex = 11
        Me.RadLabel4.Text = "Partname:"
        '
        'txtPartName
        '
        Me.txtPartName.Enabled = False
        Me.txtPartName.Location = New System.Drawing.Point(928, 72)
        Me.txtPartName.Name = "txtPartName"
        Me.txtPartName.Size = New System.Drawing.Size(231, 24)
        Me.txtPartName.TabIndex = 2
        '
        'btnAddToList
        '
        Me.btnAddToList.Location = New System.Drawing.Point(1049, 316)
        Me.btnAddToList.Name = "btnAddToList"
        Me.btnAddToList.Size = New System.Drawing.Size(110, 24)
        Me.btnAddToList.TabIndex = 9
        Me.btnAddToList.Text = "Add to List"
        '
        'txtCustomerCode
        '
        Me.txtCustomerCode.Location = New System.Drawing.Point(885, 318)
        Me.txtCustomerCode.Name = "txtCustomerCode"
        Me.txtCustomerCode.Size = New System.Drawing.Size(28, 24)
        Me.txtCustomerCode.TabIndex = 8
        Me.txtCustomerCode.Visible = False
        '
        'txtCustomer
        '
        Me.txtCustomer.Enabled = False
        Me.txtCustomer.Location = New System.Drawing.Point(928, 98)
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New System.Drawing.Size(231, 24)
        Me.txtCustomer.TabIndex = 3
        '
        'txtPartNo
        '
        Me.txtPartNo.Enabled = False
        Me.txtPartNo.Location = New System.Drawing.Point(928, 20)
        Me.txtPartNo.Name = "txtPartNo"
        Me.txtPartNo.Size = New System.Drawing.Size(231, 24)
        Me.txtPartNo.TabIndex = 0
        '
        'RadLabel3
        '
        Me.RadLabel3.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel3.Location = New System.Drawing.Point(788, 126)
        Me.RadLabel3.Name = "RadLabel3"
        Me.RadLabel3.Size = New System.Drawing.Size(134, 18)
        Me.RadLabel3.TabIndex = 6
        Me.RadLabel3.Text = "BOX Qty / STD Lot 1 Reel:"
        '
        'RadLabel2
        '
        Me.RadLabel2.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel2.Location = New System.Drawing.Point(863, 100)
        Me.RadLabel2.Name = "RadLabel2"
        Me.RadLabel2.Size = New System.Drawing.Size(57, 18)
        Me.RadLabel2.TabIndex = 5
        Me.RadLabel2.Text = "Customer:"
        '
        'RadLabel1
        '
        Me.RadLabel1.BackColor = System.Drawing.Color.Transparent
        Me.RadLabel1.Location = New System.Drawing.Point(873, 22)
        Me.RadLabel1.Name = "RadLabel1"
        Me.RadLabel1.Size = New System.Drawing.Size(47, 18)
        Me.RadLabel1.TabIndex = 4
        Me.RadLabel1.Text = "Part No:"
        '
        'gvMasterlist
        '
        Me.gvMasterlist.AccessibleDescription = ""
        Me.gvMasterlist.AutoScroll = True
        Me.gvMasterlist.Dock = System.Windows.Forms.DockStyle.Left
        Me.gvMasterlist.Location = New System.Drawing.Point(0, 0)
        '
        '
        '
        Me.gvMasterlist.MasterTemplate.ViewDefinition = TableViewDefinition1
        Me.gvMasterlist.Name = "gvMasterlist"
        Me.gvMasterlist.Size = New System.Drawing.Size(762, 369)
        Me.gvMasterlist.TabIndex = 0
        '
        'gvData
        '
        Me.gvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gvData.Location = New System.Drawing.Point(0, 480)
        '
        '
        '
        Me.gvData.MasterTemplate.ViewDefinition = TableViewDefinition2
        Me.gvData.Name = "gvData"
        Me.gvData.Size = New System.Drawing.Size(1197, 543)
        Me.gvData.TabIndex = 2
        '
        'RadStatusStrip1
        '
        Me.RadStatusStrip1.Items.AddRange(New Telerik.WinControls.RadItem() {Me.RadLabelElement1, Me.leCountRec})
        Me.RadStatusStrip1.Location = New System.Drawing.Point(0, 1023)
        Me.RadStatusStrip1.Name = "RadStatusStrip1"
        Me.RadStatusStrip1.Size = New System.Drawing.Size(1197, 24)
        Me.RadStatusStrip1.TabIndex = 1
        '
        'RadLabelElement1
        '
        Me.RadLabelElement1.Name = "RadLabelElement1"
        Me.RadStatusStrip1.SetSpring(Me.RadLabelElement1, False)
        Me.RadLabelElement1.Text = "Total Rows:"
        Me.RadLabelElement1.TextWrap = True
        '
        'leCountRec
        '
        Me.leCountRec.Name = "leCountRec"
        Me.RadStatusStrip1.SetSpring(Me.leCountRec, False)
        Me.leCountRec.Text = "0"
        Me.leCountRec.TextWrap = True
        '
        'RadCommandBar1
        '
        Me.RadCommandBar1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadCommandBar1.Location = New System.Drawing.Point(0, 425)
        Me.RadCommandBar1.Name = "RadCommandBar1"
        Me.RadCommandBar1.Rows.AddRange(New Telerik.WinControls.UI.CommandBarRowElement() {Me.CommandBarRowElement1})
        Me.RadCommandBar1.Size = New System.Drawing.Size(1197, 55)
        Me.RadCommandBar1.TabIndex = 0
        '
        'CommandBarRowElement1
        '
        Me.CommandBarRowElement1.MinSize = New System.Drawing.Size(25, 25)
        Me.CommandBarRowElement1.Name = "CommandBarRowElement1"
        Me.CommandBarRowElement1.Strips.AddRange(New Telerik.WinControls.UI.CommandBarStripElement() {Me.CommandBarStripElement1})
        '
        'CommandBarStripElement1
        '
        Me.CommandBarStripElement1.DisplayName = "CommandBarStripElement1"
        Me.CommandBarStripElement1.Items.AddRange(New Telerik.WinControls.UI.RadCommandBarBaseItem() {Me.CommandBarLabel1, Me.cbddKanbanType, Me.cbhPOBase, Me.CommandBarLabel2, Me.cbbCreateQr, Me.cbbDeleteRow})
        Me.CommandBarStripElement1.Name = "CommandBarStripElement1"
        '
        '
        '
        Me.CommandBarStripElement1.OverflowButton.Visibility = Telerik.WinControls.ElementVisibility.Hidden
        Me.CommandBarStripElement1.StretchHorizontally = True
        CType(Me.CommandBarStripElement1.GetChildAt(2), Telerik.WinControls.UI.RadCommandBarOverflowButton).Visibility = Telerik.WinControls.ElementVisibility.Hidden
        '
        'CommandBarLabel1
        '
        Me.CommandBarLabel1.DisplayName = "CommandBarLabel1"
        Me.CommandBarLabel1.Name = "CommandBarLabel1"
        Me.CommandBarLabel1.Text = "kanban Type:"
        '
        'cbddKanbanType
        '
        Me.cbddKanbanType.DisplayName = "CommandBarDropDownList1"
        Me.cbddKanbanType.DropDownAnimationEnabled = True
        Me.cbddKanbanType.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList
        RadListDataItem1.Text = "REGULAR"
        RadListDataItem2.Text = "SPECIAL"
        RadListDataItem3.Text = "FFC"
        RadListDataItem4.Text = "EXPORT"
        RadListDataItem5.Text = "TPO"
        RadListDataItem6.Text = "BSS"
        Me.cbddKanbanType.Items.Add(RadListDataItem1)
        Me.cbddKanbanType.Items.Add(RadListDataItem2)
        Me.cbddKanbanType.Items.Add(RadListDataItem3)
        Me.cbddKanbanType.Items.Add(RadListDataItem4)
        Me.cbddKanbanType.Items.Add(RadListDataItem5)
        Me.cbddKanbanType.Items.Add(RadListDataItem6)
        Me.cbddKanbanType.Name = "cbddKanbanType"
        Me.cbddKanbanType.Text = "REGULAR"
        '
        'cbhPOBase
        '
        Me.cbhPOBase.AutoSize = False
        Me.cbhPOBase.Bounds = New System.Drawing.Rectangle(0, 0, 18, 18)
        Me.cbhPOBase.DisplayName = "CommandBarHostItem1"
        Me.cbhPOBase.Margin = New System.Windows.Forms.Padding(5, 0, 0, 0)
        Me.cbhPOBase.Name = "cbhPOBase"
        Me.cbhPOBase.PositionOffset = New System.Drawing.SizeF(0!, 18.0!)
        Me.cbhPOBase.Text = "CommandBarHostItem1"
        '
        'CommandBarLabel2
        '
        Me.CommandBarLabel2.DisplayName = "CommandBarLabel2"
        Me.CommandBarLabel2.Margin = New System.Windows.Forms.Padding(2, 0, 5, 0)
        Me.CommandBarLabel2.Name = "CommandBarLabel2"
        Me.CommandBarLabel2.Text = "PO Base:"
        '
        'cbbCreateQr
        '
        Me.cbbCreateQr.AccessibleDescription = "Create QRCode"
        Me.cbbCreateQr.AccessibleName = "Create QRCode"
        Me.cbbCreateQr.DisplayName = "CommandBarButton1"
        Me.cbbCreateQr.DrawText = True
        Me.cbbCreateQr.Image = CType(resources.GetObject("cbbCreateQr.Image"), System.Drawing.Image)
        Me.cbbCreateQr.Name = "cbbCreateQr"
        Me.cbbCreateQr.Text = "Create Kanban"
        Me.cbbCreateQr.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'cbbDeleteRow
        '
        Me.cbbDeleteRow.DisplayName = "CommandBarButton1"
        Me.cbbDeleteRow.DrawText = True
        Me.cbbDeleteRow.Image = CType(resources.GetObject("cbbDeleteRow.Image"), System.Drawing.Image)
        Me.cbbDeleteRow.Name = "cbbDeleteRow"
        Me.cbbDeleteRow.Text = "Delete Row"
        Me.cbbDeleteRow.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText
        '
        'bwLoadData
        '
        Me.bwLoadData.WorkerReportsProgress = True
        '
        'qrCode
        '
        Me.qrCode.ErrorCorrectLevel = Gma.QrCodeNet.Encoding.ErrorCorrectionLevel.M
        Me.qrCode.Image = CType(resources.GetObject("qrCode.Image"), System.Drawing.Image)
        Me.qrCode.Location = New System.Drawing.Point(962, 318)
        Me.qrCode.Name = "qrCode"
        Me.qrCode.QuietZoneModule = Gma.QrCodeNet.Encoding.Windows.Render.QuietZoneModules.Two
        Me.qrCode.Size = New System.Drawing.Size(18, 20)
        Me.qrCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.qrCode.TabIndex = 8
        Me.qrCode.TabStop = False
        Me.qrCode.Visible = False
        '
        'RadPanel1
        '
        Me.RadPanel1.AutoScroll = True
        Me.RadPanel1.BackColor = System.Drawing.Color.Silver
        Me.RadPanel1.Controls.Add(Me.txtFSIBCustomerCode)
        Me.RadPanel1.Controls.Add(Me.txtPartNo)
        Me.RadPanel1.Controls.Add(Me.RadLabel11)
        Me.RadPanel1.Controls.Add(Me.RadLabel1)
        Me.RadPanel1.Controls.Add(Me.RadLabel8)
        Me.RadPanel1.Controls.Add(Me.RadLabel2)
        Me.RadPanel1.Controls.Add(Me.txtFeapPartNo)
        Me.RadPanel1.Controls.Add(Me.RadLabel3)
        Me.RadPanel1.Controls.Add(Me.txtRemarks)
        Me.RadPanel1.Controls.Add(Me.txtCustomer)
        Me.RadPanel1.Controls.Add(Me.RadLabel10)
        Me.RadPanel1.Controls.Add(Me.txtCustomerCode)
        Me.RadPanel1.Controls.Add(Me.txtPurpose)
        Me.RadPanel1.Controls.Add(Me.qrCode)
        Me.RadPanel1.Controls.Add(Me.txtQuantity)
        Me.RadPanel1.Controls.Add(Me.btnAddToList)
        Me.RadPanel1.Controls.Add(Me.txtPONumber)
        Me.RadPanel1.Controls.Add(Me.txtPartName)
        Me.RadPanel1.Controls.Add(Me.RadLabel4)
        Me.RadPanel1.Controls.Add(Me.RadLabel7)
        Me.RadPanel1.Controls.Add(Me.txtLocation)
        Me.RadPanel1.Controls.Add(Me.RadLabel9)
        Me.RadPanel1.Controls.Add(Me.txtSRCLine)
        Me.RadPanel1.Controls.Add(Me.RadLabel6)
        Me.RadPanel1.Controls.Add(Me.txtPartition)
        Me.RadPanel1.Controls.Add(Me.RadLabel5)
        Me.RadPanel1.Controls.Add(Me.gvMasterlist)
        Me.RadPanel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.RadPanel1.Location = New System.Drawing.Point(0, 56)
        Me.RadPanel1.Name = "RadPanel1"
        Me.RadPanel1.Size = New System.Drawing.Size(1197, 369)
        Me.RadPanel1.TabIndex = 2
        '
        'frmFGKanbanCreator
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1197, 1047)
        Me.Controls.Add(Me.gvData)
        Me.Controls.Add(Me.RadStatusStrip1)
        Me.Controls.Add(Me.RadCommandBar1)
        Me.Controls.Add(Me.RadPanel1)
        Me.Controls.Add(Me.RadCommandBar2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmFGKanbanCreator"
        Me.Text = "FG KANBAN QRCode Creator"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.RadCommandBar2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFSIBCustomerCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel11, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel8, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtFeapPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtRemarks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel10, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPurpose, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPONumber, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel9, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartition, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtSRCLine, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtLocation, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAddToList, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomerCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtCustomer, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPartNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadLabel1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvMasterlist.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvMasterlist, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData.MasterTemplate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvData, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadStatusStrip1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadCommandBar1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.qrCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RadPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.RadPanel1.ResumeLayout(False)
        Me.RadPanel1.PerformLayout()
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents RadStatusStrip1 As Telerik.WinControls.UI.RadStatusStrip
    Friend WithEvents RadLabelElement1 As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents leCountRec As Telerik.WinControls.UI.RadLabelElement
    Friend WithEvents RadCommandBar1 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement1 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement1 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents gvData As Telerik.WinControls.UI.RadGridView
    Friend WithEvents gvMasterlist As Telerik.WinControls.UI.RadGridView
    Friend WithEvents bwLoadData As System.ComponentModel.BackgroundWorker
    Friend WithEvents txtCustomer As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPartNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel1 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel2 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel3 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtCustomerCode As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents qrCode As Gma.QrCodeNet.Encoding.Windows.Forms.QrCodeImgControl
    Friend WithEvents btnAddToList As Telerik.WinControls.UI.RadButton
    Friend WithEvents RadLabel4 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPartName As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents cbbCreateQr As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents txtPartition As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtSRCLine As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtLocation As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel5 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel6 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents RadLabel7 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents CommandBarLabel1 As Telerik.WinControls.UI.CommandBarLabel
    Friend WithEvents cbddKanbanType As Telerik.WinControls.UI.CommandBarDropDownList
    Friend WithEvents RadCommandBar2 As Telerik.WinControls.UI.RadCommandBar
    Friend WithEvents CommandBarRowElement2 As Telerik.WinControls.UI.CommandBarRowElement
    Friend WithEvents CommandBarStripElement2 As Telerik.WinControls.UI.CommandBarStripElement
    Friend WithEvents cbbAdd As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbbDeleteRow As Telerik.WinControls.UI.CommandBarButton
    Friend WithEvents cbhPOBase As Telerik.WinControls.UI.CommandBarHostItem
    Friend WithEvents CommandBarLabel2 As Telerik.WinControls.UI.CommandBarLabel
    Friend WithEvents txtQuantity As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel8 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtFeapPartNo As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel11 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtRemarks As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel10 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtPurpose As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents txtPONumber As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadLabel9 As Telerik.WinControls.UI.RadLabel
    Friend WithEvents txtFSIBCustomerCode As Telerik.WinControls.UI.RadTextBox
    Friend WithEvents RadPanel1 As Telerik.WinControls.UI.RadPanel
End Class

