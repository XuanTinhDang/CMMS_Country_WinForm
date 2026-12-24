Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWTicketEmployeeModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetList(ticketID As Integer, docType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", ticketID))
            lstPara.Add(New SqlParameter("@DocType", docType))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_TicketEmployee_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= GetList(ticketID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function Dashboard_Employee_KPI(periodYear As Integer, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@PeriodYear", periodYear))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Employee_KPI", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_Employee_KPI(periodYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function
End Class
