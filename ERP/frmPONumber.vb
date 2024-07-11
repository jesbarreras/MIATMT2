Imports Telerik.WinControls
Imports Telerik.WinControls.Data
Imports Telerik.WinControls.UI
Public Class FrmPONumber

    Private Sub FrmPONumber_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Slipknot.changeTheme(Me)

        loadPONo()

    End Sub

    Private Sub loadPONo()

        Dim row As DataRow = Slipknot.rowSelectManual("SELECT fldCustomerName FROM tblCustomer WHERE fldCustomerCode = '" & txtCustomerCode.Text & "'")

        If row IsNot Nothing Then

            txtCustomer.Text = Convert.ToString(row.Item("fldCustomerName"))

            Dim dt As DataTable = Slipknot.dbSelectManual("SELECT * FROM tblPOH WHERE fldCustomer = '" & txtCustomerCode.Text & "'")

            Dim fldPONumber As New GridViewTextBoxColumn("PO Number")
            fldPONumber.FieldName = "fldPONo"
            fldPONumber.Width = 120
            mcbPONo.MultiColumnComboBoxElement.Columns.Add(fldPONumber)

            mcbPONo.DataSource = dt
            mcbPONo.ValueMember = "fldPONo"
            mcbPONo.DisplayMember = "fldPONo"
            mcbPONo.MultiColumnComboBoxElement.DropDownWidth = 170

            mcbPONo.AutoFilter = True
            mcbPONo.AutoCompleteMode = AutoCompleteMode.SuggestAppend

            Dim compositeFilter As New CompositeFilterDescriptor
            Dim poNumber As New FilterDescriptor("fldPONo", FilterOperator.Contains, "")

            compositeFilter.FilterDescriptors.Add(poNumber)

            compositeFilter.LogicalOperator = FilterLogicalOperator.Or
            mcbPONo.EditorControl.FilterDescriptors.Add(compositeFilter)

        End If

    End Sub

    Private Sub btnPutPONumber_Click(sender As Object, e As EventArgs) Handles btnPutPONumber.Click
        If mcbPONo.SelectedValue Is Nothing Then
            RadMessageBox.Show("Please select PO number properly", "Warning", MessageBoxButtons.OK, RadMessageIcon.Exclamation)

            mcbPONo.Select()
            Exit Sub
        End If

        providePOForAddPallet()

        'If frm Is Nothing Then
        '    providePOForAddPallet()
        'Else
        '    providePOForTransferItems()
        'End If

        Me.Close()

    End Sub

    Private Sub providePOForAddPallet()

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(frmImportItemPO.gvData.SelectedRows.Count - 1) {}
        frmImportItemPO.gvData.SelectedRows.CopyTo(rows, 0)

        For i As Integer = 0 To rows.Length - 1



            frmImportItemPO.gvData.SelectedRows(i).Cells("PONumber").Value = mcbPONo.SelectedValue

            'If validateItem(Convert.ToString(frmImportItemPO.gvData.SelectedRows(i).Cells("partNo").Value)) = False Then

            '    If Convert.ToString(frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value) = "This LCS is not for customer " & frmImportItemPO.txtCustomer.Text & "" Then
            '        frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value = frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value & ", " & "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
            '    Else
            '        frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value = "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
            '    End If

            'Else
            '    frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value = String.Empty
            'End If

            'If frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value = String.Empty Then
            '    frmImportItemPO.gvData.SelectedRows(i).Cells("status").Value = String.Empty
            'Else
            '    frmImportItemPO.gvData.SelectedRows(i).Cells("status").Value = "NG"
            'End If

        Next

    End Sub

    'Private Sub providePOForTransferItems()

    '    Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(frm.gvTo.SelectedRows.Count - 1) {}
    '    frm.gvTo.SelectedRows.CopyTo(rows, 0)

    '    For i As Integer = 0 To rows.Length - 1

    '        frm.gvTo.SelectedRows(i).Cells("fldPONumber").Value = mcbPONo.SelectedValue

    '        If validateItem(Convert.ToString(frm.gvTo.SelectedRows(i).Cells("fldCustomerPartNumber").Value)) = False Then

    '            If Convert.ToString(frm.gvTo.SelectedRows(i).Cells("warning").Value) = "This LCS is not for customer " & Convert.ToString(frm.mcbPlTo.EditorControl.CurrentRow.Cells("fldCode").Value) & "" Then
    '                frm.gvTo.SelectedRows(i).Cells("warning").Value = frmImportItemPO.gvData.SelectedRows(i).Cells("warning").Value & ", " & "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
    '            Else
    '                frm.gvTo.SelectedRows(i).Cells("warning").Value = "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
    '            End If

    '        Else
    '            frm.gvTo.SelectedRows(i).Cells("warning").Value = String.Empty
    '        End If

    '        If frm.gvTo.SelectedRows(i).Cells("warning").Value = String.Empty Then
    '            frm.gvTo.SelectedRows(i).Cells("status").Value = String.Empty
    '        Else
    '            frm.gvTo.SelectedRows(i).Cells("status").Value = "NG"
    '        End If

    '    Next

    'End Sub

    Function validateItem(ByVal customerPartNo As String) As Boolean

        Dim checkRow As DataRow = Slipknot.rowSelectManual("SELECT fldCustomerPartNumber FROM tblPOD WHERE fldPONo = '" & mcbPONo.SelectedValue & "' AND fldCustomerPartNo = '" & customerPartNo & "' LIMIT 1 ")

        If checkRow Is Nothing Then
            Return False

            Exit Function
        End If

        Return True
    End Function
End Class
