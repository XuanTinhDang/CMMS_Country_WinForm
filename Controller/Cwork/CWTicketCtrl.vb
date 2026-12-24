Imports Model

Public Class CWTicketCtrl

    Private Shared model As New CWTicketModel

    Public Shared Function GetNewID(ByRef strError As String) As Integer
        Return model.GetNewID(strError)
    End Function

    Public Shared Function CheckRequestIDIsExist(requestID As Integer, ByRef strError As String) As Boolean
        Return model.CheckRequestIDIsExist(requestID, strError)
    End Function

    Public Shared Sub Insert(info As CWTicketInfo, ByRef strError As String)
        model.Insert(info, strError)
    End Sub


    Public Shared Function GetList(fromDate As DateTime, toDate As DateTime, status As Integer, requestID As Integer, equipCode As String, ByRef strError As String) As DataTable
        Return model.GetList(fromDate, toDate, status, requestID, equipCode, strError)
    End Function


    Public Shared Sub Post_WorkOrder(info As CWTicketInfo, tblItem As DataTable, tblEmployee As DataTable, docType As String, ByRef strError As String)
        model.Post_WorkOrder(info, tblItem, tblEmployee, docType, strError)
    End Sub


    Public Shared Function GetQtyTicketIsPending(ByRef strError As String) As Integer
        Return model.GetQtyTicketIsPending(strError)
    End Function


    Public Shared Function Dashboard_WorkOrder(ByRef strError As String) As DataTable
        Return model.Dashboard_WorkOrder(strError)
    End Function

    Public Shared Function GetQtyTicketByDate(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As Integer
        Return model.GetQtyTicketByDate(fromDate, toDate, strError)
    End Function


    Public Shared Function ReportTicket(fromDate As DateTime, toDate As DateTime, status As Integer, equipCode As String, ByRef strError As String) As DataTable
        Return model.ReportTicket(fromDate, toDate, status, equipCode, strError)
    End Function
    Public Shared Function GetHistoryByEquimentID(equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetHistoryByEquimentID(equipID, strError)
    End Function
#Region "Thanh modify 04/11/2020 8h30"

#End Region
End Class
