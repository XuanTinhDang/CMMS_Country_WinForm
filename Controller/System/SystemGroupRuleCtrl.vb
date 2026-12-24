Imports Model
Imports System.Data.SqlClient
Imports System.Data

Public Class SystemGroupRuleCtrl

    Private Shared model As New SystemGroupRuleModel

    Public Shared Sub Insert(info As SystemGroupRuleInfo, ByRef strError As String)
        model.Insert(info, strError)
    End Sub

    Public Shared Sub PostData(groupUser As String, lst As List(Of SystemGroupRuleInfo), ByRef strError As String)
        model.PostData(groupUser, lst, strError)
    End Sub

    Public Shared Sub DeleteByRowID(rowID As Integer, ByRef strError As String)
        model.DeleteByRowID(rowID, strError)
    End Sub

    Public Shared Sub DeleteByGroupUser(groupUser As String, ByRef strError As String)
        model.DeleteByGroupUser(groupUser, strError)
    End Sub

    'upadate security button
    Public Shared Sub UpdateSecurityButton(idRow As Integer, userGroupName As String, formName As String, strListButton As String, isReadOnly As Integer, ByRef strError As String)
        model.UpdateSecurityButton(idRow, userGroupName, formName, strListButton, isReadOnly, strError)
    End Sub

    'get datarow by IdRow
    Public Shared Function GetDataRowInfoOfFunction(idRow As Integer, ByRef strError As String) As DataRow
        Return model.GetDataRowInfoOfFunction(idRow, strError)
    End Function

    'get datarow by IdRow
    Public Shared Function GetDataRowInfoOfFunction(groupUser As String, formName As String, ByRef strError As String) As DataRow

        Return model.GetDataRowInfoOfFunction(groupUser, formName, strError)
    End Function
End Class
