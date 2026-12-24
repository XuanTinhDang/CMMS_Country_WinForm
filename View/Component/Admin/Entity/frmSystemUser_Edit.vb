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
Public Class frmSystemUser_Edit
    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared OUTPUT_RESULT As Boolean

    Sub New()
        InitializeComponent()
        Untils.ChangeLanguage(Me)
        InitForm()
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            If INPUT_DATA_ROW Is Nothing Then Return
            Me.txtUsername.Text = Untils.Null2Empty(INPUT_DATA_ROW("UserName"))

            Me.txtPassword.Text = Untils.Null2Empty(INPUT_DATA_ROW("Pass"))
            Me.txtPassword.Properties.ReadOnly = True
            Me.txtPassword.Tag = 0

            Me.txtPasswordMobile.Text = Untils.Null2Empty(INPUT_DATA_ROW("PasswordMobile"))
            Me.txtPasswordMobile.Properties.ReadOnly = True
            Me.txtPasswordMobile.Tag = 0

            Dim tblEmployee As New DataTable
            tblEmployee = EmployeeCtrl.GetList(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbEmployee, tblEmployee, "Code", "FullName", "", "--- Chọn nhân viên ---")


            Dim tblGroup As New DataTable
            tblGroup = SystemGroupUserCtrl.GetData(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbGroupUser, tblGroup, "Code", "Name", "", "--- Chọn nhóm người dùng ---")



            Me.cmbEmployee.EditValue = Untils.Null2Empty(INPUT_DATA_ROW("EmployeeNo"))
            Me.cmbGroupUser.EditValue = Untils.Null2Empty(INPUT_DATA_ROW("GroupUser"))


            If Untils.Null2ZeroInt(INPUT_DATA_ROW("IsUsed")) = 1 Then
                chkActive.Checked = True
            Else
                chkActive.Checked = False
            End If

            OUTPUT_RESULT = False
        Catch ex As Exception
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
            info.IdRow = Untils.Null2ZeroInt(INPUT_DATA_ROW("IdRow"))
            info.UserName = Me.txtUsername.Text.Trim

            If CInt(Me.txtPassword.Tag) = 1 Then
                info.Pass = coreBase.Security.EncryptMD5(Me.txtPassword.Text.Trim)
            Else
                info.Pass = Me.txtPassword.Text.Trim
            End If
            info.PasswordMobile = Me.txtPasswordMobile.Text.Trim

            info.EmployeeNo = Untils.Null2Empty(cmbEmployee.EditValue)
            info.GroupUser = Untils.Null2Empty(cmbGroupUser.EditValue)
            info.IsUsed = CInt(IIf(chkActive.Checked = True, 1, 0))
            info.EditWho = GlobalData.configSystem.UserName
            info.EditDate = Now
            info.Exported = 0
            SystemUserCtrl.Update(info, GlobalData.STRERROR)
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
            Dim idRow As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("IdRow"))
            If userName = "" Then
                Untils.ShowMessageBox("Tên đăng nhập không được để trống")
                Me.txtUsername.Focus()
                Return result
            End If

            GlobalData.STRERROR = ""
            'If SystemUserCtrl.CheckUserIsExist(userName, GlobalData.STRERROR) = True Then
            '    Untils.ShowMessageBox("Tên người dùng tồn tại")
            '    Me.txtUsername.Focus()
            '    Me.txtUsername.SelectAll()
            '    Return result
            'End If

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


    Private Sub frmSystemUser_Edit_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Me.btnSave.Focus()
    End Sub

    Private Sub cmbEmployee_ButtonClick(sender As Object, e As XtraEditors.Controls.ButtonPressedEventArgs) Handles cmbEmployee.ButtonClick
        Select Case e.Button.Caption
            Case "delete"
                Me.cmbEmployee.EditValue = Nothing
        End Select
    End Sub

    Private Sub txtPassword_ButtonClick(sender As Object, e As XtraEditors.Controls.ButtonPressedEventArgs) Handles txtPassword.ButtonClick
        Select Case e.Button.Caption
            Case "clear"
                Me.txtPassword.Text = ""
                Me.txtPassword.ReadOnly = False
                txtPassword.Tag = 1
                Me.txtPassword.Focus()
        End Select
    End Sub

    Private Sub txtPasswordMobile_ButtonClick(sender As Object, e As XtraEditors.Controls.ButtonPressedEventArgs) Handles txtPasswordMobile.ButtonClick
        Select Case e.Button.Caption
            Case "clear"
                Me.txtPasswordMobile.Text = ""
                Me.txtPasswordMobile.ReadOnly = False
                txtPasswordMobile.Tag = 1
                Me.txtPasswordMobile.Focus()
        End Select
    End Sub





#End Region

End Class