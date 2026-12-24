Imports Model

Public Class CWEquipmentGroupCtrl
    Private Shared model As New CWEquipmentGroupModel
    Public Shared Function GetList(level As String, parentCode As String, ByRef strError As String) As DataTable
        Return model.GetList(level, parentCode, strError)
    End Function

    Public Shared Function CheckCodeIsExist(code As String, level As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, level, strError)
    End Function

    Public Shared Sub PostData(info As CWEquipmentGroupInfo, ByRef strError As String)
        model.PostData(info, strError)
    End Sub

    Public Shared Function CheckRelationship(code As String, level As String, ByRef strError As String) As Boolean
        Return model.CheckRelationship(code, level, strError)
    End Function

    Public Shared Sub Delete(idRow As Integer, ByRef strError As String)
        model.Delete(idRow, strError)
    End Sub
End Class
