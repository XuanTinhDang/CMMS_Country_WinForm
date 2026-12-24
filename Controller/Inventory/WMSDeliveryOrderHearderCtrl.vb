Imports Model

Public Class WMSDeliveryOrderHearderCtrl

    Private Shared model As New WMSDeliveryOrderHeaderModel

    'Public Shared Function GetNewCode(currentYear As Integer, ByRef strError As String) As Integer
    '    Return model.GetNewCode(currentYear, strError)
    'End Function

    Public Shared Function GetList(fromDate As DateTime, toDate As DateTime, documentNo As String, extDocNo As String, status As Integer, ByRef strError As String) As DataTable
        Return model.GetList(fromDate, toDate, documentNo, extDocNo, status, strError)
    End Function

    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function


    'Public Shared Sub Insert(info As WMSDeliveryOrderHearderInfo, ByRef strError As String)
    '    model.Insert(info, strError)
    'End Sub

    'Public Shared Sub Update(info As WMSDeliveryOrderHearderInfo, ByRef strError As String)
    '    model.Update(info, strError)
    'End Sub


    Public Shared Sub PostData(info As WMSDeliveryOrderHeaderInfo, lstItem As List(Of WMSDeliveryOrderLineInfo), userName As String, ByRef strError As String)
        model.PostData(info, lstItem, userName, strError)
    End Sub

    Public Shared Sub Print_DeliveryOrder(documentNo As String, ByRef row As DataRow, ByRef tblItem As DataTable, ByRef strError As String)
        model.Print_DeliveryOrder(documentNo, row, tblItem, strError)
    End Sub

    Public Shared Sub ReopenDocument(documentNo As String, newStatus As Integer, userName As String, ByRef strError As String)
        model.ReopenDocument(documentNo, newStatus, userName, strError)
    End Sub
End Class
