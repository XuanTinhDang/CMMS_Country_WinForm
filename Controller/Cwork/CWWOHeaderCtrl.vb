Imports Model

Public Class CWWOHeaderCtrl

    Private Shared model As New CWWOHeaderModel

    Public Shared Function GetList(fromDate As DateTime, toDate As DateTime, status As Integer, workOrderNo As Integer, equipCode As String, ByRef strError As String) As DataTable
        Return model.GetList(fromDate, toDate, status, workOrderNo, equipCode, strError)
    End Function

    Public Shared Sub PostData(info As CWWOHeaderInfo, lstDetail As List(Of CWWODetailInfo), ByRef strError As String)
        model.PostData(info, lstDetail, strError)
    End Sub


    Public Shared Sub UpdateWO(info As CWWOHeaderInfo, originStatus As Integer, tblWorks As DataTable, tblItems As DataTable, tblAssignee As DataTable, docType As String, ByRef strError As String)
        model.UpdateWO(info, originStatus, tblWorks, tblItems, tblAssignee, docType, strError)
    End Sub

    Public Shared Sub ReportWO(workOrderNo As Integer, ByRef rowMaster As DataRow, ByRef tblDetail As DataTable, ByRef tblEmployee As DataTable, ByRef tblItem As DataTable, ByRef strError As String)
        model.ReportWO(workOrderNo, rowMaster, tblDetail, tblEmployee, tblItem, strError)
    End Sub

    Public Shared Function GetQtyWorkOrdersNotComplete(ByRef strError As String) As Integer
        Return model.GetQtyWorkOrdersNotComplete(strError)
    End Function


    Public Shared Function Dashboard_MaintenanceWO_Ontime(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.Dashboard_MaintenanceWO_Ontime(fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_WorkOrdersComplete(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.Dashboard_WorkOrdersComplete(fromDate, toDate, strError)
    End Function

    Public Shared Function GetHistoryByEquimentID(equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetHistoryByEquimentID(equipID, strError)
    End Function

End Class
