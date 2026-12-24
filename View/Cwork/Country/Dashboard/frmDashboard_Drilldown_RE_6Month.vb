Imports DevExpress
Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraCharts

Public Class frmDashboard_Drilldown_RE_6Month
    Dim tblSource As New DataTable
    Public Shared INPUT_POINTNO As String
    Public Shared INPUT_POINTNO_NAME As String
    Public Shared INPUT_FROM_DATE As Date
    Public Shared INPUT_TO_DATE As Date
    Public Shared INPUT_STATUS As Integer = 0
    Public Shared DocumentType As String = ""
    Dim tblFactory As New DataTable
    Dim DataSource As New DataTable
    Dim tblStatus As New DataTable
    Dim pointNo As String = ""
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            CodeUnit.InitDateEdit(dtpFFFromDate, INPUT_FROM_DATE, False)
            CodeUnit.InitDateEdit(dtpFFToDate, INPUT_TO_DATE, False)

            tblStatus = CWStatusCtrl.GetListStatus_WO(GlobalData.STRERROR)
            Me.cmbFFStatus.Properties.DataSource = tblStatus
            cmbFFStatus.Properties.NullText = ""
            Me.cmbFFStatus.Properties.ValueMember = "Code"
            Me.cmbFFStatus.Properties.DisplayMember = "Name"
            Me.cmbFFStatus.Properties.ShowHeader = False
            Me.cmbFFStatus.Properties.ForceInitialize()
            Me.cmbFFStatus.Properties.PopulateColumns()
            Me.cmbFFStatus.Properties.Columns("Code").Visible = False

            tblFactory = CWFactoryCtrl.GetListFactory(GlobalData.STRERROR)
            Me.cmbFactory.Properties.DataSource = tblFactory
            Me.cmbFactory.Properties.NullText = ""
            Me.cmbFactory.Properties.ValueMember = "Code"
            Me.cmbFactory.Properties.DisplayMember = "Name"
            Me.cmbFactory.Properties.ShowHeader = False
            Me.cmbFactory.Properties.ForceInitialize()
            Me.cmbFactory.Properties.PopulateColumns()
            Me.cmbFactory.Properties.Columns("Code").Visible = False
            Me.cmbFactory.EditValue = INPUT_POINTNO

            InitChart()
            InitGrid()
            AddHandler Me.cmbFactory.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.cmbFFStatus.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.dtpFFFromDate.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.dtpFFToDate.EditValueChanged, AddressOf FilterData_EditValue
            Untils.ChangeLanguage(Me)
            Me.Text = String.Format("Factory: {0}", INPUT_POINTNO_NAME)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub InitChart()
        Try
            GlobalData.STRERROR = ""
            Dim tblChart As New DataTable
            Dim factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            tblChart = PlantCtrl.Dashboard_RE_WO_6Month_By_Factory(factory, DocumentType, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Dashboard.BarChart_2D(Me.barChart, "", tblChart, True, False, 1)

            AddHandler Me.barChart.ObjectSelected, AddressOf barChartEmployeeKPI_ObjectSelected
            AddHandler Me.barChart.ObjectHotTracked, AddressOf barChartEmployeeKPI_ObjectHotTracked
        Catch ex As Exception

        End Try
    End Sub

    Private Sub InitGrid()
        Try
            GetData()
            Me.view.Columns("IdRow").Visible = False
            Me.view.Columns("DocumentType").Visible = False
            Me.view.Columns("WorkTime").Visible = False
            Me.view.Columns("Downtime").Visible = False
            Me.view.Columns("EquipID").Visible = False
            Me.view.Columns("StopEquipment").Visible = False
            Me.view.Columns("Exported").Visible = False
            Me.view.Columns("PathPicture").Visible = False
            Me.view.Columns("StartDate").Visible = False
            Me.view.Columns("EndDate").Visible = False
            'Me.view.Columns("Source").Visible = False
            Me.view.Columns("PathSign").Visible = False
            Me.view.Columns("Priority").Caption = "Priority (*)"
            Dim imageCombo As RepositoryItemImageComboBox = TryCast(grid.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            Dim images As New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(0))
            images.AddImage(ImageCollection1.Images(1))
            images.AddImage(ImageCollection1.Images(2))
            imageCombo.SmallImages = images
            imageCombo.Items.Add(New ImageComboBoxItem("Low", 1, 0))
            imageCombo.Items.Add(New ImageComboBoxItem("Medium", 2, 1))
            imageCombo.Items.Add(New ImageComboBoxItem("High", 3, 2))
            imageCombo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            grid.RepositoryItems.Add(imageCombo)
            view.Columns("Priority").ColumnEdit = imageCombo
            Me.view.Columns("DocEntry").Caption = "Request ID (*)"
            Me.view.Columns("PostingDate").Caption = "Posting Date (*)"
            Me.view.Columns("PostingDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("EquipCode").Caption = "Equip Code (*)"
            Me.view.Columns("EquipName").Caption = "Description Local Language"
            Me.view.Columns("EquipLocation").Caption = "Location"
            Me.view.Columns("Description").Caption = "Description (*)"
            Me.view.Columns("Cost").Visible = False
            Me.view.Columns("Solution").Visible = False
            Me.view.Columns("RootCase").Visible = False
            Me.view.Columns("MobileConfirm").Visible = False
            Me.view.Columns("MobileComment").Visible = False
            Untils.SetGridColumnIsNumber(Me.view.Columns("Cost"), True)

            Me.view.Columns("Comments").Visible = False
            Dim imageComboRemarks As RepositoryItemImageComboBox = TryCast(grid.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            images = New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(3))
            images.AddImage(ImageCollection1.Images(4))
            imageComboRemarks.SmallImages = images
            imageComboRemarks.Items.Add(New ImageComboBoxItem("Good", "Good", 0))
            imageComboRemarks.Items.Add(New ImageComboBoxItem("Not Good", "Not Good", 1))
            imageComboRemarks.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            grid.RepositoryItems.Add(imageComboRemarks)
            view.Columns("Comments").ColumnEdit = imageComboRemarks


            Me.view.Columns("Status").Caption = "Status"
            Me.view.Columns("EstTime").Caption = "Downtime (Minutes)"
            Untils.SetGridColumnIsNumber(Me.view.Columns("EstTime"), True)

            Me.view.Columns("SourceNo").Caption = "Source"
            Me.view.Columns("AddWho").Visible = False
            Dim memoEdit As New RepositoryItemMemoEdit
            memoEdit.WordWrap = True
            Me.view.Columns("Description").ColumnEdit = memoEdit
            Me.view.Columns("RootCase").ColumnEdit = memoEdit
            Me.view.Columns("Solution").ColumnEdit = memoEdit
            'Me.view.OptionsBehavior.Editable = False
            Me.view.OptionsBehavior.ReadOnly = True

            view.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            view.OptionsView.RowAutoHeight = True
            view.Columns("DocEntry").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Me.view.Columns("Status").ColumnEdit = CodeUnit.InitItemLookupEdit_TicketStatus(Me.tblStatus, "")
            Dim tblEmployee As New DataTable
            tblEmployee = EmployeeCtrl.GetList(GlobalData.STRERROR)
            Me.view.Columns("Requestor").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee(tblEmployee, "")
            Me.view.Columns("Assignee").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee(tblEmployee, "")
            Me.view.Columns("Requestor").Caption = "Requestor"
            Me.view.Columns("Assignee").Visible = False
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.Columns("PathPictureAfter").Visible = False
            Me.view.BestFitColumns()
            Me.view.Columns("Description").Width = 200
            Me.view.Columns("RootCase").Width = 200
            Me.view.Columns("Solution").Width = 200

            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("DocEntry").ColumnEdit = linkEdit
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""

            Dim fromDate As Date = Convert.ToDateTime(dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(dtpFFToDate.EditValue).Date
            Dim Factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            Dim status As Integer = -1
            If Me.cmbFFStatus.ItemIndex >= 0 Then
                status = Untils.Null2ZeroInt(cmbFFStatus.EditValue)
            End If

            tblSource = PlantCtrl.Dashboard_RE_WO_6Month_Drilldown(Factory, fromDate, toDate, status, DocumentType, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = tblSource
            Me.view.BestFitColumns()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.view.FocusedRowHandle < 0 Then Return
            Dim row As DataRow = Me.view.GetFocusedDataRow
            If Untils.Null2Empty(view.GetFocusedRowCellValue("DocumentType")) = "WO" Then
                frmLookupView_WO.OUTPUT_RESULT = False
                frmLookupView_WO.INPUT_DATA_ROW = row
                frmLookupView_WO.FACTORY = Untils.Null2Empty(cmbFactory.EditValue)
                Dim dlg As New frmLookupView_WO
                dlg.ShowDialog()
            Else
                frmLookupView_RE.OUTPUT_RESULT = False
                frmLookupView_RE.INPUT_DATA_ROW = row
                frmLookupView_RE.WorkOrderNo = Untils.Null2ZeroInt(row("WorkOrderNo"))
                frmLookupView_RE.FACTORY = Untils.Null2Empty(cmbFactory.EditValue)
                Dim frm As New frmLookupView_RE
                frm.ShowDialog()
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        InitChart()
    End Sub

    Private Sub cmbFFStatus_ButtonClick(sender As Object, e As ButtonPressedEventArgs)
        If e.Button.Caption.ToLower = "delete" Then
            Me.cmbFFStatus.EditValue = Nothing
        End If
    End Sub

    Private Shared Sub barChartEmployeeKPI_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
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
                Dim splitData As String() = pointNo.Split("/")

                If splitData.Length <> 2 Then Return
                Dim fromDate As DateTime = New Date(Untils.Null2ZeroInt(splitData(1)), Untils.Null2ZeroInt(splitData(0)), 1)
                Dim toDate As DateTime = Nothing
                If Untils.Null2ZeroInt(splitData(1)) <> Year(Now) Then
                    toDate = New Date(Untils.Null2ZeroInt(splitData(1)) + 1, 1, 1).AddDays(-1)
                Else
                    toDate = New Date(Untils.Null2ZeroInt(splitData(1)), Untils.Null2ZeroInt(splitData(0)) + 1, 1).AddDays(-1)
                End If
                Dim Status As Integer = 0
                Dim Stringstatus As String = seriesSelect.Name.ToLower
                Select Case Stringstatus
                    Case "open"
                        Status = 1
                    Case "in progress"
                        Status = 2
                    Case "done"
                        Status = 3
                    Case "completed"
                        Status = 10
                    Case "completed & confirmed"
                        Status = 20
                End Select
                cmbFFStatus.EditValue = Status
                dtpFFFromDate.EditValue = fromDate
                dtpFFToDate.EditValue = toDate
                GetData()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Untils.ExportData(Me.view, "Maintenance WorkOrder")
    End Sub

    Private Sub btnClose_Click_1(sender As Object, e As EventArgs) Handles btnClose.Click
        Close()
    End Sub

End Class