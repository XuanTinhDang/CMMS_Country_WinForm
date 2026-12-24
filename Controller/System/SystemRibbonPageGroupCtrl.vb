Imports Model

Public Class SystemRibbonPageGroupCtrl

    Private Shared model As New SystemRibbonPageGroupModel
    Public Shared Function GetData(ByRef strError As String) As DataTable
        Return model.GetData(strError)
    End Function

    Public Shared Function Insert(info As SystemRibbonPageGroupInfo, ByRef strError As String) As Integer
        Return model.Insert(info, strError)
    End Function

    Public Shared Sub Update(info As SystemRibbonPageGroupInfo, ByRef strError As String)
        model.Update(info, strError)
    End Sub

    Public Shared Function CheckCodeIsExist(code As String, rowID As Integer, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, rowID, strError)
    End Function

    'delete data by dynamic conditional
    Public Shared Sub DeleteByDynamicCondition(scond As String, ByRef strError As String)
        model.DeleteByConditionDynamic(scond, strError)
    End Sub


    Public Shared Function GetMaxID(ByRef strError As String) As Integer
        Return model.GetMaxID(strError)
    End Function

    Public Shared Function GetData(strField As String, ByRef strError As String) As DataTable
        Return model.GetData(strField, strError)
    End Function

End Class
