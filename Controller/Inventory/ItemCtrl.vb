Imports Model

Public Class ItemCtrl

    Private Shared model As New ItemModel

    Public Shared Function GetNewCode(currentYear As Integer, ByRef strError As String) As Integer
        Return model.GetNewCode(currentYear, strError)
    End Function

    Public Shared Function GetList(code As String, code2 As String, extCode As String, name As String, name2 As String, ByRef strError As String) As DataTable
        Return model.GetList(code, code2, extCode, name, name2, strError)
    End Function

    Public Shared Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Return model.CheckCodeIsExist(code, strError)
    End Function

    Public Shared Sub Insert(info As ItemInfo, ByRef strError As String)
        model.Insert(info, strError)
    End Sub

    Public Shared Sub Insert(lst As List(Of ItemInfo), ByRef strError As String)
        model.Insert(lst, strError)
    End Sub

    Public Shared Sub Update(info As ItemInfo, ByRef strError As String)
        model.Update(info, strError)
    End Sub

    Public Shared Function GetItemInfo(code As String, ByRef strError As String) As DataRow
        Return model.GetItemInfo(code, strError)
    End Function
    Public Shared Sub SynData(row As DataRow, ByRef strError As String)
        model.SynData(row, strError)
    End Sub
    Public Shared Function GetUnitCost(ItemCode As String, ByRef strError As String) As Integer
        Return model.GetUnitCost(ItemCode, strError)
    End Function

    Public Shared Function CheckItemInfo(code As String, ByRef strError As String) As DataRow
        Return model.CheckItemInfo(code, strError)
    End Function
End Class
