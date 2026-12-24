Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class SystemUserModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function CheckUserLoginIsValidate(info As SystemUserInfo, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT TOP 1 * FROM SystemUsers WHERE [UserName]=@UserName AND [Pass]=@Pass AND [IsUsed]=1"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@UserName", info.UserName))
            lstPara.Add(New SqlParameter("@Pass", info.Pass))

            'Dim para(1) As SqlParameter
            'para(0) = New SqlParameter("@UserName", info.UserName)
            'para(1) = New SqlParameter("@Pass", info.Pass)
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara)
                If reader.Read() Then
                    info.GroupUser = coreBase.Untils.Null2Empty(reader("GroupUser")).ToString().Trim()
                    info.EmployeeNo = coreBase.Untils.Null2Empty(reader("EmployeeNo")).ToString().Trim()
                    info.AllowChangeLanguage = coreBase.Untils.Null2ZeroInt(reader("AllowChangeLanguage")).ToString().Trim()
                    info.DefaultLanguage = coreBase.Untils.Null2Empty(reader("DefaultLanguage")).ToString().Trim()
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckUserLoginIsValidate(info As SystemUserInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function ChangePasswordUser(info As SystemUserInfo, newPassword As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        'Try
        '    strSQL = "SELECT TOP 1 [IdRow] FROM SystemUsers WHERE [UserName]=@UserName AND [Pass]=@Pass AND [IsUsed]=1"
        '    Dim para(1) As SqlParameter
        '    para(0) = New SqlParameter("@UserName", info.UserName)
        '    para(1) = New SqlParameter("@Pass", info.Pass)
        '    Using reader As SqlDataReader = ExecuteReader(strSQL, para)
        '        If reader.Read() = False Then
        '            Return False
        '        End If
        '    End Using


        '    strSQL = "UPDATE SystemUsers SET [Pass]=@NewPassword WHERE [UserName]=@UserName AND [Pass]=@Pass AND [IsUsed]=1"
        '    Dim paraUpdate(2) As SqlParameter
        '    paraUpdate(0) = New SqlParameter("@UserName", info.UserName)
        '    paraUpdate(1) = New SqlParameter("@Pass", info.Pass)
        '    paraUpdate(2) = New SqlParameter("@NewPassword", newPassword)
        '    MyBase.ExecuteNoneQuery(strSQL, paraUpdate)
        '    result = True
        'Catch ex As System.Exception
        '    strError = String.Format("[Action=ChangePasswordUser(info As SystemUserInfo, newPassword As String, ByRef strError As String)], [Error={0}]", ex.Message)
        'End Try
        Return result
    End Function


    Public Function Insert(info As SystemUserInfo, ByRef strError As String) As Integer
        Dim rowID As Integer = -1
        Try
            Dim para(15) As SqlParameter
            para(0) = New SqlParameter("@IdRow", SqlDbType.Int)
            para(0).Direction = ParameterDirection.Output
            para(1) = New SqlParameter("@UserName", info.UserName)
            para(2) = New SqlParameter("@Pass", info.Pass)
            para(3) = New SqlParameter("@EmployeeNo", info.EmployeeNo)
            para(4) = New SqlParameter("@GroupUser", info.GroupUser)
            para(5) = New SqlParameter("@BranchID", info.BranchID)
            para(6) = New SqlParameter("@IsUsed", info.IsUsed)
            para(7) = New SqlParameter("@IsActived", info.IsActived)
            para(8) = New SqlParameter("@AddWho", info.AddWho)
            para(9) = New SqlParameter("@AddDate", info.AddDate)
            para(10) = New SqlParameter("@EditWho", info.EditWho)
            para(11) = New SqlParameter("@EditDate", info.EditDate)
            para(12) = New SqlParameter("@AllowChangeLanguage", info.AllowChangeLanguage)
            para(13) = New SqlParameter("@DefaultLanguage", info.DefaultLanguage)
            para(14) = New SqlParameter("@Exported", info.Exported)
            para(15) = New SqlParameter("@PasswordMobile", info.PasswordMobile)
            'return value [IdRow] row after insert
            rowID = MyBase.ExecuteNoneQueryReturnRowID("usp_SystemUser_Insert", para, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Insert(info As SystemUsersInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return rowID
    End Function

    Public Sub Update(info As SystemUserInfo, ByRef strError As String)
        Try
            strSQL = "UPDATE SystemUsers SET [UserName]=@UserName,[Pass]=@Pass,[EmployeeNo]=@EmployeeNo,[GroupUser]=@GroupUser,[IsUsed]=@IsUsed,[EditWho]=@EditWho,[EditDate]=@EditDate, [Exported]=@Exported, [PasswordMobile]=@PasswordMobile WHERE [IdRow]=@IdRow"

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
            lstPara.Add(New SqlParameter("@UserName", info.UserName))
            lstPara.Add(New SqlParameter("@Pass", info.Pass))
            lstPara.Add(New SqlParameter("@EmployeeNo", info.EmployeeNo))
            lstPara.Add(New SqlParameter("@GroupUser", info.GroupUser))
            lstPara.Add(New SqlParameter("@IsUsed", info.IsUsed))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@EditDate", info.EditDate))
            lstPara.Add(New SqlParameter("@Exported", info.Exported))
            lstPara.Add(New SqlParameter("@PasswordMobile", info.PasswordMobile))
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=Update(info As SystemUsersInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub

    Public Sub ChangePass(info As SystemUserInfo, ByRef strError As String)
        Try
            strSQL = "UPDATE SystemUsers SET [Pass]=@Pass,[EditWho]=@EditWho,[EditDate]=GETDATE(), [Exported]=@Exported WHERE [UserName]=@UserName"

            Dim lstPara As New List(Of SqlParameter)

            lstPara.Add(New SqlParameter("@UserName", info.UserName))
            lstPara.Add(New SqlParameter("@Pass", info.Pass))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@Exported", info.Exported))
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=ChangePass(info As SystemUsersInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub


    Public Function CheckCodeIsExist(code As String, rowID As Integer, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        '' ''Try
        '' ''    strSQL = "SELECT TOP 1 [IdRow] FROM SystemUsers WHERE [Code]=@Code AND [IdRow]<>@IdRow"
        '' ''    Dim para(1) As SqlParameter
        '' ''    para(0) = New SqlParameter("@Code", code)
        '' ''    para(1) = New SqlParameter("@IdRow", rowID)
        '' ''    Using reader As SqlDataReader = ExecuteReader(strSQL, para)
        '' ''        If reader.Read() Then
        '' ''            result = True
        '' ''        End If
        '' ''    End Using
        '' ''Catch ex As System.Exception
        '' ''    strError = String.Format("[Action=CheckCodeIsExist(string code, int rowID, ref string strError)], [Error={0}]", ex.Message)
        '' ''End Try
        Return result
    End Function

    Public Function CheckUserIsExist(userName As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT UserName FROM SystemUsers WHERE [UserName]=@UserName"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@UserName", userName))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckUserIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function CheckUserIsExist(userName As String, idRow As Integer, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT UserName FROM SystemUsers WHERE [UserName]=@UserName AND [IdRow]<>@IdRow"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@UserName", userName))
            lstPara.Add(New SqlParameter("@IdRow", idRow))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckUserIsExist(userName As String, idRow As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Sub DeleteByConditionDynamic(strDynamicCond As String, ByRef strError As String)
        Try
            strSQL = String.Format("DELETE FROM SystemUsers WHERE {0}", strDynamicCond)
            MyBase.ExecuteNoneQuery(strSQL)
        Catch ex As Exception
            strError = String.Format("[Action=DeleteByDynamicCondition(string scond,string strError)], [Error={0}]", ex.Message)
        End Try
    End Sub


    Public Sub UserLogOut(info As SystemLogInfo, ByRef strError As String)
        'Try

        '    Dim para(5) As SqlParameter
        '    para(0) = New SqlParameter("@UserName", info.UserName)
        '    para(1) = New SqlParameter("@FullName", info.FullName)
        '    para(2) = New SqlParameter("@GroupUser", info.GroupUser)
        '    para(3) = New SqlParameter("@IPAddress", info.IPAddress)
        '    para(4) = New SqlParameter("@HostName", info.HostName)
        '    para(5) = New SqlParameter("@Action", info.Action)
        '    MyBase.ExecuteNoneQuery("usp_User_Logout", para, "sp")
        'Catch ex As Exception
        '    strError = String.Format("[Action=UserLogOut(info As SystemLogInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        'End Try
    End Sub


    Public Function Dashboard_GetListUserLogin(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate.Date))
            lstPara.Add(New SqlParameter("@ToDate", toDate.Date))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_GetListUserLogin", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_GetListUserLogin(fromDate As DateTime, toDate As DateTime, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_HistoryUserLogin(fromDate As DateTime, toDate As DateTime, userName As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@UserName", userName))
            lstPara.Add(New SqlParameter("@FromDate", fromDate.Date))
            lstPara.Add(New SqlParameter("@ToDate", toDate.Date))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_GetDetailTransactionUserLogin", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_HistoryUserLogin(fromDate As DateTime, toDate As DateTime, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function CheckGroupUserIsExist(groupUser As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT * FROM SystemUsers WHERE GroupUser=@GroupUser"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@GroupUser", groupUser))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action= CheckGroupUserIsExist(groupUser As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetListUsers(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT * FROM SystemUsers ORDER BY IdRow DESC"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListUsers(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
    Public Function GetListEmployee(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT IdRow,Code,LastName,FirstName,FullName,JobTitle,Department,HandPhone,Email,Picture,AddWho,AddDate,EditWho,EditDate FROM Employee ORDER BY FirstName"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListEmployee(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
    Public Function CheckEmployeeIsExist(Code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM Employee WHERE [Code]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", Code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckEmployeeIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
    Public Sub InsertEmployee(info As EmployeeInfo, ByRef strError As String)
        Try
            strSQL = "Insert into Employee (Code, No_2, LastName, FirstName, FullName, Sex, PostingGroup, BirthDate, PlaceOfBirth, 
                        Address, City, Status, JobTitle, Department, Religion, Race, IDCard, DateOfIssue, PlaceOfIssue, Phone, HandPhone, 
                         Email, Picture, AddWho, AddDate, EditWho, EditDate)
                        Values (@Code,@No_2,@LastName,@FirstName,@FullName,@Sex,@PostingGroup,@BirthDate,@PlaceOfBirth,@Address,@City,@Status,@JobTitle,@Department,@Religion,@Race,@IDCard,@DateOfIssue,@PlaceOfIssue,@Phone,@HandPhone,
                                @Email,@Picture,@AddWho,@AddDate,@EditWho,@EditDate)"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", info.Code))
            lstPara.Add(New SqlParameter("@No_2", info.No_2))
            lstPara.Add(New SqlParameter("@LastName", info.LastName))
            lstPara.Add(New SqlParameter("@FirstName", info.FirstName))
            lstPara.Add(New SqlParameter("@FullName", info.FullName))
            lstPara.Add(New SqlParameter("@Sex", info.Sex))
            lstPara.Add(New SqlParameter("@PostingGroup", info.PostingGroup))
            lstPara.Add(New SqlParameter("@BirthDate", info.BirthDate))
            lstPara.Add(New SqlParameter("@PlaceOfBirth", info.PlaceOfBirth))
            lstPara.Add(New SqlParameter("@Address", info.Address))
            lstPara.Add(New SqlParameter("@City", info.City))
            lstPara.Add(New SqlParameter("@Status", info.Status))
            lstPara.Add(New SqlParameter("@JobTitle", info.JobTitle))
            lstPara.Add(New SqlParameter("@Department", info.Department))
            lstPara.Add(New SqlParameter("@Religion", info.Religion))
            lstPara.Add(New SqlParameter("@Race", info.Race))
            lstPara.Add(New SqlParameter("@IDCard", info.IDCard))
            lstPara.Add(New SqlParameter("@DateOfIssue", info.DateOfIssue))
            lstPara.Add(New SqlParameter("@PlaceOfIssue", info.PlaceOfIssue))
            lstPara.Add(New SqlParameter("@Phone", info.Phone))
            lstPara.Add(New SqlParameter("@HandPhone", info.HandPhone))
            lstPara.Add(New SqlParameter("@Email", info.Email))
            lstPara.Add(New SqlParameter("@Picture", info.Picture))
            lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
            lstPara.Add(New SqlParameter("@AddDate", info.AddDate))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@EditDate", info.EditDate))
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=InsertEmployee(info As EmployeeInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub
    Public Sub UpdateEmployee(info As EmployeeInfo, ByRef strError As String)
        Try
            strSQL = "Update Employee set LastName=@LastName, FirstName=@FirstName, FullName=@FullName, JobTitle=@JobTitle, Department=@Department,HandPhone=@HandPhone, 
                         Email=@Email, Picture=@Picture,EditWho=@EditWho, EditDate=@EditDate, Exported=0 where Code=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", info.Code))
            lstPara.Add(New SqlParameter("@LastName", info.LastName))
            lstPara.Add(New SqlParameter("@FirstName", info.FirstName))
            lstPara.Add(New SqlParameter("@FullName", info.FullName))
            lstPara.Add(New SqlParameter("@JobTitle", info.JobTitle))
            lstPara.Add(New SqlParameter("@Department", info.Department))
            lstPara.Add(New SqlParameter("@HandPhone", info.HandPhone))
            lstPara.Add(New SqlParameter("@Email", info.Email))
            lstPara.Add(New SqlParameter("@Picture", info.Picture))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@EditDate", info.EditDate))
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=UpdateEmployee(info As EmployeeInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub
    Public Function GetNewCodeEmployee(ByRef strError As String) As String
        Dim result As String = ""
        Dim MaxCode As Integer = 0
        Try
            strSQL = "SELECT top 1 Code FROM Employee Order by Idrow desc"
            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing, "")
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                    If result <> "" Then
                        MaxCode = Untils.Null2ZeroInt(result.Substring(1)) + 1
                        Select Case MaxCode.ToString.Length
                            Case 1
                                result = "E000" & MaxCode.ToString
                            Case 2
                                result = "E00" & MaxCode.ToString
                            Case 3
                                result = "E0" & MaxCode.ToString
                            Case 4
                                result = "E" & MaxCode.ToString
                        End Select
                    End If
                End If
            End Using
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckUserIsExist(userName As String, idRow As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


End Class
