Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI

Public Class FrmProdOutputNewLineForAddLotRow

    Private Sub FrmProdOutputNewLineForAddLotRow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadItemMaster()
        mcbPartNameFront.Text = ""
        txtFG.Text = ""
    End Sub
    Private Sub loadItemMaster()

        mcbPartNameFront.Columns.Clear()

        Dim dtProduct As DataTable = Slipknot.dbSelect("SP_SelectAllItemMasterData")

        Dim dtProdLinq = (From x In dtProduct.AsEnumerable() Where x.Field(Of String)("fldItemCode").Contains("FG") Select x).ToList()

        Dim fldPartName As New GridViewTextBoxColumn("PART NAME")
        fldPartName.FieldName = "fldPartName"
        fldPartName.Width = 200
        mcbPartNameFront.MultiColumnComboBoxElement.Columns.Add(fldPartName)

        Dim fldItemCode As New GridViewTextBoxColumn("ITEM CODE")
        fldItemCode.FieldName = "fldItemCode"
        fldItemCode.Width = 160
        mcbPartNameFront.MultiColumnComboBoxElement.Columns.Add(fldItemCode)

        mcbPartNameFront.DataSource = dtProdLinq.CopyToDataTable()
        mcbPartNameFront.ValueMember = "fldItemCode"
        mcbPartNameFront.DisplayMember = "fldPartName"
        mcbPartNameFront.MultiColumnComboBoxElement.DropDownWidth = 400

        mcbPartNameFront.AutoFilter = True
        mcbPartNameFront.AutoCompleteMode = AutoCompleteMode.SuggestAppend

        Dim PartName As New FilterDescriptor()
        PartName.PropertyName = "fldPartName"
        PartName.Operator = FilterOperator.Contains
        mcbPartNameFront.EditorControl.FilterDescriptors.Add(PartName)

    End Sub

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        For i As Integer = 0 To FrmProdDailyReportTemplate.gvForColumn.Rows.Count - 1

            If FrmProdDailyReportTemplate.gvForColumn.Rows(i).Cells("Check").Value Then

                Slipknot.addParameter("parColumn", FrmProdDailyReportTemplate.gvForColumn.Rows(i).Cells("fldColumnName").Value)
                Slipknot.addParameter("parWP", FrmProdDailyReportTemplate.gvForColumn.Rows(i).Cells("fldWPRM").Value)
                Slipknot.addParameter("parFG", txtFG.Text)
                Slipknot.addParameter("parHourlyType", FrmProdDailyReportTemplate.gvForColumn.Rows(i).Cells("fldHourlyType").Value)
                Slipknot.addParameter("parSort", FrmProdDailyReportTemplate.gvForColumn.Rows(i).Cells("fldSort").Value)
                Slipknot.dbAED("SP_InsertProdNewLineColumn")

            End If

        Next

        RadMessageBox.SetThemeName("VisualStudio2012Dark")
        RadMessageBox.Show("The data added successfully", "SAVE SUCCESSFULLY!", MessageBoxButtons.OK, RadMessageIcon.Info)

        Me.Close()

    End Sub

    Private Sub mcbPartNameFront_SelectedIndexChanged(sender As Object, e As EventArgs) Handles mcbPartNameFront.SelectedIndexChanged
        txtFG.Text = mcbPartNameFront.SelectedValue
    End Sub
End Class
