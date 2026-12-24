Imports Model

Public Class CWMaintenanceCtrl

    Private Shared model As New CWMaintenanceModel

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function


End Class
