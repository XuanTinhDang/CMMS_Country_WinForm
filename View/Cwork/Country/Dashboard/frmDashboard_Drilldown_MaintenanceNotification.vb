Imports DevExpress
Imports Controller
Imports DevExpress.XtraCharts
Imports DevExpress.XtraEditors.Repository
Public Class frmDashboard_Drilldown_MaintenanceNotification
    Public Shared INPUT_POINTNO As String
    Public Shared INPUT_POINTNO_NAME As String
    Public Shared INPUT_DAYS As Integer
    Public Shared INPUT_FROM_DATE As Date
    Public Shared INPUT_TO_DATE As Date
    Dim tblFactory As New DataTable
    Dim DataSource As New DataTable
    Dim fromDate As Date = Nothing
    Dim toDate As Date = Nothing
    Dim Type As Integer = 0

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        Me.InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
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
            Me.txtNumberWeek.EditValue = INPUT_DAYS
            InitChart()
            InitGrid()
            AddHandler Me.cmbFactory.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.txtNumberWeek.EditValueChanged, AddressOf FilterData_EditValue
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
            fromDate = New Date(Untils.Null2ZeroInt(Year(Now)), 1, 1)
            toDate = Now.AddDays(Untils.Null2ZeroInt(txtNumberWeek.EditValue))
            tblChart = PlantCtrl.Dashboard_MaintenanceNotification_By_Factory(factory, fromDate, toDate, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Dashboard.BarChart_2D(Me.barChart, "", tblChart, True, False, 1)

            AddHandler Me.barChart.ObjectSelected, AddressOf barChart_ObjectSelected
            AddHandler Me.barChart.ObjectHotTracked, AddressOf barChart_ObjectHotTracked
        Catch ex As Exception

        End Try
    End Sub

    Private Sub InitGrid()
        Try
            GlobalData.STRERROR = ""
            GetData()
            Me.view.Columns("EquipID").Visible = False
            Me.view.Columns("Equip").Group()
            Me.view.Columns("Equip").Caption = "Equip"
            Me.view.Columns("WorkCode").Caption = "Work Code"
            Me.view.Columns("WorkName").Caption = "Work Name"
            Me.view.Columns("LastDate").Caption = "LastDate"
            Me.view.Columns("Frequency").Caption = "Frequency"
            Me.view.Columns("NextDate").Caption = "NextDate"
            Me.view.Columns("Description").Caption = "Description"
            Me.view.Columns("LastDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("NextDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Untils.SetGridColumnIsNumber(Me.view.Columns("Frequency"), False)
            Me.view.OptionsBehavior.ReadOnly = True
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.OptionsView.ShowFooter = True
            Me.view.OptionsView.RowAutoHeight = True
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.Columns("WorkCode").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Me.view.BestFitColumns()
            Me.view.ExpandAllGroups()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            Dim factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            Me.DataSource = PlantCtrl.Dashboard_MaintenanceNotification_Drilldown(factory, Type, fromDate, toDate, GlobalData.STRERROR)
            Me.grid.DataSource = Me.DataSource
            Me.view.BestFitColumns()
            Me.view.ExpandAllGroups()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click

    End Sub

    Private Shared Sub barChart_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
        Else
            Cursor.Current = Cursors.Default
        End If
    End Sub

    Private Sub barChart_ObjectSelected(sender As Object, e As XtraCharts.HotTrackEventArgs)
        Try
            If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
                Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
                Dim seriesSelect As Series = TryCast(e.Object, Series)
                If seriesSelect Is Nothing OrElse point Is Nothing Then Return
                Type = Untils.Null2ZeroInt(seriesSelect.Tag)
                Dim typeName As String = seriesSelect.Name
                GetData()
                view.ViewCaption = String.Format("Maintenance of equipment {0}", typeName)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        InitChart()
    End Sub
End Class