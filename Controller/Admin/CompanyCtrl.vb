Imports Model

Public Class CompanyCtrl

    Private Shared model As New CompanyModel
    Public Shared Function GetInfo(ByRef strError As String) As CompanyInfo
        Return model.GetInfo(strError)
    End Function

   
End Class
