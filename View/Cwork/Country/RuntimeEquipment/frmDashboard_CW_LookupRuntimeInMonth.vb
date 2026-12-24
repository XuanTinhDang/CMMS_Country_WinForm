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

Public Class frmDashboard_CW_LookupRuntimeInMonth

    Public Shared INPUT_DATAROW_EQUIP As DataRow
    Public Shared INPUT_MONTH As Integer
    Public Shared INPUT_YEAR As Integer

    Private dataSource As New DataTable()

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        Me.InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            Dim equipCode As String = Untils.Null2Empty(INPUT_DATAROW_EQUIP("EquipCode"))

            Me.Text = String.Format("Runtime [{0}] Detail : {1} {2}", equipCode, MonthName(INPUT_MONTH, True), INPUT_YEAR)
            Me.InitGrid()
            AddHandler Me.Activated, AddressOf form_Active
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        Finally
            Untils.CloseWaitDialog()
        End Try

    End Sub

    Private Sub form_Active(sender As Object, e As EventArgs)
        Me.grid.Focus()
    End Sub


#Region "Init Grid"

#Region "GridView"

    Private Sub InitGrid()
        Try
            GlobalData.STRERROR = ""
            GetData()
            Me.view.Columns("ShiftDate").Caption = "Work Date"
            Me.view.Columns("ShiftDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("TotalRunTime").Caption = "Runtime (Hours)"
            Me.view.Columns("TotalStopTime").Caption = "Stoptime (Hours)"
            Me.view.Columns("NumberStartTimes").Caption = "Numbers Of Restart (Times)"
            Me.view.Columns("AddDate").Caption = "Posting Date"
            Me.view.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Untils.SetGridColumnIsNumber(Me.view.Columns("NumberStartTimes"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("TotalRunTime"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("TotalStopTime"), True)
            Me.view.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.IndicatorWidth = 30
            Me.view.OptionsBehavior.[ReadOnly] = True
            Me.view.OptionsBehavior.Editable = False
            view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None
            view.OptionsSelection.EnableAppearanceFocusedRow = False
            view.OptionsSelection.EnableAppearanceFocusedCell = False
            view.OptionsSelection.EnableAppearanceHideSelection = False
            view.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.[False]
            view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.[False]
            AddHandler view.RowStyle, AddressOf viewItem_RowStyle
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            Dim scadaEquipID As Integer = Untils.Null2ZeroInt(INPUT_DATAROW_EQUIP("ExtEquipID"))
            Me.dataSource = CWEquipmentCtrl.Dashboard_CW_EquipmentRuntimeDetail_ByMonth(INPUT_MONTH, INPUT_YEAR, scadaEquipID, GlobalData.STRERROR)
            Me.grid.DataSource = Me.dataSource
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub viewItem_RowStyle(sender As Object, e As RowStyleEventArgs)
        Dim v As GridView = TryCast(sender, GridView)
        If e.RowHandle >= 0 Then
            If e.RowHandle Mod 2 = 0 Then
                e.Appearance.BackColor = Color.LightGreen
                e.Appearance.BackColor2 = Color.Snow
            End If
        End If
    End Sub
#End Region

#End Region

#Region "Event Button"
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmLookupCustomer_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub


    Private Sub frmDashboard_CW_LookupRuntimeInMonth_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Untils.ExportData(Me.view, "RuntimeEquipDetail")
    End Sub

#End Region
End Class