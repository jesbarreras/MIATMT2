Partial Class rptSalesInvoice_ver2

    'NOTE: The following procedure is required by the telerik Reporting Designer
    'It can be modified using the telerik Reporting Designer.  
    'Do not modify it using the code editor.
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(rptSalesInvoice_ver2))
        Dim TableGroup1 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup2 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup3 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup4 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup5 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup6 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup7 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup8 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup9 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup10 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup11 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup12 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup13 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup14 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup15 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup16 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup17 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup18 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup19 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim TableGroup20 As Telerik.Reporting.TableGroup = New Telerik.Reporting.TableGroup()
        Dim ReportParameter1 As Telerik.Reporting.ReportParameter = New Telerik.Reporting.ReportParameter()
        Dim ReportParameter2 As Telerik.Reporting.ReportParameter = New Telerik.Reporting.ReportParameter()
        Dim StyleRule1 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Dim StyleRule2 As Telerik.Reporting.Drawing.StyleRule = New Telerik.Reporting.Drawing.StyleRule()
        Me.textBox35 = New Telerik.Reporting.TextBox()
        Me.textBox37 = New Telerik.Reporting.TextBox()
        Me.textBox39 = New Telerik.Reporting.TextBox()
        Me.textBox49 = New Telerik.Reporting.TextBox()
        Me.textBox26 = New Telerik.Reporting.TextBox()
        Me.textBox41 = New Telerik.Reporting.TextBox()
        Me.textBox43 = New Telerik.Reporting.TextBox()
        Me.textBox45 = New Telerik.Reporting.TextBox()
        Me.textBox47 = New Telerik.Reporting.TextBox()
        Me.textBox60 = New Telerik.Reporting.TextBox()
        Me.textBox61 = New Telerik.Reporting.TextBox()
        Me.textBox62 = New Telerik.Reporting.TextBox()
        Me.textBox63 = New Telerik.Reporting.TextBox()
        Me.textBox64 = New Telerik.Reporting.TextBox()
        Me.textBox65 = New Telerik.Reporting.TextBox()
        Me.textBox66 = New Telerik.Reporting.TextBox()
        Me.textBox67 = New Telerik.Reporting.TextBox()
        Me.dsMain = New Telerik.Reporting.SqlDataSource()
        Me.dsItems = New Telerik.Reporting.SqlDataSource()
        Me.pageHeaderSection1 = New Telerik.Reporting.PageHeaderSection()
        Me.detailSection1 = New Telerik.Reporting.DetailSection()
        Me.panel1 = New Telerik.Reporting.Panel()
        Me.pictureBox1 = New Telerik.Reporting.PictureBox()
        Me.textBox1 = New Telerik.Reporting.TextBox()
        Me.textBox2 = New Telerik.Reporting.TextBox()
        Me.textBox3 = New Telerik.Reporting.TextBox()
        Me.textBox4 = New Telerik.Reporting.TextBox()
        Me.textBox5 = New Telerik.Reporting.TextBox()
        Me.textBox6 = New Telerik.Reporting.TextBox()
        Me.textBox7 = New Telerik.Reporting.TextBox()
        Me.textBox8 = New Telerik.Reporting.TextBox()
        Me.textBox9 = New Telerik.Reporting.TextBox()
        Me.textBox10 = New Telerik.Reporting.TextBox()
        Me.textBox11 = New Telerik.Reporting.TextBox()
        Me.textBox12 = New Telerik.Reporting.TextBox()
        Me.textBox13 = New Telerik.Reporting.TextBox()
        Me.textBox22 = New Telerik.Reporting.TextBox()
        Me.textBox21 = New Telerik.Reporting.TextBox()
        Me.textBox20 = New Telerik.Reporting.TextBox()
        Me.textBox19 = New Telerik.Reporting.TextBox()
        Me.textBox18 = New Telerik.Reporting.TextBox()
        Me.textBox17 = New Telerik.Reporting.TextBox()
        Me.textBox16 = New Telerik.Reporting.TextBox()
        Me.textBox15 = New Telerik.Reporting.TextBox()
        Me.textBox14 = New Telerik.Reporting.TextBox()
        Me.textBox23 = New Telerik.Reporting.TextBox()
        Me.textBox24 = New Telerik.Reporting.TextBox()
        Me.textBox25 = New Telerik.Reporting.TextBox()
        Me.textBox27 = New Telerik.Reporting.TextBox()
        Me.textBox28 = New Telerik.Reporting.TextBox()
        Me.textBox29 = New Telerik.Reporting.TextBox()
        Me.textBox30 = New Telerik.Reporting.TextBox()
        Me.textBox31 = New Telerik.Reporting.TextBox()
        Me.textBox32 = New Telerik.Reporting.TextBox()
        Me.textBox33 = New Telerik.Reporting.TextBox()
        Me.textBox34 = New Telerik.Reporting.TextBox()
        Me.textBox253 = New Telerik.Reporting.TextBox()
        Me.textBox68 = New Telerik.Reporting.TextBox()
        Me.textBox69 = New Telerik.Reporting.TextBox()
        Me.textBox70 = New Telerik.Reporting.TextBox()
        Me.textBox71 = New Telerik.Reporting.TextBox()
        Me.textBox72 = New Telerik.Reporting.TextBox()
        Me.textBox73 = New Telerik.Reporting.TextBox()
        Me.textBox74 = New Telerik.Reporting.TextBox()
        Me.textBox75 = New Telerik.Reporting.TextBox()
        Me.textBox76 = New Telerik.Reporting.TextBox()
        Me.textBox77 = New Telerik.Reporting.TextBox()
        Me.textBox78 = New Telerik.Reporting.TextBox()
        Me.table1 = New Telerik.Reporting.Table()
        Me.textBox36 = New Telerik.Reporting.TextBox()
        Me.textBox38 = New Telerik.Reporting.TextBox()
        Me.textBox40 = New Telerik.Reporting.TextBox()
        Me.textBox42 = New Telerik.Reporting.TextBox()
        Me.textBox44 = New Telerik.Reporting.TextBox()
        Me.textBox46 = New Telerik.Reporting.TextBox()
        Me.textBox48 = New Telerik.Reporting.TextBox()
        Me.textBox50 = New Telerik.Reporting.TextBox()
        Me.textBox254 = New Telerik.Reporting.TextBox()
        Me.textBox51 = New Telerik.Reporting.TextBox()
        Me.table2 = New Telerik.Reporting.Table()
        Me.textBox52 = New Telerik.Reporting.TextBox()
        Me.textBox53 = New Telerik.Reporting.TextBox()
        Me.textBox54 = New Telerik.Reporting.TextBox()
        Me.textBox55 = New Telerik.Reporting.TextBox()
        Me.textBox56 = New Telerik.Reporting.TextBox()
        Me.textBox57 = New Telerik.Reporting.TextBox()
        Me.textBox58 = New Telerik.Reporting.TextBox()
        Me.textBox59 = New Telerik.Reporting.TextBox()
        Me.panel2 = New Telerik.Reporting.Panel()
        Me.textBox220 = New Telerik.Reporting.TextBox()
        Me.textBox221 = New Telerik.Reporting.TextBox()
        Me.textBox222 = New Telerik.Reporting.TextBox()
        Me.textBox223 = New Telerik.Reporting.TextBox()
        Me.textBox224 = New Telerik.Reporting.TextBox()
        Me.textBox225 = New Telerik.Reporting.TextBox()
        Me.textBox226 = New Telerik.Reporting.TextBox()
        Me.textBox227 = New Telerik.Reporting.TextBox()
        Me.textBox228 = New Telerik.Reporting.TextBox()
        Me.textBox229 = New Telerik.Reporting.TextBox()
        Me.textBox230 = New Telerik.Reporting.TextBox()
        Me.textBox231 = New Telerik.Reporting.TextBox()
        Me.textBox232 = New Telerik.Reporting.TextBox()
        Me.textBox233 = New Telerik.Reporting.TextBox()
        Me.textBox234 = New Telerik.Reporting.TextBox()
        Me.textBox236 = New Telerik.Reporting.TextBox()
        Me.textBox235 = New Telerik.Reporting.TextBox()
        Me.textBox237 = New Telerik.Reporting.TextBox()
        Me.textBox238 = New Telerik.Reporting.TextBox()
        Me.textBox239 = New Telerik.Reporting.TextBox()
        Me.textBox242 = New Telerik.Reporting.TextBox()
        Me.textBox241 = New Telerik.Reporting.TextBox()
        Me.textBox240 = New Telerik.Reporting.TextBox()
        Me.textBox245 = New Telerik.Reporting.TextBox()
        Me.textBox244 = New Telerik.Reporting.TextBox()
        Me.textBox243 = New Telerik.Reporting.TextBox()
        Me.textBox248 = New Telerik.Reporting.TextBox()
        Me.textBox247 = New Telerik.Reporting.TextBox()
        Me.textBox246 = New Telerik.Reporting.TextBox()
        Me.textBox249 = New Telerik.Reporting.TextBox()
        Me.textBox250 = New Telerik.Reporting.TextBox()
        Me.textBox251 = New Telerik.Reporting.TextBox()
        Me.textBox252 = New Telerik.Reporting.TextBox()
        Me.pageFooterSection1 = New Telerik.Reporting.PageFooterSection()
        CType(Me, System.ComponentModel.ISupportInitialize).BeginInit()
        '
        'textBox35
        '
        Me.textBox35.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox35.Name = "textBox35"
        Me.textBox35.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.022R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox35.Style.Font.Bold = True
        Me.textBox35.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox35.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox35.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox35.Value = "Ref. No."
        '
        'textBox37
        '
        Me.textBox37.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox37.Name = "textBox37"
        Me.textBox37.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.334R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox37.Style.Font.Bold = True
        Me.textBox37.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox37.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox37.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox37.Value = "Part No."
        '
        'textBox39
        '
        Me.textBox39.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox39.Name = "textBox39"
        Me.textBox39.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.821R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox39.Style.Font.Bold = True
        Me.textBox39.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox39.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox39.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox49
        '
        Me.textBox49.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox49.Name = "textBox49"
        Me.textBox49.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.67R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox49.Style.Font.Bold = True
        Me.textBox49.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox49.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox49.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox49.StyleName = ""
        Me.textBox49.Value = "Part Name"
        '
        'textBox26
        '
        Me.textBox26.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox26.Name = "textBox26"
        Me.textBox26.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.985R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox26.Style.Font.Bold = True
        Me.textBox26.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox26.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox26.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox26.StyleName = ""
        Me.textBox26.Value = "Desciption"
        '
        'textBox41
        '
        Me.textBox41.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox41.Name = "textBox41"
        Me.textBox41.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.624R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox41.Style.Font.Bold = True
        Me.textBox41.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox41.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox41.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox41.StyleName = ""
        Me.textBox41.Value = "UNIT PRICE"
        '
        'textBox43
        '
        Me.textBox43.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox43.Name = "textBox43"
        Me.textBox43.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.574R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox43.Style.Font.Bold = True
        Me.textBox43.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox43.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox43.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox43.StyleName = ""
        Me.textBox43.Value = "QUANTITY"
        '
        'textBox45
        '
        Me.textBox45.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox45.Name = "textBox45"
        Me.textBox45.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.328R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox45.Style.Font.Bold = True
        Me.textBox45.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox45.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox45.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox45.StyleName = ""
        Me.textBox45.Value = "UNIT"
        '
        'textBox47
        '
        Me.textBox47.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox47.Name = "textBox47"
        Me.textBox47.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.642R), Telerik.Reporting.Drawing.Unit.Inch(0.136R))
        Me.textBox47.Style.Font.Bold = True
        Me.textBox47.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox47.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox47.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox47.StyleName = ""
        Me.textBox47.Value = "AMOUNT"
        '
        'textBox60
        '
        Me.textBox60.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox60.Name = "textBox60"
        Me.textBox60.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.024R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox60.Style.Font.Bold = True
        Me.textBox60.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox60.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox60.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox61
        '
        Me.textBox61.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox61.Name = "textBox61"
        Me.textBox61.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.32R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox61.Style.Font.Bold = True
        Me.textBox61.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox61.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox61.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox62
        '
        Me.textBox62.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox62.Name = "textBox62"
        Me.textBox62.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.822R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox62.Style.Font.Bold = True
        Me.textBox62.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox62.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox62.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        '
        'textBox63
        '
        Me.textBox63.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox63.Name = "textBox63"
        Me.textBox63.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.659R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox63.Style.Font.Bold = True
        Me.textBox63.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox63.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox63.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox63.StyleName = ""
        '
        'textBox64
        '
        Me.textBox64.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox64.Name = "textBox64"
        Me.textBox64.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.625R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox64.Style.Font.Bold = True
        Me.textBox64.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox64.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox64.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox64.StyleName = ""
        '
        'textBox65
        '
        Me.textBox65.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox65.Name = "textBox65"
        Me.textBox65.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.575R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox65.Style.Font.Bold = True
        Me.textBox65.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox65.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox65.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox65.StyleName = ""
        '
        'textBox66
        '
        Me.textBox66.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox66.Name = "textBox66"
        Me.textBox66.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.329R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox66.Style.Font.Bold = True
        Me.textBox66.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox66.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox66.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox66.StyleName = ""
        '
        'textBox67
        '
        Me.textBox67.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox67.Name = "textBox67"
        Me.textBox67.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.645R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox67.Style.Font.Bold = True
        Me.textBox67.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox67.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox67.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox67.StyleName = ""
        '
        'dsMain
        '
        Me.dsMain.ConnectionString = "server=192.168.191.22;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbM" &
    "IA;"
        Me.dsMain.Name = "dsMain"
        Me.dsMain.Parameters.Add(New Telerik.Reporting.SqlDataSourceParameter("@parID", System.Data.DbType.[String], "= Parameters.parID.Value"))
        Me.dsMain.ProviderName = "MySql.Data.MySqlClient"
        Me.dsMain.SelectCommand = resources.GetString("dsMain.SelectCommand")
        '
        'dsItems
        '
        Me.dsItems.CommandTimeout = 0
        Me.dsItems.ConnectionString = "server=192.168.191.22;uid=feap;pwd=45|iF$;Convert Zero Datetime=True;database=dbM" &
    "IA;"
        Me.dsItems.Name = "dsItems"
        Me.dsItems.Parameters.Add(New Telerik.Reporting.SqlDataSourceParameter("@parID", System.Data.DbType.Int32, "= Parameters.parID.Value"))
        Me.dsItems.ProviderName = "MySql.Data.MySqlClient"
        Me.dsItems.SelectCommand = "dbMIA.SP_SelectInvoiceItems"
        Me.dsItems.SelectCommandType = Telerik.Reporting.SqlDataSourceCommandType.StoredProcedure
        '
        'pageHeaderSection1
        '
        Me.pageHeaderSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(0.052R)
        Me.pageHeaderSection1.Name = "pageHeaderSection1"
        '
        'detailSection1
        '
        Me.detailSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(7.848R)
        Me.detailSection1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.panel1, Me.table1, Me.textBox51, Me.table2, Me.panel2})
        Me.detailSection1.Name = "detailSection1"
        '
        'panel1
        '
        Me.panel1.Docking = Telerik.Reporting.DockingStyle.Top
        Me.panel1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.pictureBox1, Me.textBox1, Me.textBox2, Me.textBox3, Me.textBox4, Me.textBox5, Me.textBox6, Me.textBox7, Me.textBox8, Me.textBox9, Me.textBox10, Me.textBox11, Me.textBox12, Me.textBox13, Me.textBox22, Me.textBox21, Me.textBox20, Me.textBox19, Me.textBox18, Me.textBox17, Me.textBox16, Me.textBox15, Me.textBox14, Me.textBox23, Me.textBox24, Me.textBox25, Me.textBox27, Me.textBox28, Me.textBox29, Me.textBox30, Me.textBox31, Me.textBox32, Me.textBox33, Me.textBox34, Me.textBox253, Me.textBox68, Me.textBox69, Me.textBox70, Me.textBox71, Me.textBox72, Me.textBox73, Me.textBox74, Me.textBox75, Me.textBox76, Me.textBox77, Me.textBox78})
        Me.panel1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.panel1.Name = "panel1"
        Me.panel1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(8.0R), Telerik.Reporting.Drawing.Unit.Inch(3.248R))
        '
        'pictureBox1
        '
        Me.pictureBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.163R), Telerik.Reporting.Drawing.Unit.Inch(0.043R))
        Me.pictureBox1.MimeType = "image/png"
        Me.pictureBox1.Name = "pictureBox1"
        Me.pictureBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.4R), Telerik.Reporting.Drawing.Unit.Inch(0.4R))
        Me.pictureBox1.Sizing = Telerik.Reporting.Drawing.ImageSizeMode.ScaleProportional
        Me.pictureBox1.Value = CType(resources.GetObject("pictureBox1.Value"), Object)
        '
        'textBox1
        '
        Me.textBox1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.563R), Telerik.Reporting.Drawing.Unit.Inch(0.193R))
        Me.textBox1.Name = "textBox1"
        Me.textBox1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(3.7R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox1.Style.Font.Bold = False
        Me.textBox1.Style.Font.Name = "Arial Black"
        Me.textBox1.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.textBox1.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox1.Value = "Furukawa Electric Autoparts Phils.,Inc - "
        '
        'textBox2
        '
        Me.textBox2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.226R), Telerik.Reporting.Drawing.Unit.Inch(0.043R))
        Me.textBox2.Name = "textBox2"
        Me.textBox2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.586R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox2.Style.Font.Bold = True
        Me.textBox2.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(14.0R)
        Me.textBox2.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox2.Value = "SALES INVOICE"
        '
        'textBox3
        '
        Me.textBox3.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.263R), Telerik.Reporting.Drawing.Unit.Inch(0.193R))
        Me.textBox3.Name = "textBox3"
        Me.textBox3.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.87R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox3.Style.Font.Bold = False
        Me.textBox3.Style.Font.Name = "Arial Black"
        Me.textBox3.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.textBox3.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox3.Value = "=Fields.fldActivity"
        '
        'textBox4
        '
        Me.textBox4.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(0.393R))
        Me.textBox4.Name = "textBox4"
        Me.textBox4.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.7R))
        Me.textBox4.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox4.Value = resources.GetString("textBox4.Value")
        '
        'textBox5
        '
        Me.textBox5.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.155R))
        Me.textBox5.Name = "textBox5"
        Me.textBox5.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox5.Style.Font.Bold = True
        Me.textBox5.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox5.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox5.Value = "SOLD TO:"
        '
        'textBox6
        '
        Me.textBox6.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.255R))
        Me.textBox6.Name = "textBox6"
        Me.textBox6.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox6.Style.Font.Bold = True
        Me.textBox6.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox6.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox6.Value = "=Fields.fldSoldToCompName"
        '
        'textBox7
        '
        Me.textBox7.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.355R))
        Me.textBox7.Name = "textBox7"
        Me.textBox7.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.9R), Telerik.Reporting.Drawing.Unit.Inch(0.25R))
        Me.textBox7.Style.Font.Bold = False
        Me.textBox7.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox7.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Top
        Me.textBox7.Value = "=Fields.fldSoldToAddress"
        '
        'textBox8
        '
        Me.textBox8.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.605R))
        Me.textBox8.Name = "textBox8"
        Me.textBox8.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox8.Style.Font.Bold = False
        Me.textBox8.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox8.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox8.Value = "=""Tel: "" + Fields.fldSoldToTelNo"
        '
        'textBox9
        '
        Me.textBox9.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.763R), Telerik.Reporting.Drawing.Unit.Inch(1.605R))
        Me.textBox9.Name = "textBox9"
        Me.textBox9.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.2R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox9.Style.Font.Bold = False
        Me.textBox9.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox9.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox9.Value = "=""Fax: "" + Fields.fldSoldToFaxNo"
        '
        'textBox10
        '
        Me.textBox10.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.705R))
        Me.textBox10.Name = "textBox10"
        Me.textBox10.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.6R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox10.Style.Font.Bold = False
        Me.textBox10.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox10.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox10.Value = "=""TIN: "" + Fields.soldToTIN"
        '
        'textBox11
        '
        Me.textBox11.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.805R))
        Me.textBox11.Name = "textBox11"
        Me.textBox11.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox11.Style.Font.Bold = False
        Me.textBox11.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox11.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox11.Value = "=""Business Style: "" + Fields.soldToBusinessType"
        '
        'textBox12
        '
        Me.textBox12.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(1.905R))
        Me.textBox12.Name = "textBox12"
        Me.textBox12.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox12.Style.Font.Bold = True
        Me.textBox12.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox12.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox12.Value = "=""Contact Person: ""+ Fields.fldSoldToPIC"
        '
        'textBox13
        '
        Me.textBox13.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.763R), Telerik.Reporting.Drawing.Unit.Inch(2.006R))
        Me.textBox13.Name = "textBox13"
        Me.textBox13.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.998R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox13.Style.Font.Bold = False
        Me.textBox13.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox13.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox13.Value = "= Fields.fldSoldToPos"
        '
        'textBox22
        '
        Me.textBox22.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(2.254R))
        Me.textBox22.Name = "textBox22"
        Me.textBox22.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox22.Style.Font.Bold = True
        Me.textBox22.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox22.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox22.Value = "SHIPPED TO:"
        '
        'textBox21
        '
        Me.textBox21.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(2.354R))
        Me.textBox21.Name = "textBox21"
        Me.textBox21.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox21.Style.Font.Bold = True
        Me.textBox21.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox21.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox21.Value = "=Fields.fldShippedToCompName"
        '
        'textBox20
        '
        Me.textBox20.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(2.454R))
        Me.textBox20.Name = "textBox20"
        Me.textBox20.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.8R), Telerik.Reporting.Drawing.Unit.Inch(0.25R))
        Me.textBox20.Style.Font.Bold = False
        Me.textBox20.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox20.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Top
        Me.textBox20.Value = "=Fields.fldShippedToAddress"
        '
        'textBox19
        '
        Me.textBox19.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(2.704R))
        Me.textBox19.Name = "textBox19"
        Me.textBox19.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.4R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox19.Style.Font.Bold = False
        Me.textBox19.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox19.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox19.Value = "=""Tel: "" + Fields.fldShippedToTelNo"
        '
        'textBox18
        '
        Me.textBox18.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(1.761R), Telerik.Reporting.Drawing.Unit.Inch(2.704R))
        Me.textBox18.Name = "textBox18"
        Me.textBox18.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.202R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox18.Style.Font.Bold = False
        Me.textBox18.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox18.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox18.Value = "=""Fax: "" + Fields.fldShippedToFaxNo"
        '
        'textBox17
        '
        Me.textBox17.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(2.804R))
        Me.textBox17.Name = "textBox17"
        Me.textBox17.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.6R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox17.Style.Font.Bold = False
        Me.textBox17.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox17.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox17.Value = "=""TIN: "" + Fields.shippedToTIN"
        '
        'textBox16
        '
        Me.textBox16.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(2.904R))
        Me.textBox16.Name = "textBox16"
        Me.textBox16.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox16.Style.Font.Bold = False
        Me.textBox16.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox16.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox16.Value = "=""Business Style: "" + Fields.shippedToBusinessType"
        '
        'textBox15
        '
        Me.textBox15.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.063R), Telerik.Reporting.Drawing.Unit.Inch(3.004R))
        Me.textBox15.Name = "textBox15"
        Me.textBox15.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(4.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox15.Style.Font.Bold = True
        Me.textBox15.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox15.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox15.Value = "=""Contact Person: "" + Fields.fldShippedToPIC"
        '
        'textBox14
        '
        Me.textBox14.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.761R), Telerik.Reporting.Drawing.Unit.Inch(3.105R))
        Me.textBox14.Name = "textBox14"
        Me.textBox14.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.0R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox14.Style.Font.Bold = False
        Me.textBox14.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox14.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox14.Value = "=Fields.fldShippedToPos"
        '
        'textBox23
        '
        Me.textBox23.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.163R), Telerik.Reporting.Drawing.Unit.Inch(1.255R))
        Me.textBox23.Name = "textBox23"
        Me.textBox23.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.36R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox23.Style.Font.Bold = True
        Me.textBox23.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox23.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox23.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox23.Value = "DELIVERY RECEIPT NO.:"
        '
        'textBox24
        '
        Me.textBox24.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.608R), Telerik.Reporting.Drawing.Unit.Inch(1.355R))
        Me.textBox24.Name = "textBox24"
        Me.textBox24.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.915R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox24.Style.Font.Bold = True
        Me.textBox24.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox24.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox24.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox24.Value = "INVOICE DATE:"
        '
        'textBox25
        '
        Me.textBox25.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.938R), Telerik.Reporting.Drawing.Unit.Inch(1.455R))
        Me.textBox25.Name = "textBox25"
        Me.textBox25.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.585R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox25.Style.Font.Bold = True
        Me.textBox25.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox25.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox25.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox25.Value = "P.O NO.:"
        '
        'textBox27
        '
        Me.textBox27.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.958R), Telerik.Reporting.Drawing.Unit.Inch(1.705R))
        Me.textBox27.Name = "textBox27"
        Me.textBox27.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.565R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox27.Style.Font.Bold = True
        Me.textBox27.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox27.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox27.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox27.Value = "PC NO.:"
        '
        'textBox28
        '
        Me.textBox28.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.953R), Telerik.Reporting.Drawing.Unit.Inch(1.906R))
        Me.textBox28.Name = "textBox28"
        Me.textBox28.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.57R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox28.Style.Font.Bold = True
        Me.textBox28.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox28.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox28.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox28.Value = "TERMS:"
        '
        'textBox29
        '
        Me.textBox29.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.748R), Telerik.Reporting.Drawing.Unit.Inch(2.006R))
        Me.textBox29.Name = "textBox29"
        Me.textBox29.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.775R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox29.Style.Font.Bold = True
        Me.textBox29.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox29.Style.Font.Strikeout = False
        Me.textBox29.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox29.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox29.Value = "CURRENCY:"
        '
        'textBox30
        '
        Me.textBox30.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.676R), Telerik.Reporting.Drawing.Unit.Inch(2.106R))
        Me.textBox30.Name = "textBox30"
        Me.textBox30.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.847R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox30.Style.Font.Bold = True
        Me.textBox30.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox30.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox30.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox30.Value = "SHIPPED VIA:"
        '
        'textBox31
        '
        Me.textBox31.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.193R), Telerik.Reporting.Drawing.Unit.Inch(2.206R))
        Me.textBox31.Name = "textBox31"
        Me.textBox31.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.33R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox31.Style.Font.Bold = True
        Me.textBox31.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox31.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox31.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox31.Value = "SAILING ON OR ABOUT:"
        '
        'textBox32
        '
        Me.textBox32.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.498R), Telerik.Reporting.Drawing.Unit.Inch(2.306R))
        Me.textBox32.Name = "textBox32"
        Me.textBox32.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.025R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox32.Style.Font.Bold = True
        Me.textBox32.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox32.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox32.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox32.Value = "FREIGHT TERMS:"
        '
        'textBox33
        '
        Me.textBox33.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.293R), Telerik.Reporting.Drawing.Unit.Inch(2.704R))
        Me.textBox33.Name = "textBox33"
        Me.textBox33.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.23R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox33.Style.Font.Bold = True
        Me.textBox33.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox33.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox33.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox33.Value = "FREIGHT CONDITION:"
        '
        'textBox34
        '
        Me.textBox34.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.348R), Telerik.Reporting.Drawing.Unit.Inch(2.805R))
        Me.textBox34.Name = "textBox34"
        Me.textBox34.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.175R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox34.Style.Font.Bold = True
        Me.textBox34.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox34.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox34.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox34.Value = "NO. OF PACKAGES:"
        '
        'textBox253
        '
        Me.textBox253.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.226R), Telerik.Reporting.Drawing.Unit.Inch(0.243R))
        Me.textBox253.Name = "textBox253"
        Me.textBox253.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.586R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox253.Style.Font.Bold = True
        Me.textBox253.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(12.0R)
        Me.textBox253.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox253.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox253.Value = "=Fields.fldInvoiceNo"
        '
        'textBox68
        '
        Me.textBox68.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(1.705R))
        Me.textBox68.Name = "textBox68"
        Me.textBox68.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox68.Style.Font.Bold = True
        Me.textBox68.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox68.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox68.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox68.Value = "=Fields.fldPCNo"
        '
        'textBox69
        '
        Me.textBox69.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(1.255R))
        Me.textBox69.Name = "textBox69"
        Me.textBox69.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox69.Style.Font.Bold = True
        Me.textBox69.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox69.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox69.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox69.Value = "=Fields.fldDRNo"
        '
        'textBox70
        '
        Me.textBox70.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(1.355R))
        Me.textBox70.Name = "textBox70"
        Me.textBox70.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox70.Style.Font.Bold = True
        Me.textBox70.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox70.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox70.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox70.Value = "=Format('{0:MM/dd/yyy}',Fields.fldInvoiceDate)"
        '
        'textBox71
        '
        Me.textBox71.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(1.455R))
        Me.textBox71.Name = "textBox71"
        Me.textBox71.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox71.Style.Font.Bold = True
        Me.textBox71.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox71.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox71.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox71.Value = "=Replace(Fields.fldPONo,"","", "" " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & " "")"
        '
        'textBox72
        '
        Me.textBox72.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(1.905R))
        Me.textBox72.Name = "textBox72"
        Me.textBox72.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox72.Style.Font.Bold = True
        Me.textBox72.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox72.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox72.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox72.Value = "=Fields.fldTerms"
        '
        'textBox73
        '
        Me.textBox73.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(2.006R))
        Me.textBox73.Name = "textBox73"
        Me.textBox73.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox73.Style.Font.Bold = True
        Me.textBox73.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox73.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox73.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox73.Value = "=IIf(Fields.fldCurrency=""JPY"",""Japanese Yen (¥)""," & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "IIf(Fields.fldCurrency=""USD"",""" &
    "US Dollar ($)"",""Philippine Peso (?)"")) "
        '
        'textBox74
        '
        Me.textBox74.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(2.106R))
        Me.textBox74.Name = "textBox74"
        Me.textBox74.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox74.Style.Font.Bold = True
        Me.textBox74.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox74.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox74.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox74.Value = "=Fields.fldShipVia"
        '
        'textBox75
        '
        Me.textBox75.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(2.206R))
        Me.textBox75.Name = "textBox75"
        Me.textBox75.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox75.Style.Font.Bold = True
        Me.textBox75.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox75.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox75.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox75.Value = "=Fields.fldSailingOnOrAbout"
        '
        'textBox76
        '
        Me.textBox76.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(2.306R))
        Me.textBox76.Name = "textBox76"
        Me.textBox76.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox76.Style.Font.Bold = True
        Me.textBox76.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox76.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox76.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox76.Value = "=Fields.fldFreightTerms"
        '
        'textBox77
        '
        Me.textBox77.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(2.704R))
        Me.textBox77.Name = "textBox77"
        Me.textBox77.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox77.Style.Font.Bold = True
        Me.textBox77.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox77.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox77.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox77.Value = "=Fields.fldFreightCondition"
        '
        'textBox78
        '
        Me.textBox78.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.523R), Telerik.Reporting.Drawing.Unit.Inch(2.804R))
        Me.textBox78.Name = "textBox78"
        Me.textBox78.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.079R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox78.Style.Font.Bold = True
        Me.textBox78.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox78.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Left
        Me.textBox78.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox78.Value = "=Fields.fldNoOfPackages"
        '
        'table1
        '
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.022R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.334R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.821R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.67R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.985R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.624R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.574R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.328R)))
        Me.table1.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.642R)))
        Me.table1.Body.Rows.Add(New Telerik.Reporting.TableBodyRow(Telerik.Reporting.Drawing.Unit.Inch(0.104R)))
        Me.table1.Body.SetCellContent(0, 0, Me.textBox36)
        Me.table1.Body.SetCellContent(0, 1, Me.textBox38)
        Me.table1.Body.SetCellContent(0, 2, Me.textBox40)
        Me.table1.Body.SetCellContent(0, 5, Me.textBox42)
        Me.table1.Body.SetCellContent(0, 6, Me.textBox44)
        Me.table1.Body.SetCellContent(0, 7, Me.textBox46)
        Me.table1.Body.SetCellContent(0, 8, Me.textBox48)
        Me.table1.Body.SetCellContent(0, 3, Me.textBox50)
        Me.table1.Body.SetCellContent(0, 4, Me.textBox254)
        TableGroup1.Name = "tableGroup"
        TableGroup1.ReportItem = Me.textBox35
        TableGroup2.Name = "tableGroup1"
        TableGroup2.ReportItem = Me.textBox37
        TableGroup3.Name = "tableGroup2"
        TableGroup3.ReportItem = Me.textBox39
        TableGroup4.Name = "group4"
        TableGroup4.ReportItem = Me.textBox49
        TableGroup5.Name = "group25"
        TableGroup5.ReportItem = Me.textBox26
        TableGroup6.Name = "group"
        TableGroup6.ReportItem = Me.textBox41
        TableGroup7.Name = "group1"
        TableGroup7.ReportItem = Me.textBox43
        TableGroup8.Name = "group2"
        TableGroup8.ReportItem = Me.textBox45
        TableGroup9.Name = "group3"
        TableGroup9.ReportItem = Me.textBox47
        Me.table1.ColumnGroups.Add(TableGroup1)
        Me.table1.ColumnGroups.Add(TableGroup2)
        Me.table1.ColumnGroups.Add(TableGroup3)
        Me.table1.ColumnGroups.Add(TableGroup4)
        Me.table1.ColumnGroups.Add(TableGroup5)
        Me.table1.ColumnGroups.Add(TableGroup6)
        Me.table1.ColumnGroups.Add(TableGroup7)
        Me.table1.ColumnGroups.Add(TableGroup8)
        Me.table1.ColumnGroups.Add(TableGroup9)
        Me.table1.Docking = Telerik.Reporting.DockingStyle.Top
        Me.table1.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox36, Me.textBox38, Me.textBox40, Me.textBox50, Me.textBox254, Me.textBox42, Me.textBox44, Me.textBox46, Me.textBox48, Me.textBox35, Me.textBox37, Me.textBox39, Me.textBox49, Me.textBox26, Me.textBox41, Me.textBox43, Me.textBox45, Me.textBox47})
        Me.table1.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(3.248R))
        Me.table1.Name = "table1"
        TableGroup10.Groupings.Add(New Telerik.Reporting.Grouping(Nothing))
        TableGroup10.Name = "detailTableGroup"
        Me.table1.RowGroups.Add(TableGroup10)
        Me.table1.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(8.0R), Telerik.Reporting.Drawing.Unit.Inch(0.24R))
        '
        'textBox36
        '
        Me.textBox36.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox36.Name = "textBox36"
        Me.textBox36.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.022R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        '
        'textBox38
        '
        Me.textBox38.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox38.Name = "textBox38"
        Me.textBox38.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.334R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        '
        'textBox40
        '
        Me.textBox40.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox40.Name = "textBox40"
        Me.textBox40.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.821R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        '
        'textBox42
        '
        Me.textBox42.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox42.Name = "textBox42"
        Me.textBox42.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.624R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox42.StyleName = ""
        '
        'textBox44
        '
        Me.textBox44.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox44.Name = "textBox44"
        Me.textBox44.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.574R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox44.StyleName = ""
        '
        'textBox46
        '
        Me.textBox46.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox46.Name = "textBox46"
        Me.textBox46.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.328R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox46.StyleName = ""
        '
        'textBox48
        '
        Me.textBox48.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox48.Name = "textBox48"
        Me.textBox48.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.642R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox48.StyleName = ""
        '
        'textBox50
        '
        Me.textBox50.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox50.Name = "textBox50"
        Me.textBox50.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.67R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox50.StyleName = ""
        '
        'textBox254
        '
        Me.textBox254.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox254.Name = "textBox254"
        Me.textBox254.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.985R), Telerik.Reporting.Drawing.Unit.Inch(0.104R))
        Me.textBox254.StyleName = ""
        '
        'textBox51
        '
        Me.textBox51.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(2.78R), Telerik.Reporting.Drawing.Unit.Inch(3.441R))
        Me.textBox51.Name = "textBox51"
        Me.textBox51.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.135R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox51.Style.Font.Bold = True
        Me.textBox51.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox51.Style.Font.Underline = True
        Me.textBox51.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox51.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox51.Value = "=Fields.fldDescription"
        '
        'table2
        '
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.024R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(1.32R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.822R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(2.659R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.625R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.575R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.329R)))
        Me.table2.Body.Columns.Add(New Telerik.Reporting.TableBodyColumn(Telerik.Reporting.Drawing.Unit.Inch(0.645R)))
        Me.table2.Body.Rows.Add(New Telerik.Reporting.TableBodyRow(Telerik.Reporting.Drawing.Unit.Inch(0.135R)))
        Me.table2.Body.SetCellContent(0, 0, Me.textBox52)
        Me.table2.Body.SetCellContent(0, 1, Me.textBox53)
        Me.table2.Body.SetCellContent(0, 2, Me.textBox54)
        Me.table2.Body.SetCellContent(0, 4, Me.textBox55)
        Me.table2.Body.SetCellContent(0, 5, Me.textBox56)
        Me.table2.Body.SetCellContent(0, 6, Me.textBox57)
        Me.table2.Body.SetCellContent(0, 7, Me.textBox58)
        Me.table2.Body.SetCellContent(0, 3, Me.textBox59)
        TableGroup11.Name = "tableGroup"
        TableGroup11.ReportItem = Me.textBox60
        TableGroup12.Name = "tableGroup1"
        TableGroup12.ReportItem = Me.textBox61
        TableGroup13.Name = "tableGroup2"
        TableGroup13.ReportItem = Me.textBox62
        TableGroup14.Name = "group4"
        TableGroup14.ReportItem = Me.textBox63
        TableGroup15.Name = "group"
        TableGroup15.ReportItem = Me.textBox64
        TableGroup16.Name = "group1"
        TableGroup16.ReportItem = Me.textBox65
        TableGroup17.Name = "group2"
        TableGroup17.ReportItem = Me.textBox66
        TableGroup18.Name = "group3"
        TableGroup18.ReportItem = Me.textBox67
        Me.table2.ColumnGroups.Add(TableGroup11)
        Me.table2.ColumnGroups.Add(TableGroup12)
        Me.table2.ColumnGroups.Add(TableGroup13)
        Me.table2.ColumnGroups.Add(TableGroup14)
        Me.table2.ColumnGroups.Add(TableGroup15)
        Me.table2.ColumnGroups.Add(TableGroup16)
        Me.table2.ColumnGroups.Add(TableGroup17)
        Me.table2.ColumnGroups.Add(TableGroup18)
        Me.table2.DataSource = Me.dsItems
        Me.table2.Docking = Telerik.Reporting.DockingStyle.Top
        Me.table2.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox52, Me.textBox53, Me.textBox54, Me.textBox59, Me.textBox55, Me.textBox56, Me.textBox57, Me.textBox58, Me.textBox60, Me.textBox61, Me.textBox62, Me.textBox63, Me.textBox64, Me.textBox65, Me.textBox66, Me.textBox67})
        Me.table2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(3.488R))
        Me.table2.Name = "table2"
        TableGroup20.Name = "group5"
        TableGroup19.ChildGroups.Add(TableGroup20)
        TableGroup19.Groupings.Add(New Telerik.Reporting.Grouping(Nothing))
        TableGroup19.Name = "detailTableGroup"
        Me.table2.RowGroups.Add(TableGroup19)
        Me.table2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(7.999R), Telerik.Reporting.Drawing.Unit.Inch(0.239R))
        '
        'textBox52
        '
        Me.textBox52.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox52.Name = "textBox52"
        Me.textBox52.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.024R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox52.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox52.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox52.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox52.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox52.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox52.Value = "= Fields.fldReferenceNo"
        '
        'textBox53
        '
        Me.textBox53.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox53.Name = "textBox53"
        Me.textBox53.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.32R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox53.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox53.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox53.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox53.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox53.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox53.Value = "= Fields.fldCustomerPartNo"
        '
        'textBox54
        '
        Me.textBox54.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox54.Name = "textBox54"
        Me.textBox54.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.822R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox54.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox54.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox54.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox54.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox54.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox54.Value = "= Fields.fldPartNo"
        '
        'textBox55
        '
        Me.textBox55.Format = "{0:N2}"
        Me.textBox55.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox55.Name = "textBox55"
        Me.textBox55.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.625R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox55.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox55.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox55.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox55.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox55.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox55.StyleName = ""
        Me.textBox55.Value = "= Fields.fldUnitPrice"
        '
        'textBox56
        '
        Me.textBox56.Format = "{0:N0}"
        Me.textBox56.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox56.Name = "textBox56"
        Me.textBox56.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.575R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox56.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox56.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox56.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox56.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox56.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox56.StyleName = ""
        Me.textBox56.Value = "= Fields.fldQuantity"
        '
        'textBox57
        '
        Me.textBox57.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox57.Name = "textBox57"
        Me.textBox57.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.329R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox57.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox57.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox57.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox57.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox57.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox57.StyleName = ""
        Me.textBox57.Value = "= Fields.fldUnit"
        '
        'textBox58
        '
        Me.textBox58.Format = "{0:N2}"
        Me.textBox58.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox58.Name = "textBox58"
        Me.textBox58.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.645R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox58.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox58.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox58.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox58.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox58.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox58.StyleName = ""
        Me.textBox58.Value = "= CDbl(Fields.fldQuantity) * CDbl(Fields.fldUnitPrice)"
        '
        'textBox59
        '
        Me.textBox59.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(0R))
        Me.textBox59.Name = "textBox59"
        Me.textBox59.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.659R), Telerik.Reporting.Drawing.Unit.Inch(0.135R))
        Me.textBox59.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox59.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox59.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox59.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox59.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox59.StyleName = ""
        Me.textBox59.Value = "= Fields.fldPartName"
        '
        'panel2
        '
        Me.panel2.Docking = Telerik.Reporting.DockingStyle.Top
        Me.panel2.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.textBox220, Me.textBox221, Me.textBox222, Me.textBox223, Me.textBox224, Me.textBox225, Me.textBox226, Me.textBox227, Me.textBox228, Me.textBox229, Me.textBox230, Me.textBox231, Me.textBox232, Me.textBox233, Me.textBox234, Me.textBox236, Me.textBox235, Me.textBox237, Me.textBox238, Me.textBox239, Me.textBox242, Me.textBox241, Me.textBox240, Me.textBox245, Me.textBox244, Me.textBox243, Me.textBox248, Me.textBox247, Me.textBox246, Me.textBox249, Me.textBox250, Me.textBox251, Me.textBox252})
        Me.panel2.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0R), Telerik.Reporting.Drawing.Unit.Inch(3.727R))
        Me.panel2.Name = "panel2"
        Me.panel2.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(8.0R), Telerik.Reporting.Drawing.Unit.Inch(4.021R))
        '
        'textBox220
        '
        Me.textBox220.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.6R), Telerik.Reporting.Drawing.Unit.Inch(0.07R))
        Me.textBox220.Name = "textBox220"
        Me.textBox220.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.9R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox220.Style.Font.Bold = False
        Me.textBox220.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox220.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox220.Value = "VATable Sales"
        '
        'textBox221
        '
        Me.textBox221.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.601R), Telerik.Reporting.Drawing.Unit.Inch(0.27R))
        Me.textBox221.Name = "textBox221"
        Me.textBox221.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.977R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox221.Style.Font.Bold = False
        Me.textBox221.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox221.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox221.Value = "VAT-Exempt Sale"
        '
        'textBox222
        '
        Me.textBox222.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.601R), Telerik.Reporting.Drawing.Unit.Inch(0.47R))
        Me.textBox222.Name = "textBox222"
        Me.textBox222.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.177R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox222.Style.Font.Bold = False
        Me.textBox222.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox222.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox222.Value = "VAT Zero-Rated Sale"
        '
        'textBox223
        '
        Me.textBox223.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.6R), Telerik.Reporting.Drawing.Unit.Inch(0.67R))
        Me.textBox223.Name = "textBox223"
        Me.textBox223.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.177R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox223.Style.Font.Bold = False
        Me.textBox223.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox223.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox223.Value = "Total Sale"
        '
        'textBox224
        '
        Me.textBox224.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(4.601R), Telerik.Reporting.Drawing.Unit.Inch(0.87R))
        Me.textBox224.Name = "textBox224"
        Me.textBox224.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.177R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox224.Style.Font.Bold = False
        Me.textBox224.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox224.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox224.Value = "Value Added Tax"
        '
        'textBox225
        '
        Me.textBox225.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(0.07R))
        Me.textBox225.Name = "textBox225"
        Me.textBox225.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.369R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox225.Style.Font.Bold = False
        Me.textBox225.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox225.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox225.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox225.Value = "0.00"
        '
        'textBox226
        '
        Me.textBox226.Format = "{0:N2}"
        Me.textBox226.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(0.27R))
        Me.textBox226.Name = "textBox226"
        Me.textBox226.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.369R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox226.Style.Font.Bold = False
        Me.textBox226.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox226.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox226.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox226.Value = "= IIf(Parameters.parClassification.Value=""LOCAL"", CDbl(Fields.invoiceTotalVat),0)" &
    ""
        '
        'textBox227
        '
        Me.textBox227.Format = "{0:N2}"
        Me.textBox227.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(0.47R))
        Me.textBox227.Name = "textBox227"
        Me.textBox227.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.369R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox227.Style.BorderStyle.Bottom = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox227.Style.BorderWidth.Bottom = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox227.Style.Font.Bold = False
        Me.textBox227.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox227.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox227.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox227.Value = "= IIf(Parameters.parClassification.Value=""EXPORT"", CDbl(Fields.invoiceTotalVat),0" &
    ")"
        '
        'textBox228
        '
        Me.textBox228.Format = "{0:N2}"
        Me.textBox228.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(0.67R))
        Me.textBox228.Name = "textBox228"
        Me.textBox228.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.369R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox228.Style.Font.Bold = False
        Me.textBox228.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox228.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox228.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox228.Value = "= CDbl(Fields.invoiceTotalVat)"
        '
        'textBox229
        '
        Me.textBox229.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(0.87R))
        Me.textBox229.Name = "textBox229"
        Me.textBox229.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.369R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox229.Style.BorderStyle.Bottom = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox229.Style.BorderWidth.Bottom = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox229.Style.Font.Bold = False
        Me.textBox229.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox229.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox229.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox229.Value = "0.00"
        '
        'textBox230
        '
        Me.textBox230.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.264R), Telerik.Reporting.Drawing.Unit.Inch(1.147R))
        Me.textBox230.Name = "textBox230"
        Me.textBox230.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.5R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox230.Style.Font.Bold = True
        Me.textBox230.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox230.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox230.Value = "TOTAL"
        '
        'textBox231
        '
        Me.textBox231.Format = "{0:N0}"
        Me.textBox231.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.456R), Telerik.Reporting.Drawing.Unit.Inch(1.147R))
        Me.textBox231.Name = "textBox231"
        Me.textBox231.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.569R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox231.Style.Font.Bold = True
        Me.textBox231.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox231.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox231.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox231.Value = "= CDbl(Fields.actualTotal)"
        '
        'textBox232
        '
        Me.textBox232.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(7.03R), Telerik.Reporting.Drawing.Unit.Inch(1.147R))
        Me.textBox232.Name = "textBox232"
        Me.textBox232.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.329R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox232.Style.Font.Bold = True
        Me.textBox232.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox232.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox232.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox232.Value = "=Fields.fldInvoiceUOM"
        '
        'textBox233
        '
        Me.textBox233.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.676R), Telerik.Reporting.Drawing.Unit.Inch(1.4R))
        Me.textBox233.Name = "textBox233"
        Me.textBox233.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.388R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox233.Style.Font.Bold = True
        Me.textBox233.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox233.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox233.Value = "=Fields.fldCurrency"
        '
        'textBox234
        '
        Me.textBox234.Format = "{0:N2}"
        Me.textBox234.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(1.4R))
        Me.textBox234.Name = "textBox234"
        Me.textBox234.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.368R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox234.Style.Font.Bold = True
        Me.textBox234.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox234.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox234.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox234.Value = "= CDbl(Fields.invoiceTotalVat)"
        '
        'textBox236
        '
        Me.textBox236.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.676R), Telerik.Reporting.Drawing.Unit.Inch(1.647R))
        Me.textBox236.Name = "textBox236"
        Me.textBox236.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.488R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox236.Style.Font.Bold = True
        Me.textBox236.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox236.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox236.Value = "USD ($)"
        '
        'textBox235
        '
        Me.textBox235.Format = "{0:N2}"
        Me.textBox235.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.521R), Telerik.Reporting.Drawing.Unit.Inch(1.647R))
        Me.textBox235.Name = "textBox235"
        Me.textBox235.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.368R), Telerik.Reporting.Drawing.Unit.Inch(0.2R))
        Me.textBox235.Style.Font.Bold = True
        Me.textBox235.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(8.0R)
        Me.textBox235.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox235.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox235.Value = resources.GetString("textBox235.Value")
        '
        'textBox237
        '
        Me.textBox237.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.078R), Telerik.Reporting.Drawing.Unit.Inch(1.947R))
        Me.textBox237.Name = "textBox237"
        Me.textBox237.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox237.Style.Font.Bold = True
        Me.textBox237.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox237.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox237.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox237.Value = "Prepared By:"
        '
        'textBox238
        '
        Me.textBox238.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.878R), Telerik.Reporting.Drawing.Unit.Inch(2.047R))
        Me.textBox238.Name = "textBox238"
        Me.textBox238.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox238.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox238.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox238.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox238.Style.Font.Bold = True
        Me.textBox238.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox238.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox238.Value = "=""Ms. "" + Fields.fldPreparedByName"
        '
        'textBox239
        '
        Me.textBox239.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.878R), Telerik.Reporting.Drawing.Unit.Inch(2.167R))
        Me.textBox239.Name = "textBox239"
        Me.textBox239.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox239.Style.Font.Bold = False
        Me.textBox239.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox239.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox239.Value = "=Fields.fldPreparedByPosition"
        '
        'textBox242
        '
        Me.textBox242.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.078R), Telerik.Reporting.Drawing.Unit.Inch(2.447R))
        Me.textBox242.Name = "textBox242"
        Me.textBox242.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox242.Style.Font.Bold = True
        Me.textBox242.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox242.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox242.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox242.Value = "Checked By:"
        '
        'textBox241
        '
        Me.textBox241.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.878R), Telerik.Reporting.Drawing.Unit.Inch(2.547R))
        Me.textBox241.Name = "textBox241"
        Me.textBox241.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox241.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox241.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox241.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox241.Style.Font.Bold = True
        Me.textBox241.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox241.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox241.Value = "=""Ms. "" + Fields.fldCheckedByName"
        '
        'textBox240
        '
        Me.textBox240.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.878R), Telerik.Reporting.Drawing.Unit.Inch(2.667R))
        Me.textBox240.Name = "textBox240"
        Me.textBox240.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox240.Style.Font.Bold = False
        Me.textBox240.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox240.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox240.Value = "=Fields.fldCheckedByPosition"
        '
        'textBox245
        '
        Me.textBox245.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.078R), Telerik.Reporting.Drawing.Unit.Inch(2.947R))
        Me.textBox245.Name = "textBox245"
        Me.textBox245.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox245.Style.Font.Bold = True
        Me.textBox245.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox245.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox245.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox245.Value = "Noted By:"
        '
        'textBox244
        '
        Me.textBox244.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.878R), Telerik.Reporting.Drawing.Unit.Inch(3.047R))
        Me.textBox244.Name = "textBox244"
        Me.textBox244.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox244.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox244.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox244.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox244.Style.Font.Bold = True
        Me.textBox244.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox244.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox244.Value = "=""Ms. "" + Fields.fldNotedByName"
        '
        'textBox243
        '
        Me.textBox243.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.878R), Telerik.Reporting.Drawing.Unit.Inch(3.167R))
        Me.textBox243.Name = "textBox243"
        Me.textBox243.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox243.Style.Font.Bold = False
        Me.textBox243.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox243.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox243.Value = "=Fields.fldNotedByPosition"
        '
        'textBox248
        '
        Me.textBox248.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.164R), Telerik.Reporting.Drawing.Unit.Inch(2.947R))
        Me.textBox248.Name = "textBox248"
        Me.textBox248.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(0.7R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox248.Style.Font.Bold = True
        Me.textBox248.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox248.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Right
        Me.textBox248.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox248.Value = "Approved By:"
        '
        'textBox247
        '
        Me.textBox247.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.964R), Telerik.Reporting.Drawing.Unit.Inch(3.047R))
        Me.textBox247.Name = "textBox247"
        Me.textBox247.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox247.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox247.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox247.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox247.Style.Font.Bold = True
        Me.textBox247.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox247.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox247.Value = "=""Ms. "" + Fields.fldApprovedByName"
        '
        'textBox246
        '
        Me.textBox246.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(3.964R), Telerik.Reporting.Drawing.Unit.Inch(3.167R))
        Me.textBox246.Name = "textBox246"
        Me.textBox246.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.textBox246.Style.Font.Bold = False
        Me.textBox246.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox246.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox246.Value = "=Fields.fldApprovedByPosition"
        '
        'textBox249
        '
        Me.textBox249.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(6.091R), Telerik.Reporting.Drawing.Unit.Inch(2.047R))
        Me.textBox249.Name = "textBox249"
        Me.textBox249.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.798R), Telerik.Reporting.Drawing.Unit.Inch(0.12R))
        Me.textBox249.Style.BorderStyle.Default = Telerik.Reporting.Drawing.BorderType.None
        Me.textBox249.Style.BorderStyle.Top = Telerik.Reporting.Drawing.BorderType.Solid
        Me.textBox249.Style.BorderWidth.Default = Telerik.Reporting.Drawing.Unit.Pixel(1.0R)
        Me.textBox249.Style.Font.Bold = True
        Me.textBox249.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox249.Style.TextAlign = Telerik.Reporting.Drawing.HorizontalAlign.Center
        Me.textBox249.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Bottom
        Me.textBox249.Value = "Customer's Signature"
        '
        'textBox250
        '
        Me.textBox250.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(3.647R))
        Me.textBox250.Name = "textBox250"
        Me.textBox250.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.486R), Telerik.Reporting.Drawing.Unit.Inch(0.13R))
        Me.textBox250.Style.Font.Bold = False
        Me.textBox250.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox250.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox250.Value = "=""BIR Permit No : "" + Fields.BIRPermitNo"
        '
        'textBox251
        '
        Me.textBox251.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(0.2R), Telerik.Reporting.Drawing.Unit.Inch(3.847R))
        Me.textBox251.Name = "textBox251"
        Me.textBox251.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(2.486R), Telerik.Reporting.Drawing.Unit.Inch(0.13R))
        Me.textBox251.Style.Font.Bold = False
        Me.textBox251.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox251.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox251.Value = "=""Date Issued   : "" + Fields.BIRDateIssued"
        '
        'textBox252
        '
        Me.textBox252.Location = New Telerik.Reporting.Drawing.PointU(Telerik.Reporting.Drawing.Unit.Inch(5.293R), Telerik.Reporting.Drawing.Unit.Inch(3.647R))
        Me.textBox252.Name = "textBox252"
        Me.textBox252.Size = New Telerik.Reporting.Drawing.SizeU(Telerik.Reporting.Drawing.Unit.Inch(1.971R), Telerik.Reporting.Drawing.Unit.Inch(0.13R))
        Me.textBox252.Style.Font.Bold = False
        Me.textBox252.Style.Font.Size = Telerik.Reporting.Drawing.Unit.Point(7.0R)
        Me.textBox252.Style.VerticalAlign = Telerik.Reporting.Drawing.VerticalAlign.Middle
        Me.textBox252.Value = "=""Range of Series :  "" + Fields.BIRSeriesFrom + "" to "" + Fields.BIRSeriesTo"
        '
        'pageFooterSection1
        '
        Me.pageFooterSection1.Height = Telerik.Reporting.Drawing.Unit.Inch(0.052R)
        Me.pageFooterSection1.Name = "pageFooterSection1"
        '
        'rptSalesInvoice_ver2
        '
        Me.DataSource = Me.dsMain
        Me.Items.AddRange(New Telerik.Reporting.ReportItemBase() {Me.pageHeaderSection1, Me.detailSection1, Me.pageFooterSection1})
        Me.Name = "rptSalesInvoice"
        Me.PageSettings.ColumnCount = 1
        Me.PageSettings.ColumnSpacing = Telerik.Reporting.Drawing.Unit.Inch(0R)
        Me.PageSettings.ContinuousPaper = False
        Me.PageSettings.Landscape = False
        Me.PageSettings.Margins = New Telerik.Reporting.Drawing.MarginsU(Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R), Telerik.Reporting.Drawing.Unit.Inch(0.1R))
        Me.PageSettings.PaperKind = System.Drawing.Printing.PaperKind.A4
        ReportParameter1.Name = "parID"
        ReportParameter1.Type = Telerik.Reporting.ReportParameterType.[Integer]
        ReportParameter1.Value = ""
        ReportParameter2.Name = "parClassification"
        ReportParameter2.Value = ""
        Me.ReportParameters.Add(ReportParameter1)
        Me.ReportParameters.Add(ReportParameter2)
        Me.Style.BackgroundImage.MimeType = "image/png"
        Me.Style.BackgroundImage.Repeat = Telerik.Reporting.Drawing.BackgroundRepeat.NoRepeat
        Me.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Inch(0R)
        StyleRule1.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule1.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule1.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Selectors.AddRange(New Telerik.Reporting.Drawing.ISelector() {New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.TextItemBase)), New Telerik.Reporting.Drawing.TypeSelector(GetType(Telerik.Reporting.HtmlTextBox))})
        StyleRule2.Style.Padding.Left = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        StyleRule2.Style.Padding.Right = Telerik.Reporting.Drawing.Unit.Point(2.0R)
        Me.StyleSheet.AddRange(New Telerik.Reporting.Drawing.StyleRule() {StyleRule1, StyleRule2})
        Me.Width = Telerik.Reporting.Drawing.Unit.Inch(8.0R)
        CType(Me, System.ComponentModel.ISupportInitialize).EndInit()

    End Sub

    Friend WithEvents dsMain As Telerik.Reporting.SqlDataSource
    Friend WithEvents dsItems As Telerik.Reporting.SqlDataSource
    Friend WithEvents pageHeaderSection1 As Telerik.Reporting.PageHeaderSection
    Friend WithEvents detailSection1 As Telerik.Reporting.DetailSection
    Friend WithEvents panel1 As Telerik.Reporting.Panel
    Friend WithEvents pictureBox1 As Telerik.Reporting.PictureBox
    Friend WithEvents textBox1 As Telerik.Reporting.TextBox
    Friend WithEvents textBox2 As Telerik.Reporting.TextBox
    Friend WithEvents textBox3 As Telerik.Reporting.TextBox
    Friend WithEvents textBox4 As Telerik.Reporting.TextBox
    Friend WithEvents textBox5 As Telerik.Reporting.TextBox
    Friend WithEvents textBox6 As Telerik.Reporting.TextBox
    Friend WithEvents textBox7 As Telerik.Reporting.TextBox
    Friend WithEvents textBox8 As Telerik.Reporting.TextBox
    Friend WithEvents textBox9 As Telerik.Reporting.TextBox
    Friend WithEvents textBox10 As Telerik.Reporting.TextBox
    Friend WithEvents textBox11 As Telerik.Reporting.TextBox
    Friend WithEvents textBox12 As Telerik.Reporting.TextBox
    Friend WithEvents textBox13 As Telerik.Reporting.TextBox
    Friend WithEvents textBox22 As Telerik.Reporting.TextBox
    Friend WithEvents textBox21 As Telerik.Reporting.TextBox
    Friend WithEvents textBox20 As Telerik.Reporting.TextBox
    Friend WithEvents textBox19 As Telerik.Reporting.TextBox
    Friend WithEvents textBox18 As Telerik.Reporting.TextBox
    Friend WithEvents textBox17 As Telerik.Reporting.TextBox
    Friend WithEvents textBox16 As Telerik.Reporting.TextBox
    Friend WithEvents textBox15 As Telerik.Reporting.TextBox
    Friend WithEvents textBox14 As Telerik.Reporting.TextBox
    Friend WithEvents textBox23 As Telerik.Reporting.TextBox
    Friend WithEvents textBox24 As Telerik.Reporting.TextBox
    Friend WithEvents textBox25 As Telerik.Reporting.TextBox
    Friend WithEvents textBox27 As Telerik.Reporting.TextBox
    Friend WithEvents textBox28 As Telerik.Reporting.TextBox
    Friend WithEvents textBox29 As Telerik.Reporting.TextBox
    Friend WithEvents textBox30 As Telerik.Reporting.TextBox
    Friend WithEvents textBox31 As Telerik.Reporting.TextBox
    Friend WithEvents textBox32 As Telerik.Reporting.TextBox
    Friend WithEvents textBox33 As Telerik.Reporting.TextBox
    Friend WithEvents textBox34 As Telerik.Reporting.TextBox
    Friend WithEvents textBox253 As Telerik.Reporting.TextBox
    Friend WithEvents textBox68 As Telerik.Reporting.TextBox
    Friend WithEvents textBox69 As Telerik.Reporting.TextBox
    Friend WithEvents textBox70 As Telerik.Reporting.TextBox
    Friend WithEvents textBox71 As Telerik.Reporting.TextBox
    Friend WithEvents textBox72 As Telerik.Reporting.TextBox
    Friend WithEvents textBox73 As Telerik.Reporting.TextBox
    Friend WithEvents textBox74 As Telerik.Reporting.TextBox
    Friend WithEvents textBox75 As Telerik.Reporting.TextBox
    Friend WithEvents textBox76 As Telerik.Reporting.TextBox
    Friend WithEvents textBox77 As Telerik.Reporting.TextBox
    Friend WithEvents textBox78 As Telerik.Reporting.TextBox
    Friend WithEvents table1 As Telerik.Reporting.Table
    Friend WithEvents textBox36 As Telerik.Reporting.TextBox
    Friend WithEvents textBox38 As Telerik.Reporting.TextBox
    Friend WithEvents textBox40 As Telerik.Reporting.TextBox
    Friend WithEvents textBox42 As Telerik.Reporting.TextBox
    Friend WithEvents textBox44 As Telerik.Reporting.TextBox
    Friend WithEvents textBox46 As Telerik.Reporting.TextBox
    Friend WithEvents textBox48 As Telerik.Reporting.TextBox
    Friend WithEvents textBox50 As Telerik.Reporting.TextBox
    Friend WithEvents textBox254 As Telerik.Reporting.TextBox
    Friend WithEvents textBox35 As Telerik.Reporting.TextBox
    Friend WithEvents textBox37 As Telerik.Reporting.TextBox
    Friend WithEvents textBox39 As Telerik.Reporting.TextBox
    Friend WithEvents textBox49 As Telerik.Reporting.TextBox
    Friend WithEvents textBox26 As Telerik.Reporting.TextBox
    Friend WithEvents textBox41 As Telerik.Reporting.TextBox
    Friend WithEvents textBox43 As Telerik.Reporting.TextBox
    Friend WithEvents textBox45 As Telerik.Reporting.TextBox
    Friend WithEvents textBox47 As Telerik.Reporting.TextBox
    Friend WithEvents textBox51 As Telerik.Reporting.TextBox
    Friend WithEvents table2 As Telerik.Reporting.Table
    Friend WithEvents textBox52 As Telerik.Reporting.TextBox
    Friend WithEvents textBox53 As Telerik.Reporting.TextBox
    Friend WithEvents textBox54 As Telerik.Reporting.TextBox
    Friend WithEvents textBox55 As Telerik.Reporting.TextBox
    Friend WithEvents textBox56 As Telerik.Reporting.TextBox
    Friend WithEvents textBox57 As Telerik.Reporting.TextBox
    Friend WithEvents textBox58 As Telerik.Reporting.TextBox
    Friend WithEvents textBox59 As Telerik.Reporting.TextBox
    Friend WithEvents textBox60 As Telerik.Reporting.TextBox
    Friend WithEvents textBox61 As Telerik.Reporting.TextBox
    Friend WithEvents textBox62 As Telerik.Reporting.TextBox
    Friend WithEvents textBox63 As Telerik.Reporting.TextBox
    Friend WithEvents textBox64 As Telerik.Reporting.TextBox
    Friend WithEvents textBox65 As Telerik.Reporting.TextBox
    Friend WithEvents textBox66 As Telerik.Reporting.TextBox
    Friend WithEvents textBox67 As Telerik.Reporting.TextBox
    Friend WithEvents panel2 As Telerik.Reporting.Panel
    Friend WithEvents textBox220 As Telerik.Reporting.TextBox
    Friend WithEvents textBox221 As Telerik.Reporting.TextBox
    Friend WithEvents textBox222 As Telerik.Reporting.TextBox
    Friend WithEvents textBox223 As Telerik.Reporting.TextBox
    Friend WithEvents textBox224 As Telerik.Reporting.TextBox
    Friend WithEvents textBox225 As Telerik.Reporting.TextBox
    Friend WithEvents textBox226 As Telerik.Reporting.TextBox
    Friend WithEvents textBox227 As Telerik.Reporting.TextBox
    Friend WithEvents textBox228 As Telerik.Reporting.TextBox
    Friend WithEvents textBox229 As Telerik.Reporting.TextBox
    Friend WithEvents textBox230 As Telerik.Reporting.TextBox
    Friend WithEvents textBox231 As Telerik.Reporting.TextBox
    Friend WithEvents textBox232 As Telerik.Reporting.TextBox
    Friend WithEvents textBox233 As Telerik.Reporting.TextBox
    Friend WithEvents textBox234 As Telerik.Reporting.TextBox
    Friend WithEvents textBox236 As Telerik.Reporting.TextBox
    Friend WithEvents textBox235 As Telerik.Reporting.TextBox
    Friend WithEvents textBox237 As Telerik.Reporting.TextBox
    Friend WithEvents textBox238 As Telerik.Reporting.TextBox
    Friend WithEvents textBox239 As Telerik.Reporting.TextBox
    Friend WithEvents textBox242 As Telerik.Reporting.TextBox
    Friend WithEvents textBox241 As Telerik.Reporting.TextBox
    Friend WithEvents textBox240 As Telerik.Reporting.TextBox
    Friend WithEvents textBox245 As Telerik.Reporting.TextBox
    Friend WithEvents textBox244 As Telerik.Reporting.TextBox
    Friend WithEvents textBox243 As Telerik.Reporting.TextBox
    Friend WithEvents textBox248 As Telerik.Reporting.TextBox
    Friend WithEvents textBox247 As Telerik.Reporting.TextBox
    Friend WithEvents textBox246 As Telerik.Reporting.TextBox
    Friend WithEvents textBox249 As Telerik.Reporting.TextBox
    Friend WithEvents textBox250 As Telerik.Reporting.TextBox
    Friend WithEvents textBox251 As Telerik.Reporting.TextBox
    Friend WithEvents textBox252 As Telerik.Reporting.TextBox
    Friend WithEvents pageFooterSection1 As Telerik.Reporting.PageFooterSection
End Class