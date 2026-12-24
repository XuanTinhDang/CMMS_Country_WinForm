Imports System.Media
Public Class frmMessageBoxAutoHide

    Public Shared strMessage As String
    Private timer As New Timer()
    Private counter As Integer = 0

    Private Sub btnOk_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub frmMessageBoxAutoHide_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.lblMessage.Text = strMessage
        SystemSounds.Beep.Play()
        Me.counter = 0
        Me.timer.Interval = 200
        Me.timer.Enabled = True
        AddHandler Me.timer.Tick, AddressOf TimerTick
    End Sub


    Private Sub TimerTick(sender As Object, e As EventArgs)
        Me.counter += 1
        If Me.counter = 5 Then
            Me.counter = 0
            Me.timer.Enabled = False
            MyBase.Close()
        End If
    End Sub
End Class