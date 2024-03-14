Partial Class rptIMMachineLabel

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
        Me.txtMatTypeVal = New Telerik.Reporting.TextBox()
        Me.txtDryingTimeLabel = New Telerik.Reporting.TextBox()
        Me.txtDryingTimeVal = New Telerik.Reporting.TextBox()
        Me.txtDryingTempVal = New Telerik.Reporting.TextBox()
        Me.txtDryingTempCelcius = New Telerik.Reporting.TextBox()
        Me.txtDryingTempSymbol = New Telerik.Reporting.TextBox()
        Me.barcode1 = New Telerik.Reporting.Barcode()
        Me.txtDryingTempLabel = New Telerik.Reporting.TextBox()
        Me.txtGradeVal = New Telerik.Reporting.TextBox()
        Me.txtPartNoVal = New Telerik.Reporting.TextBox()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'detailSection1
        '
        Me.detailSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(4.0R)
        Me.detailSection1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.shape1, Me.txtMatTypeVal, Me.txtDryingTimeLabel, Me.txtDryingTimeVal, Me.txtDryingTempVal, Me.txtDryingTempCelcius, Me.txtDryingTempSymbol, Me.barcode1, Me.txtDryingTempLabel, Me.txtGradeVal, Me.txtPartNoVal})
        Me.detailSection1.Name = "detailSection1"
        '
        'shape1
        '
        Me.shape1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.shape1.Name = "shape1"
        Me.shape1.ShapeType = New Telerik.Reporting.Drawing.Shapes.PolygonShape(4, 45.0R, 10)
        Me.shape1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(6.908R), Telerik.Reporting.Drawing.Unit.Inch(3.7R))
        Me.shape1.Stretch = True
        '
        'txtMatTypeVal
        '
        Me.txtMatTypeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.313R), Telerik.Reporting.Drawing.Unit.Inch(1.3R))
        Me.txtMatTypeVal.Name = "txtMatTypeVal"
        Me.txtMatTypeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(6.691R), Telerik.Reporting.Drawing.Unit.Inch(1.229R))
        Me.txtMatTypeVal.Style.Font.Bold = True
        Me.txtMatTypeVal.Style.Font.Name = "Arial Black"
        Me.txtMatTypeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(40.0R)
        Me.txtMatTypeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatTypeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatTypeVal.Value = "= Fields.fldDesc"
        '
        'txtDryingTimeLabel
        '
        Me.txtDryingTimeLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.2R), Telerik.Reporting.Drawing.Unit.Inch(0.8R))
        Me.txtDryingTimeLabel.Name = "txtDryingTimeLabel"
        Me.txtDryingTimeLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.908R), Telerik.Reporting.Drawing.Unit.Inch(0.5R))
        Me.txtDryingTimeLabel.Style.Font.Bold = True
        Me.txtDryingTimeLabel.Style.Font.Name = "Arial"
        Me.txtDryingTimeLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.txtDryingTimeLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtDryingTimeLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtDryingTimeLabel.Value = "DRYING TIME:"
        '
        'txtDryingTimeVal
        '
        Me.txtDryingTimeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.108R), Telerik.Reporting.Drawing.Unit.Inch(0.8R))
        Me.txtDryingTimeVal.Name = "txtDryingTimeVal"
        Me.txtDryingTimeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.508R), Telerik.Reporting.Drawing.Unit.Inch(0.5R))
        Me.txtDryingTimeVal.Style.Font.Bold = True
        Me.txtDryingTimeVal.Style.Font.Name = "Arial"
        Me.txtDryingTimeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(20.0R)
        Me.txtDryingTimeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtDryingTimeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtDryingTimeVal.Value = "= Fields.fldDryingTime"
        '
        'txtDryingTempVal
        '
        Me.txtDryingTempVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.108R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.txtDryingTempVal.Name = "txtDryingTempVal"
        Me.txtDryingTempVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.9R), Telerik.Reporting.Drawing.Unit.Inch(0.5R))
        Me.txtDryingTempVal.Style.Font.Bold = True
        Me.txtDryingTempVal.Style.Font.Name = "Arial"
        Me.txtDryingTempVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(16.0R)
        Me.txtDryingTempVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtDryingTempVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtDryingTempVal.Value = "= Fields.fldDryingTemp"
        '
        'txtDryingTempCelcius
        '
        Me.txtDryingTempCelcius.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.115R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.txtDryingTempCelcius.Name = "txtDryingTempCelcius"
        Me.txtDryingTempCelcius.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.5R))
        Me.txtDryingTempCelcius.Style.Font.Bold = True
        Me.txtDryingTempCelcius.Style.Font.Name = "Arial"
        Me.txtDryingTempCelcius.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(20.0R)
        Me.txtDryingTempCelcius.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtDryingTempCelcius.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtDryingTempCelcius.Value = "C"
        '
        'txtDryingTempSymbol
        '
        Me.txtDryingTempSymbol.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.008R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.txtDryingTempSymbol.Name = "txtDryingTempSymbol"
        Me.txtDryingTempSymbol.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.108R), Telerik.Reporting.Drawing.Unit.Inch(0.5R))
        Me.txtDryingTempSymbol.Style.Font.Bold = True
        Me.txtDryingTempSymbol.Style.Font.Name = "Arial"
        Me.txtDryingTempSymbol.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtDryingTempSymbol.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtDryingTempSymbol.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtDryingTempSymbol.Value = "0" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'barcode1
        '
        Me.barcode1.Encoder = QrCodeEncoder1
        Me.barcode1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.838R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.barcode1.Name = "barcode1"
        Me.barcode1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.896R), Telerik.Reporting.Drawing.Unit.Inch(0.896R))
        Me.barcode1.Stretch = True
        Me.barcode1.Value = "= Fields.qrCode"
        '
        'txtDryingTempLabel
        '
        Me.txtDryingTempLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.2R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.txtDryingTempLabel.Name = "txtDryingTempLabel"
        Me.txtDryingTempLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.908R), Telerik.Reporting.Drawing.Unit.Inch(0.5R))
        Me.txtDryingTempLabel.Style.Font.Bold = True
        Me.txtDryingTempLabel.Style.Font.Name = "Arial"
        Me.txtDryingTempLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(18.0R)
        Me.txtDryingTempLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtDryingTempLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtDryingTempLabel.Value = "DRYING TEMP:"
        '
        'txtGradeVal
        '
        Me.txtGradeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.313R), Telerik.Reporting.Drawing.Unit.Inch(2.529R))
        Me.txtGradeVal.Name = "txtGradeVal"
        Me.txtGradeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(6.691R), Telerik.Reporting.Drawing.Unit.Inch(1.184R))
        Me.txtGradeVal.Style.Font.Bold = True
        Me.txtGradeVal.Style.Font.Name = "Arial Black"
        Me.txtGradeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(40.0R)
        Me.txtGradeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtGradeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtGradeVal.Value = "= Fields.qrGrade"
        '
        'txtPartNoVal
        '
        Me.txtPartNoVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.313R), Telerik.Reporting.Drawing.Unit.Inch(0.3R))
        Me.txtPartNoVal.Name = "txtPartNoVal"
        Me.txtPartNoVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.887R), Telerik.Reporting.Drawing.Unit.Inch(1.0R))
        Me.txtPartNoVal.Style.Font.Bold = True
        Me.txtPartNoVal.Style.Font.Name = "Arial Black"
        Me.txtPartNoVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(26.0R)
        Me.txtPartNoVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.txtPartNoVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNoVal.Value = "= Fields.fldPartNo"
        '
        'rptIMMachineLabel
        '
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.detailSection1})
        Me.Name = "rptIMMachineLabel"
        Me.PageSettings.ColumnCount = 1
        Me.PageSettings.ColumnSpacing = Telerik.Reporting.Drawing.Unit.Inch(0R)
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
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
        Me.Width = Telerik.Reporting.Drawing.Unit.Inch(7.868R)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub
    Friend WithEvents detailSection1 As Telerik.Reporting.DetailSection
    Friend WithEvents shape1 As Telerik.Reporting.Shape
    Friend WithEvents txtMatTypeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtDryingTimeLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtDryingTimeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtDryingTempVal As Telerik.Reporting.TextBox
    Friend WithEvents txtDryingTempCelcius As Telerik.Reporting.TextBox
    Friend WithEvents txtDryingTempSymbol As Telerik.Reporting.TextBox
    Friend WithEvents barcode1 As Telerik.Reporting.Barcode
    Friend WithEvents txtDryingTempLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtGradeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtPartNoVal As Telerik.Reporting.TextBox
End Class