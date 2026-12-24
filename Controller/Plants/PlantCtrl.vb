Imports Model

Public Class PlantCtrl
    Private Shared model As New PlantModel

    Public Shared Function Dashboard_RE_WO_Status(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.Dashboard_RE_WO_Status(fromDate, toDate, strError)
    End Function

    Public Shared Sub Dashboard_RE_WO_Status_By_Factory(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef totalMaintenanceWO As Integer, ByRef completeMaintenaceWO As Integer, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)
        model.Dashboard_RE_WO_Status_By_Factory(fromDate, toDate, Factory, totalMaintenanceWO, completeMaintenaceWO, totalRequest, completeRequest, strError)
    End Sub

    Public Shared Function Dashboard_RE_WO_Status_DrillDown(fromDate As DateTime, toDate As DateTime, Factory As String, DocumentType As String, ByRef strError As String) As DataTable
        Return model.Dashboard_RE_WO_Status_DrillDown(fromDate, toDate, Factory, DocumentType, strError)
    End Function

    Public Shared Function Dashboard_WO_Ontime(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.Dashboard_WO_Ontime(fromDate, toDate, strError)
    End Function

    Public Shared Sub Dashboard_WO_Ontime_By_Factory(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef totalWO As Integer, ByRef ontimeWO As Integer, ByRef strError As String)
        model.Dashboard_WO_Ontime_By_Factory(fromDate, toDate, Factory, totalWO, ontimeWO, strError)
    End Sub

    Public Shared Function Dashboard_WO_Ontime_DrillDown(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef strError As String) As DataTable
        Return model.Dashboard_WO_Ontime_DrillDown(fromDate, toDate, Factory, strError)
    End Function

    Public Shared Function Dashboard_Employee_KPI(fromDate As Date, toDate As Date, ByRef strError As String) As DataTable
        Return model.Dashboard_Employee_KPI(fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_Employee_KPI_By_Factory(fromDate As Date, toDate As Date, Factory As String, ByRef strError As String) As DataTable
        Return model.Dashboard_Employee_KPI_By_Factory(fromDate, toDate, Factory, strError)
    End Function

    Public Shared Function Dashboard_Employee_KPI_Drilldown(fromDate As Date, toDate As Date, Factory As String, EmployeeNo As String, ByRef strError As String) As DataTable
        Return model.Dashboard_Employee_KPI_Drilldown(fromDate, toDate, Factory, EmployeeNo, strError)
    End Function

    Public Shared Function Dashboard_RE_WO_6Month(docType As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_RE_WO_6Month(docType, strError)
    End Function

    Public Shared Function Dashboard_RE_WO_6Month_By_Factory(Factory As String, DocumentType As String, ByRef strError As String) As DataTable
        Return model.Dashboard_RE_WO_6Month_By_Factory(Factory, DocumentType, strError)
    End Function

    Public Shared Function Dashboard_RE_WO_6Month_Drilldown(Factory As String, fromDate As DateTime, toDate As DateTime, status As Integer, DocumentType As String, ByRef strError As String) As DataTable
        Return model.Dashboard_RE_WO_6Month_Drilldown(Factory, fromDate, toDate, status, DocumentType, strError)
    End Function

    Public Shared Function Dashboard_MaintenanceNotification(fromDate As Date, toDate As Date, ByRef strError As String) As DataTable
        Return model.Dashboard_MaintenanceNotification(fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_MaintenanceNotification_By_Factory(Factory As String, fromDate As Date, toDate As Date, ByRef strError As String) As DataTable
        Return model.Dashboard_MaintenanceNotification_By_Factory(Factory, fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_MaintenanceNotification_Drilldown(Factory As String, Type As Integer, fromDate As Date, toDate As Date, ByRef strError As String) As DataTable
        Return model.Dashboard_MaintenanceNotification_Drilldown(Factory, Type, fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_CW_Cost(iYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Cost(iYear, strError)
    End Function

    Public Shared Function Dashboard_CW_Cost_By_Factory(Factory As String, iYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Cost_By_Factory(Factory, iYear, strError)
    End Function

    Public Shared Function Dashboard_CW_Cost_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Cost_Drilldown(Factory, iYear, Month, strError)
    End Function

    Public Shared Function Dashboard_DownTimeInFlowchart(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.Dashboard_DownTimeInFlowchart(fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_CW_Receive(iYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Receive(iYear, strError)
    End Function

    Public Shared Function Dashboard_CW_Receive_By_Factory(Factory As String, iYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Receive_By_Factory(Factory, iYear, strError)
    End Function

    Public Shared Function Dashboard_CW_Receive_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Receive_Drilldown(Factory, iYear, Month, strError)
    End Function

    Public Shared Function Dashboard_CW_Delivery(iYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Delivery(iYear, strError)
    End Function

    Public Shared Function Dashboard_CW_Delivery_By_Factory(Factory As String, iYear As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Delivery_By_Factory(Factory, iYear, strError)
    End Function

    Public Shared Function Dashboard_CW_Delivery_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_Delivery_Drilldown(Factory, iYear, Month, strError)
    End Function

    Public Shared Sub Dashboard_WorkOrdersCompleteByRM(fromDate As DateTime, toDate As DateTime, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)
        model.Dashboard_WorkOrdersCompleteByRM(fromDate, toDate, totalRequest, completeRequest, strError)
    End Sub

    Public Shared Function GetListTaskByEmployee(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Return model.GetListTaskByEmployee(fromDate, toDate, strError)
    End Function

    Public Shared Function GetListMaintenancePlanByEachMonth(Factory As String, Year As String, ByRef strError As String) As DataTable
        Return model.GetListMaintenancePlanByEachMonth(Factory, Year, strError)
    End Function

    Public Shared Function GetListTicketByWO(Factory As String, WorkOrderNo As Integer, ByRef strError As String) As DataRow
        Return model.GetListTicketByWO(Factory, WorkOrderNo, strError)
    End Function

    Public Shared Function GetEquipCodeByEquipId(Factory As String, EquipId As String, ByRef strError As String) As String
        Return model.GetEquipCodeByEquipId(Factory, EquipId, strError)
    End Function

    Public Shared Function GetEquipIdByEquipCode(Factory As String, EquipId As String, ByRef strError As String) As Integer
        Return model.GetEquipIdByEquipCode(Factory, EquipId, strError)
    End Function

    Public Shared Function GetExtEquipIDByEquipId(Factory As String, EquipId As Integer, ByRef strError As String) As Integer
        Return model.GetExtEquipIDByEquipId(Factory, EquipId, strError)
    End Function

    Public Shared Function GetlistLotoByDocEntry(Factory As String, WorkOrderNo As Integer, DocType As String, ByRef strError As String) As DataTable
        Return model.GetlistLotoByDocEntry(Factory, WorkOrderNo, DocType, strError)
    End Function

    Public Shared Function GetListElement(Factory As String, equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetListElement(Factory, equipID, strError)
    End Function

    Public Shared Function GetListEmployee(Factory As String, WorkOrderNo As Integer, docType As String, ByRef strError As String) As DataTable
        Return model.GetListEmployee(Factory, WorkOrderNo, docType, strError)
    End Function

    Public Shared Function GetListItem(Factory As String, WorkOrderNo As Integer, docType As String, ByRef strError As String) As DataTable
        Return model.GetListItem(Factory, WorkOrderNo, docType, strError)
    End Function

    Public Shared Function GetListWODetail(Factory As String, workOrderNo As Integer, ByRef strError As String) As DataTable
        Return model.GetListWODetail(Factory, workOrderNo, strError)
    End Function

    Public Shared Function GetListMaintenanceWorkOrder(Factory As String, WorkOrderNo As Integer, ByRef strError As String) As DataRow
        Return model.GetListMaintenanceWorkOrder(Factory, WorkOrderNo, strError)
    End Function

    Public Shared Function Dashboard_CW_EquipmentRuntime(Factory As String, Shift As String, fromDate As Date, toDate As Date, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_EquipmentRuntime(Factory, Shift, fromDate, toDate, strError)
    End Function

    Public Shared Function Dashboard_CW_EquipmentRuntim_ByEquipID(Factory As String, Shift As String, fromDate As Date, toDate As Date, EquipID As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_EquipmentRuntim_ByEquipID(Factory, Shift, fromDate, toDate, EquipID, strError)
    End Function

    Public Shared Function Dashboard_CW_EquipmentRuntimeDetail(Factory As String, Shift As String, fromDate As Date, toDate As Date, scadaEquipID As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_EquipmentRuntimeDetail(Factory, Shift, fromDate, toDate, scadaEquipID, strError)
    End Function

    Public Shared Function GetListRequestOrderHistoryByEquimentID(Factory As String, fromDate As Date, toDate As Date, equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetListRequestOrderHistoryByEquimentID(Factory, fromDate, toDate, equipID, strError)
    End Function

    Public Shared Function GetListMaintenanceOrderHistoryByEquimentID(Factory As String, fromDate As Date, toDate As Date, equipID As Integer, ByRef strError As String) As DataTable
        Return model.GetListMaintenanceOrderHistoryByEquimentID(Factory, fromDate, toDate, equipID, strError)
    End Function

    Public Shared Function Dashboard_CW_EquipmentRuntime_ByDay(Factory As String, Shift As String, fromDate As Date, toDate As Date, scadaEquipID As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_EquipmentRuntime_ByDay(Factory, Shift, fromDate, toDate, scadaEquipID, strError)
    End Function
End Class
