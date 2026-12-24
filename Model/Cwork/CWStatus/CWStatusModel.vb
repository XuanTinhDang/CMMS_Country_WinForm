Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWStatusModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetListStatus_Ticket(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT [Code],[Name] FROM CWStatus WHERE [Owner]='CWTicket' ORDER BY Code"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListStatus_Ticket(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetListStatus_WO(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT [Code],[Name] FROM CWStatus WHERE [Owner]='CWWO' ORDER BY Code"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListStatus_WO(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListStatus_Inventory(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT [Code],[Name] FROM CWStatus WHERE [Owner]='INVENTORY' ORDER BY Code"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListStatus_Inventory(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

End Class
