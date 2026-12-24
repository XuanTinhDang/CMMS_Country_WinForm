Imports Model

Public Class WMSAdjustmentOrderLineCtrl

    Private Shared model As New WMSAdjustmentOrderLineModel

    Public Shared Function GetList(documentNo As String, ByRef strError As String) As DataTable
        Return model.GetList(documentNo, strError)
    End Function


End Class
