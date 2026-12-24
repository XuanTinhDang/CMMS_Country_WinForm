Imports System
Imports System.Data

Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Utils
Imports Controller
Imports coreBase

Public Class frmCWEquipCategory
    Dim tblSource As New DataTable

    Dim tblRoute As New DataTable
    Dim flagForm As Boolean = False
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            Me.lblTitle.Text = Me.Text

            InitGrid()

            AddHandler Me.Activated, AddressOf Form_Activated
            Untils.ChangeLanguage(Me)
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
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

            Me.view.Columns("IdRow").Visible = False

            Me.view.Columns("Code").Caption = "Code (*)"
            Me.view.Columns("Name").Caption = "Name (*)"
            Me.view.Columns("Description").Caption = "Remarks"

            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit

            Me.view.Columns("EditWho").Visible = False
            Me.view.Columns("EditDate").Visible = False
            Me.view.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("EditWho").Visible = False
            Me.view.Columns("EditDate").Visible = False

            'Me.view.OptionsBehavior.Editable = False
            Me.view.OptionsBehavior.ReadOnly = True
            View.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            view.Columns("Code").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("Code").ColumnEdit = linkEdit
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.view.FocusedRowHandle < 0 Then Return
            Dim row As DataRow = Me.view.GetFocusedDataRow
            Dim code As String = Untils.Null2Empty(row("Code"))
            frmCWEquipCategory_Edit.INPUT_DATA_ROW = row
            frmCWEquipCategory_Edit.INPUT_TYPE = "U"
            frmCWEquipCategory_Edit.OUTPUT_RESULT = False
            Dim dlg As New frmCWEquipCategory_Edit
            dlg.ShowDialog()

            If frmCWEquipCategory_Edit.OUTPUT_RESULT = True Then
                Me.RefreshData()
                Dim iRow As Integer = view.LocateByValue("Code", code)
                Me.view.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle
                Me.view.FocusedRowHandle = iRow
                Me.view.SelectRow(iRow)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            tblSource = CWEquipmentCategoryCtrl.GetList(GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = tblSource
            Me.view.BestFitColumns()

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

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Untils.ExportData(Me.view, "Equipment Category")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        frmCWEquipCategory_Edit.INPUT_DATA_ROW = Nothing
        frmCWEquipCategory_Edit.INPUT_TYPE = "I"
        frmCWEquipCategory_Edit.OUTPUT_RESULT = False
        Dim dlg As New frmCWEquipCategory_Edit
        dlg.ShowDialog()

        If frmCWEquipCategory_Edit.OUTPUT_RESULT = True Then
            Me.RefreshData()
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshData()
    End Sub
End Class