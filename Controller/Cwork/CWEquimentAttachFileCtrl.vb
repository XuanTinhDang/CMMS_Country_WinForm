Imports Model

Public Class CWEquimentAttachFileCtrl

    Private Shared model As New CWEquimentAttachFileModel


    Public Shared Sub Insert(equipID As Integer, sourcePath As String, targetPath As String, fileName As String, fileExt As String, userName As String, ByRef strError As String)
        model.Insert(equipID, sourcePath, targetPath, fileName, fileExt, userName, strError)
    End Sub


    Public Shared Function GetListFileAttach(equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetListFileAttach(equipID, strError)
    End Function


End Class
