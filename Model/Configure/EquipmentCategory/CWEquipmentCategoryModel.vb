Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWEquipmentCategoryModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_EquipmentCategory_GetList", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function



    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM CWEquipmentCategory WHERE [Code]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckCodeIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    Public Sub PostData(info As CWEquipmentCategoryInfo, ByRef strError As String)
        strError = ""
        Try

            Dim lstPara As New List(Of SqlParameter)


            If info.IdRow > 0 Then 'update
                strSQL = "UPDATE CWEquipmentCategory SET [Name]=@Name,[Description]=@Description,EditWho=@EditWho,EditDate=GETDATE() WHERE [IdRow]=@IdRow"
                lstPara.Add(New SqlParameter("@Name", info.Name))
                lstPara.Add(New SqlParameter("@Description", info.Description))
                lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
                lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
            Else
                strSQL = "INSERT INTO CWEquipmentCategory(Code,[Name],Description,AddWho,AddDate,EditWho,EditDate) VALUES (@Code,@Name,@Description,@AddWho,GETDATE(),@EditWho,GETDATE())"
                lstPara.Add(New SqlParameter("@Code", info.Code))
                lstPara.Add(New SqlParameter("@Name", info.Name))
                lstPara.Add(New SqlParameter("@Description", info.Description))
                lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
                lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            End If

            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")

        Catch ex As Exception
            strError = String.Format("[Action=PostData(info As CWEquipmentCategoryInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub



End Class
