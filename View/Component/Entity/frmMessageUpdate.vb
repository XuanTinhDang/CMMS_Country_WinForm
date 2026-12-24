Imports System.Media

Public Class frmMessageUpdate
    Public Shared time As Integer
    Private timer As New Timer()
    Dim counter As Integer = 10

    Sub New()
        InitializeComponent()
        InitForm()
    End Sub

    Private Sub InitForm()
        If GlobalData.LANGUAGE = "VN" Then
            Me.lblMessage.Text = String.Format("Ứng dụng sẽ đóng sau {0} giây để cập nhật phiên bản mới", counter)
        Else
            Me.lblMessage.Text = String.Format("Application will be close in {0} seconds for update new version", counter)
        End If
        Me.timer.Enabled = True
        timer.Interval = 1000
        AddHandler Me.timer.Tick, AddressOf TimerTick
    End Sub

    Private Sub TimerTick(sender As Object, e As EventArgs)
        If GlobalData.LANGUAGE = "VN" Then
            Me.lblMessage.Text = String.Format("Ứng dụng sẽ đóng sau {0} giây để cập nhật phiên bản mới", counter)
        Else
            Me.lblMessage.Text = String.Format("Application will be close in {0} seconds for update new version", counter)
        End If
        Me.counter -= 1
        If Me.counter = -1 Then
            Me.timer.Enabled = False
            Application.Exit()
        End If
    End Sub
End Class