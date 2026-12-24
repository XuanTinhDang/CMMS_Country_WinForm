Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class SystemGroupUserModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function getlist(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT Code,Name FROM SystemGroupUser ORDER BY Name"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetData(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Sub Delete(code As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()


            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = "usp_SystemGroupUser_Delete"
            MyBase.cmd.CommandType = CommandType.StoredProcedure
            MyBase.cmd.Parameters.Add(New SqlParameter("@Code", code))
            MyBase.cmd.ExecuteNonQuery()


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=Delete(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub

    Public Sub Insert(code As String, name As String, copyFromGroup As String, userName As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()
            Dim flag As Boolean = False


            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = "usp_SystemGroupUser_Insert"
            MyBase.cmd.CommandType = CommandType.StoredProcedure
            MyBase.cmd.Parameters.Add(New SqlParameter("@Code", code))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Name", name))
            MyBase.cmd.Parameters.Add(New SqlParameter("@CopyFromGroup", copyFromGroup))
            MyBase.cmd.Parameters.Add(New SqlParameter("@UserName", userName))
            MyBase.cmd.ExecuteNonQuery()


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=Insert(code As String, name As String, copyFromGroup As String, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub


    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM SystemGroupUser WHERE [Code]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckCodeIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function CheckNameIsExist(name As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM SystemGroupUser WHERE [Name]=@Name"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Name", name))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckNameIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    Public Function CheckNameIsExist(code As String, name As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM SystemGroupUser WHERE [Name]=@Name AND [Code]<>@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Name", name))
            lstPara.Add(New SqlParameter("@Code", code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckNameIsExist(code As String, name As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    Public Sub Update(code As String, name As String, copyFromGroup As String, userName As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()
            Dim flag As Boolean = False


            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = "usp_SystemGroupUser_Update"
            MyBase.cmd.CommandType = CommandType.StoredProcedure
            MyBase.cmd.Parameters.Add(New SqlParameter("@Code", code))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Name", name))
            MyBase.cmd.Parameters.Add(New SqlParameter("@CopyFromGroup", copyFromGroup))
            MyBase.cmd.Parameters.Add(New SqlParameter("@UserName", userName))
            MyBase.cmd.ExecuteNonQuery()


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=Insert(Update As String, name As String, copyFromGroup As String, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub
End Class
