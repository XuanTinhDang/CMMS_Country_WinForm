Imports Model

Public Class CWConfigureCtrl

    Private Shared model As New CWConfigureModel


    Public Shared Function Equipment_GetPathAttachFile(ByRef strError As String) As String
        Return model.Equipment_GetPathAttachFile(strError)
    End Function


    Public Shared Function GetFactoryID(ByRef strError As String) As String
        Return model.GetFactoryID(strError)
    End Function

    Public Shared Function Equipment_GetPathPicture(ByRef strError As String) As String
        Return model.Equipment_GetPathPicture(strError)
    End Function


    Public Shared Function Ticket_GetPathPicture(ByRef strError As String) As String
        Return model.Ticket_GetPathPicture(strError)
    End Function

    Public Shared Function GetAllConfig(ByRef strError As String) As DataTable
        Return model.GetAllConfig(strError)
    End Function
End Class
