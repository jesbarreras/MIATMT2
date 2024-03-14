Partial Class rptBSSKanban

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(rptBSSKanban))
        Dim Group1 As Telerik.Reporting.Group = New Telerik.Reporting.Group()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.groupFooterSection = New Telerik.Reporting.GroupFooterSection()
        Me.groupHeaderSection = New Telerik.Reporting.GroupHeaderSection()
        Me.PictureBox3 = New Telerik.Reporting.PictureBox()
        Me.txtTitle = New Telerik.Reporting.TextBox()
        Me.TextBox2 = New Telerik.Reporting.TextBox()
        Me.TextBox3 = New Telerik.Reporting.TextBox()
        Me.txtPartNo = New Telerik.Reporting.TextBox()
        Me.txtPartname = New Telerik.Reporting.TextBox()
        Me.txtSrcLine = New Telerik.Reporting.TextBox()
        Me.TextBox7 = New Telerik.Reporting.TextBox()
        Me.txtPartition = New Telerik.Reporting.TextBox()
        Me.TextBox9 = New Telerik.Reporting.TextBox()
        Me.TextBox10 = New Telerik.Reporting.TextBox()
        Me.TextBox11 = New Telerik.Reporting.TextBox()
        Me.txtCustomer = New Telerik.Reporting.TextBox()
        Me.txtLocation = New Telerik.Reporting.TextBox()
        Me.PictureBox1 = New Telerik.Reporting.PictureBox()
        Me.txtQty = New Telerik.Reporting.TextBox()
        Me.TextBox1 = New Telerik.Reporting.TextBox()
        Me.PictureBox2 = New Telerik.Reporting.PictureBox()
        Me.detail = New Telerik.Reporting.DetailSection()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'groupFooterSection
        '
        Me.groupFooterSection.Height = Telerik.Reporting.Drawing.Unit.Inch(0.089R)
        Me.groupFooterSection.Name = "groupFooterSection"
        '
        'groupHeaderSection
        '
        Me.groupHeaderSection.Height = Telerik.Reporting.Drawing.Unit.Inch(2.668R)
        Me.groupHeaderSection.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.PictureBox3, Me.txtTitle, Me.TextBox2, Me.TextBox3, Me.txtPartNo, Me.txtPartname, Me.txtSrcLine, Me.TextBox7, Me.txtPartition, Me.TextBox9, Me.TextBox10, Me.TextBox11, Me.txtCustomer, Me.txtLocation, Me.PictureBox1, Me.txtQty, Me.TextBox1, Me.PictureBox2})
        Me.groupHeaderSection.Name = "groupHeaderSection"
        Me.groupHeaderSection.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.groupHeaderSection.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        '
        'PictureBox3
        '
        Me.PictureBox3.Docking = Telerik.Reporting.DockingStyle.Fill
        Me.PictureBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.PictureBox3.MimeType = ""
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(7.4R), Telerik.Reporting.Drawing.Unit.Inch(2.668R))
        Me.PictureBox3.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.PictureBox3.Value = CType(resources.GetObject("PictureBox3.Value"), Object)
        '
        'txtTitle
        '
        Me.txtTitle.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.305R))
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(6.3R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.txtTitle.Style.BorderStyle.Bottom = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtTitle.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.txtTitle.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.txtTitle.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtTitle.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtTitle.Value = "BSS Assembly Process Production Ordering Kanban"
        '
        'TextBox2
        '
        Me.TextBox2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(1.526R))
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.153R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.TextBox2.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.TextBox2.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox2.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox2.Value = "Part Name"
        '
        'TextBox3
        '
        Me.TextBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(2.152R))
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.153R), Telerik.Reporting.Drawing.Unit.Inch(0.482R))
        Me.TextBox3.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(13.0R)
        Me.TextBox3.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox3.Value = "Equipment"
        '
        'txtPartNo
        '
        Me.txtPartNo.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.253R), Telerik.Reporting.Drawing.Unit.Inch(0.9R))
        Me.txtPartNo.Name = "txtPartNo"
        Me.txtPartNo.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.8R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.txtPartNo.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNo.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(28.0R)
        Me.txtPartNo.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNo.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNo.Value = "=Fields.partNo"
        '
        'txtPartname
        '
        Me.txtPartname.CanGrow = True
        Me.txtPartname.CanShrink = False
        Me.txtPartname.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.253R), Telerik.Reporting.Drawing.Unit.Inch(1.526R))
        Me.txtPartname.Name = "txtPartname"
        Me.txtPartname.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.8R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.txtPartname.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartname.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(28.0R)
        Me.txtPartname.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartname.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartname.TextWrap = True
        Me.txtPartname.Value = "=Fields.partName"
        '
        'txtSrcLine
        '
        Me.txtSrcLine.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.253R), Telerik.Reporting.Drawing.Unit.Inch(2.148R))
        Me.txtSrcLine.Name = "txtSrcLine"
        Me.txtSrcLine.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.1R), Telerik.Reporting.Drawing.Unit.Inch(0.486R))
        Me.txtSrcLine.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtSrcLine.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(13.0R)
        Me.txtSrcLine.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtSrcLine.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtSrcLine.Value = "=Fields.srcLine"
        '
        'TextBox7
        '
        Me.TextBox7.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.853R), Telerik.Reporting.Drawing.Unit.Inch(2.148R))
        Me.TextBox7.Name = "TextBox7"
        Me.TextBox7.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.1R), Telerik.Reporting.Drawing.Unit.Inch(0.486R))
        Me.TextBox7.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox7.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.TextBox7.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox7.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox7.Value = "Next Process"
        '
        'txtPartition
        '
        Me.txtPartition.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.953R), Telerik.Reporting.Drawing.Unit.Inch(2.148R))
        Me.txtPartition.Name = "txtPartition"
        Me.txtPartition.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.1R), Telerik.Reporting.Drawing.Unit.Inch(0.486R))
        Me.txtPartition.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartition.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(13.0R)
        Me.txtPartition.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartition.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartition.Value = "=Fields.partition"
        '
        'TextBox9
        '
        Me.TextBox9.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.091R), Telerik.Reporting.Drawing.Unit.Inch(0.9R))
        Me.TextBox9.Name = "TextBox9"
        Me.TextBox9.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.2R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.TextBox9.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox9.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.TextBox9.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox9.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox9.Value = "BOX Quantity"
        '
        'TextBox10
        '
        Me.TextBox10.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.091R), Telerik.Reporting.Drawing.Unit.Inch(1.526R))
        Me.TextBox10.Name = "TextBox10"
        Me.TextBox10.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.2R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.TextBox10.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox10.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.TextBox10.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox10.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox10.Value = "Location"
        '
        'TextBox11
        '
        Me.TextBox11.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.091R), Telerik.Reporting.Drawing.Unit.Inch(2.145R))
        Me.TextBox11.Name = "TextBox11"
        Me.TextBox11.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.2R), Telerik.Reporting.Drawing.Unit.Inch(0.489R))
        Me.TextBox11.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox11.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.TextBox11.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox11.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox11.Value = "Customer"
        '
        'txtCustomer
        '
        Me.txtCustomer.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.291R), Telerik.Reporting.Drawing.Unit.Inch(2.145R))
        Me.txtCustomer.Name = "txtCustomer"
        Me.txtCustomer.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.062R), Telerik.Reporting.Drawing.Unit.Inch(0.489R))
        Me.txtCustomer.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtCustomer.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtCustomer.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtCustomer.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtCustomer.Value = "=Fields.customerName"
        '
        'txtLocation
        '
        Me.txtLocation.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.291R), Telerik.Reporting.Drawing.Unit.Inch(1.526R))
        Me.txtLocation.Name = "txtLocation"
        Me.txtLocation.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.062R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.txtLocation.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtLocation.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtLocation.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtLocation.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtLocation.Value = "=Fields.location"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.653R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.PictureBox1.MimeType = ""
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.7R))
        Me.PictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.PictureBox1.Value = "=Fields.qrCode"
        '
        'txtQty
        '
        Me.txtQty.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.291R), Telerik.Reporting.Drawing.Unit.Inch(0.9R))
        Me.txtQty.Name = "txtQty"
        Me.txtQty.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.062R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.txtQty.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtQty.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtQty.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtQty.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtQty.Value = "=Fields.qty"
        '
        'TextBox1
        '
        Me.TextBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.9R))
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.153R), Telerik.Reporting.Drawing.Unit.Inch(0.6R))
        Me.TextBox1.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.TextBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.TextBox1.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.TextBox1.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.TextBox1.Value = "Part Number"
        '
        'PictureBox2
        '
        Me.PictureBox2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.381R), Telerik.Reporting.Drawing.Unit.Inch(2.336R))
        Me.PictureBox2.MimeType = ""
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.442R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.PictureBox2.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.PictureBox2.Value = CType(resources.GetObject("PictureBox2.Value"), Object)
        '
        'detail
        '
        Me.detail.Height = Telerik.Reporting.Drawing.Unit.Inch(0.052R)
        Me.detail.Name = "detail"
        '
        'rptBSSKanban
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
    Friend WithEvents TextBox1 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox2 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox3 As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNo As Telerik.Reporting.TextBox
    Friend WithEvents txtPartname As Telerik.Reporting.TextBox
    Friend WithEvents txtSrcLine As Telerik.Reporting.TextBox
    Friend WithEvents TextBox7 As Telerik.Reporting.TextBox
    Friend WithEvents txtPartition As Telerik.Reporting.TextBox
    Friend WithEvents TextBox9 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox10 As Telerik.Reporting.TextBox
    Friend WithEvents TextBox11 As Telerik.Reporting.TextBox
    Friend WithEvents txtCustomer As Telerik.Reporting.TextBox
    Friend WithEvents txtLocation As Telerik.Reporting.TextBox
    Friend WithEvents PictureBox1 As Telerik.Reporting.PictureBox
    Friend WithEvents txtQty As Telerik.Reporting.TextBox
    Friend WithEvents txtTitle As Telerik.Reporting.TextBox
    Friend WithEvents groupHeaderSection As Telerik.Reporting.GroupHeaderSection
    Friend WithEvents groupFooterSection As Telerik.Reporting.GroupFooterSection
    Friend WithEvents PictureBox2 As Telerik.Reporting.PictureBox
    Friend WithEvents PictureBox3 As Telerik.Reporting.PictureBox
End Class