Imports System.Data.SqlClient
Imports System.Data
Imports coreBase

Public Class OtherModel
    Inherits OtherProvider

    Dim strSQL As String = ""

    Public Function GetListDatabase(ByRef strError As String) As DataTable
        Dim tlbSource As DataTable = Nothing
        Try
            strSQL = "SELECT name FROM master.sys.databases where  name NOT IN ('master', 'tempdb', 'model', 'msdb')"

            tlbSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")

        Catch ex As System.Exception
            strError = String.Format("[Action=GetListDatabase(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tlbSource
    End Function

    Public Function GetListObject(TypeGet As Integer, DatabaseName As String, ByRef strError As String) As DataTable
        Dim tlbSource As DataTable = Nothing
        Try
            Select Case TypeGet
                Case 0
                    'strSQL = "use " & DatabaseName & "
                    '  go
                    '    SELECT Table_Name as 'Name' FROM information_schema.tables
                    '    where TABLE_TYPE = 'BASE TABLE'"
                    strSQL = "Select [NAME] from " & DatabaseName & ".dbo.sysobjects where type = 'U' and category = 0"
                Case 1
                    strSQL = "Select [NAME] from " & DatabaseName & ".dbo.sysobjects where  type = 'V' and category = 0"
                Case 2
                    strSQL = "Select [NAME] from " & DatabaseName & ".dbo.sysobjects where  type = 'P' and category = 0"
            End Select

            tlbSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")

        Catch ex As System.Exception
            strError = String.Format("[Action=GetListDatabase(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tlbSource
    End Function

    Public Sub PostData(IdRow As Integer, connectionName As String, servername As String, UserName As String, password As String, TypeData As Integer, TargetName As String, UserLogin As String, ByRef strError As String)
        strError = ""
        Try

            Dim lstPara As New List(Of SqlParameter)


            If IdRow > 0 Then 'update
                strSQL = "Update  dbo.ConfigOtherDatabase set ConnectionName=@ConnectionName,ServerName=@ServerName, UserName=@UserName,Password=@Password,TypeData=@TypeData, 
	                        TargetName=@TargetName, EditWho=@EditWho,EditDate=@EditDate  where IdRow=@IdRow"
                lstPara.Add(New SqlParameter("@ConnectionName", connectionName))
                lstPara.Add(New SqlParameter("@ServerName", servername))
                lstPara.Add(New SqlParameter("@UserName", UserName))
                lstPara.Add(New SqlParameter("@Password", password))
                lstPara.Add(New SqlParameter("@TypeData", TypeData))
                lstPara.Add(New SqlParameter("@TargetName", TargetName))
                lstPara.Add(New SqlParameter("@IdRow", IdRow))
                lstPara.Add(New SqlParameter("@EditWho", UserLogin))
                lstPara.Add(New SqlParameter("@EditDate", Now))
            Else
                strSQL = "insert into dbo.ConfigOtherDatabase (
	                        ConnectionName, ServerName, UserName, Password, TypeData, TargetName, ParameterData1, ParameterData2
	                        , ParameterData3, ParameterData4, ParameterData5, AddWho, AddDate, EditWho, EditDate)
                            values (@ConnectionName,@ServerName,@UserName,@Password,@TypeData,@TargetName,@ParameterData1,@ParameterData2
	                        ,@ParameterData3,@ParameterData4,@ParameterData5,@AddWho,@AddDate,@EditWho,@EditDate)"
                lstPara.Add(New SqlParameter("@ConnectionName", connectionName))
                lstPara.Add(New SqlParameter("@ServerName", servername))
                lstPara.Add(New SqlParameter("@UserName", UserName))
                lstPara.Add(New SqlParameter("@Password", password))
                lstPara.Add(New SqlParameter("@TypeData", TypeData))
                lstPara.Add(New SqlParameter("@TargetName", TargetName))
                lstPara.Add(New SqlParameter("@ParameterData1", ""))
                lstPara.Add(New SqlParameter("@ParameterData2", ""))
                lstPara.Add(New SqlParameter("@ParameterData3", ""))
                lstPara.Add(New SqlParameter("@ParameterData4", ""))
                lstPara.Add(New SqlParameter("@ParameterData5", ""))
                lstPara.Add(New SqlParameter("@AddWho", UserLogin))
                lstPara.Add(New SqlParameter("@AddDate", Now))
                lstPara.Add(New SqlParameter("@EditWho", UserLogin))
                lstPara.Add(New SqlParameter("@EditDate", Now))
            End If

            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")

        Catch ex As Exception
            strError = String.Format("[Action=PostData(IdRow As Integer, connectionName As String, servername As String, UserName As String, password As String, TypeData As Integer, TargetName As String, UserLogin As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub

    Public Function CheckKeyIsExit(ServerName As String, ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            strSQL = "SELECT TOP 1 IdRow FROM ConfigOtherDatabase WHERE ServerName= @ServerName"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@ServerName", ServerName))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara)
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckKeyIsExit(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

End Class
