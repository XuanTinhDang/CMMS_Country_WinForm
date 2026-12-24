Imports Model

Public Class CWTicketItemCtrl

    Private Shared model As New CWTicketItemModel


    Public Shared Function GetList(ticketID As Integer, docType As String, ByRef strError As String) As DataTable
        Return model.GetList(ticketID, docType, strError)
    End Function


    Public Shared Function GetHistoryByEquimentID(equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetHistoryByEquimentID(equipID, strError)
    End Function


End Class
