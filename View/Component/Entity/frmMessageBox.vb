Imports System.Media
Public Class frmMessageBox

    Public Shared strMessage As String


    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        Me.Close()
    End Sub

    Private Sub frmMessageBox_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblMessage.Text = strMessage
        SystemSounds.Beep.Play()
    End Sub

    Private Sub frmMessageBox_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        Me.btnOk.Focus()
    End Sub
End Class