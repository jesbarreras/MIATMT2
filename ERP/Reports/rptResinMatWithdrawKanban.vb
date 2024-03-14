Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing

Partial Public Class rptResinMatWithdrawKanban
    Inherits Telerik.Reporting.Report
    Public Sub New()
        InitializeComponent()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT fldId,
                                                       fldDesc,
                                                       fldPartNo,
                                                       fldGrade,
                                                       fldMade,
                                                       fldMachineNo,
                                                       fldUsedFor,
                                                       fldStdQty,
                                                       fldUnit,
                                                       fldKgs,
                                                       fldIssuanceType,
                                                       fldPhoto,
                                                       fldDateAdded,
                                                       IF(length(fldPartNo) >= 20, fldPartNo, concat(fldPartNo, space(20 - length(fldPartNo)))  ) AS qrPartNo,
                                                       IF(length(fldDesc) >= 20, fldDesc, concat(fldDesc, space(20 - length(fldDesc)))  ) AS qrDesc,
                                                       IF(length(fldGrade) >= 20, fldGrade, concat(fldGrade, space(20 - length(fldGrade)))  ) AS qrGrade,
                                                       IF(length(fldMade) >= 20, fldMade, concat(fldMade, space(20 - length(fldMade)))  ) AS qrMade,
                                                       IF(length(fldMachineNo) >= 15, fldMachineNo, concat(fldMachineNo, space(15 - length(fldMachineNo)))  ) AS qrMachineNo,
                                                       IF(length(fldUsedFor) >= 30, fldUsedFor, concat(fldUsedFor, space(30 - length(fldUsedFor)))  ) AS qrUsedFor,
                                                       concat((SELECT qrPartNo), (SELECT qrDesc), (SELECT qrGrade), (SELECT qrMade), (SELECT qrMachineNo), (SELECT qrUsedFor)) AS qrCode
                                                       FROM 
                                                       tblLabels
                                                       WHERE 
                                                       FIND_IN_SET(fldId, '" & publicText & "')")

        Me.DataSource = dt

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblLabelTemplates WHERE fldName = '" & frmResinWithdrawalKanban.cbddTemplate.Text & "' AND fldLabelType = 'Resin Material Withdrawal Kanban' ")

        If row IsNot Nothing Then

            '//

            If IsDBNull(row.Item("fldColorLabel1")) = False Then
                txtTitle.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                txtMachineNoLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            If IsDBNull(row.Item("fldColorLabel3")) = False Then
                txtPartNoLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel3"))
            End If

            If IsDBNull(row.Item("fldColorLabel4")) = False Then
                txtMatTypeLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel4"))
            End If

            If IsDBNull(row.Item("fldColorLabel5")) = False Then
                txtMatGradLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel5"))
            End If

            If IsDBNull(row.Item("fldColorLabel6")) = False Then
                txtMakerLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel6"))
            End If

            If IsDBNull(row.Item("fldColorLabel7")) = False Then
                txtUseForLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel7"))
            End If

            If IsDBNull(row.Item("fldColorLabel8")) = False Then
                txtStdQtyLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel8"))
            End If

            If IsDBNull(row.Item("fldColorLabel9")) = False Then
                txtMatInfoLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                txtMachineNoVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                txtPartNoVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                txtMatTypeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                txtMatGradVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                txtMakerVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                txtUseForVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            If IsDBNull(row.Item("fldColorVal7")) = False Then
                txtStdQtyVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal7"))
            End If

            If IsDBNull(row.Item("fldColorVal7")) = False Then
                txtUnitVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal7"))
            End If

            If IsDBNull(row.Item("fldColorVal7")) = False Then
                txtKgsVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal7"))
            End If

            If IsDBNull(row.Item("fldColorVal8")) = False Then
                barcode1.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal8"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                txtTitle.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                txtMachineNoLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel3")) = False Then
                txtPartNoLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel3"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel4")) = False Then
                txtMatTypeLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel4"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel5")) = False Then
                txtMatGradLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel5"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel6")) = False Then
                txtMakerLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel6"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel7")) = False Then
                txtUseForLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel7"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel8")) = False Then
                txtStdQtyLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel8"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel9")) = False Then
                txtMatInfoLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                txtMachineNoVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                txtPartNoVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                txtMatTypeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                txtMatGradVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                txtMakerVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                txtUseForVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

            If IsDBNull(row.Item("fldFontColorVal7")) = False Then
                txtStdQtyVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal7"))
            End If

            If IsDBNull(row.Item("fldFontColorVal7")) = False Then
                txtUnitVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal7"))
            End If

            If IsDBNull(row.Item("fldFontColorVal7")) = False Then
                txtKgsVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal7"))
            End If

            If IsDBNull(row.Item("fldFontColorVal8")) = False Then
                barcode1.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal8"))
            End If

        End If

    End Sub
End Class