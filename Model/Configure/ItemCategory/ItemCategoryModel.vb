Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class ItemCategoryModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetList(code As String, name As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            If code.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Code", code))
            Else
                lstPara.Add(New SqlParameter("@Code", DBNull.Value))
            End If

            If name.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Name", name))
            Else
                lstPara.Add(New SqlParameter("@Name", DBNull.Value))
            End If

            dataSource = MyBase.ExecuteSelectQuery("usp_ItemCategory_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(code As String, code2 As String, extCode As String, name As String, name2 As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
    Public Sub Modify(Modify As String, info As ItemCategoryInfo, ByRef strError As String)
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Modify", Modify))
            lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
            lstPara.Add(New SqlParameter("@Code", info.Code))
            lstPara.Add(New SqlParameter("@Name", info.Name))
            lstPara.Add(New SqlParameter("@Description", info.Description))
            lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
            lstPara.Add(New SqlParameter("@AddDate", info.AddDate))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@EditDate", info.EditDate))
            MyBase.ExecuteNoneQuery("usp_ItemCategory_Modify", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Insert(info As ItemInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub
    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "select top 1 Code from ItemCategory where Code=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                    Return result
                End If
            End Using

            result = False
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckCodeIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
End Class
