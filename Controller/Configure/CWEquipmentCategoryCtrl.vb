Imports Model

Public Class CWEquipmentCategoryCtrl

    Private Shared model As New CWEquipmentCategoryModel

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function


    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function

    Public Shared Sub PostData(info As CWEquipmentCategoryInfo, ByRef strError As String)
        model.PostData(info, strError)
    End Sub
End Class
