Imports Model

Public Class CWFactoryCtrl

        Private Shared model As New CWFactoryModel

    Public Shared Function GetListFactory(ByRef strError As String) As DataTable
        Return model.GetListFactory(strError)
    End Function

End Class
