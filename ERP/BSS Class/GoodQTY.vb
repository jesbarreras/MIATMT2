Public Class GoodQTY
    Dim dtBssSummaryNew As DataTable

    Public Sub New(dtBssSummaryNew As DataTable)
        Me.dtBssSummaryNew = dtBssSummaryNew
    End Sub

    Overloads Function GrandTotalQTY(ByVal BSSLine As String)
        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "IN PROCESS") AndAlso Equals(Convert.ToString(r("fldLine")), BSSLine) And Not r.IsNull("fldTotalGoodQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldTotalGoodQTY"), 0, Convert.ToInt32(r("fldTotalGoodQTY")))
        )
        Return TotalDefect
    End Function

    Overloads Function GrandTotalQTY()
        Dim TotalDefect = dtBssSummaryNew.AsEnumerable().Where(
        Function(r) Equals(Convert.ToString(r("fldDefectCategory")), "IN PROCESS") And Not r.IsNull("fldTotalGoodQTY")
        ).Sum(
            Function(r) If(r.IsNull("fldTotalGoodQTY"), 0, Convert.ToInt32(r("fldTotalGoodQTY")))
        )
        Return TotalDefect
    End Function

End Class
