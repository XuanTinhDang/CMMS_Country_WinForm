Imports System.Data.SqlClient
Imports System.Data
Imports coreBase

Public Class SystemPermissionModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetPermissionByGroupUser(groupUser As String, objectName As String, ByRef strError As String) As DataRow
        Dim dataSource As New DataTable
        Dim row As DataRow = Nothing
        Try
            Dim lstPara As New List(Of SqlParameter)

            strSQL = "SELECT TOP 1 * FROM SystemPermission WHERE GroupUser=@GroupUser AND ObjectName=@ObjectName"
            lstPara.Add(New SqlParameter("@GroupUser", groupUser))
            lstPara.Add(New SqlParameter("@ObjectName", objectName))

            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")
            If dataSource.Rows.Count > 0 Then
                row = dataSource.Rows(0)
            End If

        Catch ex As Exception
            strError = String.Format("[Action=GetPremission(groupUser As String, objectName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return row
    End Function


    Public Sub PostData(groupUser As String, row As DataRow, userName As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()
            Dim flag As Boolean = False

            Dim objectName As String = Untils.Null2Empty(row("Code"))

            strSQL = "SELECT TOP 1 IdRow FROM SystemPermission WHERE [GroupUser]=@GroupUser AND [ObjectName]=@ObjectName"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@GroupUser", groupUser))
            MyBase.cmd.Parameters.Add(New SqlParameter("@ObjectName", objectName))

            Using reader As SqlDataReader = MyBase.cmd.ExecuteReader()
                If reader.Read() Then
                    flag = True
                End If
            End Using


            If flag = False Then
                strSQL = "INSERT INTO  SystemPermission (GroupUser,ObjectName,Caption,IsVisible,IsReadonly,IsInsert,IsUpdate,IsDelete,IsPrint,AddWho,AddDate,EditWho,EditDate)"
                strSQL &= " VALUES (@GroupUser,@ObjectName,@Caption,@IsVisible,@IsReadonly,@IsInsert,@IsUpdate,@IsDelete,@IsPrint,@AddWho,GETDATE(),@EditWho,GETDATE())"

                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQL
                MyBase.cmd.Parameters.Add(New SqlParameter("@GroupUser", groupUser))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ObjectName", Untils.Null2Empty(row("Code"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Caption", Untils.Null2Empty(row("Caption"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsVisible", Untils.Null2ZeroInt(row("Visible"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsReadonly", Untils.Null2ZeroInt(row("Readonly"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsInsert", Untils.Null2ZeroInt(row("Insert"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsUpdate", Untils.Null2ZeroInt(row("Update"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsDelete", Untils.Null2ZeroInt(row("Delete"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsPrint", Untils.Null2ZeroInt(row("Print"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", userName))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", userName))
                MyBase.cmd.ExecuteNonQuery()

            Else

                strSQL = "UPDATE SystemPermission SET IsVisible=@IsVisible,IsReadonly=@IsReadonly,IsInsert=@IsInsert,IsUpdate=@IsUpdate,IsDelete=@IsDelete,IsPrint=@IsPrint,EditWho=@EditWho,EditDate=GETDATE()"
                strSQL &= " WHERE [GroupUser]=@GroupUser AND [ObjectName]=@ObjectName"

                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQL
                MyBase.cmd.Parameters.Add(New SqlParameter("@GroupUser", groupUser))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ObjectName", Untils.Null2Empty(row("Code"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsVisible", Untils.Null2ZeroInt(row("Visible"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsReadonly", Untils.Null2ZeroInt(row("Readonly"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsInsert", Untils.Null2ZeroInt(row("Insert"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsUpdate", Untils.Null2ZeroInt(row("Update"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsDelete", Untils.Null2ZeroInt(row("Delete"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@IsPrint", Untils.Null2ZeroInt(row("Print"))))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", userName))
                MyBase.cmd.ExecuteNonQuery()
            End If




            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=PostData(groupUser As String, row As DataRow, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub



    Public Function GetListPermissionByGroupUser(groupUser As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        Try
            Dim lstPara As New List(Of SqlParameter)

            strSQL = "SELECT * FROM SystemPermission WHERE GroupUser=@GroupUser"
            lstPara.Add(New SqlParameter("@GroupUser", groupUser))
            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")

        Catch ex As Exception
            strError = String.Format("[Action=GetListPermissionByGroupUser(groupUser As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
    Public Function CheckFormNameIsExist(FormName As String, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "SELECT top 1 IdRow FROM  dbo.SystemPermissionForm WHERE FormName=@FormName"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FormName", FormName))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                    Return result
                End If
            End Using
            result = False
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckFormNameIsExist(FormName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
    'INSERT INTO dbo.SystemPermissionForm (ObjectName, FormName, Caption, AddWho, AddDate, EditWho, EditDate, Status )
    Public Sub InsertPermissionForm(objectName As String, FormName As String, Caption As String, userName As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()
            strSQL = "INSERT INTO dbo.SystemPermissionForm (ObjectName, FormName, Caption, AddWho, AddDate, EditWho, EditDate, Status )"
            strSQL &= " VALUES (@ObjectName, @FormName, @Caption, @AddWho, @AddDate, @EditWho, @EditDate, @Status )"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@ObjectName", objectName))
            MyBase.cmd.Parameters.Add(New SqlParameter("@FormName", FormName))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Caption", Caption))
            MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", userName))
            MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", Now))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", userName))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", Now))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Status", 1))
            MyBase.cmd.ExecuteNonQuery()

            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=objectName As String, FormName As String, Caption As String, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub
    Public Function GetFormNameByObjectName(ObjectName As String, ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT top 1 FormName FROM  dbo.SystemPermissionForm WHERE ObjectName=@ObjectName"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@ObjectName", ObjectName))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = reader(0)
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetFormNameByObjectName(FormName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
End Class
