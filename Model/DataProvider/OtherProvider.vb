Imports System.Data
Imports System.Data.SqlClient
Imports System.Collections.Generic
Imports System.Runtime.Remoting.Messaging
Public Class OtherProvider

    Public Shared Property ConnectionString() As String
        Get
            Return _connectionString
        End Get
        Set(value As String)
            _connectionString = value
        End Set
    End Property
    Private Shared _connectionString As String
    Protected adapter As SqlDataAdapter
    Public cmd As SqlCommand
    Protected con As SqlConnection
    'public SqlTransaction transaction;

#Region "Transaction"

    Public Sub BeginTrans()
        Me.cmd.Transaction = Me.con.BeginTransaction()
    End Sub

    Public Sub CommitTrans()
        Me.cmd.Transaction.Commit()
    End Sub

    Public Sub RollbackTrans()
        Try
            Me.cmd.Transaction.Rollback()
        Catch ex As Exception

        End Try

    End Sub

#End Region

#Region "Connect/Disconect 2 DALbase"

    Public Sub Disconnect()
        Try
            If Me.con.State = ConnectionState.Open OrElse Me.con.State = ConnectionState.Broken Then
                Me.cmd.Connection.Close()
                Me.cmd.Connection.Dispose()
                Me.con.Dispose()
                Me.con.Close()
            End If
        Catch ex As Exception
            'Presentation.GlobalVar.STRERROR = "";
            Throw ex
        End Try
    End Sub

    Public Sub Connect()
        Me.con = New SqlConnection()
        Me.cmd = New SqlCommand()
        Try
            Me.con.ConnectionString = ConnectionString
            If Me.con.State = ConnectionState.Closed OrElse Me.con.State = ConnectionState.Broken Then
                Me.con.Open()
            End If
            Me.cmd.Connection = Me.con
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
#End Region

