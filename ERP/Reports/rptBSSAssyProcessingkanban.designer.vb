Partial Class rptBSSAssyProcessingkanban

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim QrCodeEncoder1 As Telerik.Reporting.Barcodes.QRCodeEncoder = New Telerik.Reporting.Barcodes.QRCodeEncoder()
        Dim ReportParameter1 As Telerik.Reporting.ReportParameter = New Telerik.Reporting.ReportParameter()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Dim StyleRule2 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.detailSection1 = New Telerik.Reporting.DetailSection()
        Me.shape1 = New Telerik.Reporting.Shape()
        Me.barcode1 = New Telerik.Reporting.Barcode()
        Me.txtTitleLabel = New Telerik.Reporting.TextBox()
        Me.txtLocationLabel = New Telerik.Reporting.TextBox()
        Me.txtPartNameLabel = New Telerik.Reporting.TextBox()
        Me.txtPartNameVal = New Telerik.Reporting.TextBox()
        Me.txtLocationVal = New Telerik.Reporting.TextBox()
        Me.txtPartNoVal = New Telerik.Reporting.TextBox()
        Me.txtPartNoLabel = New Telerik.Reporting.TextBox()
        Me.pictureBox1 = New Telerik.Reporting.PictureBox()
        Me.txtMatTypeLabel = New Telerik.Reporting.TextBox()
        Me.txtMatTypeVal = New Telerik.Reporting.TextBox()
        Me.txtStdQtyLabel = New Telerik.Reporting.TextBox()
        Me.txtStdQtyVal = New Telerik.Reporting.TextBox()
        Me.txtCycleTimeLabel = New Telerik.Reporting.TextBox()
        Me.txtCycleTimeVal = New Telerik.Reporting.TextBox()
        Me.txtPreparedBy = New Telerik.Reporting.TextBox()
        Me.txtIssueNoLabel = New Telerik.Reporting.TextBox()
        Me.txtIssueNoVal = New Telerik.Reporting.TextBox()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'detailSection1
        '
        Me.detailSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(2.871R)
        Me.detailSection1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.shape1, Me.barcode1, Me.txtTitleLabel, Me.txtLocationLabel, Me.txtPartNameLabel, Me.txtPartNameVal, Me.txtLocationVal, Me.txtPartNoVal, Me.txtPartNoLabel, Me.pictureBox1, Me.txtMatTypeLabel, Me.txtMatTypeVal, Me.txtStdQtyLabel, Me.txtStdQtyVal, Me.txtCycleTimeLabel, Me.txtCycleTimeVal, Me.txtPreparedBy, Me.txtIssueNoLabel, Me.txtIssueNoVal})
        Me.detailSection1.Name = "detailSection1"
        '
        'shape1
        '
        Me.shape1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.shape1.Name = "shape1"
        Me.shape1.ShapeType = New Telerik.Reporting.Drawing.Shapes.PolygonShape(4, 45.0R, 0)
        Me.shape1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(7.159R), Telerik.Reporting.Drawing.Unit.Inch(2.792R))
        Me.shape1.Stretch = True
        '
        'barcode1
        '
        Me.barcode1.Encoder = QrCodeEncoder1
        Me.barcode1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.184R), Telerik.Reporting.Drawing.Unit.Inch(0.093R))
        Me.barcode1.Name = "barcode1"
        Me.barcode1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.789R), Telerik.Reporting.Drawing.Unit.Inch(0.789R))
        Me.barcode1.Stretch = True
        Me.barcode1.Value = "= Fields.qrCode"
        '
        'txtTitleLabel
        '
        Me.txtTitleLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.036R), Telerik.Reporting.Drawing.Unit.Inch(0.037R))
        Me.txtTitleLabel.Name = "txtTitleLabel"
        Me.txtTitleLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(5.161R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtTitleLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtTitleLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtTitleLabel.Style.Color = System.Drawing.Color.Black
        Me.txtTitleLabel.Style.Font.Bold = True
        Me.txtTitleLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.txtTitleLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtTitleLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtTitleLabel.Value = "BSS ASSEMBLY PROCESSING KANBAN"
        '
        'txtLocationLabel
        '
        Me.txtLocationLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.23R), Telerik.Reporting.Drawing.Unit.Inch(0.037R))
        Me.txtLocationLabel.Name = "txtLocationLabel"
        Me.txtLocationLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.822R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtLocationLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtLocationLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtLocationLabel.Style.Font.Bold = True
        Me.txtLocationLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtLocationLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtLocationLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtLocationLabel.Value = "LOCATION"
        '
        'txtPartNameLabel
        '
        Me.txtPartNameLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.594R), Telerik.Reporting.Drawing.Unit.Inch(0.331R))
        Me.txtPartNameLabel.Name = "txtPartNameLabel"
        Me.txtPartNameLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.603R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtPartNameLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNameLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNameLabel.Style.Font.Bold = True
        Me.txtPartNameLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.txtPartNameLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNameLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNameLabel.Value = "PART NAME"
        '
        'txtPartNameVal
        '
        Me.txtPartNameVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.594R), Telerik.Reporting.Drawing.Unit.Inch(0.614R))
        Me.txtPartNameVal.Name = "txtPartNameVal"
        Me.txtPartNameVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.603R), Telerik.Reporting.Drawing.Unit.Inch(1.186R))
        Me.txtPartNameVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNameVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNameVal.Style.Font.Bold = True
        Me.txtPartNameVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.txtPartNameVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNameVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNameVal.Value = "= Fields.partName"
        '
        'txtLocationVal
        '
        Me.txtLocationVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.23R), Telerik.Reporting.Drawing.Unit.Inch(0.331R))
        Me.txtLocationVal.Name = "txtLocationVal"
        Me.txtLocationVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.822R), Telerik.Reporting.Drawing.Unit.Inch(0.603R))
        Me.txtLocationVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtLocationVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtLocationVal.Style.Font.Bold = True
        Me.txtLocationVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtLocationVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtLocationVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtLocationVal.Value = "= Fields.fldMachineNo"
        '
        'txtPartNoVal
        '
        Me.txtPartNoVal.Angle = 90.0R
        Me.txtPartNoVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.23R), Telerik.Reporting.Drawing.Unit.Inch(0.977R))
        Me.txtPartNoVal.Name = "txtPartNoVal"
        Me.txtPartNoVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.822R), Telerik.Reporting.Drawing.Unit.Inch(1.117R))
        Me.txtPartNoVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNoVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNoVal.Style.Font.Bold = True
        Me.txtPartNoVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(16.0R)
        Me.txtPartNoVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNoVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNoVal.Value = "= Fields.fldPartNo"
        '
        'txtPartNoLabel
        '
        Me.txtPartNoLabel.Angle = 90.0R
        Me.txtPartNoLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.052R), Telerik.Reporting.Drawing.Unit.Inch(0.977R))
        Me.txtPartNoLabel.Name = "txtPartNoLabel"
        Me.txtPartNoLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.056R), Telerik.Reporting.Drawing.Unit.Inch(1.117R))
        Me.txtPartNoLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNoLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNoLabel.Style.Font.Bold = True
        Me.txtPartNoLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtPartNoLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNoLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNoLabel.Value = "PART NUMBER"
        '
        'pictureBox1
        '
        Me.pictureBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.036R), Telerik.Reporting.Drawing.Unit.Inch(0.331R))
        Me.pictureBox1.MimeType = ""
        Me.pictureBox1.Name = "pictureBox1"
        Me.pictureBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.534R), Telerik.Reporting.Drawing.Unit.Inch(1.469R))
        Me.pictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.pictureBox1.Value = "=Fields.fldPhoto"
        '
        'txtMatTypeLabel
        '
        Me.txtMatTypeLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.036R), Telerik.Reporting.Drawing.Unit.Inch(1.831R))
        Me.txtMatTypeLabel.Name = "txtMatTypeLabel"
        Me.txtMatTypeLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.529R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtMatTypeLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatTypeLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatTypeLabel.Style.Font.Bold = True
        Me.txtMatTypeLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.txtMatTypeLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtMatTypeLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatTypeLabel.Value = "MATERIAL TYPE"
        '
        'txtMatTypeVal
        '
        Me.txtMatTypeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.036R), Telerik.Reporting.Drawing.Unit.Inch(2.094R))
        Me.txtMatTypeVal.Name = "txtMatTypeVal"
        Me.txtMatTypeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.529R), Telerik.Reporting.Drawing.Unit.Inch(0.651R))
        Me.txtMatTypeVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatTypeVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatTypeVal.Style.Font.Bold = True
        Me.txtMatTypeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(11.0R)
        Me.txtMatTypeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtMatTypeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatTypeVal.Value = "= Fields.fldRMNo + "" "" + Fields.fldDesc + "" "" + Fields.fldGrade"
        '
        'txtStdQtyLabel
        '
        Me.txtStdQtyLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.565R), Telerik.Reporting.Drawing.Unit.Inch(1.831R))
        Me.txtStdQtyLabel.Name = "txtStdQtyLabel"
        Me.txtStdQtyLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.632R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtStdQtyLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtStdQtyLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtStdQtyLabel.Style.Font.Bold = True
        Me.txtStdQtyLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(15.0R)
        Me.txtStdQtyLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtStdQtyLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtStdQtyLabel.Value = "STD. QTY."
        '
        'txtStdQtyVal
        '
        Me.txtStdQtyVal.Format = "{0:N0}"
        Me.txtStdQtyVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.565R), Telerik.Reporting.Drawing.Unit.Inch(2.094R))
        Me.txtStdQtyVal.Name = "txtStdQtyVal"
        Me.txtStdQtyVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.632R), Telerik.Reporting.Drawing.Unit.Inch(0.651R))
        Me.txtStdQtyVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtStdQtyVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtStdQtyVal.Style.Font.Bold = True
        Me.txtStdQtyVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtStdQtyVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtStdQtyVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtStdQtyVal.Value = "= FORMAT(""{0:#,##0}"", Fields.fldStdQty) + "" Pcs"""
        '
        'txtCycleTimeLabel
        '
        Me.txtCycleTimeLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.197R), Telerik.Reporting.Drawing.Unit.Inch(1.831R))
        Me.txtCycleTimeLabel.Name = "txtCycleTimeLabel"
        Me.txtCycleTimeLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtCycleTimeLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtCycleTimeLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtCycleTimeLabel.Style.Font.Bold = True
        Me.txtCycleTimeLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(11.0R)
        Me.txtCycleTimeLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtCycleTimeLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtCycleTimeLabel.Value = "CYCLE TIME"
        '
        'txtCycleTimeVal
        '
        Me.txtCycleTimeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.197R), Telerik.Reporting.Drawing.Unit.Inch(2.094R))
        Me.txtCycleTimeVal.Name = "txtCycleTimeVal"
        Me.txtCycleTimeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.651R))
        Me.txtCycleTimeVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtCycleTimeVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtCycleTimeVal.Style.Font.Bold = True
        Me.txtCycleTimeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtCycleTimeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.txtCycleTimeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtCycleTimeVal.Value = "= IIF(Fields.fldCycleTime = 0,"""",Fields.fldCycleTime) + ""(S)"""
        '
        'txtPreparedBy
        '
        Me.txtPreparedBy.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.23R), Telerik.Reporting.Drawing.Unit.Inch(2.094R))
        Me.txtPreparedBy.Name = "txtPreparedBy"
        Me.txtPreparedBy.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.072R), Telerik.Reporting.Drawing.Unit.Inch(0.651R))
        Me.txtPreparedBy.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPreparedBy.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPreparedBy.Style.Font.Bold = True
        Me.txtPreparedBy.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtPreparedBy.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPreparedBy.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPreparedBy.Value = "PC/Log Department"
        '
        'txtIssueNoLabel
        '
        Me.txtIssueNoLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.33R), Telerik.Reporting.Drawing.Unit.Inch(2.094R))
        Me.txtIssueNoLabel.Name = "txtIssueNoLabel"
        Me.txtIssueNoLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.778R), Telerik.Reporting.Drawing.Unit.Inch(0.263R))
        Me.txtIssueNoLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtIssueNoLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtIssueNoLabel.Style.Font.Bold = True
        Me.txtIssueNoLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.txtIssueNoLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtIssueNoLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtIssueNoLabel.Value = "ISSUE NO."
        '
        'txtIssueNoVal
        '
        Me.txtIssueNoVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.33R), Telerik.Reporting.Drawing.Unit.Inch(2.386R))
        Me.txtIssueNoVal.Name = "txtIssueNoVal"
        Me.txtIssueNoVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.778R), Telerik.Reporting.Drawing.Unit.Inch(0.359R))
        Me.txtIssueNoVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtIssueNoVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtIssueNoVal.Style.Font.Bold = True
        Me.txtIssueNoVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtIssueNoVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtIssueNoVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtIssueNoVal.Value = ""
        '
        'rptBSSAssyProcessingkanban
        '
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.detailSection1})
        Me.Name = "rptIMMachineLabel"
        Me.PageSettings.ColumnCount = 1
        Me.PageSettings.ColumnSpacing = Telerik.Reporting.Drawing.Unit.Inch(0R)
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.01R))
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
        ReportParameter1.AllowNull = True
        ReportParameter1.Name = "parIdArray"
        ReportParameter1.Value = ""
        Me.ReportParameters.Add(ReportParameter1)
        StyleRule1.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule1.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule1.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule2.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        Me.StyleSheet.AddRange(New Telerik.Reporting.Drawing.StyleRule() {StyleRule1, StyleRule2})
        Me.Width = Telerik.Reporting.Drawing.Unit.Inch(7.4R)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents detailSection1 As Telerik.Reporting.DetailSection
    Friend WithEvents shape1 As Telerik.Reporting.Shape
    Friend WithEvents barcode1 As Telerik.Reporting.Barcode
    Friend WithEvents txtTitleLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtLocationLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNameLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNameVal As Telerik.Reporting.TextBox
    Friend WithEvents txtLocationVal As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNoVal As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNoLabel As Telerik.Reporting.TextBox
    Friend WithEvents pictureBox1 As Telerik.Reporting.PictureBox
    Friend WithEvents txtMatTypeLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMatTypeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtStdQtyLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtStdQtyVal As Telerik.Reporting.TextBox
    Friend WithEvents txtCycleTimeLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtCycleTimeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtPreparedBy As Telerik.Reporting.TextBox
    Friend WithEvents txtIssueNoLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtIssueNoVal As Telerik.Reporting.TextBox
End Class