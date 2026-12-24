Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class UnitModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = " SELECT  Code,[Name] FROM UnitOfMeasure ORDER BY Name"

            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

End Class
