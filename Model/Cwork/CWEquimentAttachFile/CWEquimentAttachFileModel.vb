Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWEquimentAttachFileModel
    Inherits DataProvider

    Dim strSQL As String = ""
    Public Sub Insert(equipID As Integer, sourcePath As String, targetPath As String, fileName As String, fileExt As String, userName As String, ByRef strError As String)

        strError = ""

        Try
            strSQL = "INSERT CWEquimentAttachFile([EquipID],SourcePath,TargetPath,[FileName],[FileExt],[Date],[UserName])"
            strSQL &= " VALUES (@EquipID,@SourcePath,@TargetPath,@FileName,@FileExt,GETDATE(),@UserName)"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            lstPara.Add(New SqlParameter("@SourcePath", sourcePath))
            lstPara.Add(New SqlParameter("@TargetPath", targetPath))
            lstPara.Add(New SqlParameter("@FileName", fileName))
            lstPara.Add(New SqlParameter("@FileExt", fileExt))
            lstPara.Add(New SqlParameter("@UserName", userName))

            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")

        Catch ex As Exception
            strError = String.Format("[Action=Insert(equipID As Integer, sourcePath As String, targetPath As String, fileName As String, fileExt As String, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub


    Public Function GetListFileAttach(equipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Equipment_GetListFileAttach", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetListFileAttach(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function



End Class
