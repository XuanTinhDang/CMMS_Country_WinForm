Imports Model
Imports System.Data.SqlClient
Imports System.Data

Public Class SystemSetupGridCtrl

    Private Shared model As New SystemSetupGridModel

    Public Shared Function GetListFieldOnGridView(groupUser As String, formName As String, gridName As String, ByRef strError As String) As String()
        Return model.GetListFieldOnGridView(groupUser, formName, gridName, strError)
    End Function


End Class
