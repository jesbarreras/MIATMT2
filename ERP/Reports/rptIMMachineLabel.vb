Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing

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



        End If

    End Sub
End Class