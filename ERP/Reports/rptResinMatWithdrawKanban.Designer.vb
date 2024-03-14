Partial Class rptResinMatWithdrawKanban

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(rptResinMatWithdrawKanban))
        Dim QrCodeEncoder1 As Telerik.Reporting.Barcodes.QRCodeEncoder = New Telerik.Reporting.Barcodes.QRCodeEncoder()
        Dim ReportParameter1 As Telerik.Reporting.ReportParameter = New Telerik.Reporting.ReportParameter()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Dim StyleRule2 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.detailSection1 = New Telerik.Reporting.DetailSection()
        Me.shape1 = New Telerik.Reporting.Shape()
        Me.txtTitle = New Telerik.Reporting.TextBox()
        Me.txtMachineNoLabel = New Telerik.Reporting.TextBox()
        Me.txtPartNoLabel = New Telerik.Reporting.TextBox()
        Me.txtMatTypeLabel = New Telerik.Reporting.TextBox()
        Me.txtMatGradLabel = New Telerik.Reporting.TextBox()
        Me.txtMachineNoVal = New Telerik.Reporting.TextBox()
        Me.txtPartNoVal = New Telerik.Reporting.TextBox()
        Me.txtMatTypeVal = New Telerik.Reporting.TextBox()
        Me.txtMatGradVal = New Telerik.Reporting.TextBox()
        Me.txtMakerLabel = New Telerik.Reporting.TextBox()
        Me.txtUseForLabel = New Telerik.Reporting.TextBox()
        Me.txtMakerVal = New Telerik.Reporting.TextBox()
        Me.txtUseForVal = New Telerik.Reporting.TextBox()
        Me.txtStdQtyLabel = New Telerik.Reporting.TextBox()
        Me.textBox6 = New Telerik.Reporting.TextBox()
        Me.pictureBox1 = New Telerik.Reporting.PictureBox()
        Me.txtMatInfoLabel = New Telerik.Reporting.TextBox()
        Me.pictureBox3 = New Telerik.Reporting.PictureBox()
        Me.barcode1 = New Telerik.Reporting.Barcode()
        Me.textBox1 = New Telerik.Reporting.TextBox()
        Me.textBox8 = New Telerik.Reporting.TextBox()
        Me.txtStdQtyVal = New Telerik.Reporting.TextBox()
        Me.txtUnitVal = New Telerik.Reporting.TextBox()
        Me.txtKgsVal = New Telerik.Reporting.TextBox()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'detailSection1
        '
        Me.detailSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(7.629R)
        Me.detailSection1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.shape1, Me.txtTitle, Me.txtMachineNoLabel, Me.txtPartNoLabel, Me.txtMatTypeLabel, Me.txtMatGradLabel, Me.txtMachineNoVal, Me.txtPartNoVal, Me.txtMatTypeVal, Me.txtMatGradVal, Me.txtMakerLabel, Me.txtUseForLabel, Me.txtMakerVal, Me.txtUseForVal, Me.txtStdQtyLabel, Me.textBox6, Me.pictureBox1, Me.txtMatInfoLabel, Me.pictureBox3, Me.barcode1, Me.textBox1, Me.textBox8, Me.txtStdQtyVal, Me.txtUnitVal, Me.txtKgsVal})
        Me.detailSection1.Name = "detailSection1"
        '
        'shape1
        '
        Me.shape1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.199R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.shape1.Name = "shape1"
        Me.shape1.ShapeType = New Telerik.Reporting.Drawing.Shapes.PolygonShape(4, 45.0R, 5)
        Me.shape1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.138R), Telerik.Reporting.Drawing.Unit.Inch(7.3R))
        Me.shape1.Stretch = True
        Me.shape1.Style.LineWidth = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        '
        'txtTitle
        '
        Me.txtTitle.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(0.651R))
        Me.txtTitle.Name = "txtTitle"
        Me.txtTitle.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.137R), Telerik.Reporting.Drawing.Unit.Inch(0.391R))
        Me.txtTitle.Style.BackgroundColor = System.Drawing.Color.White
        Me.txtTitle.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtTitle.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtTitle.Style.Font.Bold = True
        Me.txtTitle.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtTitle.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtTitle.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtTitle.Value = "= ""RESIN MATERIAL WITHDRAWAL KANBAN ("" + Fields.fldIssuanceType + "")"""
        '
        'txtMachineNoLabel
        '
        Me.txtMachineNoLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.202R), Telerik.Reporting.Drawing.Unit.Inch(2.329R))
        Me.txtMachineNoLabel.Name = "txtMachineNoLabel"
        Me.txtMachineNoLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.587R))
        Me.txtMachineNoLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMachineNoLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMachineNoLabel.Style.Font.Bold = True
        Me.txtMachineNoLabel.Style.Font.Name = "Arial Black"
        Me.txtMachineNoLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtMachineNoLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMachineNoLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMachineNoLabel.Value = "MACHINE NO.:"
        '
        'txtPartNoLabel
        '
        Me.txtPartNoLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.202R), Telerik.Reporting.Drawing.Unit.Inch(2.917R))
        Me.txtPartNoLabel.Name = "txtPartNoLabel"
        Me.txtPartNoLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.579R))
        Me.txtPartNoLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNoLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNoLabel.Style.Font.Bold = True
        Me.txtPartNoLabel.Style.Font.Name = "Arial Black"
        Me.txtPartNoLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtPartNoLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtPartNoLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNoLabel.Value = "PART NO.:"
        '
        'txtMatTypeLabel
        '
        Me.txtMatTypeLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.202R), Telerik.Reporting.Drawing.Unit.Inch(3.496R))
        Me.txtMatTypeLabel.Name = "txtMatTypeLabel"
        Me.txtMatTypeLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.586R))
        Me.txtMatTypeLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatTypeLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatTypeLabel.Style.Font.Bold = True
        Me.txtMatTypeLabel.Style.Font.Name = "Arial Black"
        Me.txtMatTypeLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMatTypeLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatTypeLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatTypeLabel.Value = "MATERIAL TYPE:"
        '
        'txtMatGradLabel
        '
        Me.txtMatGradLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.202R), Telerik.Reporting.Drawing.Unit.Inch(4.082R))
        Me.txtMatGradLabel.Name = "txtMatGradLabel"
        Me.txtMatGradLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.586R))
        Me.txtMatGradLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatGradLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatGradLabel.Style.Font.Bold = True
        Me.txtMatGradLabel.Style.Font.Name = "Arial Black"
        Me.txtMatGradLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMatGradLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatGradLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatGradLabel.Value = "MATERIAL GRADE:"
        '
        'txtMachineNoVal
        '
        Me.txtMachineNoVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.661R), Telerik.Reporting.Drawing.Unit.Inch(2.329R))
        Me.txtMachineNoVal.Name = "txtMachineNoVal"
        Me.txtMachineNoVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.664R), Telerik.Reporting.Drawing.Unit.Inch(0.587R))
        Me.txtMachineNoVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMachineNoVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMachineNoVal.Style.Font.Bold = True
        Me.txtMachineNoVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMachineNoVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMachineNoVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMachineNoVal.Value = "= Fields.fldMachineNo"
        '
        'txtPartNoVal
        '
        Me.txtPartNoVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.66R), Telerik.Reporting.Drawing.Unit.Inch(2.917R))
        Me.txtPartNoVal.Name = "txtPartNoVal"
        Me.txtPartNoVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.664R), Telerik.Reporting.Drawing.Unit.Inch(0.579R))
        Me.txtPartNoVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNoVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNoVal.Style.Font.Bold = True
        Me.txtPartNoVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtPartNoVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtPartNoVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNoVal.Value = "= Fields.fldPartNo"
        '
        'txtMatTypeVal
        '
        Me.txtMatTypeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.66R), Telerik.Reporting.Drawing.Unit.Inch(3.496R))
        Me.txtMatTypeVal.Name = "txtMatTypeVal"
        Me.txtMatTypeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.664R), Telerik.Reporting.Drawing.Unit.Inch(0.586R))
        Me.txtMatTypeVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatTypeVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatTypeVal.Style.Font.Bold = True
        Me.txtMatTypeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMatTypeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatTypeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatTypeVal.Value = "= Fields.fldDesc"
        '
        'txtMatGradVal
        '
        Me.txtMatGradVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.66R), Telerik.Reporting.Drawing.Unit.Inch(4.082R))
        Me.txtMatGradVal.Name = "txtMatGradVal"
        Me.txtMatGradVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.664R), Telerik.Reporting.Drawing.Unit.Inch(0.586R))
        Me.txtMatGradVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatGradVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatGradVal.Style.Font.Bold = True
        Me.txtMatGradVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMatGradVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatGradVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatGradVal.Value = "= Fields.fldGrade"
        '
        'txtMakerLabel
        '
        Me.txtMakerLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.202R), Telerik.Reporting.Drawing.Unit.Inch(4.668R))
        Me.txtMakerLabel.Name = "txtMakerLabel"
        Me.txtMakerLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.535R))
        Me.txtMakerLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMakerLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMakerLabel.Style.Font.Bold = True
        Me.txtMakerLabel.Style.Font.Name = "Arial Black"
        Me.txtMakerLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtMakerLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMakerLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMakerLabel.Value = "MAKER:"
        '
        'txtUseForLabel
        '
        Me.txtUseForLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.199R), Telerik.Reporting.Drawing.Unit.Inch(5.203R))
        Me.txtUseForLabel.Name = "txtUseForLabel"
        Me.txtUseForLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.524R))
        Me.txtUseForLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtUseForLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtUseForLabel.Style.Font.Bold = True
        Me.txtUseForLabel.Style.Font.Name = "Arial Black"
        Me.txtUseForLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtUseForLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtUseForLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtUseForLabel.Value = "USE FOR MOLD PART:"
        '
        'txtMakerVal
        '
        Me.txtMakerVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.659R), Telerik.Reporting.Drawing.Unit.Inch(4.668R))
        Me.txtMakerVal.Name = "txtMakerVal"
        Me.txtMakerVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.665R), Telerik.Reporting.Drawing.Unit.Inch(0.535R))
        Me.txtMakerVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMakerVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMakerVal.Style.Font.Bold = True
        Me.txtMakerVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMakerVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMakerVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMakerVal.Value = "= Fields.fldMade"
        '
        'txtUseForVal
        '
        Me.txtUseForVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.658R), Telerik.Reporting.Drawing.Unit.Inch(5.213R))
        Me.txtUseForVal.Name = "txtUseForVal"
        Me.txtUseForVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.667R), Telerik.Reporting.Drawing.Unit.Inch(0.516R))
        Me.txtUseForVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtUseForVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtUseForVal.Style.Font.Bold = True
        Me.txtUseForVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtUseForVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtUseForVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtUseForVal.Value = "= Fields.fldUsedFor"
        '
        'txtStdQtyLabel
        '
        Me.txtStdQtyLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.202R), Telerik.Reporting.Drawing.Unit.Inch(5.727R))
        Me.txtStdQtyLabel.Name = "txtStdQtyLabel"
        Me.txtStdQtyLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.458R), Telerik.Reporting.Drawing.Unit.Inch(0.526R))
        Me.txtStdQtyLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtStdQtyLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtStdQtyLabel.Style.Font.Bold = True
        Me.txtStdQtyLabel.Style.Font.Name = "Arial Black"
        Me.txtStdQtyLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtStdQtyLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtStdQtyLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtStdQtyLabel.Value = "STD. QTY:"
        '
        'textBox6
        '
        Me.textBox6.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.661R), Telerik.Reporting.Drawing.Unit.Inch(5.727R))
        Me.textBox6.Name = "textBox6"
        Me.textBox6.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.664R), Telerik.Reporting.Drawing.Unit.Inch(0.526R))
        Me.textBox6.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox6.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.textBox6.Style.Font.Bold = True
        Me.textBox6.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.textBox6.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox6.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox6.Value = ""
        '
        'pictureBox1
        '
        Me.pictureBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.658R), Telerik.Reporting.Drawing.Unit.Inch(6.253R))
        Me.pictureBox1.MimeType = ""
        Me.pictureBox1.Name = "pictureBox1"
        Me.pictureBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.665R), Telerik.Reporting.Drawing.Unit.Inch(1.189R))
        Me.pictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.Stretch
        Me.pictureBox1.Value = "=Fields.fldPhoto"
        '
        'txtMatInfoLabel
        '
        Me.txtMatInfoLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.201R), Telerik.Reporting.Drawing.Unit.Inch(6.253R))
        Me.txtMatInfoLabel.Name = "txtMatInfoLabel"
        Me.txtMatInfoLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.459R), Telerik.Reporting.Drawing.Unit.Inch(1.189R))
        Me.txtMatInfoLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatInfoLabel.Style.BorderStyle.Left = Telerik.Reporting.Drawing.BorderType.None
        Me.txtMatInfoLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatInfoLabel.Style.Font.Bold = True
        Me.txtMatInfoLabel.Style.Font.Name = "Arial Black"
        Me.txtMatInfoLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtMatInfoLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatInfoLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatInfoLabel.Value = "MATERIAL INFORMATION:"
        '
        'pictureBox3
        '
        Me.pictureBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.201R), Telerik.Reporting.Drawing.Unit.Inch(0.395R))
        Me.pictureBox3.MimeType = "image/png"
        Me.pictureBox3.Name = "pictureBox3"
        Me.pictureBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.099R), Telerik.Reporting.Drawing.Unit.Inch(0.256R))
        Me.pictureBox3.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.ScaleProportional
        Me.pictureBox3.Style.Font.Bold = True
        Me.pictureBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.pictureBox3.Style.Padding.Bottom = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.pictureBox3.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.pictureBox3.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.pictureBox3.Style.Padding.Top = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.pictureBox3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.pictureBox3.StyleName = ""
        Me.pictureBox3.Value = CType(resources.GetObject("pictureBox3.Value"), Object)
        '
        'barcode1
        '
        Me.barcode1.Encoder = QrCodeEncoder1
        Me.barcode1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.18R), Telerik.Reporting.Drawing.Unit.Inch(1.198R))
        Me.barcode1.Name = "barcode1"
        Me.barcode1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.966R), Telerik.Reporting.Drawing.Unit.Inch(0.965R))
        Me.barcode1.Stretch = True
        Me.barcode1.Value = "= Fields.qrCode"
        '
        'textBox1
        '
        Me.textBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.1R), Telerik.Reporting.Drawing.Unit.Inch(0.535R))
        Me.textBox1.Name = "textBox1"
        Me.textBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.691R), Telerik.Reporting.Drawing.Unit.Inch(0.096R))
        Me.textBox1.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox1.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.textBox1.Style.Font.Bold = False
        Me.textBox1.Style.Font.Name = "Arial"
        Me.textBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(4.0R)
        Me.textBox1.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox1.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox1.Value = "ESTABLISHED DATE:"
        '
        'textBox8
        '
        Me.textBox8.Format = "{0:d}"
        Me.textBox8.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.791R), Telerik.Reporting.Drawing.Unit.Inch(0.535R))
        Me.textBox8.Name = "textBox8"
        Me.textBox8.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.546R), Telerik.Reporting.Drawing.Unit.Inch(0.096R))
        Me.textBox8.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox8.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.textBox8.Style.Font.Bold = False
        Me.textBox8.Style.Font.Name = "Arial"
        Me.textBox8.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(4.0R)
        Me.textBox8.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox8.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox8.Value = "=Fields.fldDateAdded"
        '
        'txtStdQtyVal
        '
        Me.txtStdQtyVal.Format = "{0:N0}"
        Me.txtStdQtyVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.655R), Telerik.Reporting.Drawing.Unit.Inch(5.854R))
        Me.txtStdQtyVal.Name = "txtStdQtyVal"
        Me.txtStdQtyVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.828R), Telerik.Reporting.Drawing.Unit.Inch(0.179R))
        Me.txtStdQtyVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.txtStdQtyVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtStdQtyVal.Style.Font.Bold = True
        Me.txtStdQtyVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtStdQtyVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.txtStdQtyVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtStdQtyVal.Value = "= Fields.fldStdQty"
        '
        'txtUnitVal
        '
        Me.txtUnitVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.484R), Telerik.Reporting.Drawing.Unit.Inch(5.853R))
        Me.txtUnitVal.Name = "txtUnitVal"
        Me.txtUnitVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.838R), Telerik.Reporting.Drawing.Unit.Inch(0.18R))
        Me.txtUnitVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.txtUnitVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtUnitVal.Style.Font.Bold = True
        Me.txtUnitVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtUnitVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtUnitVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtUnitVal.Value = "= Fields.fldUnit"
        '
        'txtKgsVal
        '
        Me.txtKgsVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.657R), Telerik.Reporting.Drawing.Unit.Inch(6.033R))
        Me.txtKgsVal.Name = "txtKgsVal"
        Me.txtKgsVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.665R), Telerik.Reporting.Drawing.Unit.Inch(0.167R))
        Me.txtKgsVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.txtKgsVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtKgsVal.Style.Font.Bold = True
        Me.txtKgsVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtKgsVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtKgsVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtKgsVal.Value = "= ""("" + Fields.fldKgs + ""Kgs.)"""
        '
        'rptResinMatWithdrawKanban
        '
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.detailSection1})
        Me.Name = "rptResinInfoLabel"
        Me.PageSettings.ColumnCount = 2
        Me.PageSettings.ColumnSpacing = Telerik.Reporting.Drawing.Unit.Inch(0R)
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.05R), Telerik.Reporting.Drawing.Unit.Inch(0.05R))
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
        ReportParameter1.AllowNull = True
        ReportParameter1.Name = "parIdArray"
        Me.ReportParameters.Add(ReportParameter1)
        StyleRule1.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule1.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule1.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule2.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        Me.StyleSheet.AddRange(New Telerik.Reporting.Drawing.StyleRule() {StyleRule1, StyleRule2})
        Me.Width = Telerik.Reporting.Drawing.Unit.Inch(3.634R)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents detailSection1 As Telerik.Reporting.DetailSection
    Friend WithEvents shape1 As Telerik.Reporting.Shape
    Friend WithEvents txtTitle As Telerik.Reporting.TextBox
    Friend WithEvents txtMachineNoLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNoLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMatTypeLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMatGradLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMachineNoVal As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNoVal As Telerik.Reporting.TextBox
    Friend WithEvents txtMatTypeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtMatGradVal As Telerik.Reporting.TextBox
    Friend WithEvents txtMakerLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtUseForLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMakerVal As Telerik.Reporting.TextBox
    Friend WithEvents txtUseForVal As Telerik.Reporting.TextBox
    Friend WithEvents txtStdQtyLabel As Telerik.Reporting.TextBox
    Friend WithEvents textBox6 As Telerik.Reporting.TextBox
    Friend WithEvents pictureBox1 As Telerik.Reporting.PictureBox
    Friend WithEvents txtMatInfoLabel As Telerik.Reporting.TextBox
    Friend WithEvents pictureBox3 As Telerik.Reporting.PictureBox
    Friend WithEvents barcode1 As Telerik.Reporting.Barcode
    Friend WithEvents textBox1 As Telerik.Reporting.TextBox
    Friend WithEvents textBox8 As Telerik.Reporting.TextBox
    Friend WithEvents txtStdQtyVal As Telerik.Reporting.TextBox
    Friend WithEvents txtUnitVal As Telerik.Reporting.TextBox
    Friend WithEvents txtKgsVal As Telerik.Reporting.TextBox
End Class