Imports System.Net

Public Class frmZoomPicture
    Public Shared pathEquipPicture As String

    Private Sub FrmZoomDevice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If pathEquipPicture <> "" Then

                If pathEquipPicture.Substring(0, 4).ToUpper <> "HTTP" Then
                    If System.IO.File.Exists(pathEquipPicture) = True Then
                        Me.picEquipment.Image = Image.FromFile(pathEquipPicture)
                    End If
                Else
                    Dim obj As Image = Image.FromStream(WebRequest.Create(pathEquipPicture).GetResponse().GetResponseStream)
                    Me.picEquipment.Image = obj
                End If
            End If

            Me.picEquipment.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch
            Me.picEquipment.Properties.ShowMenu = False
        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub
End Class