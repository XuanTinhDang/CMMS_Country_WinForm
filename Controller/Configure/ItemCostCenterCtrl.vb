Imports Model

Public Class ItemCostCenterCtrl

    Private Shared model As New ItemCostCenterModel

    Public Shared Function GetList(code As String, name As String, AccountNo As String, ByRef strError As String) As DataTable
        Return model.GetList(code, name, AccountNo, strError)
    End Function
    Public Shared Sub Modify(Modify As String, info As ItemCostCenterInfo, ByRef strError As String)
        model.Modify(Modify, info, strError)
    End Sub
    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function
End Class
