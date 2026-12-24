Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class EmployeeModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetList(PlantId As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@PlantId", PlantId))
            strSQL = "SELECT [Code],[FullName] FROM Employee WHERE PlantId=@PlantId ORDER BY FullName"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            strSQL = "SELECT [Code],[FullName] FROM Employee ORDER BY FullName"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

End Class
