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
Imports Model
Imports coreBase
Public Class frmSystemUser_Add
    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared INPUT_TYPE As String
    Public Shared OUTPUT_RESULT As Boolean
    Sub New()
        InitializeComponent()
        Untils.ChangeLanguage(Me)
        InitForm()
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            Dim tblEmployee As New DataTable
            tblEmployee = EmployeeCtrl.GetList(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbEmployee, tblEmployee, "Code", "FullName", "", "--- Chọn nhân viên ---")
            Dim tblGroup As New DataTable
            tblGroup = SystemGroupUserCtrl.GetData(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbGroupUser, tblGroup, "Code", "Name", "", "--- Chọn nhóm người dùng ---")

            OUTPUT_RESULT = False
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

#Region "Save data"
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            OUTPUT_RESULT = False
            If CheckDataIsValid() = False Then Return
            If Untils.ShowQuestionMessageBox("Save") = False Then Exit Sub

            Untils.ShowWaitDialog(Me, "Saving...")
            GlobalData.STRERROR = ""

            Dim info As New SystemUserInfo
            info.UserName = Me.txtUsername.Text.Trim
            info.Pass = coreBase.Security.EncryptMD5(Me.txtPassword.Text.Trim)
            info.PasswordMobile = txtPasswordMobile.Text.Trim
            info.EmployeeNo = Untils.Null2Empty(cmbEmployee.EditValue)
            info.GroupUser = Untils.Null2Empty(cmbGroupUser.EditValue)
            info.BranchID = ""
            info.IsActived = 0
            info.IsUsed = CInt(IIf(chkActive.Checked = True, 1, 0))
            info.AddWho = GlobalData.configSystem.UserName
            info.AddDate = Now
            info.EditWho = GlobalData.configSystem.UserName
            info.EditDate = Now
            info.AllowChangeLanguage = 1
            info.DefaultLanguage = "VN"
            info.Exported = 0

            SystemUserCtrl.Insert(info, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If


            OUTPUT_RESULT = True
            Me.Close()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Function CheckDataIsValid() As Boolean
        Dim result As Boolean = False

        Try
            Dim userName As String = txtUsername.Text.Trim
            If userName = "" Then
                Untils.ShowMessageBox("Tên đăng nhập không được để trống")
                Me.txtUsername.Focus()
                Return result
            End If

            GlobalData.STRERROR = ""
            If SystemUserCtrl.CheckUserIsExist(userName, GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Tên người dùng tồn tại")
                Me.txtUsername.Focus()
                Me.txtUsername.SelectAll()
                Return result
            End If

            If Me.txtPassword.Text.Trim() = "" Then
                Untils.ShowMessageBox("Mật khẩu không được để trống")
                Me.txtPassword.Focus()
                Return result
            End If

            If Me.cmbGroupUser.ItemIndex < 0 Then
                Untils.ShowMessageBox("Nhóm người dùng không được để trống")
                Me.cmbGroupUser.Focus()
                Return result
            End If
            result = True
        Catch ex As Exception

        End Try

        Return result
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        OUTPUT_RESULT = False
        Me.Close()
    End Sub

    Private Sub cmbCopyFrom_ButtonClick(sender As Object, e As XtraEditors.Controls.ButtonPressedEventArgs) Handles cmbEmployee.ButtonClick, cmbGroupUser.ButtonClick
        Select Case e.Button.Caption
            Case "delete"
                Me.cmbEmployee.EditValue = Nothing
        End Select
    End Sub

    Private Sub frmSystemUser_Add_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Me.txtUsername.Focus()
    End Sub

    Private Sub cmbEmployee_ButtonClick(sender As Object, e As XtraEditors.Controls.ButtonPressedEventArgs) Handles cmbEmployee.ButtonClick
        Select Case e.Button.Caption
            Case "delete"
                Me.cmbEmployee.EditValue = Nothing
        End Select
    End Sub

    Private Sub txtPassword_KeyUp(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyUp
        txtPasswordMobile.Text = txtPassword.Text
    End Sub

#End Region

End Class