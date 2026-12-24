Imports Model

Public Class WMSReceiveOrderHearderCtrl

    Private Shared model As New WMSReceiveOrderHeaderModel

    'Public Shared Function GetNewCode(currentYear As Integer, ByRef strError As String) As Integer
    '    Return model.GetNewCode(currentYear, strError)
    'End Function

    Public Shared Function GetList(fromDate As DateTime, toDate As DateTime, documentNo As String, invoiceNo As String, status As Integer, ByRef strError As String) As DataTable
        Return model.GetList(fromDate, toDate, documentNo, invoiceNo, status, strError)
    End Function

    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function


    'Public Shared Sub Insert(info As WMSReceiveOrderHearderInfo, ByRef strError As String)
    '    model.Insert(info, strError)
    'End Sub

    'Public Shared Sub Update(info As WMSReceiveOrderHearderInfo, ByRef strError As String)
    '    model.Update(info, strError)
    'End Sub
    Public Shared Sub Print_GoodsReceiptOrder(documentNo As String, ByRef row As DataRow, ByRef tblItem As DataTable, ByRef strError As String)
        model.Print_GoodsReceiptOrder(documentNo, row, tblItem, strError)
    End Sub


    Public Shared Sub PostData(info As WMSReceiveOrderHeaderInfo, lstItem As List(Of WMSReceiveOrderLineInfo), userName As String, ByRef strError As String)
        model.PostData(info, lstItem, userName, strError)
    End Sub

    Public Shared Sub ReopenDocument(documentNo As String, newStatus As Integer, userName As String, ByRef strError As String)
        model.ReopenDocument(documentNo, newStatus, userName, strError)
    End Sub
End Class
