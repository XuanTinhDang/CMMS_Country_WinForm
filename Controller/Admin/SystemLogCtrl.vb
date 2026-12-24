Imports Model

Public Class SystemLogCtrl

    Private Shared model As New SystemLogModel
   
    Public Shared Sub WriteLog(info As SystemLogInfo, ByRef strError As String)
        model.WriteLog(info, strError)
    End Sub
    
    Public Shared Sub UserLogin(info As SystemLogInfo, ByRef strError As String)
        model.UserLogin(info, strError)
    End Sub

    Public Shared Sub UserLogout(info As SystemLogInfo, ByRef strError As String)
        model.UserLogout(info, strError)
    End Sub
End Class
