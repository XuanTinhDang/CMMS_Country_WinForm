Imports System.Data.SqlClient
Imports System.Data
Public Class SqlQueryModel
    Inherits DataProvider
    Private strSQL As String = String.Empty
    Public Function ExecuteQueryByStringSQL(query As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable()
        Try
            dataSource = ExecuteSelectQuery(query)
        Catch ex As Exception
            strError = String.Format("[Action= ExecuteQueryByStringSQL(string query, ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function ExecuteQueryByStringSQL(query As String, lstSQLParam As List(Of SqlParameter), ByRef strError As String) As DataTable
        Dim dataSource As New DataTable()
        Try
            dataSource = ExecuteSelectQuery(query, lstSQLParam, "")
        Catch ex As Exception
            strError = String.Format("[Action= ExecuteQueryByStringSQL(string query, ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


End Class

