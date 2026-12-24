Imports DevExpress
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports DevExpress.XtraGauges.Core.Model
Imports DevExpress.XtraEditors.Controls

Public Class frmDashboard_Drilldown_RE_WO
    Public Shared INPUT_POINTNO As String
    Public Shared INPUT_POINTNO_NAME As String
    Public Shared INPUT_FROM_DATE As Date
    Public Shared INPUT_TO_DATE As Date
    Dim tblStatus As New DataTable
    Dim tblFactory As New DataTable
    Dim DataSource As New DataTable
    Dim DocumentType As String = ""
    Public Sub New()
        MyBase.New()
        InitializeComponent()
        Me.InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            CodeUnit.InitDateEdit(dtpFFFromDate, INPUT_FROM_DATE, False)
            CodeUnit.InitDateEdit(dtpFFToDate, INPUT_TO_DATE, False)

            tblStatus = CWStatusCtrl.GetListStatus_WO(GlobalData.STRERROR)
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

            Dim fromDate As DateTime = Convert.ToDateTime(dtpFFFromDate.EditValue)
            Dim toDate As DateTime = Convert.ToDateTime(dtpFFToDate.EditValue)
            Dim tag As String = ""

            Dim factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            Dim totalMaintenance As Integer = 0
            Dim completeMaintenance As Integer = 0

            Dim totalRequest As Integer = 0
            Dim completeRequest As Integer = 0
            PlantCtrl.Dashboard_RE_WO_Status_By_Factory(fromDate, toDate, factory, totalMaintenance, completeMaintenance, totalRequest, completeRequest, GlobalData.STRERROR)
            arcRequestWO.EnableAnimation = True
            arcRequestWO.EasingMode = XtraGauges.Core.Model.EasingMode.EaseInOut
            arcRequestWO.EasingFunction = New BounceEase
            Me.arcRequestWO.MinValue = 0

            If totalRequest <= 2 Then
                arcRequestWO.MajorTickCount = 2
                arcRequestWO.MinorTickCount = 4
            Else
                arcRequestWO.MajorTickCount = 7
                arcRequestWO.MinorTickCount = 4
            End If
            Me.arcRequestWO.MaxValue = totalRequest
            Me.arcRequestWO.Value = completeRequest

            If totalRequest = completeRequest Then
                If GlobalData.LANGUAGE = "VN" Then
                    lblRequest.Text = String.Format("<font='Tahoma'size=12 color=Bule><b>{0:###,###,##0}/{1}</b> </font>", completeRequest, totalRequest) +
             String.Format("<font='Tahoma'size=8 color=DarkGray><b>Sự Cố Đã Hoàn Thành</b></font><br>")
                Else
                    lblRequest.Text = String.Format("<font='Tahoma'size=12 color=Bule><b>{0:###,###,##0}/{1}</b> </font>", completeRequest, totalRequest) +
             String.Format("<font='Tahoma'size=8 color=DarkGray><b>Request completed</b></font><br>")
                End If
            Else
                If GlobalData.LANGUAGE = "VN" Then
                    lblRequest.Text = String.Format("<font='Tahoma'size=12 color=Bule><b>{0:###,###,##0}/{1}</b> </font>", completeRequest, totalRequest) +
             String.Format("<font='Tahoma'size=8 color=DarkGray><b>Sự Cố Đã Hoàn Thành</b></font><br>")
                Else
                    lblRequest.Text = String.Format("<font='Tahoma'size=12 color=Red><b>{0:###,###,##0}/{1}</b> </font>", completeRequest, totalRequest) +
           String.Format("<font='Tahoma'size=8 color=Red><b>Request completed</b></font><br>")
                End If
            End If
            lblRequest.AllowHtmlString = True
            lblRequest.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
            lblRequest.Appearance.Options.UseTextOptions = True
            lblRequest.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
            arcMaintenanceWO.EnableAnimation = True
            arcMaintenanceWO.EasingMode = XtraGauges.Core.Model.EasingMode.EaseInOut
            arcMaintenanceWO.EasingFunction = New BackEase()
            Me.arcMaintenanceWO.MinValue = 0
            Me.arcMaintenanceWO.MaxValue = totalMaintenance
            Me.arcMaintenanceWO.Value = completeMaintenance
            If totalMaintenance <= 2 Then
                arcMaintenanceWO.MajorTickCount = 2
                arcMaintenanceWO.MinorTickCount = 4
            Else
                arcMaintenanceWO.MajorTickCount = 7
                arcMaintenanceWO.MinorTickCount = 4
            End If

            If completeMaintenance = totalMaintenance Then
                If GlobalData.LANGUAGE = "VN" Then
                    lblMaintenanceWO.Text = String.Format("<font='Tahoma'size=12 color=Bule><b>{0:###,###,##0}/{1:###,###,##0}</b> </font>", completeMaintenance, totalMaintenance) +
                       String.Format("<font='Tahoma'size=8 color=Bule> <b>Phiếu BTBT Đã Hoàn Thành</b></font><br>")
                Else
                    lblMaintenanceWO.Text = String.Format("<font='Tahoma'size=12 color=Bule><b>{0:###,###,##0}/{1:###,###,##0}</b> </font>", completeMaintenance, totalMaintenance) +
                       String.Format("<font='Tahoma'size=8 color=Bule> <b>Maintenance work order completed</b></font><br>")
                End If
            Else
                If GlobalData.LANGUAGE = "VN" Then
                    lblMaintenanceWO.Text = String.Format("<font='Tahoma'size=12 color=Red><b>{0:###,###,##0}/{1:###,###,##0}</b> </font>", completeMaintenance, totalMaintenance) +
                       String.Format("<font='Tahoma'size=8 color=Red> <b>Phiếu BTBT Đã Hoàn Thành</b></font><br>")
                Else
                    lblMaintenanceWO.Text = String.Format("<font='Tahoma'size=12 color=Red><b>{0:###,###,##0}/{1:###,###,##0}</b> </font>", completeMaintenance, totalMaintenance) +
                       String.Format("<font='Tahoma'size=8 color=Red> <b>Maintenance work order completed</b></font><br>")
                End If
            End If
            lblMaintenanceWO.AllowHtmlString = True
            lblMaintenanceWO.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
            lblMaintenanceWO.Appearance.Options.UseTextOptions = True
            lblMaintenanceWO.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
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
            Me.view.Columns("Exported").Visible = False

            Dim memoEdit As New RepositoryItemMemoEdit
            memoEdit.WordWrap = True
            Me.view.Columns("WorkOrderName").ColumnEdit = memoEdit
            Me.view.OptionsBehavior.ReadOnly = True

            view.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            view.OptionsView.RowAutoHeight = True
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("WorkOrderNo").ColumnEdit = linkEdit
            view.Columns("WorkOrderNo").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(dtpFFToDate.EditValue).Date
            Dim Factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            Me.grid.DataSource = Nothing
            Me.DataSource = PlantCtrl.Dashboard_RE_WO_Status_DrillDown(fromDate, toDate, Factory, DocumentType, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = Me.DataSource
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

    Private Sub viewItem_RowStyle(sender As Object, e As RowStyleEventArgs)
        Dim v As GridView = TryCast(sender, GridView)
        If e.RowHandle >= 0 Then
            If e.RowHandle Mod 2 = 0 Then
                e.Appearance.BackColor = Color.LightPink
                e.Appearance.BackColor2 = Color.Snow

            End If
        End If
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Untils.ExportData(Me.view, "HistoryLogin")
    End Sub

    Private Sub lblRequest_Click(sender As Object, e As EventArgs) Handles lblRequest.Click
        Try
            DocumentType = "RE"
            GetData()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub lblMaintenanceWO_Click(sender As Object, e As EventArgs) Handles lblMaintenanceWO.Click
        Try
            DocumentType = "WO"
            GetData()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class