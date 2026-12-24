Imports System.Data.SqlClient
Imports System.Data
Public Class SystemLogModel
    Inherits DataProvider

    Dim strSQL As String = ""
   



    Public Sub UserLogin(info As SystemLogInfo, ByRef strError As String)
        Try
            Dim lstPara As New List(Of SqlParameter)

            lstPara.Add(New SqlParameter("@UserName", info.UserName))
            lstPara.Add(New SqlParameter("@FullName", info.FullName))
            lstPara.Add(New SqlParameter("@GroupUser", info.GroupUser))
            lstPara.Add(New SqlParameter("@IPAddress", info.IPAddress))
            lstPara.Add(New SqlParameter("@HostName", info.HostName))
            lstPara.Add(New SqlParameter("@Action", info.Action))
            MyBase.ExecuteNoneQuery("usp_User_Login", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=UserLogin(info As SystemLogInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub

    Public Sub UserLogout(info As SystemLogInfo, ByRef strError As String)
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@UserName", info.UserName))
            lstPara.Add(New SqlParameter("@FullName", info.FullName))
            lstPara.Add(New SqlParameter("@GroupUser", info.GroupUser))
            lstPara.Add(New SqlParameter("@IPAddress", info.IPAddress))
            lstPara.Add(New SqlParameter("@HostName", info.HostName))
            lstPara.Add(New SqlParameter("@Action", info.Action))

            MyBase.ExecuteNoneQuery("usp_User_Logout", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=UserLogout(info As SystemLogInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub
  

    Public Sub WriteLog(info As SystemLogInfo, ByRef strError As String)
        Try

            'Dim para(5) As SqlParameter
            'para(0) = New SqlParameter("@UserName", info.UserName)
            'para(1) = New SqlParameter("@FullName", info.FullName)
            'para(2) = New SqlParameter("@GroupUser", info.GroupUser)
            'para(3) = New SqlParameter("@IPAddress", info.IPAddress)
            'para(4) = New SqlParameter("@HostName", info.HostName)
            'para(5) = New SqlParameter("@Action", info.Action)
            'MyBase.ExecuteNoneQuery("usp_SystemLog_Insert", para, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=WriteLog(info As SystemLogInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub



End Class
