Imports Model

Public Class WMSReceiveOrderLineCtrl

    Private Shared model As New WMSReceiveOrderLineModel

    Public Shared Function GetList(documentNo As String, ByRef strError As String) As DataTable
        Return model.GetList(documentNo, strError)
    End Function


End Class
