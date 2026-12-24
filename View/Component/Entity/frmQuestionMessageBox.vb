Imports System.Media
Public Class frmQuestionMessageBox

    Public Shared strMessage As String
    Public Shared isQuestion As Boolean


    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        isQuestion = True
        Me.Close()
    End Sub

    Private Sub frmQuestionMessageBox_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        isQuestion = False
        Me.lblMessage.Text = strMessage
        SystemSounds.Beep.Play()
    End Sub

    Private Sub frmQuestionMessageBox_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        isQuestion = False
        Me.btnOk.Focus()
    End Sub

    Private Sub btnNo_Click(sender As Object, e As EventArgs) Handles btnNo.Click
        isQuestion = False
        Me.Close()
    End Sub
End Class