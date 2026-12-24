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
Imports System.Collections.Concurrent
Imports System.IO

Public Class FrmEmployee_Edit
    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared OUTPUT_RESULT As Boolean

    Private Sub btnAttach_Click(sender As Object, e As EventArgs)
        Try
            Dim listFileSelected As New List(Of String)

            Dim filterFile As String = "JPEGs|*.jpg|PNG|*.png|GIFs|*.gif|Bitmaps|*.bmp|All Files|*.*"

            Untils.ShowDialogSelectFiles(listFileSelected, filterFile, False)

            If listFileSelected.Count <= 0 Then Return
            Dim fileName As String = listFileSelected(0)

            Me.pctImage.Image = Image.FromFile(fileName)
            pctImage.Tag = fileName

        Catch ex As Exception

        End Try

    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        OUTPUT_RESULT = False
        INPUT_DATA_ROW = Nothing
        Me.Close()
    End Sub

    Private Sub FrmEmployee_Edit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Untils.ChangeLanguage(Me)
            GlobalData.STRERROR = ""
            txtCode.Text = Untils.Null2Empty(INPUT_DATA_ROW("Code"))
            txtFirstName.Text = Untils.Null2Empty(INPUT_DATA_ROW("FirstName"))
            txtLastName.Text = Untils.Null2Empty(INPUT_DATA_ROW("LastName"))
            txtFullName.Text = Untils.Null2Empty(INPUT_DATA_ROW("FullName"))
            txtJobTitle.Text = Untils.Null2Empty(INPUT_DATA_ROW("JobTitle"))
            txtEmail.Text = Untils.Null2Empty(INPUT_DATA_ROW("Email"))
            txtDepartment.Text = Untils.Null2Empty(INPUT_DATA_ROW("Department"))
            txtPhone.Text = Untils.Null2Empty(INPUT_DATA_ROW("HandPhone"))
            Dim pathImage As String = Untils.Null2Empty(INPUT_DATA_ROW("Picture"))
            If pathImage <> "" Then
                pctImage.Image = GetImage(pathImage)
                'pctImage.Tag = pathImage
            Else
                pctImage.Image = Nothing
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If txtFirstName.Text.Trim = "" Then
                Untils.ShowMessageBox("Họ không được để trống")
                txtFirstName.Focus()
                Exit Sub
            End If
            If txtLastName.Text.Trim = "" Then
                Untils.ShowMessageBox("Tên không được để trống")
                txtFirstName.Focus()
                Exit Sub
            End If
            If txtDepartment.Text.Trim = "" Then
                Untils.ShowMessageBox("Bộ phận không được để trống")
                txtFirstName.Focus()
                Exit Sub
            End If
            Dim info As New EmployeeInfo
            info.Code = txtCode.Text
            info.FirstName = txtFirstName.Text
            info.LastName = txtLastName.Text
            info.FullName = txtFullName.Text

            info.JobTitle = txtJobTitle.Text.Trim
            info.Department = txtDepartment.Text.Trim
            info.HandPhone = txtPhone.Text.Trim
            info.Email = txtEmail.Text.Trim
            'info.Picture = ""
            Dim targetPicture As String = ""
            Dim sourceFile As String = Untils.Null2Empty(Me.pctImage.Tag)

            info.Picture = targetPicture
            info.EditDate = Now
            info.EditWho = GlobalData.configSystem.UserName
            GlobalData.STRERROR = ""
            SystemUserCtrl.UpdateEmployee(info, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Exit Sub
            Else
                Untils.ShowMessageBoxAutoHide("Successfull")
                OUTPUT_RESULT = True
                INPUT_DATA_ROW = Nothing
                Me.Close()
            End If

        Catch ex As Exception

        End Try
    End Sub
    Private Shared imagesCache As ConcurrentDictionary(Of String, Image) = New ConcurrentDictionary(Of String, Image)()

    Public Function GetImage(ByVal image_filename As String) As Image
        Try
            'If Not imagesCache.ContainsKey(image_filename) Then

            Using fs = New FileStream(image_filename, FileMode.Open, FileAccess.Read)
                    imagesCache(image_filename) = Image.FromStream(fs)
                End Using
            'End If
        Catch ex As Exception

        End Try
        Return imagesCache(image_filename)
    End Function

    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs) Handles txtLastName.TextChanged, txtFirstName.TextChanged
        Try
            txtFullName.Text = String.Format("{0} {1}", txtLastName.Text.Trim, txtFirstName.Text.Trim)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pctImage_DoubleClick(sender As Object, e As EventArgs) Handles pctImage.DoubleClick
        btnAttach_Click(Nothing, Nothing)
    End Sub
End Class