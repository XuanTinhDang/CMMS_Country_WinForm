Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class ProjectModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetList(ByRef strError As String) As DataTable
        Dim result As New DataTable
        Try
            strSQL = "SELECT Name,Code,Type,Lead,AddWho,AddDate FROM Project"
            result = ExecuteSelectQuery(strSQL, Nothing, "")

        Catch ex As System.Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    'Public Function ChangePasswordUser(info As ProjectInfo, newPassword As String, ByRef strError As String) As Boolean
    '    Dim result As Boolean = False
    '    Try
    '        strSQL = "SELECT TOP 1 [IdRow] FROM Projects WHERE [UserName]=@UserName AND [Pass]=@Pass AND [IsUsed]=1"
    '        Dim para(1) As SqlParameter
    '        para(0) = New SqlParameter("@UserName", info.UserName)
    '        para(1) = New SqlParameter("@Pass", info.Pass)
    '        Using reader As SqlDataReader = ExecuteReader(strSQL, para)
    '            If reader.Read() = False Then
    '                Return False
    '            End If
    '        End Using


    '        strSQL = "UPDATE Projects SET [Pass]=@NewPassword WHERE [UserName]=@UserName AND [Pass]=@Pass AND [IsUsed]=1"
    '        Dim paraUpdate(2) As SqlParameter
    '        paraUpdate(0) = New SqlParameter("@UserName", info.UserName)
    '        paraUpdate(1) = New SqlParameter("@Pass", info.Pass)
    '        paraUpdate(2) = New SqlParameter("@NewPassword", newPassword)
    '        MyBase.ExecuteNoneQuery(strSQL, paraUpdate)
    '        result = True
    '    Catch ex As System.Exception
    '        strError = String.Format("[Action=ChangePasswordUser(info As ProjectInfo, newPassword As String, ByRef strError As String)], [Error={0}]", ex.Message)
    '    End Try
    '    Return result
    'End Function


    'Public Function Insert(info As ProjectInfo, ByRef strError As String) As Integer
    '    Dim rowID As Integer = -1
    '    Try
    '        Dim para(13) As SqlParameter
    '        para(0) = New SqlParameter("@IdRow", SqlDbType.Int)
    '        para(0).Direction = ParameterDirection.Output
    '        para(1) = New SqlParameter("@UserName", info.UserName)
    '        para(2) = New SqlParameter("@Pass", info.Pass)
    '        para(3) = New SqlParameter("@EmployeeNo", info.EmployeeNo)
    '        para(4) = New SqlParameter("@GroupUser", info.GroupUser)
    '        para(5) = New SqlParameter("@BranchID", info.BranchID)
    '        para(6) = New SqlParameter("@IsUsed", info.IsUsed)
    '        para(7) = New SqlParameter("@IsActived", info.IsActived)
    '        para(8) = New SqlParameter("@AddWho", info.AddWho)
    '        para(9) = New SqlParameter("@AddDate", info.AddDate)
    '        para(10) = New SqlParameter("@EditWho", info.EditWho)
    '        para(11) = New SqlParameter("@EditDate", info.EditDate)

    '        para(12) = New SqlParameter("@AllowChangeLanguage", info.AllowChangeLanguage)
    '        para(13) = New SqlParameter("@DefaultLanguage", info.DefaultLanguage)


    '        'return value [IdRow] row after insert
    '        rowID = MyBase.ExecuteNoneQueryReturnRowID("usp_Project_Insert", para, "sp")
    '    Catch ex As Exception
    '        strError = String.Format("[Action=Insert(info As ProjectsInfo, ByRef strError As String)], [Error={0}]", ex.Message)
    '    End Try
    '    Return rowID
    'End Function

    'Public Sub Update(info As ProjectInfo, ByRef strError As String)
    '    Try

    '        Dim para(13) As SqlParameter
    '        para(0) = New SqlParameter("@IdRow", info.IdRow)
    '        para(1) = New SqlParameter("@UserName", info.UserName)
    '        para(2) = New SqlParameter("@Pass", info.Pass)
    '        para(3) = New SqlParameter("@EmployeeNo", info.EmployeeNo)
    '        para(4) = New SqlParameter("@GroupUser", info.GroupUser)
    '        para(5) = New SqlParameter("@BranchID", info.BranchID)
    '        para(6) = New SqlParameter("@IsUsed", info.IsUsed)
    '        para(7) = New SqlParameter("@IsActived", info.IsActived)
    '        para(8) = New SqlParameter("@AddWho", info.AddWho)
    '        para(9) = New SqlParameter("@AddDate", info.AddDate)
    '        para(10) = New SqlParameter("@EditWho", info.EditWho)
    '        para(11) = New SqlParameter("@EditDate", info.EditDate)
    '        para(12) = New SqlParameter("@AllowChangeLanguage", info.AllowChangeLanguage)
    '        para(13) = New SqlParameter("@DefaultLanguage", info.DefaultLanguage)
    '        'end add parameter
    '        MyBase.ExecuteNoneQuery("usp_Project_Update", para, "sp")
    '    Catch ex As Exception
    '        strError = String.Format("[Action=Update(info As ProjectsInfo, ByRef strError As String)], [Error={0}]", ex.Message)
    '    End Try
    'End Sub


    'Public Function CheckCodeIsExist(code As String, rowID As Integer, ByRef strError As String) As Boolean
    '    Dim result As Boolean = False
    '    '' ''Try
    '    '' ''    strSQL = "SELECT TOP 1 [IdRow] FROM Projects WHERE [Code]=@Code AND [IdRow]<>@IdRow"
    '    '' ''    Dim para(1) As SqlParameter
    '    '' ''    para(0) = New SqlParameter("@Code", code)
    '    '' ''    para(1) = New SqlParameter("@IdRow", rowID)
    '    '' ''    Using reader As SqlDataReader = ExecuteReader(strSQL, para)
    '    '' ''        If reader.Read() Then
    '    '' ''            result = True
    '    '' ''        End If
    '    '' ''    End Using
    '    '' ''Catch ex As System.Exception
    '    '' ''    strError = String.Format("[Action=CheckCodeIsExist(string code, int rowID, ref string strError)], [Error={0}]", ex.Message)
    '    '' ''End Try
    '    Return result
    'End Function

    'Public Sub DeleteByConditionDynamic(strDynamicCond As String, ByRef strError As String)
    '    Try
    '        strSQL = String.Format("DELETE FROM Projects WHERE {0}", strDynamicCond)
    '        MyBase.ExecuteNoneQuery(strSQL)
    '    Catch ex As Exception
    '        strError = String.Format("[Action=DeleteByDynamicCondition(string scond,string strError)], [Error={0}]", ex.Message)
    '    End Try
    'End Sub


    ''Public Sub UserLogOut(info As SystemLogInfo, ByRef strError As String)
    ''    Try

    ''        Dim para(5) As SqlParameter
    ''        para(0) = New SqlParameter("@UserName", info.UserName)
    ''        para(1) = New SqlParameter("@FullName", info.FullName)
    ''        para(2) = New SqlParameter("@GroupUser", info.GroupUser)
    ''        para(3) = New SqlParameter("@IPAddress", info.IPAddress)
    ''        para(4) = New SqlParameter("@HostName", info.HostName)
    ''        para(5) = New SqlParameter("@Action", info.Action)
    ''        MyBase.ExecuteNoneQuery("usp_User_Logout", para, "sp")
    ''    Catch ex As Exception
    ''        strError = String.Format("[Action=UserLogOut(info As SystemLogInfo, ByRef strError As String)], [Error={0}]", ex.Message)
    ''    End Try
    ''End Sub

End Class
