Imports Model

Public Class SystemGroupUserCtrl

    Private Shared model As New SystemGroupUserModel
    Public Shared Function GetData(ByRef strError As String) As DataTable
        Return model.getlist(strError)
    End Function

    ''Public Shared Function Insert(info As SystemGroupUserInfo, ByRef strError As String) As Integer
    ''    Return model.Insert(info, strError)
    ''End Function

    ''Public Shared Sub Update(info As SystemGroupUserInfo, ByRef strError As String)
    ''    model.Update(info, strError)
    ''End Sub

    ''Public Shared Function CheckCodeIsExist(code As String, rowID As Integer, ByRef strError As String) As Boolean
    ''    Return model.CheckCodeIsExist(code, rowID, strError)
    ''End Function

    '''delete data by dynamic conditional
    ''Public Shared Sub DeleteByDynamicCondition(scond As String, ByRef strError As String)
    ''    model.DeleteByConditionDynamic(scond, strError)
    ''End Sub


    Public Shared Sub Insert(code As String, name As String, copyFromGroup As String, userName As String, ByRef strError As String)
        model.Insert(code, name, copyFromGroup, userName, strError)
    End Sub

    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function

    Public Shared Function CheckNameIsExist(name As String, ByRef strError As String) As Boolean
        Return model.CheckNameIsExist(name, strError)
    End Function

    Public Shared Function CheckNameIsExist(code As String, name As String, ByRef strError As String) As Boolean
        Return model.CheckNameIsExist(code, name, strError)
    End Function

    Public Shared Sub Update(code As String, name As String, copyFromGroup As String, userName As String, ByRef strError As String)
        model.Update(code, name, copyFromGroup, userName, strError)
    End Sub

    Public Shared Sub Delete(code As String, ByRef strError As String)
        model.Delete(code, strError)
    End Sub
End Class
