Imports System
Imports System.Data
Imports DevExpress.XtraCharts
Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Utils
Imports Controller
Imports coreBase
Imports DevExpress.XtraGauges.Core.Model
Imports DevExpress.XtraGauges.Win
Imports DevExpress.XtraGauges.Base
Imports DevExpress.XtraGauges.Win.Base
Imports DevExpress.XtraEditors.Controls

Public Class frmDashboard_Cwork
    Dim tblSource As New DataTable
    Dim tblFactory As New DataTable
    Dim tblEmployeeKPI As New DataTable
    Dim flagForm As Boolean = False
    Dim flag As Boolean = False
    Dim tblStatus As New DataTable
    Dim isShow As Int16 = 0
    Dim fromDate As Date = Nothing
    Dim toDate As Date = Nothing
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
        Me.LabelControl6.Text = String.Format("Year: {0}", Now.Year)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            Dim toDate As DateTime = Now.Date
            Dim fromDate As DateTime = toDate.AddMonths(-1)
            CodeUnit.InitDateEdit(dtpFFRuntime_FromDate, coreBase.Components.GetBeginOfMonth(), False)
            CodeUnit.InitDateEdit(dtpFFRuntime_ToDate, coreBase.Components.GetEndOfMonth(), False)
            CodeUnit.InitDateEdit(dtpFromDate_RE_WO_Status, coreBase.Components.GetBeginOfMonth(), False)
            CodeUnit.InitDateEdit(dtpToDate_RE_WO_Status, coreBase.Components.GetEndOfMonth(), False)
            CodeUnit.InitDateEdit(dtpFromDate_WO_Ontime, coreBase.Components.GetBeginOfMonth(), False)
            CodeUnit.InitDateEdit(dtpToDate_WO_Ontime, coreBase.Components.GetEndOfMonth(), False)
            CodeUnit.InitDateEdit(dtpFromDate_KPI, coreBase.Components.GetBeginOfMonth(), False)
            CodeUnit.InitDateEdit(dtpToDate_KPI, coreBase.Components.GetEndOfMonth(), False)
            tblFactory = CWFactoryCtrl.GetListFactory(GlobalData.STRERROR)
            tblStatus = CWStatusCtrl.GetListStatus_Ticket(GlobalData.STRERROR)

            For i As Integer = 2000 To 2050
                Me.cmbCost.Properties.Items.Add(i)
                Me.cmbYear_Receice_Delivery.Properties.Items.Add(i)
            Next
            Me.cmbCost.EditValue = Now.Year
            Me.cmbYear_Receice_Delivery.EditValue = Now.Year

            InitDashboard()
            'Event - MaintenanceWO
            AddHandler Me.dtpFromDate_RE_WO_Status.EditValueChanged, AddressOf cmbWO_RE_EditValueChanged
            AddHandler Me.dtpToDate_RE_WO_Status.EditValueChanged, AddressOf cmbWO_RE_EditValueChanged
            AddHandler Me.barChart_RE_WO_Status.ObjectSelected, AddressOf barChart_RE_WO_Status_ObjectSelected
            AddHandler Me.barChart_RE_WO_Status.ObjectHotTracked, AddressOf barChart_RE_WO_Status_ObjectHotTracked

            'Event  -  Maintenance works orders complete on time
            AddHandler Me.dtpFromDate_WO_Ontime.EditValueChanged, AddressOf Event_MaintenanceWO_EditValueChanged
            AddHandler Me.dtpToDate_WO_Ontime.EditValueChanged, AddressOf Event_MaintenanceWO_EditValueChanged
            AddHandler Me.chartDoughnut_WO_Ontime.ObjectSelected, AddressOf chartDoughnut_WO_Ontime_ObjectSelected
            AddHandler Me.chartDoughnut_WO_Ontime.ObjectHotTracked, AddressOf chartDoughnut_WO_Ontime_ObjectHotTracked

            'Event - Employee KPI
            AddHandler Me.dtpFromDate_KPI.EditValueChanged, AddressOf cmbFF_Employee_KPI_EditValueChanged
            AddHandler Me.dtpToDate_KPI.EditValueChanged, AddressOf cmbFF_Employee_KPI_EditValueChanged
            AddHandler Me.barChartEmployeeKPI.ObjectSelected, AddressOf barChartEmployeeKPI_ObjectSelected
            AddHandler Me.barChartEmployeeKPI.ObjectHotTracked, AddressOf barChartEmployeeKPI_ObjectHotTracked

            'Event - Maintenance/request work orders last 06 month
            AddHandler Me.rd_RE_WO_6Month.EditValueChanged, AddressOf rd_RE_WO_6Month_EditValueChanged
            AddHandler Me.barChart_RE_WO_6Month.ObjectSelected, AddressOf barChart_RE_WO_6Month_ObjectSelected
            AddHandler Me.barChart_RE_WO_6Month.ObjectHotTracked, AddressOf barChart_RE_WO_6Month_ObjectHotTracked

            'Event - MaintenanceNotification
            AddHandler Me.txtNumberWeek.EditValueChanged, AddressOf cmbFF_MaintenanceNotification_EditValueChanged
            AddHandler Me.barChartMaintenanceNotification.ObjectSelected, AddressOf barChartMaintenanceNotification_ObjectSelected
            AddHandler Me.barChartMaintenanceNotification.ObjectHotTracked, AddressOf barChartMaintenanceNotification_ObjectHotTracked

            'Event - Cost
            AddHandler Me.cmbCost.EditValueChanged, AddressOf Event_Cost_EditValueChanged
            AddHandler Me.lineChartCost.ObjectSelected, AddressOf lineChartCost_ObjectSelected
            AddHandler Me.lineChartCost.ObjectHotTracked, AddressOf lineChartCost_ObjectHotTracked

            'Event receive and delivery
            AddHandler Me.cmbYear_Receice_Delivery.EditValueChanged, AddressOf Event_Receive_EditValueChanged
            AddHandler Me.rd_Receice_Delivery.SelectedIndexChanged, AddressOf Event_Receive_EditValueChanged
            AddHandler Me.lineReceiveDelivery.ObjectSelected, AddressOf lineChartReceiveDelivery_ObjectSelected

            'Event  -  Equipment Runtime and Downtime
            AddHandler Me.dtpFFRuntime_FromDate.EditValueChanged, AddressOf Event_EquipmentRuntime_EditValueChanged
            AddHandler Me.dtpFFRuntime_ToDate.EditValueChanged, AddressOf Event_EquipmentRuntime_EditValueChanged
            AddHandler Me.doughnutChartRuntimeEquip.ObjectSelected, AddressOf doughnutChartRuntimeEquip_ObjectSelected

        Catch ex As Exception

        Finally
            Untils.CloseWaitDialog()
        End Try

    End Sub

    Private Sub InitDashboard()
        Try
            Threading.Thread.Sleep(100)
            Chart_RE_WO_Status()
            DoughnutChart_WO_CompleteOnTime()
            BarChart_Employee_KPI()
            Chart_RE_WO_6Month()
            BarChart_Dashboard_MaintenanceNotification()
            LineChart_Cost()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub RefreshData()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            InitDashboard()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub frmDashboard_Cwork_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        barChart_RE_WO_6Month.Animate()
    End Sub

    Private Sub frmDashboard_Cwork_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        If Me.flag = False Then
            Me.flag = True
        Else
            Me.RefreshData()
        End If
    End Sub

