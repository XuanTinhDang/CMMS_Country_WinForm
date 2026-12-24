Imports System
Imports System.Data
Imports DevExpress.XtraGauges.Core.Base
Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports coreBase
Imports Model
Imports DevExpress.XtraEditors.Repository


Public Class frmShowDialogInventoryDetail
    Private tblSource As New DataTable()
    Public Shared INPUT_DATASOURCE As DataTable
    Public Shared INPUT_CAPTION As String = ""

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        Me.InitForm()
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            tblSource = INPUT_DATASOURCE
            Me.Text = INPUT_CAPTION
            Me.InitGrid()
            Me.InitEventMaster()
        Finally
            Untils.CloseWaitDialog()
        End Try
        AddHandler Me.Activated, AddressOf Form_Activated
    End Sub

    Private Sub Form_Activated(sender As Object, e As EventArgs)
        grid.ForceInitialize()
        grid.Focus()
        view.FocusedColumn = Me.view.VisibleColumns(0)
        view.FocusedRowHandle = IIf(Me.view.DataRowCount > 0, 0, GridControl.InvalidRowHandle)
        view.ShowEditor()
    End Sub

    Private Sub InitGrid()
        Try
            Me.grid.DataSource = Me.tblSource
            Me.view.Columns("DocumentDate").DisplayFormat.FormatType = Utils.FormatType.DateTime
            Me.view.Columns("DocumentDate").DisplayFormat.FormatString = "{0:dd/MM/yyyy}"
            Me.view.Columns("ItemNo").Visible = False
            Me.view.Columns("UOM").Visible = False
            Me.view.Columns("Quantity").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            Me.view.Columns("Quantity").DisplayFormat.FormatString = "###,###,###,###,###,###,##0.###"
            Me.view.Columns("Quantity").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Sum, " {0:n0}")
            Me.view.Columns("Quantity").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Sum, " {0:n0}")
            Me.view.Columns("UnitPrice").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            Me.view.Columns("UnitPrice").DisplayFormat.FormatString = "###,###,###,###,###,###,##0.###"
            Me.view.Columns("VAT").Caption = "% VAT"
            Me.view.Columns("VAT").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            Me.view.Columns("VAT").DisplayFormat.FormatString = "###,###,###,###,###,###,##0.###"
            Me.view.Columns("AmountLCY").DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
            Me.view.Columns("AmountLCY").DisplayFormat.FormatString = "###,###,###,###,###,###,##0.###"
            Me.view.Columns("SourceNo").Visible = False
            Me.view.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
            Me.view.OptionsView.EnableAppearanceEvenRow = True
            Me.view.OptionsView.EnableAppearanceOddRow = True
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.IndicatorWidth = 32
            Me.view.OptionsBehavior.Editable = True
            Me.view.OptionsBehavior.ReadOnly = True
            Me.view.OptionsView.ShowAutoFilterRow = True
            'cho phép chọn nhiều giá trị trên filter
            Me.view.Columns("DocumentType").OptionsFilter.FilterPopupMode = DevExpress.XtraGrid.Columns.FilterPopupMode.CheckedList

            Dim tblDocumentType As New DataTable
            tblDocumentType.Columns.Add("Code", GetType(Integer))
            tblDocumentType.Columns.Add("Name", GetType(String))
            tblDocumentType.Rows.Add(10, "Purchase receipt")
            tblDocumentType.Rows.Add(11, "Purchase other")
            tblDocumentType.Rows.Add(-10, "Delivery")
            'tblDocumentType.Rows.Add(6, "Xuất kho")
            tblDocumentType.Rows.Add(-40, "Adjust (-)")
            tblDocumentType.Rows.Add(40, "Adjust (+)")
            view.Columns("DocumentType").ColumnEdit = CodeUnit.InitRepositoryLookupEdit(tblDocumentType, "Code", "Name")
            Me.view.BestFitColumns()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub InitEventMaster()
        Try
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub frmShowDialogInventoryDetail_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Untils.ExportData(Me.view, "ChiTietNhapXuat", 1)
    End Sub
End Class