Imports Model

Public Class UnitCtrl

    Private Shared model As New UnitModel

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function


End Class
