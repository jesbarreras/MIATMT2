Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing
Imports Font = System.Drawing.Font

Partial Public Class rptIMMachineLabel
    Inherits Telerik.Reporting.Report
    Public Sub New()
        InitializeComponent()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT 
                                                       fldId,
                                                       fldDesc,
                                                       fldPartNo,
                                                       fldGrade,
                                                       fldDryingTemp,
                                                       fldDryingTime,
                                                       IF(length(fldPartNo) >= 20, fldPartNo, concat(fldPartNo, space(20 - length(fldPartNo)))  ) AS qrPartNo,
                                                       IF(length(fldDesc) >= 20, fldDesc, concat(fldDesc, space(20 - length(fldDesc)))  ) AS qrDesc,
                                                       IF(length(fldGrade) >= 20, fldGrade, concat(fldGrade, space(20 - length(fldGrade)))  ) AS qrGrade,
                                                       IF(length(fldDryingTemp) >= 10, fldDryingTemp, concat(fldDryingTemp, space(10 - length(fldDryingTemp)))  ) AS qrDryingTemp,
                                                       IF(length(fldDryingTime) >= 10, fldDryingTime, concat(fldDryingTime, space(10 - length(fldDryingTime)))  ) AS qrDryingTime,
                                                       concat((SELECT qrPartNo), (SELECT qrDesc), (SELECT qrGrade), (SELECT qrDryingTemp), (SELECT qrDryingTime)) AS qrCode
                                                       FROM 
                                                       tblLabels
                                                       WHERE 
                                                       FIND_IN_SET(fldId, '" & publicText & "')")

        Me.DataSource = dt

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblLabelTemplates WHERE fldName = '" & frmIMMachineLabel.cbddTemplate.Text & "' AND fldLabelType = 'IM Machine Label' ")

        If row IsNot Nothing Then

            '//

            If IsDBNull(row.Item("fldColorLabel1")) = False Then
                txtDryingTempLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                txtDryingTimeLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                txtPartNoVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                txtDryingTempVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                txtDryingTempSymbol.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                txtDryingTempCelcius.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                txtDryingTimeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                txtMatTypeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                txtGradeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                barcode1.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                txtDryingTempLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                txtDryingTimeLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                txtPartNoVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                txtDryingTempVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                txtDryingTempSymbol.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                txtDryingTempCelcius.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                txtDryingTimeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                txtMatTypeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                txtGradeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                barcode1.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

            '//

            Dim tc As TypeConverter = TypeDescriptor.GetConverter(GetType(Font))

            If IsDBNull(row.Item("fldFontSizeLabel1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtDryingTempLabel.Style.Font.Name = f.Name
                txtDryingTempLabel.Style.Font.Style = f.Style
                txtDryingTempLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtDryingTimeLabel.Style.Font.Name = f.Name
                txtDryingTimeLabel.Style.Font.Style = f.Style
                txtDryingTimeLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            '//

            If IsDBNull(row.Item("fldFontSizeVal1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNoVal.Style.Font.Name = f.Name
                txtPartNoVal.Style.Font.Style = f.Style
                txtPartNoVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtDryingTempVal.Style.Font.Name = f.Name
                txtDryingTempVal.Style.Font.Style = f.Style
                txtDryingTempVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal3")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal3"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtDryingTempSymbol.Style.Font.Name = f.Name
                txtDryingTempSymbol.Style.Font.Style = f.Style
                txtDryingTempSymbol.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal4")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal4"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtDryingTempCelcius.Style.Font.Name = f.Name
                txtDryingTempCelcius.Style.Font.Style = f.Style
                txtDryingTempCelcius.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal5")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal5"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtDryingTimeVal.Style.Font.Name = f.Name
                txtDryingTimeVal.Style.Font.Style = f.Style
                txtDryingTimeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal6")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal6"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMatTypeVal.Style.Font.Name = f.Name
                txtMatTypeVal.Style.Font.Style = f.Style
                txtMatTypeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal7")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal7"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtGradeVal.Style.Font.Name = f.Name
                txtGradeVal.Style.Font.Style = f.Style
                txtGradeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

        End If

    End Sub
End Class