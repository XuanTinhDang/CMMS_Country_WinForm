Imports Model

Public Class CWStatusCtrl

    Private Shared model As New CWStatusModel


    Public Shared Function GetListStatus_Ticket(ByRef strError As String) As DataTable
        Return model.GetListStatus_Ticket(strError)
    End Function

    Public Shared Function GetListStatus_WO(ByRef strError As String) As DataTable
        Return model.GetListStatus_WO(strError)
    End Function

    Public Shared Function GetListStatus_Inventory(ByRef strError As String) As DataTable
        Return model.GetListStatus_Inventory(strError)
    End Function
End Class
