Imports System
Imports System.Data
Imports DevExpress.XtraGauges.Core.Base
Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports coreBase
Imports Model
Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports DevExpress.XtraEditors.Controls

Public Class frmDashboard_Drilldown_WO_Ontime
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

            tblFactory = CWFactoryCtrl.GetListFactory(GlobalData.STRERROR)
            tblStatus = CWStatusCtrl.GetListStatus_WO(GlobalData.STRERROR)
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
            Dim totalWO As Integer = 0
            Dim rate As Integer = 0
            Dim ontimeWO As Integer = 0
            PlantCtrl.Dashboard_WO_Ontime_By_Factory(fromDate, toDate, factory, totalWO, ontimeWO, GlobalData.STRERROR)

            If totalWO > 0 Then
                Rate = CInt((ontimeWO / totalWO) * 100)
            End If

            Me.arcWO_Ontime.MinValue = 0
            Me.arcWO_Ontime.MaxValue = totalWO
            Me.arcWO_Ontime.Value = ontimeWO
            LabelComponent1.Text = String.Format("{0}%", Rate)
            lblWO_Ontime.Text = String.Format("<size=30><b>{0}</b>/", ontimeWO) + String.Format("<font='Tahoma'size=12 color=DarkGray>{0}</font><br>", totalWO)
            lblWO_Ontime.AllowHtmlString = True
            lblWO_Ontime.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
            lblWO_Ontime.Appearance.Options.UseTextOptions = True
            lblWO_Ontime.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
            If GlobalData.LANGUAGE = "VN" Then
                lblMaintenanceWO_Remark.Text = "<font='Tahoma'size=8 color=DarkGray><b>CÁC PHIẾU BTBD<br>HOÀN THÀNH ĐÚNG THỜI GIAN</b></font>"
            Else
                lblMaintenanceWO_Remark.Text = "<font='Tahoma'size=8 color=DarkGray><b>MAINTENANCE<br>COMPLETED ON TIME</b></font>"
            End If
            lblMaintenanceWO_Remark.AllowHtmlString = True
            lblMaintenanceWO_Remark.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
            lblMaintenanceWO_Remark.Appearance.Options.UseTextOptions = True
            lblMaintenanceWO_Remark.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        InitChart()
    End Sub

    Private Sub InitGrid()
        Try
            GlobalData.STRERROR = ""
            GetData()
            Me.view.Columns("IsOnTime").Caption = "Is OnTime"
            Me.view.Columns("Priority").Caption = "Priority"
            Me.view.Columns("Status").Caption = "Status"
            Me.view.Columns("WorkOrderNo").Caption = "WO#"
            Me.view.Columns("DocumentDate").Caption = "Created On"
            Me.view.Columns("DocumentDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("DocumentName").Caption = "Document name"
            Me.view.Columns("DueDate").Caption = "Due Date"
            Me.view.Columns("DueDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("WorkOrderName").Caption = "Work Order Title"
            Me.view.Columns("Downtime").Caption = "Downtime (Minutes)"
            Untils.SetGridColumnIsNumber(Me.view.Columns("Downtime"), True)
            Me.view.Columns("Description").Caption = "Description"
            Me.view.Columns("DateCompleted").Caption = "Date Completed"
            Me.view.Columns("Downtime").Caption = "Dowmtime"
            'Me.view.Columns("DateCompleted").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("Remarks").Caption = "Remarks"
            Me.view.Columns("Cost").Visible = False
            Me.view.Columns("EndDate").Caption = "End Date"
            Me.view.Columns("Assignee").Visible = False
            Me.view.Columns("EndDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("CCRConfirm").Visible = False
            Me.view.Columns("PathSign").Visible = False
            Me.view.Columns("MobileConfirm").Visible = False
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
            view.OptionsView.ShowAutoFilterRow = True
            view.OptionsView.EnableAppearanceEvenRow = True
            view.OptionsView.EnableAppearanceOddRow = True
            Me.view.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.IndicatorWidth = 45
            Me.view.OptionsBehavior.[ReadOnly] = True
            Me.view.OptionsBehavior.Editable = False
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.OptionsView.ColumnAutoWidth = False
            view.OptionsView.RowAutoHeight = True
            view.Columns("WorkOrderNo").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim memoEdit As New RepositoryItemMemoEdit
            memoEdit.WordWrap = True
            Me.view.Columns("WorkOrderName").ColumnEdit = memoEdit

            Me.view.BestFitColumns()

            view.Columns("WorkOrderName").Width = 500

            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("WorkOrderNo").ColumnEdit = linkEdit
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As Date = Convert.ToDateTime(dtpFFFromDate.EditValue).Date
            Dim toDate As Date = Convert.ToDateTime(dtpFFToDate.EditValue).Date
            Dim Factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            Me.grid.DataSource = Nothing
            Me.DataSource = PlantCtrl.Dashboard_WO_Ontime_DrillDown(fromDate, toDate, Factory, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = Me.DataSource
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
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

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Untils.ExportData(Me.view, "Work Order Per Employee")
    End Sub

    Private Sub lblWO_Ontime_Click(sender As Object, e As EventArgs) Handles lblWO_Ontime.Click
        Try
            GetData()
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
End Class