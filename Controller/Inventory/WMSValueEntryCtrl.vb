Imports Model

Public Class WMSValueEntryCtrl

    Private Shared model As New WMSValueEntryModel

    Public Shared Function GetItemStockByDate(itemNo As String, documentDate As DateTime, ByRef strError As String) As Decimal
        Return model.GetItemStockByDate(itemNo, documentDate, strError)
    End Function

End Class
