Imports Model

Public Class CWWODetailCtrl

    Private Shared model As New CWWODetailModel

    Public Shared Function GetList(workOrderNo As Integer, ByRef strError As String) As DataTable
        Return model.GetList(workOrderNo, strError)
    End Function

End Class
