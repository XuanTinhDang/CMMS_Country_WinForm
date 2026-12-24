Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWTicketItemModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetList(ticketID As Integer, docType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", ticketID))
            lstPara.Add(New SqlParameter("@DocType", docType))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_TicketItem_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= GetList(ticketID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetHistoryByEquimentID(equipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CWEquipmentHistory_Items_By_EquipID", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetHistoryByEquimentID(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


End Class
