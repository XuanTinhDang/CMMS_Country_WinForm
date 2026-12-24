Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CodeUnitModel
    Inherits DataProvider
    Private strSQL As String = String.Empty

    Public Function GetQtyRecord(strQuery As String, lstSqlParam As List(Of SqlParameter), ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            Using reader As SqlDataReader = ExecuteReader(strQuery, lstSqlParam, "")
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader("Amount"))
                End If
            End Using
        Catch ex As Exception
            strError = String.Format("[Action=GetQtyRecord(string strSQL, List<SqlParameter> lstSqlParam, ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    'Check relationship between tables
    Public Function CheckRelationshipTables(code As String, arrRelationship As String(,), ByRef strError As String) As Boolean
        Dim result As [Boolean] = False
        Try
            For i As Integer = 0 To arrRelationship.GetLength(0) - 1
                strSQL = String.Format("SELECT TOP 1 [{0}] FROM {1} WHERE [{2}]=@Code", arrRelationship(i, 1), arrRelationship(i, 0), arrRelationship(i, 1))

                Dim lstPara As New List(Of SqlParameter)
                lstPara.Add(New SqlParameter("@Code", code))

                Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                    If reader.Read() Then
                        Return True
                    End If
                End Using
            Next
        Catch ex As Exception
            strError = String.Format("[Action=CheckRelationshipTables(string code, string[,] arrRelationship,ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Sub UpdateStatusListTableByCode(lstTable As List(Of String), code As String, status As Integer, userName As String, ByRef strError As String)
        Try
            MyBase.Connect()
            MyBase.BeginTrans()
            For Each tableName As String In lstTable
                If tableName.Contains("Header") OrElse tableName.Contains("Master") Then
                    strSQL = String.Format("UPDATE {0} SET [Status]=@Status,[ApproveWho]=@ApproveWho,[ApproveDate]=@ApproveDate WHERE [Code]=@Code", tableName)
                    MyBase.cmd.CommandText = strSQL
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add("@Code", SqlDbType.NVarChar).Value = code
                    MyBase.cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status
                    If status = 0 Then
                        MyBase.cmd.Parameters.Add("@ApproveWho", SqlDbType.NVarChar).Value = ""
                        MyBase.cmd.Parameters.Add("@ApproveDate", SqlDbType.DateTime).Value = System.DBNull.Value
                    Else
                        MyBase.cmd.Parameters.Add("@ApproveWho", SqlDbType.NVarChar).Value = userName
                        MyBase.cmd.Parameters.Add("@ApproveDate", SqlDbType.DateTime).Value = DateTime.Now
                    End If
                Else
                    strSQL = String.Format("UPDATE {0} SET [Status]=@Status WHERE [Code]=@Code", tableName)
                    MyBase.cmd.CommandText = strSQL
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add("@Code", SqlDbType.NVarChar).Value = code
                    MyBase.cmd.Parameters.Add("@Status", SqlDbType.Int).Value = status
                End If
                MyBase.cmd.ExecuteNonQuery()
            Next
            MyBase.CommitTrans()
        Catch ex As Exception
            strError = String.Format("[Action=UpdateStatusListTableByCode(List<string> lstTable, string code, int status,ref string strError)], [Error={0}]", ex.Message)
            MyBase.RollbackTrans()
        Finally
            MyBase.Disconnect()
        End Try
    End Sub


    Public Function GetDataBySql(strQuery As String, ByRef strError As String) As DataTable
        Dim result As New DataTable
        Try
            result = ExecuteSelectQuery(strQuery)
        Catch ex As Exception
            strError = String.Format("[Action=GetDataBySql(strQuery As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    Public Function GetNewID(name As String, ByRef strError As String) As Integer
        Dim idCode As Integer = 0
        Try
            strSQL = "SELECT 'Value'= ISNULL(MAX([Value]),0) + 1 FROM [TblSetup] WHERE [Name]=@Name"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Name", name))


            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    idCode = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetNewID(name As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return idCode
    End Function

    Public Function GetNewIDAndUpdate(name As String, ByRef strError As String) As Integer
        Dim idCode As Integer = 0
        
        Try
            MyBase.Connect()
            MyBase.BeginTrans()
            Dim flag As Boolean = False
            strSQL = "SELECT 'Value'= ISNULL(MAX([Value]),0) + 1 FROM [TblSetup] WHERE [Name]=@Name"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.AddWithValue("@Name", name)
            Using reader As SqlDataReader = cmd.ExecuteReader()
                If reader.Read() Then
                    idCode = Untils.Null2ZeroInt(reader(0))
                    flag = True
                End If
            End Using

            If flag = True Then
                strSQL = "UPDATE [TblSetup] SET [Value]=@NewValue WHERE [Name]=@Name"
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQL
                MyBase.cmd.Parameters.AddWithValue("@NewValue", idCode)
                MyBase.cmd.Parameters.AddWithValue("@Name", name)
                MyBase.cmd.ExecuteNonQuery()
            End If
            
            MyBase.CommitTrans()
        Catch ex As Exception

            MyBase.RollbackTrans()
            strError = String.Format("[Action=GetNewIDAndUpdate(name As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try

        Return idCode
    End Function

    Public Function GetNewIdFromTableSetup(code As String, ByRef strError As String) As Integer
        Dim idCode As Integer = 0
        Try
            strSQL = "SELECT 'Value'= ISNULL(MAX([Value]),0) + 1 FROM [TblSetup] WHERE [Name]=@Name"

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Name", code))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    idCode = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

            If idCode > 0 Then
                strSQL = "UPDATE [TblSetup] SET [Value]=@Value WHERE [Name]=@Name"

                lstPara = New List(Of SqlParameter)
                lstPara.Add(New SqlParameter("@Name", code))
                lstPara.Add(New SqlParameter("@Value", idCode))

                MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
            End If
        Catch ex As System.Exception
            strError = String.Format("[Action=GetNewIdFromTableSetup(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return idCode
    End Function


    Public Function GetDateTimeOnServer(ByRef strError As String) As DateTime
        Dim result As DateTime = Now
        Try
            Using reader As SqlDataReader = ExecuteReader("SELECT GETDATE()")
                If reader.Read() Then
                    result = Convert.ToDateTime(reader(0))
                End If
            End Using
        Catch ex As Exception
            strError = String.Format("[Action=GetDateTimeOnServer(ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
End Class

