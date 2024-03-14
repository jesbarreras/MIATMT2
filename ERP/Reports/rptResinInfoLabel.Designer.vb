Partial Class rptResinInfoLabel

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim QrCodeEncoder1 As Telerik.Reporting.Barcodes.QRCodeEncoder = New Telerik.Reporting.Barcodes.QRCodeEncoder()
        Dim ReportParameter1 As Telerik.Reporting.ReportParameter = New Telerik.Reporting.ReportParameter()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Dim StyleRule2 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.detailSection1 = New Telerik.Reporting.DetailSection()
        Me.panel1 = New Telerik.Reporting.Panel()
        Me.txtPartNoVal = New Telerik.Reporting.TextBox()
        Me.txtGradeLabel = New Telerik.Reporting.TextBox()
        Me.txtMadeLabel = New Telerik.Reporting.TextBox()
        Me.txtReceivedDateLabel = New Telerik.Reporting.TextBox()
        Me.txtMatTypeVal = New Telerik.Reporting.TextBox()
        Me.txtGradeVal = New Telerik.Reporting.TextBox()
        Me.txtMadeVal = New Telerik.Reporting.TextBox()
        Me.txtReceivedDateVal = New Telerik.Reporting.TextBox()
        Me.barcode1 = New Telerik.Reporting.Barcode()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'detailSection1
        '
        Me.detailSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(1.9R)
        Me.detailSection1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.panel1})
        Me.detailSection1.Name = "detailSection1"
        '
        'panel1
        '
        Me.panel1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.txtPartNoVal, Me.txtGradeLabel, Me.txtMadeLabel, Me.txtReceivedDateLabel, Me.txtMatTypeVal, Me.txtGradeVal, Me.txtMadeVal, Me.txtReceivedDateVal, Me.barcode1})
        Me.panel1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.02R), Telerik.Reporting.Drawing.Unit.Inch(0.152R))
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.405R), Telerik.Reporting.Drawing.Unit.Inch(1.648R))
        Me.panel1.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.panel1.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        '
        'txtPartNoVal
        '
        Me.txtPartNoVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.txtPartNoVal.Name = "txtPartNoVal"
        Me.txtPartNoVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.448R))
        Me.txtPartNoVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtPartNoVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtPartNoVal.Style.Font.Bold = True
        Me.txtPartNoVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtPartNoVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtPartNoVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtPartNoVal.Value = "= Fields.fldPartNo"
        '
        'txtGradeLabel
        '
        Me.txtGradeLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0.448R))
        Me.txtGradeLabel.Name = "txtGradeLabel"
        Me.txtGradeLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.387R))
        Me.txtGradeLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtGradeLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtGradeLabel.Style.Font.Bold = True
        Me.txtGradeLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtGradeLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtGradeLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtGradeLabel.Value = "GRADE:"
        '
        'txtMadeLabel
        '
        Me.txtMadeLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0.835R))
        Me.txtMadeLabel.Name = "txtMadeLabel"
        Me.txtMadeLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.387R))
        Me.txtMadeLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMadeLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMadeLabel.Style.Font.Bold = True
        Me.txtMadeLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.txtMadeLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMadeLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMadeLabel.Value = "MADE:"
        '
        'txtReceivedDateLabel
        '
        Me.txtReceivedDateLabel.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(1.222R))
        Me.txtReceivedDateLabel.Name = "txtReceivedDateLabel"
        Me.txtReceivedDateLabel.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.426R))
        Me.txtReceivedDateLabel.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtReceivedDateLabel.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtReceivedDateLabel.Style.Font.Bold = True
        Me.txtReceivedDateLabel.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtReceivedDateLabel.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtReceivedDateLabel.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtReceivedDateLabel.Value = "RECEIVED DATE:"
        '
        'txtMatTypeVal
        '
        Me.txtMatTypeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.txtMatTypeVal.Name = "txtMatTypeVal"
        Me.txtMatTypeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.515R), Telerik.Reporting.Drawing.Unit.Inch(0.448R))
        Me.txtMatTypeVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMatTypeVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMatTypeVal.Style.Font.Bold = True
        Me.txtMatTypeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtMatTypeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMatTypeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMatTypeVal.Value = "= Fields.fldDesc"
        '
        'txtGradeVal
        '
        Me.txtGradeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.448R))
        Me.txtGradeVal.Name = "txtGradeVal"
        Me.txtGradeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.515R), Telerik.Reporting.Drawing.Unit.Inch(0.387R))
        Me.txtGradeVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtGradeVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtGradeVal.Style.Font.Bold = True
        Me.txtGradeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(10.0R)
        Me.txtGradeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtGradeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtGradeVal.Value = "= Fields.fldGrade"
        '
        'txtMadeVal
        '
        Me.txtMadeVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(0.835R))
        Me.txtMadeVal.Name = "txtMadeVal"
        Me.txtMadeVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.405R), Telerik.Reporting.Drawing.Unit.Inch(0.387R))
        Me.txtMadeVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtMadeVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtMadeVal.Style.Font.Bold = True
        Me.txtMadeVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.txtMadeVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtMadeVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtMadeVal.Value = "= Fields.fldMade"
        '
        'txtReceivedDateVal
        '
        Me.txtReceivedDateVal.Format = "{0:MMMM dd, yyyy}"
        Me.txtReceivedDateVal.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.0R), Telerik.Reporting.Drawing.Unit.Inch(1.222R))
        Me.txtReceivedDateVal.Name = "txtReceivedDateVal"
        Me.txtReceivedDateVal.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.405R), Telerik.Reporting.Drawing.Unit.Inch(0.426R))
        Me.txtReceivedDateVal.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.Solid
        Me.txtReceivedDateVal.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Point(0.5R)
        Me.txtReceivedDateVal.Style.Font.Bold = True
        Me.txtReceivedDateVal.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(11.0R)
        Me.txtReceivedDateVal.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.txtReceivedDateVal.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.txtReceivedDateVal.Value = "= Fields.fldReceivedDate"
        '
        'barcode1
        '
        Me.barcode1.Encoder = QrCodeEncoder1
        Me.barcode1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.583R), Telerik.Reporting.Drawing.Unit.Inch(0.048R))
        Me.barcode1.Name = "barcode1"
        Me.barcode1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.743R), Telerik.Reporting.Drawing.Unit.Inch(0.743R))
        Me.barcode1.Stretch = True
        Me.barcode1.Value = "= Fields.qrCode"
        '
        'rptResinInfoLabel
        '
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.detailSection1})
        Me.Name = "rptResinInfoLabel"
        Me.PageSettings.ColumnCount = 2
        Me.PageSettings.ColumnSpacing = Telerik.Reporting.Drawing.Unit.Inch(0R)
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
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
    Friend WithEvents panel1 As Telerik.Reporting.Panel
    Friend WithEvents txtPartNoVal As Telerik.Reporting.TextBox
    Friend WithEvents txtGradeLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMadeLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtReceivedDateLabel As Telerik.Reporting.TextBox
    Friend WithEvents txtMatTypeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtGradeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtMadeVal As Telerik.Reporting.TextBox
    Friend WithEvents txtReceivedDateVal As Telerik.Reporting.TextBox
    Friend WithEvents barcode1 As Telerik.Reporting.Barcode
End Class