#Region "barChart_RE_WO_Status"
    Private Sub Chart_RE_WO_Status()
        Try
            GlobalData.STRERROR = ""
            Dim tblChart As New DataTable

            Dim fromDate As Date = Convert.ToDateTime(dtpFromDate_RE_WO_Status.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(dtpToDate_RE_WO_Status.EditValue).Date
            tblChart = PlantCtrl.Dashboard_RE_WO_Status(fromDate, toDate, GlobalData.STRERROR)
            Dashboard.StackedBarChart_2D(Me.barChart_RE_WO_Status, "", tblChart, True, False, 1)

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbWO_RE_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            Chart_RE_WO_Status()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Shared Sub barChart_RE_WO_Status_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        'toolTip = New ToolTipController()
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub

    Private Sub barChart_RE_WO_Status_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()

                If pointNo.Length <= 0 Then Return

                Dim fromDate As Date = Convert.ToDateTime(dtpFromDate_RE_WO_Status.EditValue).Date
                Dim toDate As Date = Convert.ToDateTime(dtpToDate_RE_WO_Status.EditValue).Date
                Dim factory As String = point.Argument.ToString

                frmDashboard_Drilldown_RE_WO.INPUT_POINTNO = pointNo
                frmDashboard_Drilldown_RE_WO.INPUT_POINTNO_NAME = factory
                frmDashboard_Drilldown_RE_WO.INPUT_FROM_DATE = fromDate
                frmDashboard_Drilldown_RE_WO.INPUT_TO_DATE = toDate
                Dim dlg As New frmDashboard_Drilldown_RE_WO
                dlg.ShowDialog()
            End If
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "DoughnutChart WO Complete OnTime"
    Private Sub DoughnutChart_WO_CompleteOnTime()
        Try
            'CharDougnutBar
            Dim tblChart As New DataTable
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(dtpFromDate_WO_Ontime.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(dtpToDate_WO_Ontime.EditValue).Date
            tblChart = PlantCtrl.Dashboard_WO_Ontime(fromDate, toDate, GlobalData.STRERROR)
            Dashboard.DoughnutChart_2D(chartDoughnut_WO_Ontime, "", tblChart, True, True)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Event_MaintenanceWO_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            DoughnutChart_WO_CompleteOnTime()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Shared Sub chartDoughnut_WO_Ontime_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        'toolTip = New ToolTipController()
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub

    Private Sub chartDoughnut_WO_Ontime_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()

                If pointNo.Length <= 0 Then Return
                Dim fromDate As Date = Convert.ToDateTime(dtpFromDate_WO_Ontime.EditValue).Date
                Dim toDate As Date = Convert.ToDateTime(dtpToDate_WO_Ontime.EditValue).Date
                Dim factory As String = point.Argument.ToString

                frmDashboard_Drilldown_WO_Ontime.INPUT_POINTNO = pointNo
                frmDashboard_Drilldown_WO_Ontime.INPUT_POINTNO_NAME = factory
                frmDashboard_Drilldown_WO_Ontime.INPUT_FROM_DATE = fromDate
                frmDashboard_Drilldown_WO_Ontime.INPUT_TO_DATE = toDate
                Dim dlg As New frmDashboard_Drilldown_WO_Ontime
                dlg.ShowDialog()
            End If
        Catch ex As Exception

        End Try
    End Sub

#End Region

#Region "Employee KPI"
    Private Sub BarChart_Employee_KPI()
        Try
            GlobalData.STRERROR = ""
            Dim tblChart As New DataTable

            Dim fromDate As Date = Convert.ToDateTime(dtpFromDate_KPI.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(dtpToDate_KPI.EditValue).Date
            tblChart = PlantCtrl.Dashboard_Employee_KPI(fromDate, toDate, GlobalData.STRERROR)
            Dashboard.StackedBarChart_2D(Me.barChartEmployeeKPI, "", tblChart, True, True, 0)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbFF_Employee_KPI_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            BarChart_Employee_KPI()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Shared Sub barChartEmployeeKPI_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        'toolTip = New ToolTipController()
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub

    Private Sub barChartEmployeeKPI_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()

                If pointNo.Length <= 0 Then Return
                Dim fromDate As Date = Convert.ToDateTime(dtpFromDate_KPI.EditValue).Date
                Dim toDate As Date = Convert.ToDateTime(dtpToDate_KPI.EditValue).Date
                Dim employeeName As String = point.Argument.ToString
                frmDashboard_Drilldown_EmployeeKPI.INPUT_POINTNO = pointNo
                frmDashboard_Drilldown_EmployeeKPI.INPUT_POINTNO_NAME = employeeName
                frmDashboard_Drilldown_EmployeeKPI.INPUT_FROM_DATE = fromDate
                frmDashboard_Drilldown_EmployeeKPI.INPUT_TO_DATE = toDate
                Dim dlg As New frmDashboard_Drilldown_EmployeeKPI
                dlg.ShowDialog()
            End If
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "RE && WO 6Month"
    Private Sub Chart_RE_WO_6Month()
        Try
            If GlobalData.LANGUAGE = "VN" Then
                GroupControl1.Text = "Công việc BTBD theo trạng thái - 06 tháng qua"
            Else
                GroupControl1.Text = "Maintenance work by status - last 6 months"
            End If
            Dim tblChart As New DataTable
            Dim docType As Integer = 1
            Select Case Untils.Null2ZeroInt(rd_RE_WO_6Month.EditValue)
                Case 1 'maintenance work order
                    docType = 1
                Case 2 'request work order
                    docType = 2
            End Select
            tblChart = PlantCtrl.Dashboard_RE_WO_6Month(docType, GlobalData.STRERROR)
            Dashboard.BarChart_2D(Me.barChart_RE_WO_6Month, "", tblChart, True, False, 1)
        Catch ex As Exception

        End Try
    End Sub

    Private Shared Sub barChart_RE_WO_6Month_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        'toolTip = New ToolTipController()
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub

    Private Sub barChart_RE_WO_6Month_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()

                If pointNo.Length <= 0 Then Return
                Dim splitData As String() = pointNo.Split("/")

                If splitData.Length <> 2 Then Return
                Dim fromDate As DateTime = New Date(Untils.Null2ZeroInt(splitData(1)), Untils.Null2ZeroInt(splitData(0)), 1)
                Dim toDate As DateTime = Nothing
                If Untils.Null2ZeroInt(splitData(1)) <> Year(Now) Then
                    toDate = New Date(Untils.Null2ZeroInt(splitData(1)) + 1, 1, 1).AddDays(-1)
                Else
                    toDate = New Date(Untils.Null2ZeroInt(splitData(1)), Untils.Null2ZeroInt(splitData(0)) + 1, 1).AddDays(-1)
                End If
                Dim factory As String = seriesSelect.Name
                Dim point_No As String = Untils.Null2Empty(seriesSelect.Tag)

                If rd_RE_WO_6Month.SelectedIndex = 1 Then
                    frmDashboard_Drilldown_RE_6Month.INPUT_POINTNO = point_No
                    frmDashboard_Drilldown_RE_6Month.INPUT_POINTNO_NAME = factory
                    frmDashboard_Drilldown_RE_6Month.INPUT_FROM_DATE = fromDate
                    frmDashboard_Drilldown_RE_6Month.INPUT_TO_DATE = toDate
                    frmDashboard_Drilldown_RE_6Month.DocumentType = "RE"
                    Dim dlg As New frmDashboard_Drilldown_RE_6Month
                    'Select Case point.o
                    ' dlg.cmbFFStatus.EditValue = Status
                    dlg.ShowDialog()
                Else
                    frmDashboard_Drilldown_WO_6Month.INPUT_POINTNO = point_No
                    frmDashboard_Drilldown_WO_6Month.INPUT_POINTNO_NAME = factory
                    frmDashboard_Drilldown_WO_6Month.INPUT_FROM_DATE = fromDate
                    frmDashboard_Drilldown_WO_6Month.INPUT_TO_DATE = toDate
                    frmDashboard_Drilldown_WO_6Month.DocumentType = "WO"
                    Dim dlg As New frmDashboard_Drilldown_WO_6Month
                    'Select Case point.o
                    'dlg.cmbFFStatus.EditValue = Status
                    dlg.ShowDialog()
                    isShow = 1
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub rd_RE_WO_6Month_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rd_RE_WO_6Month.SelectedIndexChanged
        Try
            Dim docType As Integer = Untils.Null2ZeroInt(rd_RE_WO_6Month.EditValue)

            Select Case docType
                Case 1
                    If GlobalData.LANGUAGE = "VN" Then
                        GroupControl1.Text = "Công việc BTBD theo trạng thái - 06 tháng qua"
                    Else
                        GroupControl1.Text = "Maintenance work by status - last 6 months"
                    End If
                Case 2
                    If GlobalData.LANGUAGE = "VN" Then
                        GroupControl1.Text = "Phiếu sử lý sự cố theo trạng thái - 06 tháng qua"
                    Else
                        GroupControl1.Text = "Request work by status - last 6 months"
                    End If
            End Select

        Catch ex As Exception

        End Try
    End Sub

    Private Sub rd_RE_WO_6Month_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            Chart_RE_WO_6Month()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
#End Region

#Region "Grid Preventative Maintenance"
    Private Sub BarChart_Dashboard_MaintenanceNotification()
        Try
            GlobalData.STRERROR = ""
            Dim tblChart As New DataTable

            fromDate = New Date(Untils.Null2ZeroInt(Year(Now)), 1, 1)
            toDate = Now.AddDays(Untils.Null2ZeroInt(txtNumberWeek.EditValue))

            tblChart = PlantCtrl.Dashboard_MaintenanceNotification(fromDate, toDate, GlobalData.STRERROR)
            Dashboard.StackedBarChart_2D(Me.barChartMaintenanceNotification, "", tblChart, True, False, 1)
        Catch ex As Exception

        End Try
    End Sub

    Private Shared Sub barChartMaintenanceNotification_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        'toolTip = New ToolTipController()
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub

    Private Sub barChartMaintenanceNotification_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()
                If pointNo.Length <= 0 Then Return
                Dim factory As String = point.Argument
                Dim _days As Integer = Untils.Null2ZeroInt(txtNumberWeek.Text)

                frmDashboard_Drilldown_MaintenanceNotification.INPUT_DAYS = _days
                frmDashboard_Drilldown_MaintenanceNotification.INPUT_POINTNO = pointNo
                frmDashboard_Drilldown_MaintenanceNotification.INPUT_POINTNO_NAME = factory
                frmDashboard_Drilldown_MaintenanceNotification.INPUT_FROM_DATE = fromDate
                frmDashboard_Drilldown_MaintenanceNotification.INPUT_TO_DATE = toDate
                Dim dlg As New frmDashboard_Drilldown_MaintenanceNotification
                dlg.ShowDialog()
            End If
        Catch ex As Exception

        End Try
    End Sub



    Private Sub cmbFF_MaintenanceNotification_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            BarChart_Dashboard_MaintenanceNotification()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
#End Region

#Region "Cost"
    Private Sub LineChart_Cost()
        Try
            GlobalData.STRERROR = ""
            Dim year1 As Integer = 0
            Dim year2 As Integer = Untils.Null2ZeroInt(Me.cmbCost.EditValue)
            Dim tblChart As New DataTable
            tblChart = PlantCtrl.Dashboard_CW_Cost(year2, GlobalData.STRERROR)
            Dashboard.LineChart_2D(Me.lineChartCost, "", tblChart, True, GlobalData.STRERROR)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Event_Cost_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            LineChart_Cost()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub lineChartCost_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()

                If pointNo.Length <= 0 Then Return
                Dim splitData As String() = pointNo.Split("/")
                'If splitData.Length <> 2 Then Return
                Dim fromDate As Integer = 0
                Dim year As Integer = Untils.Null2ZeroInt(cmbCost.EditValue)
                Dim Factory As String = pointNo
                frmDashboard_Drilldown_Cost.INPUT_POINTNO = Untils.Null2Empty(pointNo)
                frmDashboard_Drilldown_Cost.INPUT_YEAR = year
                frmDashboard_Drilldown_Cost.INPUT_POINTNO_NAME = seriesSelect.ToString
                Dim dlg As New frmDashboard_Drilldown_Cost
                dlg.ShowDialog()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Shared Sub lineChartCost_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub
#End Region

#Region "Receive && Delivery"
    Private Sub LineChart_Receive()
        Try
            GlobalData.STRERROR = ""
            Dim year As Integer = Untils.Null2ZeroInt(Me.cmbYear_Receice_Delivery.EditValue)
            Dim tblChart As New DataTable
            tblChart = PlantCtrl.Dashboard_CW_Receive(year, GlobalData.STRERROR)
            Dashboard.LineChart_2D(Me.lineReceiveDelivery, "", tblChart, True, GlobalData.STRERROR)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub LineChart_Delivery()
        Try
            GlobalData.STRERROR = ""
            Dim year As Integer = Untils.Null2ZeroInt(Me.cmbYear_Receice_Delivery.EditValue)
            Dim tblChart As New DataTable
            tblChart = PlantCtrl.Dashboard_CW_Delivery(year, GlobalData.STRERROR)
            Dashboard.LineChart_2D(Me.lineReceiveDelivery, "", tblChart, True, GlobalData.STRERROR)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Event_Receive_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            If rd_Receice_Delivery.SelectedIndex = 0 Then
                LineChart_Receive()
            Else
                LineChart_Delivery()
            End If

        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub lineChartReceiveDelivery_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()

                If pointNo.Length <= 0 Then Return
                Dim splitData As String() = pointNo.Split("/")
                'If splitData.Length <> 2 Then Return
                Dim fromDate As Integer = 0
                Dim year As Integer = Untils.Null2ZeroInt(cmbYear_Receice_Delivery.EditValue)
                Dim Factory As String = pointNo
                If rd_Receice_Delivery.SelectedIndex = 0 Then
                    frmDashboard_Drilldown_Receive.INPUT_POINTNO = Untils.Null2Empty(pointNo)
                    frmDashboard_Drilldown_Receive.INPUT_YEAR = year
                    frmDashboard_Drilldown_Receive.INPUT_POINTNO_NAME = seriesSelect.ToString
                    Dim dlg As New frmDashboard_Drilldown_Receive
                    dlg.ShowDialog()
                Else
                    frmDashboard_Drilldown_Delivery.INPUT_POINTNO = Untils.Null2Empty(pointNo)
                    frmDashboard_Drilldown_Delivery.INPUT_YEAR = year
                    frmDashboard_Drilldown_Delivery.INPUT_POINTNO_NAME = seriesSelect.ToString
                    Dim dlg As New frmDashboard_Drilldown_Delivery
                    dlg.ShowDialog()
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "Equipment Runtime and Downtime"
    Private Sub DoughnutChart_EquipmentRuntime()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As DateTime = Convert.ToDateTime(dtpFFRuntime_FromDate.EditValue)
            Dim toDate As DateTime = Convert.ToDateTime(dtpFFRuntime_ToDate.EditValue)
            Dim tblchart As DataTable = PlantCtrl.Dashboard_DownTimeInFlowchart(fromDate, toDate, GlobalData.STRERROR)
            Dashboard.BarChart_2D(Me.doughnutChartRuntimeEquip, "", tblchart, True, False, 1)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub Event_EquipmentRuntime_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            DoughnutChart_EquipmentRuntime()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub doughnutChartRuntimeEquip_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointNo As String = point.Tag.ToString().Trim()
                Dim series As String = seriesSelect.Name
                Dim fromDate As DateTime = Convert.ToDateTime(dtpFFRuntime_FromDate.EditValue).Date
                Dim toDate As DateTime = Convert.ToDateTime(dtpFFRuntime_ToDate.EditValue).Date


                frmDashboard_RuntimeEquipment.INPUT_FROM_DATE = fromDate
                frmDashboard_RuntimeEquipment.INPUT_TO_DATE = toDate
                frmDashboard_RuntimeEquipment.INPUT_GROUP = pointNo
                frmDashboard_RuntimeEquipment.INPUT_NAME = series
                Dim dlg As New frmDashboard_RuntimeEquipment
                dlg.ShowDialog()

            End If
        Catch ex As Exception

        End Try
    End Sub
#End Region

    Private Sub XtraTabControl1_SelectedPageChanged(sender As Object, e As XtraTab.TabPageChangedEventArgs) Handles XtraTabControl1.SelectedPageChanged
        Select Case e.Page.Name
            Case "xtpCost"
                Try
                    Untils.ShowWaitDialog(Me, "Loading...")
                    LineChart_Cost()
                Catch ex As Exception
                Finally
                    Untils.CloseWaitDialog()
                End Try
            Case "xtpReceiveDelivery"
                Try
                    Untils.ShowWaitDialog(Me, "Loading...")
                    If rd_Receice_Delivery.SelectedIndex = 0 Then
                        LineChart_Receive()
                    Else
                        LineChart_Delivery()
                    End If
                Catch ex As Exception
                Finally
                    Untils.CloseWaitDialog()
                End Try
            Case "xtpRuntime"
                Try
                    Untils.ShowWaitDialog(Me, "Loading...")
                    DoughnutChart_EquipmentRuntime()
                Catch ex As Exception
                Finally
                    Untils.CloseWaitDialog()
                End Try
        End Select
    End Sub

    Private Sub GetDateByFilter(value As String, ByRef fromDate As DateTime, ByRef toDate As DateTime)
        Try
            Select Case value
                Case "Today"
                    fromDate = Now.Date
                    toDate = Now.Date
                Case "This week"
                    Dim monday As DateTime = Today.AddDays((Today.DayOfWeek - DayOfWeek.Monday) * -1)
                    fromDate = monday
                    toDate = monday.AddDays(6)
                Case "This month"
                    fromDate = coreBase.Components.GetBeginOfMonth
                    toDate = coreBase.Components.GetEndOfMonth
                Case "This year"
                    fromDate = New Date(Now.Year, 1, 1)
                    toDate = New Date(Now.Year, 12, 31)
                Case "Yesterday"
                    fromDate = Now.Date.AddDays(-1)
                    toDate = Now.Date.AddDays(-1)
                Case "Last week"
                    Dim lastWeek As DateTime = Now.AddDays(-7).Date
                    Dim monday As DateTime = lastWeek.AddDays((lastWeek.DayOfWeek - DayOfWeek.Monday) * -1)
                    fromDate = monday
                    toDate = monday.AddDays(6)
                Case "Last month"
                    Dim lastMonth As DateTime
                    lastMonth = Now.Date.AddMonths(-1)
                    fromDate = coreBase.Components.GetBeginOfMonth(lastMonth.Year, lastMonth.Month)
                    toDate = coreBase.Components.GetEndOfMonth(lastMonth.Year, lastMonth.Month)
                Case "Last year"
                    fromDate = New Date(Now.Year - 1, 1, 1)
                    toDate = New Date(Now.Year - 1, 12, 31)
                Case "All data"
                    fromDate = New Date(2000, 1, 1)
                    toDate = New Date(2099, 12, 31)
            End Select
        Catch ex As Exception

        End Try
    End Sub

End Class