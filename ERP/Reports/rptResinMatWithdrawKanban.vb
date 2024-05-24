Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing
Imports Font = System.Drawing.Font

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


            '//

            Dim tc As TypeConverter = TypeDescriptor.GetConverter(GetType(Font))

            If IsDBNull(row.Item("fldFontSizeLabel1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtTitle.Style.Font.Name = f.Name
                txtTitle.Style.Font.Style = f.Style
                txtTitle.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMachineNoLabel.Style.Font.Name = f.Name
                txtMachineNoLabel.Style.Font.Style = f.Style
                txtMachineNoLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel3")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel3"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNoLabel.Style.Font.Name = f.Name
                txtPartNoLabel.Style.Font.Style = f.Style
                txtPartNoLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel4")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel4"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMatTypeLabel.Style.Font.Name = f.Name
                txtMatTypeLabel.Style.Font.Style = f.Style
                txtMatTypeLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel5")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel5"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMatGradLabel.Style.Font.Name = f.Name
                txtMatGradLabel.Style.Font.Style = f.Style
                txtMatGradLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel6")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel6"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMakerLabel.Style.Font.Name = f.Name
                txtMakerLabel.Style.Font.Style = f.Style
                txtMakerLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel7")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel7"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtUseForLabel.Style.Font.Name = f.Name
                txtUseForLabel.Style.Font.Style = f.Style
                txtUseForLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel8")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel8"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtStdQtyLabel.Style.Font.Name = f.Name
                txtStdQtyLabel.Style.Font.Style = f.Style
                txtStdQtyLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel9")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel9"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMatInfoLabel.Style.Font.Name = f.Name
                txtMatInfoLabel.Style.Font.Style = f.Style
                txtMatInfoLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            '//

            If IsDBNull(row.Item("fldFontSizeVal1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMachineNoVal.Style.Font.Name = f.Name
                txtMachineNoVal.Style.Font.Style = f.Style
                txtMachineNoVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNoVal.Style.Font.Name = f.Name
                txtPartNoVal.Style.Font.Style = f.Style
                txtPartNoVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal3")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal3"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMatTypeVal.Style.Font.Name = f.Name
                txtMatTypeVal.Style.Font.Style = f.Style
                txtMatTypeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal4")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal4"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMatGradVal.Style.Font.Name = f.Name
                txtMatGradVal.Style.Font.Style = f.Style
                txtMatGradVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal5")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal5"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMakerVal.Style.Font.Name = f.Name
                txtMakerVal.Style.Font.Style = f.Style
                txtMakerVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal6")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal6"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtUseForVal.Style.Font.Name = f.Name
                txtUseForVal.Style.Font.Style = f.Style
                txtUseForVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal7")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal7"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtStdQtyVal.Style.Font.Name = f.Name
                txtStdQtyVal.Style.Font.Style = f.Style
                txtStdQtyVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal8")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal8"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtUnitVal.Style.Font.Name = f.Name
                txtUnitVal.Style.Font.Style = f.Style
                txtUnitVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal9")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal9"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtKgsVal.Style.Font.Name = f.Name
                txtKgsVal.Style.Font.Style = f.Style
                txtKgsVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

        End If

    End Sub
End Class