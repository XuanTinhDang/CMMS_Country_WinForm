Imports Model
Public Class OtherCtrl

    Private Shared model As New OtherModel
    Public Shared Function GetListDatabase(ByRef strError As String) As DataTable
        Return model.GetListDatabase(strError)
    End Function
    Public Shared Function GetListObject(TypeGet As Integer, DatabaseName As String, ByRef strError As String) As DataTable
        Return model.GetListObject(TypeGet, DatabaseName, strError)
    End Function
    Public Shared Sub PostData(IdRow As Integer, connectionName As String, servername As String, UserName As String, password As String, TypeData As Integer, TargetName As String, UserLogin As String, ByRef strError As String)
        model.PostData(IdRow, connectionName, servername, UserName, password, TypeData, TargetName, UserLogin, strError)
    End Sub
    Public Shared Function CheckKeyIsExit(ServerName As String, ByRef strError As String) As Integer
        Return model.CheckKeyIsExit(ServerName, strError)
    End Function
End Class
