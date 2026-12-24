Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class PlantModel
    Inherits DataProvider
    Dim strSQL As String = ""


    Public Function Dashboard_RE_WO_Status(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim ds As New DataSet
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_RE_WO_Status", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=(fromDate As DateTime, toDate As DateTime, ByRef totalMaintenanceWO As Integer, ByRef completeMaintenaceWO As Integer, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Sub Dashboard_RE_WO_Status_By_Factory(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef totalMaintenanceWO As Integer, ByRef completeMaintenaceWO As Integer, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)
        Try
            Dim ds As New DataSet
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            ds = MyBase.ExecuteQueryReturnDataSet("usp_CW_Dashboard_RE_WO_Status_By_Factory", lstPara, "sp")
            If ds.Tables.Count = 4 Then
                completeMaintenaceWO = Untils.Null2ZeroInt(ds.Tables(0)(0)("QtyComplete"))
                totalMaintenanceWO = Untils.Null2ZeroInt(ds.Tables(1)(0)("TotalQty"))

                completeRequest = Untils.Null2ZeroInt(ds.Tables(2)(0)("QtyComplete"))
                totalRequest = Untils.Null2ZeroInt(ds.Tables(3)(0)("TotalQty"))
            End If

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_RE_WO_By_Factory(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef totalMaintenanceWO As Integer, ByRef completeMaintenaceWO As Integer, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub

    Public Function Dashboard_RE_WO_Status_DrillDown(fromDate As DateTime, toDate As DateTime, Factory As String, DocumentType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@DocumentType", DocumentType))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_RE_WO_Status_DrillDown", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_RE_WO_DrillDown(fromDate As DateTime, toDate As DateTime, Factory As String, DocumentType As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_WO_Ontime(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WO_Ontime", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_MaintenanceWO_Ontime(fromDate As DateTime, toDate As DateTime, ByRef totalWO As Integer, ByRef ontimeWO As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Sub Dashboard_WO_Ontime_By_Factory(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef totalWO As Integer, ByRef ontimeWO As Integer, ByRef strError As String)

        Try
            Dim ds As New DataSet
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            ds = MyBase.ExecuteQueryReturnDataSet("usp_CW_Dashboard_WO_Ontime_By_Factory", lstPara, "sp")
            If ds.Tables.Count = 2 Then
                totalWO = Untils.Null2ZeroInt(ds.Tables(0)(0)("TotalWO"))
                ontimeWO = Untils.Null2ZeroInt(ds.Tables(1)(0)("Ontime"))
            End If

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_MaintenanceWO_Ontime(fromDate As DateTime, toDate As DateTime, ByRef totalWO As Integer, ByRef ontimeWO As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub

    Public Function Dashboard_WO_Ontime_DrillDown(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@Factory", Factory))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WO_Ontime_DrillDown", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetListMaintenanceWO_Completed(fromDate As DateTime, toDate As DateTime, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_GetListWO_REByDate(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_GetListWO_REByDate", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_GetListWO_REByDate(fromDate As DateTime, toDate As DateTime, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_Employee_KPI(fromDate As Date, toDate As Date, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Employee_KPI", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_Employee_KPI(periodYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function

    Public Function Dashboard_Employee_KPI_By_Factory(fromDate As Date, toDate As Date, Factory As String, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Employee_KPI_By_Factory", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_Employee_KPI(periodYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function

    Public Function Dashboard_Employee_KPI_Drilldown(fromDate As Date, toDate As Date, Factory As String, EmployeeNo As String, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@EmployeeNo", EmployeeNo))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Employee_KPI_DrillDown", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_Employee_KPI_Drilldown(fromDate As DateTime, toDate As DateTime, Factory As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function

    Public Function Dashboard_RE_WO_6Month(docType As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Select Case docType
                Case 1 ''maintenance work orders
                    dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WO_6Month", Nothing, "sp")
                Case 2 ''request work orders
                    dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_RE_6Month", Nothing, "sp")
            End Select

        Catch ex As Exception
            strError = String.Format("[Action= Dashboard_WorkOrder(docType As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_RE_WO_6Month_By_Factory(Factory As String, DocumentType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@DocumentType", DocumentType))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WO_6Month_By_Factory", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action= Dashboard_RE_WO_6Month_By_Factory(Factory As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_RE_WO_6Month_Drilldown(Factory As String, fromDate As DateTime, toDate As DateTime, status As Integer, DocumentType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            If status > 0 Then
                lstPara.Add(New SqlParameter("@Status", status))
            Else
                lstPara.Add(New SqlParameter("@Status", DBNull.Value))
            End If

            If DocumentType <> "" Then
                lstPara.Add(New SqlParameter("@DocumentType", DocumentType))
            Else
                lstPara.Add(New SqlParameter("@DocumentType", DBNull.Value))
            End If

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WO_6Month_Drilldown", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(fromDate As DateTime, toDate As DateTime, status As Integer, workOrderNo As Integer, equipCode As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_MaintenanceNotification(fromDate As Date, toDate As Date, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_MaintenanceNotification", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action= Dashboard_MaintenanceNotification(fromDate As Date, toDate As Date, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function

    Public Function Dashboard_MaintenanceNotification_By_Factory(Factory As String, fromDate As Date, toDate As Date, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_MaintenanceNotification_By_Factory", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_MaintenanceNotification_By_Factory(Factory As String, fromDate As Date, toDate As Date, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function

    Public Function Dashboard_MaintenanceNotification_Drilldown(Factory As String, Type As Integer, fromDate As Date, toDate As Date, ByRef strError As String) As DataTable

        Dim tblSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Type", Type))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            tblSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_MaintenanceNotification_Drilldown", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_MaintenanceNotification_Drilldown(Factory As String, fromDate As Date, toDate As Date, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tblSource
    End Function

    Public Function Dashboard_CW_Cost(iYear As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Year", iYear))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Cost", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Cost(iYear1 As Integer, iYear2 As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Cost_By_Factory(Factory As String, iYear As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Year", iYear))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Cost_By_Factory", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Cost_By_Factory(Factory As String, iYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Cost_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Year", iYear))
            lstPara.Add(New SqlParameter("@Month", Month))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Cost_Drilldown", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_DownTimeInFlowchart(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Dim datasource As DataTable = Nothing
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            datasource = MyBase.ExecuteSelectQuery("usp_cw_Dashboard_DownTimeInMonth", lstPara, "sp")

        Catch ex As System.Exception
            strError = String.Format("[Action=Dashboard_EquipmentTotalRuntime(fromDate As DateTime, toDate As DateTime, ByRef runtime As Decimal, downtime As Decimal, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return datasource

    End Function

    Public Function Dashboard_CW_Receive(iYear As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Year", iYear))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Receive", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Receive(iYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Receive_By_Factory(Factory As String, iYear As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Year", iYear))
            lstPara.Add(New SqlParameter("@Factory", Factory))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Receive_By_Factory", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Receive_By_Factory(Factory As String, iYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Receive_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Year", iYear))
            lstPara.Add(New SqlParameter("@Month", Month))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Receive_Drilldown", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Receive_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Delivery(iYear As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Year", iYear))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Delivery", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Cost(iYear1 As Integer, iYear2 As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Delivery_By_Factory(Factory As String, iYear As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Year", iYear))
            lstPara.Add(New SqlParameter("@Factory", Factory))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Delivery_By_Factory", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Delivery_By_Factory(Factory As String, iYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_Delivery_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Year", iYear))
            lstPara.Add(New SqlParameter("@Month", Month))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Delivery_Drilldown", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_Delivery_Drilldown(Factory As String, iYear As Integer, Month As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Sub Dashboard_WorkOrdersCompleteByRM(fromDate As DateTime, toDate As DateTime, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)

        Try
            Dim ds As New DataSet
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            ds = MyBase.ExecuteQueryReturnDataSet("usp_CW_Dashboard_RequestMaintenance_Status", lstPara, "sp")
            If ds.Tables.Count = 2 Then
                completeRequest = Untils.Null2ZeroInt(ds.Tables(0)(0)("QtyComplete"))
                totalRequest = Untils.Null2ZeroInt(ds.Tables(1)(0)("TotalQty"))
            End If

        Catch ex As Exception
            strError = String.Format("[Action=(fromDate As DateTime, toDate As DateTime, ByRef totalMaintenanceWO As Integer, ByRef completeMaintenaceWO As Integer, ByRef totalRequest As Integer, ByRef completeRequest As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub

    Public Function GetListTaskByEmployee(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_GetListTaskByEmployee", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetListMaintenanceNotification(fromDate As DateTime, toDate As DateTime, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListMaintenancePlanByEachMonth(Factory As String, Year As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        strError = ""
        Try
            strSQL = "usp_Report_MaintenancePlanByEachMonth"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Year", Year))
            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= GetListMaintenancePlanByEachMonth(EquipName As String, Year As Date, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListTicketByWO(Factory As String, WorkOrderNo As Integer, ByRef strError As String) As DataRow
        Dim Row As DataRow = Nothing
        Try
            Dim dataSource As New DataTable
            strSQL = "usp_CW_GetListWOTicketByWO"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@WorkOrderNo", WorkOrderNo))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "sp")
            If dataSource.Rows.Count > 0 Then
                Row = dataSource.Rows(0)
            End If
        Catch ex As Exception
            strError = String.Format("[Action= GetListTicketByWO(WorkOrderNo As Integer,ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return Row
    End Function

    Public Function GetEquipCodeByEquipId(Factory As String, EquipId As String, ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT TOP 1 Code FROM CwEquipment WHERE EquipId=@EquipId AND PlantId=@Factory"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@EquipId", EquipId))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetEquipIdByEquipCode(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetEquipIdByEquipCode(Factory As String, Code As String, ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            strSQL = "SELECT TOP 1 EquipId FROM CwEquipment WHERE Code=@Code AND PlantId=@Factory"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Code", Code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetEquipIdByEquipCode(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetExtEquipIDByEquipId(Factory As String, Code As Integer, ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            strSQL = "SELECT TOP 1 ExtEquipID FROM CwEquipment WHERE EquipId=@Code AND PlantId=@Factory"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Code", Code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetEquipIdByEquipCode(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetlistLotoByDocEntry(Factory As String, DocEntry As Integer, DocType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", DocEntry))
            lstPara.Add(New SqlParameter("@DocType", DocType))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            dataSource = MyBase.ExecuteSelectQuery("usp_Cw_GetLOTObyDocEntry", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=GetlistLotoByDocEntry(DocEntry As Integer, DocType As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetListElement(Factory As String, equipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Equipment_GetListElement", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetListElement(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListEmployee(Factory As String, WorkOrderNo As Integer, docType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", WorkOrderNo))
            lstPara.Add(New SqlParameter("@DocType", docType))
            lstPara.Add(New SqlParameter("@Factory", Factory))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_TicketEmployee_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= GetList(ticketID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListItem(Factory As String, WorkOrderNo As Integer, docType As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", WorkOrderNo))
            lstPara.Add(New SqlParameter("@DocType", docType))
            lstPara.Add(New SqlParameter("@Factory", Factory))

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_TicketItem_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= GetList(ticketID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListWODetail(Factory As String, workOrderNo As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@WorkOrderNo", workOrderNo))

            dataSource = MyBase.ExecuteSelectQuery("usp_CWWODetail_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(workOrderNo As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListMaintenanceWorkOrder(Factory As String, WorkOrderNo As Integer, ByRef strError As String) As DataRow
        Dim Row As DataRow = Nothing
        Try
            Dim dataSource As New DataTable
            strSQL = "usp_CW_MaintenanceWO"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@WorkOrderNo", WorkOrderNo))
            lstPara.Add(New SqlParameter("@Factory", Factory))
            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "sp")
            If dataSource.Rows.Count > 0 Then
                Row = dataSource.Rows(0)
            End If
        Catch ex As Exception
            strError = String.Format("[Action= GetListTicketByWO(WorkOrderNo As Integer,ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return Row
    End Function

    Public Function Dashboard_CW_EquipmentRuntime(Factory As String, Shift As String, fromDate As Date, toDate As Date, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Shift", Shift))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_EquipRuntime", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_EquipmentRuntim(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_EquipmentRuntim_ByEquipID(Factory As String, Shift As String, fromDate As Date, toDate As Date, EquipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Shift", Shift))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@EquipID", EquipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_EquipRuntime_ByEquipID", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_EquipmentRuntim_ByMonth(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_EquipmentRuntimeDetail(Factory As String, Shift As String, fromDate As Date, toDate As Date, scadaEquipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Shift", Shift))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@ExtEquipId", scadaEquipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Runtime_GetDataByMonth", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_EquipmentRuntimeDetail_ByMonth(iMonth As Integer, iYear As Integer, scadaEquipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetListRequestOrderHistoryByEquimentID(Factory As String, fromDate As Date, toDate As Date, equipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_GetListRequestOrderHistory_ByEquipID", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetHistoryByEquimentID(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListMaintenanceOrderHistoryByEquimentID(Factory As String, fromDate As Date, toDate As Date, equipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_GetListMaintenanceOrderHistory_ByEquipID", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetHistoryByEquimentID(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_EquipmentRuntime_ByDay(Factory As String, Shift As String, fromDate As Date, toDate As Date, EquipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Factory", Factory))
            lstPara.Add(New SqlParameter("@Shift", Shift))
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))
            lstPara.Add(New SqlParameter("@EquipID", EquipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_EquipRuntime_ByDay", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_EquipmentRuntim_ByDay(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
End Class
