Imports Controller
Imports DevExpress.Utils
Imports DevExpress
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting

Public Class frmCW_Report_MaintenancePlanByEachMonth
    Dim tblSource As New DataTable
    Dim flagForm As Boolean = False
    Dim tblFactory As New DataTable
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            Me.lblTitle.Text = Me.Text
            For i As Integer = 2020 To 2050
                cmbYear.Properties.Items.Add(i)
            Next
            cmbYear.EditValue = Now.Date.Year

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
            InitGrid()
            InitEventFilter()
            AddHandler Me.Activated, AddressOf Form_Activated
            Untils.ChangeLanguage(Me)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub Form_Activated(sender As Object, e As EventArgs)
        Try
            If Me.flagForm = False Then
                Me.flagForm = True
            Else
                Me.RefreshData()
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub InitGrid()
        Try
            GetData()
            Me.view.Columns("Zone").Group()
            Me.view.Columns("EquipID").Visible = False
            Me.view.Columns("Code").Visible = False
            Me.view.Columns("PlantId").Visible = False
            Me.view.Columns("Name").Caption = "Equip name"
            Me.view.Columns("Zone").Caption = "Zone"
            ''Me.view.Columns("EquipCategory").Caption = "Equip Category"
            Me.view.Columns("Location").Visible = False
            Me.view.Columns("Frequency").Visible = False
            Me.view.Columns("WorkCode").Caption = "Work Code"
            Me.view.Columns("WorkName").Caption = "Work name"
            Me.view.Columns("1").Caption = "Tháng 1"
            Me.view.Columns("2").Caption = "Tháng 2"
            Me.view.Columns("3").Caption = "Tháng 3"
            Me.view.Columns("4").Caption = "Tháng 4"
            Me.view.Columns("5").Caption = "Tháng 5"
            Me.view.Columns("6").Caption = "Tháng 6"
            Me.view.Columns("7").Caption = "Tháng 7"
            Me.view.Columns("8").Caption = "Tháng 8"
            Me.view.Columns("9").Caption = "Tháng 9"
            Me.view.Columns("10").Caption = "Tháng 10"
            Me.view.Columns("11").Caption = "Tháng 11"
            Me.view.Columns("12").Caption = "Tháng 12"
            Me.view.Columns("WorkCode").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("WorkName").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("1").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("2").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("3").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("4").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("5").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("6").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("7").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("8").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("9").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("10").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("11").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.Columns("12").OptionsColumn.AllowMerge = DefaultBoolean.False
            Me.view.OptionsBehavior.ReadOnly = True
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.OptionsView.AllowCellMerge = True
            'Untils.SetGridColumnIsNumber(Me.view.Columns("Downtime"), True)
            Me.view.Columns("WorkName").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Dim imageComboCCRConfirm As RepositoryItemImageComboBox = TryCast(grid.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            Dim imagesCCRConfirm As New DevExpress.Utils.ImageCollection()
            Dim images As New DevExpress.Utils.ImageCollection()
            images.AddImage(imgCollectionStatus.Images(0))
            images.AddImage(imgCollectionStatus.Images(1))
            images.AddImage(imgCollectionStatus.Images(2))
            imageComboCCRConfirm.SmallImages = images
            imageComboCCRConfirm.Items.Add(New ImageComboBoxItem("", 0, 0)) ''không có kế hoạch
            imageComboCCRConfirm.Items.Add(New ImageComboBoxItem("", 1, 1)) '' có kế hoạch chưa hoàn thành or sắp đến
            imageComboCCRConfirm.Items.Add(New ImageComboBoxItem("", 2, 2)) '' có kế hoạch và đã hoàn thành
            imageComboCCRConfirm.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.grid.RepositoryItems.Add(imageComboCCRConfirm)
            view.Columns("1").ColumnEdit = imageComboCCRConfirm
            view.Columns("2").ColumnEdit = imageComboCCRConfirm
            view.Columns("3").ColumnEdit = imageComboCCRConfirm
            view.Columns("4").ColumnEdit = imageComboCCRConfirm
            view.Columns("5").ColumnEdit = imageComboCCRConfirm
            view.Columns("6").ColumnEdit = imageComboCCRConfirm
            view.Columns("7").ColumnEdit = imageComboCCRConfirm
            view.Columns("8").ColumnEdit = imageComboCCRConfirm
            view.Columns("9").ColumnEdit = imageComboCCRConfirm
            view.Columns("10").ColumnEdit = imageComboCCRConfirm
            view.Columns("11").ColumnEdit = imageComboCCRConfirm
            view.Columns("12").ColumnEdit = imageComboCCRConfirm


            Me.view.BestFitColumns()
            Me.view.ExpandAllGroups()
            Me.view.Columns("WorkName").Width = 350
            Me.view.Columns("Name").Width = 350

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""

            Dim year As String = Untils.Null2Empty(Me.cmbYear.EditValue)
            Dim factory As String = Untils.Null2Empty(cmbFactory.EditValue)
            tblSource = PlantCtrl.GetListMaintenancePlanByEachMonth(factory, year, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = tblSource
            Me.view.BestFitColumns()
            Me.view.ExpandAllGroups()
            Me.view.Columns("WorkName").Width = 350
            Me.view.Columns("Name").Width = 350
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RefreshData()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            GetData()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub InitEventFilter()
        Try
            AddHandler Me.cmbYear.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.cmbFactory.EditValueChanged, AddressOf FilterData_EditValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Try
            RefreshData()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Try
            Untils.ExportData(Me.view, "Report maintenance plan eachmonth")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ExportGridToExcel()
        Dim ps As New PrintingSystem()
        Dim link As New PrintableComponentLink(ps)

        AddHandler link.CreateDetailArea, AddressOf Link_CreateDetailArea

        link.Component = grid
        link.CreateDocument()
        link.PrintingSystem.ExportToXlsx("export_with_icons.xlsx")
    End Sub

    Private Sub Link_CreateDetailArea(sender As Object, e As CreateAreaEventArgs)
        Dim gridView As GridView = CType(grid.MainView, GridView)
        Dim cellText As String
        Dim iconIndex As Integer
        Dim icon As Image

        For i As Integer = 0 To gridView.RowCount - 1
            For j As Integer = 0 To gridView.Columns.Count - 1
                If gridView.Columns(j).FieldName = "1" Then
                    iconIndex = CInt(gridView.GetRowCellValue(i, gridView.Columns(j)))
                    icon = imgCollectionStatus.Images(iconIndex)
                    e.Graph.DrawImage(icon, New RectangleF(e.Graph.ClientPageSize.Width * j / gridView.Columns.Count, e.Graph.ClientPageSize.Height * i / gridView.RowCount, 16, 16))
                Else
                    cellText = gridView.GetRowCellDisplayText(i, gridView.Columns(j))
                    e.Graph.DrawString(cellText, New RectangleF(e.Graph.ClientPageSize.Width * j / gridView.Columns.Count, e.Graph.ClientPageSize.Height * i / gridView.RowCount, e.Graph.ClientPageSize.Width / gridView.Columns.Count, e.Graph.ClientPageSize.Height / gridView.RowCount))
                End If
            Next
        Next
    End Sub

End Class