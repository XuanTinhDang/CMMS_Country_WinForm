Imports Controller
Imports Model
Public Class frmLogin

    Public Shared OUT_RESULT As Boolean

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        OUT_RESULT = False
    End Sub


    Private Sub btnSignIn_Click(sender As Object, e As EventArgs) Handles btnSignIn.Click
        Login2System()
    End Sub

    Private Sub Login2System()
        If Me.txtUserName.Text.Trim() = "" Then
            Untils.ShowMessageBox("Username is required")
            Me.txtUserName.Focus()
            Me.txtUserName.SelectAll()
            Return
        End If
        Dim info As New SystemUserInfo
        info.UserName = Me.txtUserName.Text.Trim()
        info.Pass = coreBase.Security.EncryptMD5(Me.txtPassword.Text.Trim())
        ' Dim tt As String = coreBase.Security.DecryptMD5(coreBase.Security.EncryptMD5(Me.txtPassword.Text.Trim()))
        Dim isValidate As Boolean = False

        Try
            GlobalData.STRERROR = ""
            Untils.ShowWaitDialog(Me, "Login...")
            isValidate = SystemUserCtrl.CheckUserLoginIsValidate(info, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.CloseWaitDialog()
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            If isValidate = True Then
                GlobalData.configSystem.UserName = info.UserName
                GlobalData.configSystem.PostingGroup = info.GroupUser.Trim()
                GlobalData.configSystem.EmployeeNo = info.EmployeeNo.Trim()


                'GlobalData.configSystem.Warehouse = SystemGroupAccessWarehouseCtrl.GetListWarehouseByGroupUser(GlobalData.configSystem.PostingGroup, GlobalData.STRERROR)
                'If (GlobalData.STRERROR <> "") Then
                '    Untils.CloseWaitDialog()
                '    Untils.ShowMessageBox("Lỗi Khi Lấy Danh Sách Kho Được Phép Truy Cập!")
                '    Return
                'End If



                'ghi log
                GlobalData.sysLog = New SystemLogInfo()
                GlobalData.sysLog.UserName = info.UserName
                GlobalData.sysLog.FullName = GlobalData.configSystem.EmployeeNo
                GlobalData.sysLog.GroupUser = info.GroupUser
                GlobalData.sysLog.IPAddress = Untils.GetIPLAN() 'Untils.GetIPAddress()

                GlobalData.sysLog.HostName = Untils.GetHostName()
                GlobalData.sysLog.Action = "Login"
                SystemLogCtrl.UserLogin(GlobalData.sysLog, GlobalData.STRERROR)

                If Me.chkRemember.Checked = True Then

                    My.Settings.Default.UserName = GlobalData.configSystem.UserName
                    My.Settings.Default.RememberUid = True
                    My.Settings.Default.Save()

                Else

                    My.Settings.Default.UserName = ""
                    My.Settings.Default.RememberUid = False
                    My.Settings.Default.Save()

                End If
                OUT_RESULT = True
                Me.Close()

            Else
                Untils.CloseWaitDialog()
                Me.lblMessage.Visible = True


                Me.txtPassword.Focus()
                Me.txtPassword.SelectAll()
            End If
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub

    Private Sub frmLogin_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Try
            txtUserName.Text = My.Settings.Default.UserName.ToString()
            chkRemember.Checked = My.Settings.Default.RememberUid
            Me.txtUserName.Focus()
            If GlobalData.LANGUAGE = "VN" Then
                Untils.ChangeLanguage(Me)
            End If
            If GlobalData.LANGUAGE = "VN" Then
                linkResetPass.Text = "Thay đổi mật khẩu"
                txtUserName.Properties.NullValuePrompt = "Mã người dùng"
                txtPassword.Properties.NullValuePrompt = "Mật khẩu"
            End If
            If txtUserName.Text.ToUpper = "ADMIN" Then
                txtPassword.Text = "i@s"
            End If
        Catch ex As Exception

        End Try

    End Sub

    Private Sub linkResetPass_Click(sender As Object, e As EventArgs) Handles linkResetPass.Click
        Dim dlg As New frmResetPassword
        dlg.ShowDialog()
    End Sub

End Class