Imports Model

Public Class SystemVersionCtrl

    Private Shared model As New SystemVersionModel
    Public Shared Function GetInfo(ByRef pathFolder As String, ByRef strError As String) As String
        Return model.GetInfo(pathFolder, strError)
    End Function

    Public Shared Function GetInfo(ByRef strError As String) As String
        Return model.GetInfo(strError)
    End Function

End Class
