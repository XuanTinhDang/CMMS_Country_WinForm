Imports Model

Public Class SystemViewRuleCtrl

    Private Shared model As New SystemViewRuleModel
    Public Shared Function GetData(ByRef strError As String) As DataTable
        Return model.GetData(strError)
    End Function

    Public Shared Sub PostData(info As SystemViewRuleInfo, ByRef strError As String)
        model.PostData(info, strError)
    End Sub


    'delete data
    Public Shared Sub DeleteData(info As SystemViewRuleInfo, ByRef strError As String)
        model.DeleteData(info, strError)
    End Sub

    'update data
    Public Shared Sub UpdateData(info As SystemViewRuleInfo, ByRef strError As String)
        model.UpdateData(info, strError)
    End Sub
End Class
