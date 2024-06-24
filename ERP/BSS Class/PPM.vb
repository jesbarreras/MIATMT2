Public Class PPM
    Dim dtBssSummaryNew As DataTable

    Public Sub New(dtBssSummaryNew As DataTable)
        Me.dtBssSummaryNew = dtBssSummaryNew
    End Sub

    Overloads Function TotalTargetPPM(ByVal BSSLine As String)

        'Dim query = From row In dtBssSummaryNew.AsEnumerable()
        '            Where row.Field(Of String)("fldLine") = BSSLine
        '            Group row By fldPartName = row.Field(Of String)("fldPartName") Into Group
        '            Select New With {
        '        .fldPartName = fldPartName 
        '        .TotalTargetPPM = Group.Sum(Function(r) If(r.IsNull("fldTargetPPMInProcess"), 0, r.Field(Of Integer)("fldTargetPPMInProcess")))
        '    }

        '' To get the total sum of TargetPPM for all fldPartName values:
        'Dim totalGoodQTY = query.Sum(Function(item) item.TotalTargetPPM)

        '' If you want to return a list of grouped results, use 'query.ToList()' instead of 'totalGoodQTY'.

        Dim totalGoodQTY = (From row In dtBssSummaryNew.AsEnumerable()
                            Where row.Field(Of String)("fldLine") = BSSLine
                            Group row By fldPartName = row.Field(Of String)("fldPartName") Into GoodQTY = Sum(If(row.IsNull("fldTargetPPMInProcess"), 0, row.Field(Of Integer)("fldTargetPPMInProcess")))
                            Select GoodQTY
                   ).Sum()

        Return totalGoodQTY


    End Function

End Class
