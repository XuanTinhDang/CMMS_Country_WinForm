Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWLoToModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT Code,Name FROM CWLoTo ORDER BY Code"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Report_Loto(fromDate As DateTime, toDate As DateTime, equipCode As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate.Date))
            lstPara.Add(New SqlParameter("@ToDate", toDate.Date))
            If equipCode.Trim <> "" Then
                lstPara.Add(New SqlParameter("@EquipCode", equipCode))
            Else
                lstPara.Add(New SqlParameter("@EquipCode", DBNull.Value))
            End If


            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Report_Loto", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Report_Loto(fromDate As DateTime, toDate As DateTime, equipCode As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
End Class
