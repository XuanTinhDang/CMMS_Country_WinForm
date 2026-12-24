Imports Model
Imports System.Data.SqlClient
Imports System.Data

Public Class SqlQueryCtrl

    Private Shared model As New SqlQueryModel

    Public Shared Function ExecuteQueryByStringSQL(query As String, ByRef strError As String) As DataTable
        Return model.ExecuteQueryByStringSQL(query, strError)
    End Function

    Public Shared Function ExecuteQueryByStringSQL(query As String, lstSQLParam As List(Of SqlParameter), ByRef strError As String) As DataTable
        Return model.ExecuteQueryByStringSQL(query, lstSQLParam, strError)

    End Function

End Class
