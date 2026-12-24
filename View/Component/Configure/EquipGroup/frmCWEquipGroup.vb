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

Public Class frmCWEquipGroup
    Dim tblLevel1 As New DataTable

    Dim tblLevel2 As New DataTable

    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            Me.lblTitle.Text = Me.Text
            InitGridLevel01()
            InitGridLevel02()
            AddHandler Me.viewLevel01.FocusedRowChanged, AddressOf viewLevel01_FocusedRowChanged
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
    End Sub

#Region "Grid Level 01"
    Private Sub InitGridLevel01()
        Try
            GetDataLevel01()

            Me.viewLevel01.Columns("IdRow").Visible = False
            Me.viewLevel01.Columns("Exported").Visible = False
            Me.viewLevel01.Columns("GroupCode").Visible = False
            Me.viewLevel01.Columns("Code").Caption = "Code (*)"
            Me.viewLevel01.Columns("Name").Caption = "Name (*)"
            Me.viewLevel01.Columns("Description").Visible = False
            Me.viewLevel01.Columns("PlantId").Visible = False
            Me.viewLevel01.Columns("AddWho").Visible = False
            Me.viewLevel01.Columns("AddDate").Visible = False
            Me.viewLevel01.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewLevel01.Columns("EditWho").Visible = False
            Me.viewLevel01.Columns("EditDate").Visible = False
            Me.viewLevel01.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.viewLevel01.OptionsBehavior.ReadOnly = True
            viewLevel01.OptionsView.ShowFooter = True
            Me.viewLevel01.OptionsView.ColumnAutoWidth = False
            viewLevel01.Columns("Code").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.viewLevel01.Columns("Code").ColumnEdit = linkEdit
            AddHandler Me.viewLevel01.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.viewLevel01.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.viewLevel01.FocusedRowHandle < 0 Then Return
            Dim row As DataRow = Me.viewLevel01.GetFocusedDataRow
            Dim code As String = Untils.Null2Empty(row("Code"))
            frmCWEquipGroup_Element.INPUT_DATA_ROW = row
            frmCWEquipGroup_Element.INPUT_TYPE = "U"
            frmCWEquipGroup_Element.INPUT_LEVEL = "1"
            frmCWEquipGroup_Element.INPUT_PARENT_CODE = ""
            frmCWEquipGroup_Element.OUTPUT_RESULT = False
            Dim dlg As New frmCWEquipGroup_Element
            dlg.ShowDialog()
            If frmCWEquipGroup_Element.OUTPUT_RESULT = True Then
                Me.RefreshData()
                Dim iRow As Integer = viewLevel01.LocateByValue("Code", code)
                Me.viewLevel01.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle
                Me.viewLevel01.FocusedRowHandle = iRow
                Me.viewLevel01.SelectRow(iRow)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetDataLevel01()
        Try
            GlobalData.STRERROR = ""
            tblLevel1 = CWEquipmentGroupCtrl.GetList("1", "", GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.gridLevel01.DataSource = tblLevel1
            Me.viewLevel01.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub viewLevel01_FocusedRowChanged(sender As Object, e As Views.Base.FocusedRowChangedEventArgs)
        Try
            GetDataLevel02()
        Catch ex As Exception

        End Try
    End Sub

#End Region

#Region "Grid Level 02"
    Private Sub InitGridLevel02()
        Try
            GetDataLevel02()
            Me.viewLevel02.Columns("IdRow").Visible = False
            Me.viewLevel02.Columns("GroupCode").Visible = False
            Me.viewLevel02.Columns("Exported").Visible = False
            Me.viewLevel02.Columns("Code").Caption = "Code (*)"
            Me.viewLevel02.Columns("Name").Caption = "Name (*)"
            Me.viewLevel02.Columns("Description").Visible = False
            Me.viewLevel02.Columns("PlantId").Visible = False
            Me.viewLevel02.Columns("AddWho").Visible = False
            Me.viewLevel02.Columns("AddDate").Visible = False
            Me.viewLevel02.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewLevel02.Columns("EditWho").Visible = False
            Me.viewLevel02.Columns("EditDate").Visible = False
            Me.viewLevel02.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.viewLevel02.OptionsBehavior.ReadOnly = True
            viewLevel02.OptionsView.ShowFooter = True
            Me.viewLevel02.OptionsView.ColumnAutoWidth = False
            viewLevel02.Columns("Code").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink_2
            Me.viewLevel02.Columns("Code").ColumnEdit = linkEdit
            AddHandler Me.viewLevel02.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.viewLevel02.BestFitColumns()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink_2(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.viewLevel01.FocusedRowHandle < 0 Then
                Return
            End If

            If Me.viewLevel02.FocusedRowHandle < 0 Then Return
            Dim row As DataRow = Me.viewLevel02.GetFocusedDataRow
            Dim code As String = Untils.Null2Empty(row("Code"))
            frmCWEquipGroup_Element.INPUT_DATA_ROW = row
            frmCWEquipGroup_Element.INPUT_TYPE = "U"
            frmCWEquipGroup_Element.INPUT_LEVEL = "2"
            frmCWEquipGroup_Element.INPUT_PARENT_CODE = Untils.Null2Empty(viewLevel01.GetFocusedRowCellValue("Code"))
            frmCWEquipGroup_Element.OUTPUT_RESULT = False
            Dim dlg As New frmCWEquipGroup_Element
            dlg.ShowDialog()
            If frmCWEquipGroup_Element.OUTPUT_RESULT = True Then
                Me.RefreshData2()
                Dim iRow As Integer = viewLevel02.LocateByValue("Code", code)
                Me.viewLevel02.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle
                Me.viewLevel02.FocusedRowHandle = iRow
                Me.viewLevel02.SelectRow(iRow)
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetDataLevel02()
        Try
            GlobalData.STRERROR = ""

            Dim parentCode As String = ""

            If Me.viewLevel01.FocusedRowHandle >= 0 Then
                parentCode = Untils.Null2Empty(viewLevel01.GetFocusedRowCellValue("Code"))
            End If

            tblLevel2 = CWEquipmentGroupCtrl.GetList("2", parentCode, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.gridLevel02.DataSource = tblLevel2
            Me.viewLevel02.BestFitColumns()

        Catch ex As Exception

        End Try
    End Sub
#End Region

    Private Sub RefreshData()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            GetDataLevel01()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub RefreshData2()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            GetDataLevel02()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs)
        Untils.ExportData(Me.viewLevel01, "Equipment Group 01")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click

        frmCWEquipGroup_Element.INPUT_DATA_ROW = Nothing
        frmCWEquipGroup_Element.INPUT_TYPE = "I"
        frmCWEquipGroup_Element.INPUT_LEVEL = "1"
        frmCWEquipGroup_Element.INPUT_PARENT_CODE = ""
        frmCWEquipGroup_Element.OUTPUT_RESULT = False
        Dim dlg As New frmCWEquipGroup_Element
        dlg.ShowDialog()

        If frmCWEquipGroup_Element.OUTPUT_RESULT = True Then
            Me.RefreshData()
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnAddLevel2_Click(sender As Object, e As EventArgs) Handles btnAddLevel2.Click

        If Me.viewLevel01.FocusedRowHandle < 0 Then
            Return
        End If
        frmCWEquipGroup_Element.INPUT_DATA_ROW = Nothing
        frmCWEquipGroup_Element.INPUT_TYPE = "I"
        frmCWEquipGroup_Element.INPUT_LEVEL = "2"
        frmCWEquipGroup_Element.INPUT_PARENT_CODE = Untils.Null2Empty(viewLevel01.GetFocusedRowCellValue("Code"))

        frmCWEquipGroup_Element.OUTPUT_RESULT = False
        Dim dlg As New frmCWEquipGroup_Element
        dlg.ShowDialog()

        If frmCWEquipGroup_Element.OUTPUT_RESULT = True Then
            Me.RefreshData2()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            GlobalData.STRERROR = ""
            Dim code As String = Untils.Null2Empty(viewLevel01.GetFocusedDataRow("Code"))
            Dim idRow As Integer = Untils.Null2ZeroInt(viewLevel01.GetFocusedDataRow("IdRow"))

            If CWEquipmentGroupCtrl.CheckRelationship(code, "1", GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Không thể xóa")
                Return
            End If
            If Untils.ShowQuestionMessageBox("Delete") = False Then Exit Sub

            Untils.ShowWaitDialog(Me, "Deleting...")
            GlobalData.STRERROR = ""

            CWEquipmentGroupCtrl.Delete(idRow, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            RefreshData()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub btnDeleteLevel2_Click(sender As Object, e As EventArgs) Handles btnDeleteLevel2.Click
        Try
            GlobalData.STRERROR = ""
            Dim code As String = Untils.Null2Empty(viewLevel02.GetFocusedDataRow("Code"))
            Dim idRow As Integer = Untils.Null2ZeroInt(viewLevel02.GetFocusedDataRow("IdRow"))

            If CWEquipmentGroupCtrl.CheckRelationship(code, "2", GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Không thể xóa")
                Return
            End If
            If Untils.ShowQuestionMessageBox("Delete") = False Then Exit Sub

            Untils.ShowWaitDialog(Me, "Deleting...")
            GlobalData.STRERROR = ""

            CWEquipmentGroupCtrl.Delete(idRow, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            RefreshData()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
End Class