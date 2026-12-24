Imports Model

Public Class SystemUserCtrl

    Private Shared model As New SystemUserModel

    Public Shared Function CheckUserLoginIsValidate(info As SystemUserInfo, ByRef strError As String) As Boolean
        Return model.CheckUserLoginIsValidate(info, strError)
    End Function

    Public Shared Function ChangePasswordUser(info As SystemUserInfo, newPassword As String, ByRef strError As String) As Boolean
        Return model.ChangePasswordUser(info, newPassword, strError)
    End Function


    Public Shared Function Insert(info As SystemUserInfo, ByRef strError As String) As Integer
        Return model.Insert(info, strError)
    End Function

    Public Shared Sub Update(info As SystemUserInfo, ByRef strError As String)
        model.Update(info, strError)
    End Sub

    Public Shared Sub DeleteByConditionDynamic(strDynamicCond As String, ByRef strError As String)
        model.DeleteByConditionDynamic(strDynamicCond, strError)
    End Sub

    'Public Shared Sub UserLogOut(info As SystemLogInfo, ByRef strError As String)
    '    'model.UserLogOut(info, strError)
    'End Sub

    Public Shared Function Dashboard_GetListUserLogin(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.Dashboard_GetListUserLogin(fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_HistoryUserLogin(fromDate As DateTime, toDate As DateTime, userName As String, ByRef strError As String) As DataTable
        Return model.Dashboard_HistoryUserLogin(fromDate, toDate, userName, strError)
    End Function

    Public Shared Function CheckGroupUserIsExist(groupUser As String, ByRef strError As String) As Boolean
        Return model.CheckGroupUserIsExist(groupUser, strError)
    End Function

    Public Shared Function GetListUsers(ByRef strError As String) As DataTable
        Return model.GetListUsers(strError)
    End Function

    Public Shared Function CheckUserIsExist(userName As String, ByRef strError As String) As Boolean
        Return model.CheckUserIsExist(userName, strError)
    End Function

    Public Shared Function CheckUserIsExist(userName As String, idRow As Integer, ByRef strError As String) As Boolean
        Return model.CheckUserIsExist(userName, idRow, strError)
    End Function

    Public Shared Sub ChangePass(info As SystemUserInfo, ByRef strError As String)
        model.ChangePass(info, strError)
    End Sub
    Public Shared Function GetListEmployee(ByRef strError As String) As DataTable
        Return model.GetListEmployee(strError)
    End Function
    Public Shared Function CheckEmployeeIsExist(Code As String, ByRef strError As String) As Boolean
        Return model.CheckEmployeeIsExist(Code, strError)
    End Function
    Public Shared Sub InsertEmployee(info As EmployeeInfo, ByRef strError As String)
        model.InsertEmployee(info, strError)
    End Sub
    Public Shared Sub UpdateEmployee(info As EmployeeInfo, ByRef strError As String)
        model.UpdateEmployee(info, strError)
    End Sub
    Public Shared Function GetNewCodeEmployee(ByRef strError As String) As String
        Return model.GetNewCodeEmployee(strError)
    End Function
End Class
