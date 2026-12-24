Imports DevExpress
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports DevExpress.XtraCharts
Imports DevExpress.XtraEditors.Controls

Public Class frmCW_RuntimeEquipment
    Dim tblSource As New DataTable
    Dim tblFactory As New DataTable
    Dim tblElement As New DataTable
    Dim tblMaintenance As New DataTable
    Dim tblStatus As New DataTable
    Dim equipId As Integer = 0
    Dim equipCode As String = ""
    Dim factory As String = ""
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            CodeUnit.InitDateEdit(dtpFFFromDate, coreBase.Components.GetBeginOfMonth(), False)
            CodeUnit.InitDateEdit(dtpFFToDate, coreBase.Components.GetEndOfMonth(), False)
            tblFactory = CWFactoryCtrl.GetListFactory(GlobalData.STRERROR)
            Me.cmbFactory.Properties.DataSource = tblFactory
            Me.cmbFactory.Properties.NullText = ""
            Me.cmbFactory.Properties.ValueMember = "Code"
            Me.cmbFactory.Properties.DisplayMember = "Name"
            Me.cmbFactory.Properties.ShowHeader = False
            Me.cmbFactory.Properties.ForceInitialize()
            Me.cmbFactory.Properties.PopulateColumns()
            Me.cmbFactory.Properties.Columns("Code").Visible = False
            Me.cmbFactory.EditValue = "YG1"
            tblStatus = CWStatusCtrl.GetListStatus_Ticket(GlobalData.STRERROR)
            BarChartEquipmentRuntime()
            InitEventFilter()
            AddHandler barChartRuntime.ObjectSelected, AddressOf barChartRuntime_ObjectSelected
            AddHandler barChartRuntimeDetail.ObjectSelected, AddressOf barChartRuntimeDetail_ObjectSelected
            AddHandler barChartRuntimeDetailByDay.ObjectSelected, AddressOf barChartRuntimeDetailsByDay_ObjectSelected
            Untils.ChangeLanguage(Me)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub InitEventFilter()
        Try
            AddHandler Me.dtpFFFromDate.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.dtpFFToDate.EditValueChanged, AddressOf FilterData_EditValue
            'AddHandler Me.cmbFFStatus.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.cmbFactory.EditValueChanged, AddressOf FilterData_EditValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        BarChartEquipmentRuntime()
    End Sub

    Private Sub BarChartEquipmentRuntime()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(Me.dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(Me.dtpFFToDate.EditValue).Date
            factory = Untils.Null2Empty(cmbFactory.EditValue)
            Dim Shift As String = "All"
            'Select Case Me.cmbFFStatus.Text
            '    Case "All"
            '        Shift = ""
            '    Case "Ca 1"
            '        Shift = "1"
            '    Case Else
            '        Shift = "2"
            'End Select
            Dim tblChart As New DataTable
            tblChart = PlantCtrl.Dashboard_CW_EquipmentRuntime(factory, Shift, fromDate, toDate, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            If GlobalData.LANGUAGE = "VN" Then
                Dashboard.StackedBarChart_2D(Me.barChartRuntime, "Biểu đồ thời gian chạy máy", tblChart, True, False, 2)
            Else
                Dashboard.StackedBarChart_2D(Me.barChartRuntime, "Machine running time chart", tblChart, True, False, 2)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub barChartRuntime_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return
                Dim splitData As String() = point.Argument.Split("-")

                equipCode = Untils.Null2Empty(splitData(0))
                factory = Untils.Null2Empty(splitData(1))
                equipId = Untils.Null2ZeroInt(point.Tag.ToString().Trim())

                BarChartEquipmentRuntimeByEquipId()
                BarChartEquipmentRuntimeDetailByDay()
                InitGridListRequestHistory()
                InitGridListMaintenanceHistory()
                If GlobalData.LANGUAGE = "VN" Then
                    xtpDetail.Text = String.Format("Chi tiết thời gian chạy máy của thiết bị {0} - {1}", equipCode, factory)
                    xtpRE.Text = String.Format("Lịch sử sửa chữa của thiết bị {0} - {1}", equipCode, factory)
                    xtpWO.Text = String.Format("Lịch sử BTBD của thiết bị {0} - {1}", equipCode, factory)
                Else
                    xtpDetail.Text = String.Format("Detailed running time of equipment {0} - {1}", equipCode, factory)
                    xtpRE.Text = String.Format("Equipment repair history {0} - {1}", equipCode, factory)
                    xtpWO.Text = String.Format("Maintenance history of equipment {0} - {1}", equipCode, factory)
                End If
                Untils.ChangeLanguage(Me)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BarChartEquipmentRuntimeByEquipId()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(Me.dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(Me.dtpFFToDate.EditValue).Date
            Dim Shift As String = "All"
            'Select Case Me.cmbFFStatus.Text
            '    Case "All"
            '        Shift = ""
            '    Case "Ca 1"
            '        Shift = "1"
            '    Case Else
            '        Shift = "2"
            'End Select
            Dim tblChart As New DataTable
            tblChart = PlantCtrl.Dashboard_CW_EquipmentRuntim_ByEquipID(factory, Shift, fromDate, toDate, equipId, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            If GlobalData.LANGUAGE = "VN" Then
                GroupControl5.Text = String.Format("Biểu đồ của thiết bị {0} - {1}", equipCode, factory)
                Dashboard.StackedBarChart_2D(Me.barChartRuntimeDetail, String.Format("Biểu đồ của thiết bị {0} - {1}", equipCode, factory), tblChart, True, False, 2)
            Else
                GroupControl5.Text = String.Format("Equipment chart {0} - {1}", equipCode, factory)
                Dashboard.StackedBarChart_2D(Me.barChartRuntimeDetail, String.Format("Equipment chart {0} - {1}", equipCode, factory), tblChart, True, False, 2)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub barChartRuntimeDetail_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return
                equipId = Untils.Null2ZeroInt(point.Tag.ToString().Trim())
                equipCode = point.Argument
                BarChartEquipmentRuntimeDetailByDay()
            End If
        Catch ex As Exception

        End Try
    End Sub


#Region "Runtime detail"

    Private Sub BarChartEquipmentRuntimeDetailByDay()
        Try
            Dim fromDate As Date = Convert.ToDateTime(Me.dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(Me.dtpFFToDate.EditValue).Date
            Dim Shift As String = "All"
            'Select Case Me.cmbFFStatus.Text
            '    Case "All"
            '        Shift = ""
            '    Case "Shift 1"
            '        Shift = "1"
            '    Case Else
            '        Shift = "2"
            'End Select
            Dim tblChart As New DataTable
            Dim scadaEquipID As Integer = PlantCtrl.GetExtEquipIDByEquipId(factory, equipId, GlobalData.STRERROR)
            tblChart = PlantCtrl.Dashboard_CW_EquipmentRuntime_ByDay(factory, Shift, fromDate, toDate, scadaEquipID, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Dashboard.StackedBarChart_2D(Me.barChartRuntimeDetailByDay, String.Format("Equipment chart by day {0} - {1}", equipCode, factory), tblChart, True, False, 2)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub barChartRuntimeDetailsByDay_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return

                Dim pointName As String = point.Tag.ToString().Trim()

                ''Dim docType As Integer = Untils.Null2ZeroInt(seriesSelect.Tag) '20: nhập thành phẩm; -20: xuất bán thành phẩm
                If pointName.Length <= 0 Then Return
                Dim splitData As String() = pointName.Split("/")

                Dim scadaEquipID As Integer = Untils.Null2ZeroInt(Me.view.GetFocusedRowCellValue("ExtEquipID"))
                If splitData.Length <> 3 Then Return
                Dim fromDate As Date = New Date(Untils.Null2ZeroInt(splitData(2)), Untils.Null2ZeroInt(splitData(1)), Untils.Null2ZeroInt(splitData(0)))
                Dim toDate As Date = fromDate
                Dim Shift As String = ""
                'Select Case Me.cmbFFStatus.Text
                '    Case "All"
                '        Shift = ""
                '    Case "Ca 1"
                '        Shift = "1"
                '    Case Else
                '        Shift = "2"
                'End Select
                InitGridListRuntimeDetail(fromDate, toDate)
                view.ViewCaption = String.Format("Runtime by date {0:dd/MM/yyyy} equipment {1} - {2}", fromDate, equipCode, factory)
                Untils.ChangeLanguage(Me)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub InitGridListRuntimeDetail(fromDate As Date, toDate As Date)
        Try
            GlobalData.STRERROR = ""
            GetListRuntimeDetail(fromDate, toDate)
            Me.view.Columns("ShiftDate").Group()
            Me.view.Columns("Shift").Group()
            Me.view.Columns("ShiftDate").Caption = "Work Date"
            Me.view.Columns("Shift").Caption = "Shift"
            Me.view.Columns("ShiftDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("TotalRunTime").Caption = "Runtime (Hours)"
            Me.view.Columns("TotalStopTime").Caption = "Stoptime (Hours)"
            Me.view.Columns("NumberStartTimes").Caption = "Numbers Of Restart (Times)"
            Untils.SetGridColumnIsNumber(Me.view.Columns("NumberStartTimes"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("TotalRunTime"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("TotalStopTime"), True)
            Me.view.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.IndicatorWidth = 30
            Me.view.OptionsBehavior.ReadOnly = True
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
            Me.view.ExpandAllGroups()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub GetListRuntimeDetail(fromDate As Date, toDate As Date)
        Try
            GlobalData.STRERROR = ""
            'Dim fromDate As Date = Convert.ToDateTime(dtpFFFromDate.EditValue).Date
            'Dim toDate As Date = Convert.ToDateTime(dtpFFToDate.EditValue).Date
            Dim scadaEquipID As Integer = PlantCtrl.GetExtEquipIDByEquipId(factory, equipId, GlobalData.STRERROR)
            Dim dataSource As DataTable = PlantCtrl.Dashboard_CW_EquipmentRuntimeDetail(factory, "", fromDate, toDate, scadaEquipID, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            Me.grid.DataSource = dataSource
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "Request History"
    Private Sub InitGridListRequestHistory()
        Try
            GetListRequestHistory()
            Me.viewRequest.Columns("DocumentType").Visible = False
            Me.viewRequest.Columns("WorkTime").Visible = False
            Me.viewRequest.Columns("EstTime").Visible = False
            Me.viewRequest.Columns("StopEquipment").Visible = False
            Me.viewRequest.Columns("PathPicture").Visible = False
            Me.viewRequest.Columns("StartDate").Visible = False
            Me.viewRequest.Columns("EndDate").Visible = False
            Me.viewRequest.Columns("PathSign").Visible = False
            Me.viewRequest.Columns("Cost").Visible = False
            Me.viewRequest.Columns("Solution").Caption = "Solution"
            Me.viewRequest.Columns("RootCase").Caption = "RootCase"
            Me.viewRequest.Columns("MobileConfirm").Visible = False
            Me.viewRequest.Columns("DocEntry").Visible = False
            Me.viewRequest.Columns("CCRConfirm").Visible = False
            Me.viewRequest.Columns("EquipID").Visible = False
            Me.viewRequest.Columns("Comments").Visible = False
            Me.viewRequest.Columns("PathPictureAfter").Visible = False
            Me.viewRequest.Columns("Assignee").Visible = False
            Me.viewRequest.Columns("DateCompleted").Visible = False
            Me.viewRequest.Columns("Priority").Caption = "Priority"
            Me.viewRequest.Columns("Status").Caption = "Status"
            Me.viewRequest.Columns("WorkOrderNo").Caption = "WorkOrder No"
            Me.viewRequest.Columns("PostingDate").Caption = "Posting Date"
            Me.viewRequest.Columns("PostingDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.viewRequest.Columns("EquipCode").Caption = "Equip Code"
            Me.viewRequest.Columns("EquipName").Caption = "Description Local Language"
            Me.viewRequest.Columns("EquipLocation").Caption = "Location"
            Me.viewRequest.Columns("Description").Caption = "Description"
            Me.viewRequest.Columns("Downtimes").Caption = "Downtime (Minutes)"
            Me.viewRequest.Columns("SourceNo").Visible = False
            Me.viewRequest.Columns("Requestor").Caption = "Requestor"
            Me.viewRequest.Columns("Status").ColumnEdit = CodeUnit.InitItemLookupEdit_TicketStatus(Me.tblStatus, "")
            Me.viewRequest.Columns("WorkOrderNo").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")

            Dim imageCombo As RepositoryItemImageComboBox = TryCast(gridRequest.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            Dim images As New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(0))
            images.AddImage(ImageCollection1.Images(1))
            images.AddImage(ImageCollection1.Images(2))
            imageCombo.SmallImages = images
            imageCombo.Items.Add(New ImageComboBoxItem("Low", 1, 0))
            imageCombo.Items.Add(New ImageComboBoxItem("Medium", 2, 1))
            imageCombo.Items.Add(New ImageComboBoxItem("High", 3, 2))
            imageCombo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            gridRequest.RepositoryItems.Add(imageCombo)
            Me.viewRequest.Columns("Priority").ColumnEdit = imageCombo

            Dim imageComboRemarks As RepositoryItemImageComboBox = TryCast(gridRequest.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            images = New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(3))
            images.AddImage(ImageCollection1.Images(4))
            imageComboRemarks.SmallImages = images
            imageComboRemarks.Items.Add(New ImageComboBoxItem("Good", "Good", 0))
            imageComboRemarks.Items.Add(New ImageComboBoxItem("Not Good", "Not Good", 1))
            imageComboRemarks.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.gridRequest.RepositoryItems.Add(imageComboRemarks)
            Me.viewRequest.Columns("Comments").ColumnEdit = imageComboRemarks

            Dim memoEdit As New RepositoryItemMemoEdit
            memoEdit.WordWrap = True
            Me.viewRequest.Columns("Description").ColumnEdit = memoEdit
            Me.viewRequest.Columns("RootCase").ColumnEdit = memoEdit
            Me.viewRequest.Columns("Solution").ColumnEdit = memoEdit

            Dim tblEmployee As New DataTable
            tblEmployee = EmployeeCtrl.GetList(GlobalData.STRERROR)
            Me.viewRequest.Columns("Requestor").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee(tblEmployee, "")

            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLinkRE
            Me.viewRequest.Columns("WorkOrderNo").ColumnEdit = linkEdit

            Dim imageComboStatus As RepositoryItemImageComboBox = TryCast(gridRequest.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            images = New DevExpress.Utils.ImageCollection()
            images.AddImage(imgCollectionStatus.Images(0))
            images.AddImage(imgCollectionStatus.Images(1))
            imageComboStatus.SmallImages = images
            For i As Integer = 0 To Me.tblStatus.Rows.Count - 1
                Dim r As DataRow = tblStatus.Rows(i)
                Dim description As String = Untils.Null2Empty(r("Name"))
                Dim value As Integer = Untils.Null2ZeroInt(r("Code"))
                If value = 10 Then
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 1))
                Else
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 0))
                End If
            Next
            imageComboStatus.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.gridRequest.RepositoryItems.Add(imageComboStatus)
            Me.viewRequest.Columns("Status").ColumnEdit = imageComboStatus

            AddHandler Me.viewRequest.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.viewRequest.OptionsBehavior.ReadOnly = True
            Me.viewRequest.OptionsView.ShowFooter = True
            Me.viewRequest.OptionsView.ColumnAutoWidth = False
            Me.viewRequest.OptionsView.RowAutoHeight = True
            Me.viewRequest.BestFitColumns()
            Me.viewRequest.Columns("Description").Width = 200
            Me.viewRequest.Columns("RootCase").Width = 200
            Me.viewRequest.Columns("Solution").Width = 200
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListRequestHistory()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(Me.dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(Me.dtpFFToDate.EditValue).Date
            Me.tblElement = PlantCtrl.GetListRequestOrderHistoryByEquimentID(factory, fromDate, toDate, equipId, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            Me.gridRequest.DataSource = tblElement

            Me.viewRequest.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLinkRE(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.viewRequest.FocusedRowHandle < 0 Then Return
            'Dim row As DataRow = Me.viewRequest.GetFocusedDataRow
            'frmCWWorkOrder_Preview.OUTPUT_RESULT = False
            'frmCWWorkOrder_Preview.INPUT_DATA_ROW_EQUIP = INPUT_DATA_ROW
            'frmCWWorkOrder_Preview.INPUT_DATA_ROW = row
            'Dim frm As New frmCWWorkOrder_Preview
            'frm.ShowDialog()
            'frmCWWorkOrder_Preview.INPUT_DATA_ROW_EQUIP = Nothing
            'frmCWWorkOrder_Preview.INPUT_DATA_ROW = Nothing

        Catch ex As Exception

        End Try
    End Sub

#End Region

#Region "Maintenance History"
    Private Sub InitGridListMaintenanceHistory()
        Try
            GetListMaintenanceHistory()
            Me.viewMaintenance.Columns("WorkOrderNo").Caption = "WO #"
            Me.viewMaintenance.Columns("DocumentDate").Caption = "Created On"
            Me.viewMaintenance.Columns("DocumentDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewMaintenance.Columns("Priority").Caption = "Priority"
            Me.viewMaintenance.Columns("WorkCode").Caption = "Work Code"
            Me.viewMaintenance.Columns("WorkName").Caption = "Work Name"
            Me.viewMaintenance.Columns("StartDate").Caption = "Start Date"
            Me.viewMaintenance.Columns("StartDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewMaintenance.Columns("EndDate").Caption = "End Date"
            Me.viewMaintenance.Columns("EndDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewMaintenance.Columns("Frequency").Caption = "Frequency (Days)"
            Untils.SetGridColumnIsNumber(Me.viewMaintenance.Columns("Frequency"), False)
            Me.viewMaintenance.Columns("DueDate").Caption = "Next Maintenance Date"
            Me.viewMaintenance.Columns("DueDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewMaintenance.Columns("Cost").Caption = "Cost"
            Untils.SetGridColumnIsNumber(Me.viewMaintenance.Columns("Cost"), True)
            Me.viewMaintenance.Columns("Description").Caption = "Remarks"
            Me.viewMaintenance.Columns("AddWho").Visible = False
            Me.viewMaintenance.Columns("AddWho").Visible = False
            Dim imageCombo As RepositoryItemImageComboBox = TryCast(gridRequest.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            Dim images As New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(0))
            images.AddImage(ImageCollection1.Images(1))
            images.AddImage(ImageCollection1.Images(2))
            imageCombo.SmallImages = images
            imageCombo.Items.Add(New ImageComboBoxItem("Low", 1, 0))
            imageCombo.Items.Add(New ImageComboBoxItem("Medium", 2, 1))
            imageCombo.Items.Add(New ImageComboBoxItem("High", 3, 2))
            imageCombo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            gridRequest.RepositoryItems.Add(imageCombo)
            viewMaintenance.Columns("Priority").ColumnEdit = imageCombo
            viewMaintenance.OptionsView.ShowFooter = True
            Me.viewMaintenance.OptionsView.ColumnAutoWidth = False
            viewMaintenance.OptionsView.RowAutoHeight = True
            viewMaintenance.Columns("WorkOrderNo").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLinkWO
            Me.viewMaintenance.Columns("WorkOrderNo").ColumnEdit = linkEdit
            For i As Integer = 1 To viewMaintenance.Columns.Count - 1
                viewMaintenance.Columns(i).OptionsColumn.AllowEdit = False
                viewMaintenance.Columns(i).OptionsColumn.ReadOnly = True
            Next
            viewMaintenance.Columns("WorkOrderNo").OptionsColumn.AllowEdit = True
            viewMaintenance.Columns("WorkOrderNo").OptionsColumn.ReadOnly = False

            AddHandler Me.viewMaintenance.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.viewMaintenance.BestFitColumns()
            viewMaintenance.OptionsView.NewItemRowPosition = NewItemRowPosition.None
            Me.viewMaintenance.BestFitColumns()
            AddHandler Me.viewMaintenance.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.viewMaintenance.Columns("Description").Width = 250
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListMaintenanceHistory()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(Me.dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(Me.dtpFFToDate.EditValue).Date
            Me.tblMaintenance = PlantCtrl.GetListMaintenanceOrderHistoryByEquimentID(factory, fromDate, toDate, equipId, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            Me.gridMaintenance.DataSource = tblMaintenance

            Me.viewMaintenance.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLinkWO(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            'If Me.viewMaintenance.FocusedRowHandle < 0 Then Return
            'Dim row As DataRow = Me.viewMaintenance.GetFocusedDataRow
            'frmCWWorkOrder_Maintenance_Preview.OUTPUT_RESULT = False
            'frmCWWorkOrder_Maintenance_Preview.INPUT_DATA_ROW = row
            'Dim frm As New frmCWWorkOrder_Maintenance_Preview
            'frm.ShowDialog()
            'frmCWWorkOrder_Maintenance_Preview.INPUT_DATA_ROW = Nothing

        Catch ex As Exception

        End Try
    End Sub

#End Region
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class