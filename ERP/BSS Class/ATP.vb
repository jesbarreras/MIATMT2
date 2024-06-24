Imports System.ComponentModel

Public Class ATP
    Dim dtBssSummaryNew As DataTable

    Public Sub New(dtBssSummaryNew As DataTable)
        Me.dtBssSummaryNew = dtBssSummaryNew
    End Sub

    Overloads Function GetTotalATP(ByVal BSSLine As String, ByVal PartName As String)

        Dim sumRow As Decimal = 0
        Dim array2() As String = New String() {}
        If (BSSLine = "BSSL1" Or BSSLine = "BSSL2") Then
            Dim TotalATP = dtBssSummaryNew.AsEnumerable().Where(
            Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") AndAlso Equals(Convert.ToString(r("fldPartName")), PartName) AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) And Not r.IsNull("ATP")
            ).Sum(
                Function(r) If(r.IsNull("ATP"), 0, Convert.ToDecimal(r("ATP")))
            )
            Return TotalATP
        Else
            Dim groupedATP = dtBssSummaryNew.AsEnumerable() _
                        .Where(Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") _
                                        AndAlso Equals(Convert.ToString(r("fldPartName")), PartName) _
                                        AndAlso Not r.IsNull("ATP")) _
                        .Select(Function(r) New With {
                            .shift = r("fldShift"),
                            .TotalATP = If(r.IsNull("ATP"), 0, Convert.ToDecimal(r("ATP")))
                        }).ToList()
            Dim convertDT As DataTable = convertToDatatable(groupedATP)
            For Each row As DataRow In convertDT.Rows
                If (Array.IndexOf(array2, row("shift")) = -1) Then
                    sumRow = sumRow + row("TotalATP")
                    Array.Resize(array2, array2.Length + 1)
                    array2(array2.Length - 1) = row("shift")
                End If
            Next
            Return sumRow
        End If


    End Function
    Overloads Function GetTotalATP(ByVal BSSLine As String)
        Dim sumRow As Decimal = 0
        Dim array2() As String = New String() {}
        If (BSSLine = "BSSL1" Or BSSLine = "BSSL2") Then
            Dim TotalATP = dtBssSummaryNew.AsEnumerable().Where(
            Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) And Not r.IsNull("ATP")
            ).Sum(
                Function(r) If(r.IsNull("ATP"), 0, Convert.ToDecimal(r("ATP")))
            )
            Return TotalATP
        Else
            Dim groupedATP = dtBssSummaryNew.AsEnumerable() _
                        .Where(Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") _
                                        AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) _
                                        AndAlso Not r.IsNull("ATP")) _
                        .Select(Function(r) New With {
                            .shift = r("fldShift"),
                            .TotalATP = If(r.IsNull("ATP"), 0, Convert.ToDecimal(r("ATP")))
                        }).ToList()
            Dim convertDT As DataTable = convertToDatatable(groupedATP)
            For Each row As DataRow In convertDT.Rows
                If (Array.IndexOf(array2, row("shift")) = -1) Then
                    sumRow = sumRow + row("TotalATP")
                    Array.Resize(array2, array2.Length + 1)
                    array2(array2.Length - 1) = row("shift")
                End If
            Next
            Return sumRow
        End If

    End Function
    Overloads Function GetTotalATP()

        Dim TotalATP = dtBssSummaryNew.AsEnumerable().Where(
            Function(r) Equals(Convert.ToString(r("fldProcessCode")), "P044") And Not r.IsNull("ATP")
            ).Sum(
                Function(r) If(r.IsNull("ATP"), 0, Convert.ToDecimal(r("ATP")))
            )
        Return TotalATP
    End Function

    Public Shared Function convertToDatatable(Of T)(ByVal data As IList(Of T)) As DataTable
        Dim properties As PropertyDescriptorCollection = TypeDescriptor.GetProperties(GetType(T))
        Dim table As DataTable = New DataTable()
        For Each prop As PropertyDescriptor In properties
            table.Columns.Add(prop.Name)
        Next

        For Each item As T In data
            Dim row As DataRow = table.NewRow()
            For Each prop As PropertyDescriptor In properties
                row(prop.Name) = If(prop.GetValue(item), DBNull.Value)
            Next

            table.Rows.Add(row)
        Next

        Return table
    End Function
End Class
