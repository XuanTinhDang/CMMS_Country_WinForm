Imports Model

Public Class StNoSeriesDetailCtrl

    Private Shared model As New StNoSeriesDetailModel
    Public Shared Function GetNewDocument(plantID As String, seriesCode As String, periodYear As Integer, ByRef strError As String) As String
        Dim result As String = ""

        Dim nextNumber As Integer = model.GetNewNumber(seriesCode, periodYear, strError)

        result = String.Format("{0}.{1}{2}/{3:0000#}", plantID, seriesCode.ToUpper, periodYear.ToString.Substring(2), nextNumber)

        Return result
    End Function


End Class
