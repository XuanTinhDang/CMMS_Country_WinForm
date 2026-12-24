Imports DevExpress
Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraCharts

Public Class frmDashboard_Drilldown_WO_6Month
    Dim tblSource As New DataTable
    Public Shared INPUT_POINTNO As String
    Public Shared INPUT_POINTNO_NAME As String
    Public Shared INPUT_FROM_DATE As Date
    Public Shared INPUT_TO_DATE As Date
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
            Me.view.Columns("WorkType").Visible = False
            Me.view.Columns("ApprovedBy").Visible = False
            Me.view.Columns("ApprovedDate").Visible = False
            Me.view.Columns("Remarks").Visible = False
            Me.view.Columns("Cost").Visible = False
            Me.view.Columns("PathSign").Visible = False
            Me.view.Columns("Priority").Caption = "Priority (*)"
            Me.view.Columns("MobileConfirm").Visible = False
            Me.view.Columns("CCRConfirm").Caption = "CCRConfirm"
            Me.view.Columns("MobileComment").Caption = "MobileComment"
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
            Me.grid.RepositoryItems.Add(imageCombo)
            view.Columns("Priority").ColumnEdit = imageCombo

            Dim imageComboCCRConfirm As RepositoryItemImageComboBox = TryCast(grid.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            Dim imagesCCRConfirm As New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(3))
            images.AddImage(ImageCollection1.Images(4))
            images.AddImage(ImageCollection1.Images(5))
            imageComboCCRConfirm.SmallImages = images
            imageComboCCRConfirm.Items.Add(New ImageComboBoxItem("Not yet comment", 0, 5))
            imageComboCCRConfirm.Items.Add(New ImageComboBoxItem("good", 1, 3))
            imageComboCCRConfirm.Items.Add(New ImageComboBoxItem("Not good", 2, 4))
            imageComboCCRConfirm.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.grid.RepositoryItems.Add(imageComboCCRConfirm)
            view.Columns("CCRConfirm").ColumnEdit = imageComboCCRConfirm

            Dim imageComboStatus As RepositoryItemImageComboBox = TryCast(grid.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            images = New DevExpress.Utils.ImageCollection()
            images.AddImage(imgCollectionStatus.Images(0))
            images.AddImage(imgCollectionStatus.Images(1))
            images.AddImage(imgCollectionStatus.Images(2))
            images.AddImage(imgCollectionStatus.Images(3))
            images.AddImage(imgCollectionStatus.Images(4))
            imageComboStatus.SmallImages = images
            For i As Integer = 0 To Me.tblStatus.Rows.Count - 1
                Dim r As DataRow = tblStatus.Rows(i)
                Dim description As String = Untils.Null2Empty(r("Name"))
                Dim value As Integer = Untils.Null2ZeroInt(r("Code"))
                If value = 1 Then
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 0))
                ElseIf value = 2 Then
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 1))
                ElseIf value = 3 Then
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 2))
                ElseIf value = 10 Then
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 3))
                Else
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 4))
                End If
            Next
            imageComboStatus.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.grid.RepositoryItems.Add(imageComboStatus)
            view.Columns("Status").ColumnEdit = imageComboStatus
            Me.view.Columns("EndDate").Caption = "End Date"
            Me.view.Columns("EndDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("WorkOrderNo").Caption = "WO # (*)"
            Me.view.Columns("WorkOrderName").Caption = "Work Order Title"
            Me.view.Columns("DocumentDate").Caption = "Created On (*)"
            Me.view.Columns("DocumentType").Visible = False
            Me.view.Columns("DocumentName").Caption = "Document name"
            Me.view.Columns("DocumentDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("UseDate").Visible = False
            Me.view.Columns("Description").Caption = "Description"
            Me.view.Columns("DueDate").Caption = "Due Date"
            Me.view.Columns("DueDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("DateCompleted").Caption = "Date Completed"
            Me.view.Columns("Downtime").Caption = "Downtime (Minutes)"
            Untils.SetGridColumnIsNumber(Me.view.Columns("Downtime"), True)
            Me.view.Columns("Status").Caption = "Status"
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("Exported").Visible = False

            Dim memoEdit As New RepositoryItemMemoEdit
            memoEdit.WordWrap = True
            Me.view.Columns("WorkOrderName").ColumnEdit = memoEdit
            'Me.view.OptionsBehavior.Editable = False
            Me.view.OptionsBehavior.ReadOnly = True
            view.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            view.OptionsView.RowAutoHeight = True
            view.Columns("WorkOrderNo").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()

            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("WorkOrderNo").ColumnEdit = linkEdit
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

End Class