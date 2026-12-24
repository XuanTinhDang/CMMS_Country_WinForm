Imports Model

Public Class SystemPermissionCtrl

    Private Shared model As New SystemPermissionModel
    Public Shared Sub PostData(groupUser As String, row As DataRow, userName As String, ByRef strError As String)
        model.PostData(groupUser, row, userName, strError)
    End Sub

    Public Shared Function GetPermissionByGroupUser(groupUser As String, objectName As String, ByRef strError As String) As DataRow
        Return model.GetPermissionByGroupUser(groupUser, objectName, strError)
    End Function

    Public Shared Function GetListPermissionByGroupUser(groupUser As String, ByRef strError As String) As DataTable
        Return model.GetListPermissionByGroupUser(groupUser, strError)
    End Function
    Public Shared Function CheckFormNameIsExist(FormName As String, ByRef strError As String) As Boolean
        Return model.CheckFormNameIsExist(FormName, strError)
    End Function
    Public Shared Sub InsertPermissionForm(objectName As String, FormName As String, Caption As String, userName As String, ByRef strError As String)
        model.InsertPermissionForm(objectName, FormName, Caption, userName, strError)
    End Sub
    Public Shared Function GetFormNameByObjectName(ObjectName As String, ByRef strError As String) As String
        Return model.GetFormNameByObjectName(ObjectName, strError)
    End Function
End Class
