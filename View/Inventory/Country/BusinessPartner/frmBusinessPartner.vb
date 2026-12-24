Imports Controller
Imports DevExpress.XtraEditors.Repository

Public Class frmBusinessPartner
    Dim tblSource As New DataTable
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
            ''IdRow, Code, Name, Address, ContactPhone, ContactEmail, TaxCode, Description, AddWho, AddDate, EditWho, EditDate
            Me.view.Columns("IdRow").Visible = False
            Me.view.Columns("Code").Caption = "Code"
            Me.view.Columns("Name").Caption = "Name"
            Me.view.Columns("Address").Caption = "Address"
            Me.view.Columns("ContactPhone").Caption = "Phone"
            Me.view.Columns("ContactEmail").Caption = "Email"
            Me.view.Columns("TaxCode").Caption = "Tax code"
            Me.view.Columns("Description").Caption = "Remarks"
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("EditWho").Visible = False
            Me.view.Columns("EditDate").Visible = False
            Me.view.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateEdit
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("EditWho").Visible = False
            Me.view.Columns("EditDate").Visible = False
            'Me.view.OptionsBehavior.Editable = False
            Me.view.OptionsBehavior.ReadOnly = True
            view.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            view.Columns("Code").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("Code").ColumnEdit = linkEdit
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
            Me.view.Columns("Description").Width = 200
            Me.view.Columns("Address").Width = 500
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try

            If Me.view.FocusedRowHandle < 0 Then Return

            Dim row As DataRow = Me.view.GetFocusedDataRow

            Dim code As String = Untils.Null2Empty(row("Code"))


            frmBusinessPartner_Add_Update.INPUT_DATA_ROW = row
            frmBusinessPartner_Add_Update.INPUT_TYPE = "U"
            frmBusinessPartner_Add_Update.OUTPUT_RESULT = False
            Dim dlg As New frmBusinessPartner_Add_Update
            dlg.ShowDialog()

            If frmBusinessPartner_Add_Update.OUTPUT_RESULT = True Then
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
            tblSource = CWBusinessPartnerCtrl.GetList(GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = tblSource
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

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            frmBusinessPartner_Add_Update.INPUT_DATA_ROW = Nothing
            frmBusinessPartner_Add_Update.INPUT_TYPE = "I"
            frmBusinessPartner_Add_Update.OUTPUT_RESULT = False
            Dim dlg As New frmBusinessPartner_Add_Update
            dlg.ShowDialog()

            If frmBusinessPartner_Add_Update.OUTPUT_RESULT = True Then
                Me.RefreshData()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Untils.ExportData(Me.view, "Business partner")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshData()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class