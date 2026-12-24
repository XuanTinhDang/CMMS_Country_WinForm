Imports Model

Public Class WMSDeliveryOrderLineCtrl

    Private Shared model As New WMSDeliveryOrderLineModel

    Public Shared Function GetList(documentNo As String, ByRef strError As String) As DataTable
        Return model.GetList(documentNo, strError)
    End Function


End Class