#Region "Execute"

    Public Function ExecuteSelectQuery(strQuery As String, Optional lstPara As List(Of SqlParameter) = Nothing, Optional cmdType As String = "") As DataTable

        Dim dataSource As New DataTable()
        dataSource = Nothing
        Dim ds As New DataSet()
        Try
            Me.Connect()
            Me.BeginTrans()

            Me.cmd.Parameters.Clear()
            Me.cmd.CommandText = strQuery


            Select Case cmdType.ToLower()
                Case "sp"
                    Me.cmd.CommandType = CommandType.StoredProcedure
            End Select

            If lstPara IsNot Nothing AndAlso lstPara.Count > 0 Then
                For Each para As Object In lstPara
                    Me.cmd.Parameters.Add(para)
                Next
            End If

            Me.cmd.ExecuteNonQuery()
            Me.adapter = New SqlDataAdapter(Me.cmd)
            adapter.Fill(ds)
            dataSource = ds.Tables(0)

            Me.CommitTrans()
        Catch e As SqlException
            Me.RollbackTrans()
            Throw e
        Finally
            Me.Disconnect()
        End Try
        Return dataSource
    End Function

    Public Function ExecuteReader(strQuery As String, Optional lstPara As List(Of SqlParameter) = Nothing, Optional cmdType As String = "") As System.Data.SqlClient.SqlDataReader
        Dim reader As SqlDataReader = Nothing
        Try
            Me.Connect()
            'this.BeginTrans();
            Me.cmd.Parameters.Clear()
            Me.cmd.CommandText = strQuery
            Select Case cmdType.ToLower()
                Case "sp"
                    Me.cmd.CommandType = CommandType.StoredProcedure
            End Select

            If lstPara IsNot Nothing AndAlso lstPara.Count > 0 Then
                For Each para As Object In lstPara
                    Me.cmd.Parameters.Add(para)
                Next
            End If

            'this.CommitTrans();
            'this.Disconnect();
            reader = Me.cmd.ExecuteReader(CommandBehavior.CloseConnection)
        Catch e As SqlException
            'this.RollbackTrans();
            Me.Disconnect()
            Throw e
        End Try
        Return reader
    End Function


    Public Function ExecuteNoneQueryReturnRowID(strQuery As String, Optional sqlPara As SqlParameter() = Nothing, Optional cmdType As String = "") As Integer
        Me.cmd = New SqlCommand()
        Dim rowID As Integer = -999
        Try

            Me.Connect()
            Me.BeginTrans()
            Me.cmd.Parameters.Clear()
            Me.cmd.CommandText = strQuery
            Select Case cmdType.ToLower()
                Case "sp"
                    Me.cmd.CommandType = CommandType.StoredProcedure
            End Select
            If (sqlPara IsNot Nothing) AndAlso (sqlPara.Length > 0) Then
                Me.cmd.Parameters.AddRange(sqlPara)
            End If
            Me.cmd.ExecuteNonQuery()
            rowID = CInt(Me.cmd.Parameters("@IdRow").Value)
            Me.CommitTrans()
        Catch e As SqlException
            Me.cmd.Transaction.Rollback()
            Throw e
        Finally
            Me.Disconnect()
        End Try
        Return rowID
    End Function

    Public Sub ExecuteNoneQuery(listQuery As List(Of String), Optional listParameter As List(Of SqlParameter()) = Nothing)
        If listQuery.Count <> listParameter.Count Then
            Return
        End If
        Try
            Me.Connect()
            Me.BeginTrans()

            Dim n As Integer = listQuery.Count
            For i As Integer = 0 To n - 1
                Me.cmd.CommandText = listQuery(i)
                Me.cmd.Parameters.Clear()
                If (listParameter(i) IsNot Nothing) AndAlso (listParameter(i).Length > 0) Then
                    Me.cmd.Parameters.AddRange(listParameter(i))
                End If
                Me.cmd.ExecuteNonQuery()
            Next
            Me.CommitTrans()
        Catch e As SqlException
            Me.RollbackTrans()
            Throw e
        Finally
            Me.Disconnect()
        End Try
    End Sub

    Public Sub ExecuteNoneQuery(strQuery As String, Optional lstPara As List(Of SqlParameter) = Nothing, Optional cmdType As String = "")

        Try
            Me.Connect()
            Me.BeginTrans()
            Me.cmd.CommandText = strQuery
            Me.cmd.Parameters.Clear()
            Select Case cmdType.ToLower()
                Case "sp"
                    Me.cmd.CommandType = CommandType.StoredProcedure
            End Select

            If lstPara IsNot Nothing AndAlso lstPara.Count > 0 Then
                For Each para As Object In lstPara
                    Me.cmd.Parameters.Add(para)
                Next
            End If

            Me.cmd.ExecuteNonQuery()
            Me.CommitTrans()
        Catch e As SqlException
            Me.RollbackTrans()
            Throw e
        Finally
            Me.Disconnect()
        End Try
    End Sub

    Public Function ExecuteQueryReturnDataSet(strQuery As String, Optional lstPara As List(Of SqlParameter) = Nothing, Optional cmdType As String = "") As DataSet

        Dim ds As New DataSet()
        Try
            Me.Connect()
            Me.BeginTrans()

            Me.cmd.Parameters.Clear()
            Me.cmd.CommandText = strQuery

            Select Case cmdType.ToLower()
                Case "sp"
                    Me.cmd.CommandType = CommandType.StoredProcedure
            End Select


            If lstPara IsNot Nothing AndAlso lstPara.Count > 0 Then
                For Each para As Object In lstPara
                    Me.cmd.Parameters.Add(para)
                Next
            End If

            Me.cmd.ExecuteNonQuery()
            Me.adapter = New SqlDataAdapter(Me.cmd)
            adapter.Fill(ds)

            Me.CommitTrans()
        Catch e As SqlException
            Me.RollbackTrans()
            Throw e
        Finally
            Me.Disconnect()
        End Try
        Return ds
    End Function


    Public Function GetData() As DataTable
        Me.adapter = New SqlDataAdapter(Me.cmd)
        Dim danhsach As New DataSet()
        Me.adapter.Fill(danhsach)
        Return danhsach.Tables(0)
    End Function
#End Region








End Class
