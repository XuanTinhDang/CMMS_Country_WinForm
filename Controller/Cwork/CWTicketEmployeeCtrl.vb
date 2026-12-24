Imports Model

Public Class CWTicketEmployeeCtrl

    Private Shared model As New CWTicketEmployeeModel


    Public Shared Function GetList(ticketID As Integer, docType As String, ByRef strError As String) As DataTable
        Return model.GetList(ticketID, docType, strError)
    End Function

    Public Shared Function Dashboard_Employee_KPI(periodYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_Employee_KPI(periodYear, strError)
    End Function

End Class
