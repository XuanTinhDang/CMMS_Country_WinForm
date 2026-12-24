Imports Model
Imports System.Data.SqlClient
Imports System.Data

Public Class SystemVersionCtrl

    Private Shared model As New SystemVersionModel

    Public Shared Function GetCurrentVersion(ByRef strError As String, ByRef strCurrentVersion As String) As Integer
        Return model.GetCurrentVersion(strError, strCurrentVersion)
    End Function

   
End Class
