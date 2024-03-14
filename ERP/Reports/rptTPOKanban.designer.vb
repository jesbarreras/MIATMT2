Partial Class rptTPOKanban

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(rptTPOKanban))
        Dim Group1 As Telerik.Reporting.Group = New Telerik.Reporting.Group()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.groupFooterSection = New Telerik.Reporting.GroupFooterSection()
        Me.groupHeaderSection = New Telerik.Reporting.GroupHeaderSection()
        Me.PictureBox4 = New Telerik.Reporting.PictureBox()
        Me.txtQr = New Telerik.Reporting.TextBox()
        Me.PictureBox1 = New Telerik.Reporting.PictureBox()
        Me.pictureBox2 = New Telerik.Reporting.PictureBox()
        Me.txtTitle = New Telerik.Reporting.TextBox()
        Me.TextBox1 = New Telerik.Reporting.TextBox()
        Me.txtPartNo = New Telerik.Reporting.TextBox()
        Me.txtCustomer = New Telerik.Reporting.TextBox()
        Me.txtPartname = New Telerik.Reporting.TextBox()
        Me.TextBox3 = New Telerik.Reporting.TextBox()
        Me.TextBox2 = New Telerik.Reporting.TextBox()
        Me.TextBox11 = New Telerik.Reporting.TextBox()
        Me.TextBox9 = New Telerik.Reporting.TextBox()
        Me.txtPartition = New Telerik.Reporting.TextBox()
        Me.txtPONo = New Telerik.Reporting.TextBox()
        Me.txtQty = New Telerik.Reporting.TextBox()
        Me.txtLocation = New Telerik.Reporting.TextBox()
        Me.txtRemarks = New Telerik.Reporting.TextBox()
        Me.pictureBox3 = New Telerik.Reporting.PictureBox()
        Me.txtProcess = New Telerik.Reporting.TextBox()
        Me.textBox5 = New Telerik.Reporting.TextBox()
        Me.txtPurpose = New Telerik.Reporting.TextBox()
        Me.detail = New Telerik.Reporting.DetailSection()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'groupFooterSection
        '
        Me.groupFooterSection.Height = Telerik.Reporting.Drawing.Unit.Inch(0.064R)
        Me.groupFooterSection.Name = "groupFooterSection"
        '
        'groupHeaderSection
        '
        Me.groupHeaderSection.Height = Telerik.Reporting.Drawing.Unit.Inch(2.739R)
        Me.groupHeaderSection.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.PictureBox4, Me.txtQr, Me.PictureBox1, Me.pictureBox2, Me.txtTitle, Me.TextBox1, Me.txtPartNo, Me.txtCustomer, Me.txtPartname, Me.TextBox3, Me.TextBox2, Me.TextBox11, Me.TextBox9, Me.txtPartition, Me.txtPONo, Me.txtQty, Me.txtLocation, Me.txtRemarks, Me.pictureBox3, Me.txtProcess, Me.textBox5, Me.txtPurpose})
        Me.groupHeaderSection.Name = "groupHeaderSection"
        Me.groupHeaderSection.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.groupHeaderSection.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        '
        'PictureBox4
        '
        Me.PictureBox4.Docking = Telerik.Reporting.DockingStyle.Fill
        Me.PictureBox4.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.PictureBox4.MimeType = ""
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(7.4R), Telerik.Reporting.Drawing.Unit.Inch(2.739R))
        Me.PictureBox4.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.PictureBox4.Value = CType(resources.GetObject("PictureBox4.Value"), Object)
        '
        'txtQr
        '
        Me.txtQr.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.96R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.txtQr.Name = "txtQr"
        Me.txtQr.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.37R), Telerik.Reporting.Drawing.Unit.Inch(0.916R))
        Me.txtQr.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtQr.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtQr.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtQr.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtQr.Value = ""
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.278R), Telerik.Reporting.Drawing.Unit.Inch(0.211R))
        Me.PictureBox1.MimeType = ""
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.7R))
        Me.PictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.PictureBox1.Value = "=Fields.qrCode"
        '
        'pictureBox2
        '
        Me.pictureBox2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.098R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.pictureBox2.MimeType = ""
        Me.pictureBox2.Name = "pictureBox2"
        Me.pictureBox2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.236R), Telerik.Reporting.Drawing.Unit.Inch(0.39R))
        Me.pictureBox2.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.pictureBox2.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.pictureBox2.Value = CType(resources.GetObject("pictureBox2.Value"), Object)
        '
        'txtTitle
        '
        Me.txtTitle.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.5R), Telerik.Reporting.Drawing.Unit.Inch(0.39R))
        Me.txtTitle.Style.BorderStyle.Bottom = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtTitle.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtTitle.Style.Font.Bold = True
        Me.txtTitle.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.txtTitle.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtTitle.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtTitle.Value = "Special Kanban (TPO)"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.098R), Telerik.Reporting.Drawing.Unit.Inch(0.562R))
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.236R), Telerik.Reporting.Drawing.Unit.Inch(0.454R))
        Me.TextBox1.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.TextBox1.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox1.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox1.Value = "Part Number"
        '
        'txtPartNo
        '
        Me.txtPartNo.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(0.562R))
        Me.txtPartNo.Name = "txtPartNo"
        Me.txtPartNo.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.5R), Telerik.Reporting.Drawing.Unit.Inch(0.454R))
        Me.txtPartNo.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNo.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtPartNo.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNo.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNo.Value = "=Fields.partNo"
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(1.801R))
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.5R), Telerik.Reporting.Drawing.Unit.Inch(0.281R))
        Me.txtCustomer.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtCustomer.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtCustomer.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtCustomer.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtCustomer.Value = "=Fields.customerName"
        '
        'txtPartname
        '
        Me.txtPartname.CanGrow = True
        Me.txtPartname.CanShrink = False
        Me.txtPartname.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.401R), Telerik.Reporting.Drawing.Unit.Inch(1.046R))
        Me.txtPartname.Name = "txtPartname"
        Me.txtPartname.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.5R), Telerik.Reporting.Drawing.Unit.Inch(0.681R))
        Me.txtPartname.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartname.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtPartname.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartname.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartname.TextWrap = True
        Me.txtPartname.Value = "=Fields.partName"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.098R), Telerik.Reporting.Drawing.Unit.Inch(1.801R))
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.236R), Telerik.Reporting.Drawing.Unit.Inch(0.281R))
        Me.TextBox3.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.TextBox3.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox3.Value = "Customer"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.098R), Telerik.Reporting.Drawing.Unit.Inch(1.062R))
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.236R), Telerik.Reporting.Drawing.Unit.Inch(0.681R))
        Me.TextBox2.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(16.0R)
        Me.TextBox2.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox2.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox2.Value = "Description"
        '
        'TextBox11
        '
        Me.TextBox11.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.41R), Telerik.Reporting.Drawing.Unit.Inch(2.125R))
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.806R), Telerik.Reporting.Drawing.Unit.Inch(0.198R))
        Me.TextBox11.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox11.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.TextBox11.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox11.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox11.Value = "PO No."
        '
        'TextBox9
        '
        Me.TextBox9.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.102R), Telerik.Reporting.Drawing.Unit.Inch(2.125R))
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.596R), Telerik.Reporting.Drawing.Unit.Inch(0.202R))
        Me.TextBox9.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox9.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.TextBox9.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox9.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox9.Value = "Qty"
        '
        'txtPartition
        '
        Me.txtPartition.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.724R), Telerik.Reporting.Drawing.Unit.Inch(2.13R))
        Me.txtPartition.Name = "txtPartition"
        Me.txtPartition.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.654R), Telerik.Reporting.Drawing.Unit.Inch(0.197R))
        Me.txtPartition.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartition.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtPartition.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartition.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartition.Value = "Purpose"
        '
        'txtPONo
        '
        Me.txtPONo.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.41R), Telerik.Reporting.Drawing.Unit.Inch(2.323R))
        Me.txtPONo.Name = "txtPONo"
        Me.txtPONo.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.806R), Telerik.Reporting.Drawing.Unit.Inch(0.32R))
        Me.txtPONo.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPONo.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtPONo.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPONo.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPONo.Value = "=Fields.PONo"
        '
        'txtQty
        '
        Me.txtQty.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(2.327R))
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.598R), Telerik.Reporting.Drawing.Unit.Inch(0.301R))
        Me.txtQty.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtQty.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtQty.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtQty.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtQty.Value = "=Fields.qty"
        '
        'txtLocation
        '
        Me.txtLocation.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.96R), Telerik.Reporting.Drawing.Unit.Inch(1.062R))
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.384R), Telerik.Reporting.Drawing.Unit.Inch(0.325R))
        Me.txtLocation.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtLocation.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtLocation.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtLocation.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtLocation.Value = "Remarks"
        '
        'txtRemarks
        '
        Me.txtRemarks.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.96R), Telerik.Reporting.Drawing.Unit.Inch(1.387R))
        Me.txtRemarks.Name = "txtRemarks"
        Me.txtRemarks.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.384R), Telerik.Reporting.Drawing.Unit.Inch(0.695R))
        Me.txtRemarks.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtRemarks.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.txtRemarks.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtRemarks.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtRemarks.Value = "=Fields.remarks"
        '
        'pictureBox3
        '
        Me.pictureBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.249R), Telerik.Reporting.Drawing.Unit.Inch(2.13R))
        Me.pictureBox3.MimeType = ""
        Me.pictureBox3.Name = "pictureBox3"
        Me.pictureBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.647R), Telerik.Reporting.Drawing.Unit.Inch(0.554R))
        Me.pictureBox3.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Center
        Me.pictureBox3.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.pictureBox3.Value = CType(resources.GetObject("pictureBox3.Value"), Object)
        '
        'txtProcess
        '
        Me.txtProcess.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.96R), Telerik.Reporting.Drawing.Unit.Inch(2.327R))
        Me.txtProcess.Name = "txtProcess"
        Me.txtProcess.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.384R), Telerik.Reporting.Drawing.Unit.Inch(0.301R))
        Me.txtProcess.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtProcess.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtProcess.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtProcess.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtProcess.Value = "=Fields.srcLine"
        '
        'textBox5
        '
        Me.textBox5.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.96R), Telerik.Reporting.Drawing.Unit.Inch(2.13R))
        Me.textBox5.Name = "textBox5"
        Me.textBox5.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.384R), Telerik.Reporting.Drawing.Unit.Inch(0.197R))
        Me.textBox5.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox5.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.textBox5.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox5.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox5.Value = "Process"
        '
        'txtPurpose
        '
        Me.txtPurpose.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.724R), Telerik.Reporting.Drawing.Unit.Inch(2.327R))
        Me.txtPurpose.Name = "txtPurpose"
        Me.txtPurpose.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.654R), Telerik.Reporting.Drawing.Unit.Inch(0.301R))
        Me.txtPurpose.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPurpose.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtPurpose.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPurpose.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPurpose.Value = "=Fields.purpose"
        '
        'detail
        '
        Me.detail.Height = Telerik.Reporting.Drawing.Unit.Inch(0.064R)
        Me.detail.Name = "detail"
        '
        'rptTPOKanban
        '
        Group1.GroupFooter = Me.groupFooterSection
        Group1.GroupHeader = Me.groupHeaderSection
        Group1.Groupings.Add(New Telerik.Reporting.Grouping("=Fields.kanbanId"))
        Group1.Name = "group"
        Me.Groups.AddRange(New Telerik.Reporting.Group() {Group1})
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.groupHeaderSection, Me.groupFooterSection, Me.detail})
        Me.Name = "rptFGKanban"
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.3R), Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.01R))
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
        StyleRule1.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule1.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule1.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        Me.StyleSheet.AddRange(New Telerik.Reporting.Drawing.StyleRule() {StyleRule1})
        Me.Width = Telerik.Reporting.Drawing.Unit.Inch(7.4R)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents detail As Telerik.Reporting.DetailSection
    Friend WithEvents PictureBox1 As Telerik.Reporting.PictureBox
    Friend WithEvents groupHeaderSection As Telerik.Reporting.GroupHeaderSection
    Friend WithEvents groupFooterSection As Telerik.Reporting.GroupFooterSection
    Friend WithEvents pictureBox2 As Telerik.Reporting.PictureBox
    Friend WithEvents txtTitle As Telerik.Reporting.TextBox
    Friend WithEvents TextBox1 As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNo As Telerik.Reporting.TextBox
    Friend WithEvents txtCustomer As Telerik.Reporting.TextBox
    Friend WithEvents txtPartname As Telerik.Reporting.TextBox
    Friend WithEvents TextBox3 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox2 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox11 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox9 As Telerik.Reporting.TextBox
    Friend WithEvents txtPartition As Telerik.Reporting.TextBox
    Friend WithEvents txtPONo As Telerik.Reporting.TextBox
    Friend WithEvents txtQty As Telerik.Reporting.TextBox
    Friend WithEvents txtQr As Telerik.Reporting.TextBox
    Friend WithEvents txtLocation As Telerik.Reporting.TextBox
    Friend WithEvents txtRemarks As Telerik.Reporting.TextBox
    Friend WithEvents pictureBox3 As Telerik.Reporting.PictureBox
    Friend WithEvents txtProcess As Telerik.Reporting.TextBox
    Friend WithEvents textBox5 As Telerik.Reporting.TextBox
    Friend WithEvents txtPurpose As Telerik.Reporting.TextBox
    Friend WithEvents PictureBox4 As Telerik.Reporting.PictureBox
End Class