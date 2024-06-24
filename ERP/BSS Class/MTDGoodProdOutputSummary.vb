Public Class MTDGoodProdOutputSummary
    Dim DTMTDGoodProdOutputSummary As DataTable

    Public Sub New(dTMTDGoodProdOutputSummary As DataTable)
        Me.DTMTDGoodProdOutputSummary = dTMTDGoodProdOutputSummary
    End Sub

    Overloads Function GetDTMTDGoodProdOutputSummary(ByVal BSSLine As String, ByVal PartName As String, ByVal dateSet As DateTime)
        Dim result = (From tr1 In DTMTDGoodProdOutputSummary
                      Where tr1.Field(Of DateTime)("fldDate") >= New Date(dateSet.Year, dateSet.Month, 1) _
                AndAlso tr1.Field(Of DateTime)("fldDate") <= dateSet _
                AndAlso tr1.Field(Of String)("fldProcessCode") = "P044" _
                AndAlso tr1.Field(Of String)("fldPartName") = PartName _
                AndAlso tr1.Field(Of String)("fldLineNew") = BSSLine
                      Select tr1.Field(Of Int32?)("fldGoodQTY")).Sum()

        ' Handle the case where the result might be Nothing (i.e., no matching records)
        If result.HasValue Then
            Return result.Value
        Else
            Return 0 ' or any other default value you want
        End If
    End Function
    Overloads Function GetDTMTDGoodProdOutputSummary(ByVal BSSLine As String, ByVal dateSet As DateTime)
        Dim result = (From tr1 In DTMTDGoodProdOutputSummary
                      Where tr1.Field(Of DateTime)("fldDate") >= New Date(dateSet.Year, dateSet.Month, 1) _
                        AndAlso tr1.Field(Of DateTime)("fldDate") <= dateSet _
                        AndAlso tr1.Field(Of String)("fldProcessCode") = "P044" _
                        AndAlso tr1.Field(Of String)("fldLineNew") = BSSLine
                      Select tr1.Field(Of Int32?)("fldGoodQTY")).Sum()

        ' Handle the case where the result might be Nothing (i.e., no matching records)
        If result.HasValue Then
            Return result.Value
        Else
            Return 0 ' or any other default value you want
        End If
    End Function
    Overloads Function GetDTMTDGoodProdOutputSummary(ByVal dateSet As DateTime)
        Dim result = (From tr1 In DTMTDGoodProdOutputSummary
                      Where tr1.Field(Of DateTime)("fldDate") >= New Date(dateSet.Year, dateSet.Month, 1) _
                        AndAlso tr1.Field(Of DateTime)("fldDate") <= dateSet _
                        AndAlso tr1.Field(Of String)("fldProcessCode") = "P044"
                      Select tr1.Field(Of Int32?)("fldGoodQTY")).Sum()

        ' Handle the case where the result might be Nothing (i.e., no matching records)
        If result.HasValue Then
            Return result.Value
        Else
            Return 0 ' or any other default value you want
        End If
    End Function
End Class
