Imports Model

Public Class EmployeeCtrl

    Private Shared model As New EmployeeModel
    Public Shared Function GetList(PlantId As String, ByRef strError As String) As DataTable
        Return model.GetList(PlantId, strError)
    End Function

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function
End Class
