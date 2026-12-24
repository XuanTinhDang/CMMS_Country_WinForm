Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class ItemCostCenterModel
    Inherits DataProvider

    Dim strSQL As String = ""
    Public Function GetList(code As String, name As String, AccountNo As String, ByRef strError As String) As DataTable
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

            If AccountNo.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@AccountNo", AccountNo))
            Else
                lstPara.Add(New SqlParameter("@AccountNo", DBNull.Value))
            End If

            dataSource = MyBase.ExecuteSelectQuery("usp_ItemCostCenter_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(code As String, code2 As String, extCode As String, name As String, name2 As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
    Public Sub Modify(Modify As String, info As ItemCostCenterInfo, ByRef strError As String)
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Modify", Modify))
            lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
            lstPara.Add(New SqlParameter("@Code", info.Code))
            lstPara.Add(New SqlParameter("@Name", info.Name))
            lstPara.Add(New SqlParameter("@AccountNo", info.AccountNo))
            MyBase.ExecuteNoneQuery("usp_ItemCostCenter_Modify", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Insert(info As ItemInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub
    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "select top 1 Code from ItemCostCenter where Code=@Code"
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
