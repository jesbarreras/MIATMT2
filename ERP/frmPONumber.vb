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

        Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(frmImportItemPL.gvData.SelectedRows.Count - 1) {}
        frmImportItemPL.gvData.SelectedRows.CopyTo(rows, 0)

        For i As Integer = 0 To rows.Length - 1

            frmImportItemPL.gvData.SelectedRows(i).Cells("PONumber").Value = mcbPONo.SelectedValue

            'If validateItem(Convert.ToString(frmImportItemPL.gvData.SelectedRows(i).Cells("partNo").Value)) = False Then

            '    If Convert.ToString(frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value) = "This LCS is not for customer " & frmImportItemPL.txtCustomer.Text & "" Then
            '        frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value = frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value & ", " & "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
            '    Else
            '        frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value = "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
            '    End If

            'Else
            '    frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value = String.Empty
            'End If

            'If frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value = String.Empty Then
            '    frmImportItemPL.gvData.SelectedRows(i).Cells("status").Value = String.Empty
            'Else
            '    frmImportItemPL.gvData.SelectedRows(i).Cells("status").Value = "NG"
            'End If

        Next

        For Each row As GridViewRowInfo In frmImportItemPL.gvData.Rows

            Dim warning As String = frmImportItemPL.validateItemOnPaste(Convert.ToString(row.Cells("partNo").Value), Convert.ToString(row.Cells("PONumber").Value), Convert.ToString(row.Cells("customer").Value))

            row.Cells("warning").Value = warning

            If warning <> String.Empty Then
                row.Cells("status").Value = "NG"
            Else
                row.Cells("status").Value = String.Empty
            End If

        Next

    End Sub

    'Private Sub providePOForTransferItems()

    '    Dim rows As GridViewDataRowInfo() = New GridViewDataRowInfo(frm.gvTo.SelectedRows.Count - 1) {}
    '    frm.gvTo.SelectedRows.CopyTo(rows, 0)

    '    For i As Integer = 0 To rows.Length - 1

    '        frm.gvTo.SelectedRows(i).Cells("fldPONumber").Value = mcbPONo.SelectedValue

    '        If validateItem(Convert.ToString(frm.gvTo.SelectedRows(i).Cells("fldCustomerPartNumber").Value)) = False Then

    '            If Convert.ToString(frm.gvTo.SelectedRows(i).Cells("warning").Value) = "This LCS is not for customer " & Convert.ToString(frm.mcbPlTo.EditorControl.CurrentRow.Cells("fldCode").Value) & "" Then
    '                frm.gvTo.SelectedRows(i).Cells("warning").Value = frmImportItemPL.gvData.SelectedRows(i).Cells("warning").Value & ", " & "This part number is not excluded on PO number " & mcbPONo.SelectedValue & ""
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
End Class
