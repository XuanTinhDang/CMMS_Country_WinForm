Imports Controller
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports System.Xml
Imports System.Linq
Imports coreBase
Imports System.IO
Imports System.Xml.Linq
Imports Model
Imports System.Text.RegularExpressions
Imports System.Drawing.Imaging
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraTreeList
Public Class FrmListEmployee
    Dim tblEmployee As DataTable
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
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
    Private Sub InitGrid()
        Try
            GetData()
            ''IdRow,Code,LastName,FirstName,FullName,JobTitle,Department,HandPhone,Email,Picture,EditWho,EditDate
            viewEmployee.Columns("IdRow").Visible = False
            viewEmployee.Columns("Code").Caption = "Code"
            viewEmployee.Columns("LastName").Caption = "Last Name"
            viewEmployee.Columns("FirstName").Caption = "First Name"
            viewEmployee.Columns("FullName").Caption = "Full Name"
            viewEmployee.Columns("JobTitle").Caption = "Job Title"
            viewEmployee.Columns("Department").Caption = "Department"
            viewEmployee.Columns("HandPhone").Caption = "Phone"
            viewEmployee.Columns("Email").Caption = "Email"
            viewEmployee.Columns("Picture").Visible = False
            viewEmployee.Columns("EditDate").Visible = False
            viewEmployee.Columns("EditWho").Visible = False
            viewEmployee.Columns("AddDate").Visible = False
            viewEmployee.Columns("AddWho").Visible = False
            viewEmployee.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            viewEmployee.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.viewEmployee.Columns("Code").ColumnEdit = linkEdit
            viewEmployee.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            tblEmployee = SystemUserCtrl.GetListEmployee(GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.ControlEmployee.DataSource = tblEmployee
            viewEmployee.OptionsView.ColumnAutoWidth = False
            Me.viewEmployee.BestFitColumns()
            viewEmployee.OptionsBehavior.ReadOnly = True

        Catch ex As Exception

        End Try
    End Sub
    Private Sub refreshlistEmployee()
        GetData()
    End Sub
    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.viewEmployee.FocusedRowHandle < 0 Then Return
            Dim row As DataRow = Me.viewEmployee.GetFocusedDataRow
            Dim idRow As Integer = Untils.Null2ZeroInt(row("IdRow"))
            FrmEmployee_Edit.INPUT_DATA_ROW = row
            Dim dlg As New FrmEmployee_Edit
            dlg.ShowDialog()

            If FrmEmployee_Edit.OUTPUT_RESULT = True Then
                GetData()
                Dim iRow As Integer = viewEmployee.LocateByValue("IdRow", idRow)
                Me.viewEmployee.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle
                Me.viewEmployee.FocusedRowHandle = iRow


                Me.viewEmployee.UnselectRow(Me.viewEmployee.FocusedRowHandle)
                Me.viewEmployee.FocusedRowHandle = iRow
                Me.viewEmployee.SelectRow(iRow)
                Me.viewEmployee.BestFitColumns()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Try
            Dim frm As New FrmEmployee_Add
            frm.ShowDialog()
            If FrmEmployee_Add.OUTPUT_RESULT = True Then
                GetData()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Try
            Untils.ExportData(Me.viewEmployee, "Danh sách nhân viên")
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
        Me.Dispose()
    End Sub
End Class