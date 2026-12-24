Imports Model
Public Class CWBusinessPartnerCtrl

    Private Shared model As New CWBusinessPartnerModel

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function


    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function

    Public Shared Sub PostData(info As BusinessPartnerInfo, ByRef strError As String)
        model.PostData(info, strError)
    End Sub
End Class
