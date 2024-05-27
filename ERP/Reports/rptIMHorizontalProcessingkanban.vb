Imports System.ComponentModel
Imports System.Drawing
Imports System.Windows.Forms
Imports Telerik.Reporting
Imports Telerik.Reporting.Drawing
Imports Font = System.Drawing.Font

Partial Public Class rptIMHorizontalProcessingkanban
    Inherits Telerik.Reporting.Report
    Public Sub New()
        InitializeComponent()

        Dim dt As DataTable = Slipknot.dbSelectManual("SELECT 
                                                        fldId,
                                                        fldType,
                                                        fldDesc,
                                                        fldPartNo,
                                                        fldGrade,
                                                        fldMade,
                                                        fldMachineNo,
                                                        fldGroupNo,
                                                        fldUsedFor,
                                                        fldStdQty,
                                                        fldCycleTime,
                                                        fldRMNo,
                                                        fldPhoto,
                                                        fldDateAdded,
                                                        (SELECT fldPartName FROM tblItemMasterData WHERE fldItemCode = tblLabels.fldPartNo) AS partName,
                                                        (SELECT fldName FROM tblUser WHERE fldUsername = tblLabels.fldAddedBy) As preparedBy,
                                                        IF(length(fldRMNo) >= 20, fldRMNo, concat(fldRMNo, space(20 - length(fldRMNo)))  ) AS qrPartNo,
                                                        IF(length(fldPartNo) >= 20, fldPartNo, concat(fldPartNo, space(20 - length(fldPartNo)))  ) AS qrWIPNo,
                                                        IF(length(fldDesc) >= 20, fldDesc, concat(fldDesc, space(20 - length(fldDesc)))  ) AS qrDesc,
                                                        IF(length(fldGrade) >= 20, fldGrade, concat(fldGrade, space(20 - length(fldGrade)))  ) AS qrGrade,
                                                        IF(length(fldMachineNo) >= 15, fldMachineNo, concat(fldMachineNo, space(15 - length(fldMachineNo)))  ) AS qrMachineNo,
                                                        IF(length((SELECT partName)) >= 25, (SELECT partName), concat((SELECT partName), space(25 - length((SELECT partName))))  ) AS qrPartName,
                                                        IF(length(fldStdQty) >= 15, fldStdQty, concat(fldStdQty, space(15 - length(fldStdQty)))  ) AS qrStdQty,
                                                        concat((SELECT qrPartNo), (SELECT qrDesc), (SELECT qrGrade), (SELECT qrMachineNo), (SELECT qrPartName), (SELECT qrStdQty), ((SELECT qrWIPNo))) AS qrCode
                                                        FROM 
                                                        tblLabels
                                                        WHERE 
                                                        FIND_IN_SET(fldId, '" & publicText & "')")

        Me.DataSource = dt

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT * FROM tblLabelTemplates WHERE fldName = '" & frmIMHorizontalProcessingKanban.cbddTemplate.Text & "' AND fldLabelType = 'IM Horizontal Processing Kanban' ")

        If row IsNot Nothing Then

            '//

            If IsDBNull(row.Item("fldColorLabel1")) = False Then
                txtTitleLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel1"))
            End If

            If IsDBNull(row.Item("fldColorLabel2")) = False Then
                txtPartNameLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel2"))
            End If

            If IsDBNull(row.Item("fldColorLabel3")) = False Then
                txtLocationLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel3"))
            End If

            If IsDBNull(row.Item("fldColorLabel4")) = False Then
                txtMatTypeLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel4"))
            End If

            If IsDBNull(row.Item("fldColorLabel5")) = False Then
                txtStdQtyLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel5"))
            End If

            If IsDBNull(row.Item("fldColorLabel6")) = False Then
                txtCycleTimeLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel6"))
            End If

            If IsDBNull(row.Item("fldColorLabel7")) = False Then
                txtPartNoLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel7"))
            End If

            If IsDBNull(row.Item("fldColorLabel8")) = False Then
                txtIssueNoLabel.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel8"))
            End If

            If IsDBNull(row.Item("fldColorLabel9")) = False Then
                txtPreparedBy.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldColorVal1")) = False Then
                txtPartNameVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal1"))
            End If

            If IsDBNull(row.Item("fldColorVal2")) = False Then
                txtLocationVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal2"))
            End If

            If IsDBNull(row.Item("fldColorVal3")) = False Then
                txtMatTypeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal3"))
            End If

            If IsDBNull(row.Item("fldColorVal4")) = False Then
                txtStdQtyVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal4"))
            End If

            If IsDBNull(row.Item("fldColorVal5")) = False Then
                txtCycleTimeVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal5"))
            End If

            If IsDBNull(row.Item("fldColorVal6")) = False Then
                txtPartNoVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal6"))
            End If

            If IsDBNull(row.Item("fldColorVal7")) = False Then
                txtIssueNoVal.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal7"))
            End If

            If IsDBNull(row.Item("fldColorVal8")) = False Then
                barcode1.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal8"))
            End If

            If IsDBNull(row.Item("fldColorVal9")) = False Then
                txtMachineNo.Style.BackgroundColor = ColorTranslator.FromHtml(row.Item("fldColorVal9"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorLabel1")) = False Then
                txtTitleLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel1"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel2")) = False Then
                txtPartNameLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel2"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel3")) = False Then
                txtLocationLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel3"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel4")) = False Then
                txtMatTypeLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel4"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel5")) = False Then
                txtStdQtyLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel5"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel6")) = False Then
                txtCycleTimeLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel6"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel7")) = False Then
                txtPartNoLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel7"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel8")) = False Then
                txtIssueNoLabel.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel8"))
            End If

            If IsDBNull(row.Item("fldFontColorLabel9")) = False Then
                txtPreparedBy.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorLabel9"))
            End If

            '//

            If IsDBNull(row.Item("fldFontColorVal1")) = False Then
                txtPartNameVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal1"))
            End If

            If IsDBNull(row.Item("fldFontColorVal2")) = False Then
                txtLocationVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal2"))
            End If

            If IsDBNull(row.Item("fldFontColorVal3")) = False Then
                txtMatTypeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal3"))
            End If

            If IsDBNull(row.Item("fldFontColorVal4")) = False Then
                txtStdQtyVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal4"))
            End If

            If IsDBNull(row.Item("fldFontColorVal5")) = False Then
                txtCycleTimeVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal5"))
            End If

            If IsDBNull(row.Item("fldFontColorVal6")) = False Then
                txtPartNoVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal6"))
            End If

            If IsDBNull(row.Item("fldFontColorVal7")) = False Then
                txtIssueNoVal.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal7"))
            End If

            If IsDBNull(row.Item("fldFontColorVal8")) = False Then
                barcode1.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal8"))
            End If

            If IsDBNull(row.Item("fldFontColorVal9")) = False Then
                txtMachineNo.Style.Color = ColorTranslator.FromHtml(row.Item("fldFontColorVal9"))
            End If

            '//

            Dim tc As TypeConverter = TypeDescriptor.GetConverter(GetType(Font))

            If IsDBNull(row.Item("fldFontSizeLabel1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtTitleLabel.Style.Font.Name = f.Name
                txtTitleLabel.Style.Font.Style = f.Style
                txtTitleLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNameLabel.Style.Font.Name = f.Name
                txtPartNameLabel.Style.Font.Style = f.Style
                txtPartNameLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel3")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel3"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtLocationLabel.Style.Font.Name = f.Name
                txtLocationLabel.Style.Font.Style = f.Style
                txtLocationLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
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

                txtStdQtyLabel.Style.Font.Name = f.Name
                txtStdQtyLabel.Style.Font.Style = f.Style
                txtStdQtyLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel6")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel6"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtCycleTimeLabel.Style.Font.Name = f.Name
                txtCycleTimeLabel.Style.Font.Style = f.Style
                txtCycleTimeLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel7")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel7"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNoLabel.Style.Font.Name = f.Name
                txtPartNoLabel.Style.Font.Style = f.Style
                txtPartNoLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel8")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel8"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtIssueNoLabel.Style.Font.Name = f.Name
                txtIssueNoLabel.Style.Font.Style = f.Style
                txtIssueNoLabel.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeLabel9")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeLabel9"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPreparedBy.Style.Font.Name = f.Name
                txtPreparedBy.Style.Font.Style = f.Style
                txtPreparedBy.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            '//

            If IsDBNull(row.Item("fldFontSizeVal1")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal1"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNameVal.Style.Font.Name = f.Name
                txtPartNameVal.Style.Font.Style = f.Style
                txtPartNameVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal2")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal2"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtLocationVal.Style.Font.Name = f.Name
                txtLocationVal.Style.Font.Style = f.Style
                txtLocationVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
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

                txtStdQtyVal.Style.Font.Name = f.Name
                txtStdQtyVal.Style.Font.Style = f.Style
                txtStdQtyVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal5")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal5"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtCycleTimeVal.Style.Font.Name = f.Name
                txtCycleTimeVal.Style.Font.Style = f.Style
                txtCycleTimeVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal6")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal6"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtPartNoVal.Style.Font.Name = f.Name
                txtPartNoVal.Style.Font.Style = f.Style
                txtPartNoVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal7")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal7"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtIssueNoVal.Style.Font.Name = f.Name
                txtIssueNoVal.Style.Font.Style = f.Style
                txtIssueNoVal.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

            If IsDBNull(row.Item("fldFontSizeVal8")) = False Then
                Dim sFont As String = Convert.ToString(row.Item("fldFontSizeVal8"))
                Dim f As Font = CType(tc.ConvertFromString(sFont), Font)

                txtMachineNo.Style.Font.Name = f.Name
                txtMachineNo.Style.Font.Style = f.Style
                txtMachineNo.Style.Font.Size = Unit.Point(Convert.ToDouble(f.Size))
            End If

        End If

    End Sub
End Class