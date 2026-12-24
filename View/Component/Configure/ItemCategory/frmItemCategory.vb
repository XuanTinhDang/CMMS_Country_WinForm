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

Public Class frmItemCategory
    Dim tblSource As New DataTable

    Dim tblRoute As New DataTable
    Dim flagForm As Boolean = False
    Sub New()
        InitializeComponent()
        InitForm()
    End Sub

    Private Sub InitForm()
        Try

            Untils.ShowWaitDialog(Me, "Loading...")

            Me.lblTitle.Text = Me.Text

            InitGrid()
            InitFilter()

            AddHandler Me.Activated, AddressOf Form_Activated
            If GlobalData.LANGUAGE = "VN" Then
                Untils.ChangeLanguage(Me)
            End If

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
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("EditWho").Visible = False
            Me.view.Columns("EditDate").Visible = False
            Me.view.Columns("Exported").Visible = False
            Me.view.Columns("Code").Caption = "Code"
            Me.view.Columns("Description").Caption = "Description"
            Me.view.Columns("Name").Caption = "Name"
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("Code").ColumnEdit = linkEdit

            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.Columns("Description").Width = 150
            Me.view.Columns("Name").Width = 200

        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try

            If Me.view.FocusedRowHandle < 0 Then Return

            Dim row As DataRow = Me.view.GetFocusedDataRow
            frmItemCategory_Update.OUTPUT_RESULT = False
            frmItemCategory_Update.INPUT_DATA_ROW = row
            Dim dlg As New frmItemCategory_Update
            dlg.ShowDialog()
            If frmItemCategory_Update.OUTPUT_RESULT = True Then
                RefreshData()
            End If

        Catch ex As Exception

        End Try
    End Sub


    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""

            Dim code As String = Untils.Null2Empty(Me.txtFFCode.Text)
            Dim name As String = Untils.Null2Empty(Me.txtFFName.Text)

            tblSource = ItemCategoryCtrl.GetList(code, name, GlobalData.STRERROR)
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
        SearchData()
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Untils.ExportData(Me.view, "Item List")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        frmItemCategory_Add.OUTPUT_RESULT = False
        Dim dlg As New frmItemCategory_Add
        dlg.ShowDialog()

        If frmItemCategory_Add.OUTPUT_RESULT = True Then
            Me.RefreshData()
        End If
    End Sub


    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshData()
    End Sub


#Region "Filter Data"

    Private Sub InitFilter()
        AddHandler Me.txtFFCode.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFName.EditValueChanged, AddressOf FilterData_EditValueChanged
    End Sub

    Private Sub FilterData_EditValueChanged(sender As Object, e As EventArgs)
        Me.SearchData()
    End Sub

    Private Sub FilterData_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Me.SearchData()
        End If
    End Sub

    Private Sub SearchData()
        Untils.ShowWaitDialog(Me, "Loading...")
        Try
            GetData()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub
#End Region
End Class

