Imports Model

Public Class WMSAdjustOrderHearderCtrl

    Private Shared model As New WMSAdjustOrderHeaderModel

    'Public Shared Function GetNewCode(currentYear As Integer, ByRef strError As String) As Integer
    '    Return model.GetNewCode(currentYear, strError)
    'End Function

    Public Shared Function GetList(fromDate As DateTime, toDate As DateTime, documentNo As String, extDocNo As String, status As Integer, ByRef strError As String) As DataTable
        Return model.GetList(fromDate, toDate, documentNo, extDocNo, status, strError)
    End Function

    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function




    Public Shared Sub PostData(info As WMSAdjustmentOrderHeaderInfo, lstItem As List(Of WMSAdjustmentOrderLineInfo), userName As String, ByRef strError As String)
        model.PostData(info, lstItem, userName, strError)
    End Sub

    Public Shared Sub Print_Document(documentNo As String, ByRef row As DataRow, ByRef tblItem As DataTable, ByRef strError As String)
        model.Print_Document(documentNo, row, tblItem, strError)
    End Sub

    Public Shared Sub ReopenDocument(documentNo As String, newStatus As Integer, userName As String, ByRef strError As String)
        model.ReopenDocument(documentNo, newStatus, userName, strError)
    End Sub
End Class
