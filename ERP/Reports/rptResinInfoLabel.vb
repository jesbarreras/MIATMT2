Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing
Imports Font = System.Drawing.Font

Partial Public Class rptResinInfoLabel
    Inherits Telerik.Reporting.Report
    Public Sub New()
        InitializeComponent()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT 
                                                       fldId,
                                                       fldDesc,
                                                       fldPartNo,
                                                       fldGrade,
                                                       fldMade,
                                                       fldReceivedDate,
                                                       IF(length(fldPartNo) >= 20, fldPartNo, concat(fldPartNo, space(20 - length(fldPartNo)))  ) AS qrPartNo,
                                                       IF(length(fldDesc) >= 20, fldDesc, concat(fldDesc, space(20 - length(fldDesc)))  ) AS qrDesc,
                                                       IF(length(fldGrade) >= 20, fldGrade, concat(fldGrade, space(20 - length(fldGrade)))  ) AS qrGrade,
                                                       IF(length(fldMade) >= 20, fldMade, concat(fldMade, space(20 - length(fldMade)))  ) AS qrMade,
                                                       IF(length(fldReceivedDate) >= 10, fldReceivedDate, concat(fldReceivedDate, space(10 - length(fldReceivedDate)))  ) AS qrReceivedDate,
                                                       concat((SELECT qrPartNo), (SELECT qrDesc), (SELECT qrGrade), (SELECT qrMade), (SELECT qrReceivedDate)) AS qrCode
                                                       FROM 
                                                       tblLabels
                                                       WHERE 
                                                       FIND_IN_SET(fldId, '" & publicText & "')")

        Me.DataSource = dt

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblLabelTemplates WHERE fldName = '" & FrmResinInfo.cbbddTemplate.Text & "' AND fldLabelType = 'Resin Info' ")

        If row IsNot Nothing Then


            '//

            If IsDBNull(row.Item("fldColorLabel1")) = False Then
                txtGradeLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                txtMadeLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            If IsDBNull(row.Item("fldColorLabel3")) = False Then
                txtReceivedDateLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel3"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                txtPartNoVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                txtMatTypeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                txtGradeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                txtMadeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                txtReceivedDateVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                barcode1.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                txtGradeLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                txtMadeLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel3")) = False Then
                txtReceivedDateLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel3"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                txtPartNoVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                txtMatTypeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                txtGradeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                txtMadeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                txtReceivedDateVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                barcode1.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

            '//

            Dim tc As TypeConverter = TypeDescriptor.GetConverter(GetType(Font))

            If IsDBNull(row.Item("fldFontSizeLabel1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtGradeLabel.Style.Font.Name = f.Name
                txtGradeLabel.Style.Font.Style = f.Style
                txtGradeLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))

            End If

            If IsDBNull(row.Item("fldFontSizeLabel2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMadeLabel.Style.Font.Name = f.Name
                txtMadeLabel.Style.Font.Style = f.Style
                txtMadeLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel3")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel3"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtReceivedDateLabel.Style.Font.Name = f.Name
                txtReceivedDateLabel.Style.Font.Style = f.Style
                txtReceivedDateLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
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

                txtMatTypeVal.Style.Font.Name = f.Name
                txtMatTypeVal.Style.Font.Style = f.Style
                txtMatTypeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal3")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal3"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtGradeVal.Style.Font.Name = f.Name
                txtGradeVal.Style.Font.Style = f.Style
                txtGradeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal4")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal4"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMadeVal.Style.Font.Name = f.Name
                txtMadeVal.Style.Font.Style = f.Style
                txtMadeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal5")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal5"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtReceivedDateVal.Style.Font.Name = f.Name
                txtReceivedDateVal.Style.Font.Style = f.Style
                txtReceivedDateVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

        End If

    End Sub
End Class