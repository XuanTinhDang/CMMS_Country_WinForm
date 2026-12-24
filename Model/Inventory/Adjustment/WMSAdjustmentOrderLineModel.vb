Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class WMSAdjustmentOrderLineModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetList(documentNo As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocumentNo", documentNo))

            dataSource = MyBase.ExecuteSelectQuery("usp_WMSAdjustmentOrderLine_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(documentNo As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


End Class
