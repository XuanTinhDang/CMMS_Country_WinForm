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
Public Class frmResetPassword

    Public Shared OUT_RESULT As Boolean

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        OUT_RESULT = False
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ResetPass()
    End Sub

    Private Sub ResetPass()

        Dim userName As String = Me.txtUserName.Text.Trim()
        If userName = "" Then
            Untils.ShowMessageBox("Username is required")
            Me.txtUserName.Focus()
            Me.txtUserName.SelectAll()
            Return
        End If

        Dim passWord As String = Me.txtOldPassword.Text.Trim()
        If passWord = "" Then
            Untils.ShowMessageBox("Old password is required")
            Me.txtOldPassword.Focus()
            Me.txtOldPassword.SelectAll()
            Return
        End If


        If Me.txtNewPassword.Text.Trim() = "" Then
            Untils.ShowMessageBox("New password is required")
            Me.txtNewPassword.Focus()
            Me.txtNewPassword.SelectAll()
            Return
        End If


        Dim info As New SystemUserInfo
        info.UserName = userName
        info.Pass = coreBase.Security.EncryptMD5(passWord)

        Dim isValidate As Boolean = False
        GlobalData.STRERROR = ""

        isValidate = SystemUserCtrl.CheckUserLoginIsValidate(info, GlobalData.STRERROR)
        If GlobalData.STRERROR <> "" Then
            Untils.ShowMessageBox(GlobalData.STRERROR)
            Return
        End If

        If isValidate = False Then
            Untils.ShowMessageBox("User Name Or Password Is Not Correct")
            Me.txtUserName.Focus()
            Me.txtUserName.SelectAll()
            Return
        End If

        Try
            GlobalData.STRERROR = ""
            Untils.ShowWaitDialog(Me, "Saving...")

            info.Pass = coreBase.Security.EncryptMD5(Me.txtNewPassword.Text.Trim())
            info.EditWho = userName
            info.Exported = 0
            SystemUserCtrl.ChangePass(info, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.CloseWaitDialog()
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If



            OUT_RESULT = True
            Me.Close()

        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub

    Private Sub frmResetPassword_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Me.txtUserName.Focus()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Close()
    End Sub
End Class