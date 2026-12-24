Imports DevExpress
Imports Controller
Imports DevExpress.XtraCharts
Imports DevExpress.XtraEditors.Repository

Public Class frmDashboard_Drilldown_Receive
    Public Shared INPUT_POINTNO As String
    Public Shared INPUT_POINTNO_NAME As String
    Public Shared INPUT_YEAR As Integer
    Dim tblFactory As New DataTable
    Dim DataSource As New DataTable
    Dim pointNo As Integer = 0

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        Me.InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            For i As Integer = 2000 To 2050
                Me.cmbYear.Properties.Items.Add(i)
            Next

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
            Me.cmbYear.EditValue = INPUT_YEAR
            InitChart()
            InitGrid()
            AddHandler Me.cmbFactory.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.cmbYear.EditValueChanged, AddressOf FilterData_EditValue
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
            Dim year As Integer = Untils.Null2ZeroInt(cmbYear.EditValue)
            tblChart = PlantCtrl.Dashboard_CW_Receive_By_Factory(factory, year, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Dashboard.LineChart_2D(Me.barChart, "", tblChart, True, GlobalData.STRERROR)

            AddHandler Me.barChart.ObjectSelected, AddressOf barChart_ObjectSelected
            AddHandler Me.barChart.ObjectHotTracked, AddressOf barChart_ObjectHotTracked
        Catch ex As Exception

        End Try
    End Sub

    Private Sub InitGrid()
        Try
            GlobalData.STRERROR = ""
            GetData()
            Me.view.Columns("DocumentNo").Caption = "Document No"
            Me.view.Columns("ItemNo").Caption = "Item Code"
            Me.view.Columns("Code2").Caption = "Item Ref"
            Me.view.Columns("ExtCode").Caption = "External Code"
            Me.view.Columns("ItemName").Caption = "Item Name"
            Me.view.Columns("UOM").Caption = "Unit"
            Me.view.Columns("Qty").Caption = "Quantity"
            Me.view.Columns("UnitPrice").Caption = "Unit Price"
            Me.view.Columns("VATRate").Visible = False
            Me.view.Columns("VATAmount").Visible = False
            Me.view.Columns("AmountLCY").Visible = False
            Me.view.Columns("DocumentDate").Caption = "Document Date"
            Me.view.Columns("DocumentDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("DocumentType").Visible = False
            Me.view.Columns("Description").Caption = "Remarks"
            Me.view.Columns("BusinessPartnerCode").Visible = False
            Me.view.Columns("BusinessPartnerName").Caption = "Supplier"
            Untils.SetGridColumnIsNumber(Me.view.Columns("Qty"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("VATRate"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("VATAmount"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("AmountLCY"), True)
            Untils.SetGridColumnIsNumber(Me.view.Columns("UnitPrice"), True)
            Me.view.Columns("DocumentDate").ColumnEdit = Untils.SetGridColumnDateEdit()
            Me.view.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            Me.view.OptionsBehavior.ReadOnly = True
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.OptionsView.ShowFooter = True
            Me.view.OptionsView.RowAutoHeight = True
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            Dim factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            Dim year As Integer = Untils.Null2ZeroInt(cmbYear.EditValue)
            Me.DataSource = PlantCtrl.Dashboard_CW_Receive_Drilldown(factory, year, pointNo, GlobalData.STRERROR)
            Me.grid.DataSource = Me.DataSource
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Untils.ExportData(Me.view, "Cost")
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
                Dim year As Integer = Untils.Null2ZeroInt(cmbYear.EditValue)
                pointNo = Untils.Null2ZeroInt(point.Tag)
                GetData()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        InitChart()
    End Sub
End Class