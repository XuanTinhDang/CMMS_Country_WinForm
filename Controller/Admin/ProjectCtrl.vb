Imports Model

Public Class ProjectCtrl

    Private Shared model As New ProjectModel

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function

End Class
