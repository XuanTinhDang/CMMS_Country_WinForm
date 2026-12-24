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

Public Class FrmEmployee_Add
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

    Private Sub FrmEmployee_Add_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Untils.ChangeLanguage(Me)
            GlobalData.STRERROR = ""
            txtCode.Text = SystemUserCtrl.GetNewCodeEmployee(GlobalData.STRERROR)
            txtFirstName.Focus()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If SystemUserCtrl.CheckEmployeeIsExist(txtCode.Text, GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Mã nhân viên đang tồn tại, xin hãy thử lại")
                GlobalData.STRERROR = ""
                txtCode.Text = SystemUserCtrl.GetNewCodeEmployee(GlobalData.STRERROR)
                txtCode.Focus()
                Exit Sub
            End If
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
            info.No_2 = ""
            info.FirstName = txtFirstName.Text
            info.LastName = txtLastName.Text
            info.FullName = txtFullName.Text
            'Code, No_2, LastName, FirstName, FullName, Sex, PostingGroup, BirthDate, PlaceOfBirth, Address, City, Status, JobTitle,
            'Department, Religion, Race, IDCard, DateOfIssue, PlaceOfIssue, Phone, HandPhone, 
            'Email, Picture, AddWho, AddDate, EditWho, EditDate
            info.Sex = "M"
            info.PostingGroup = ""
            info.BirthDate = Convert.ToDateTime("01/01/2000")
            info.PlaceOfBirth = ""
            info.Address = ""
            info.City = ""
            info.Status = "0"
            info.JobTitle = txtJobTitle.Text.Trim
            info.Department = txtDepartment.Text.Trim
            info.Religion = ""
            info.Race = ""
            info.IDCard = ""
            info.DateOfIssue = Convert.ToDateTime("01/01/2000")
            info.PlaceOfIssue = ""
            info.Phone = ""
            info.HandPhone = txtPhone.Text.Trim
            info.Email = txtEmail.Text.Trim
            'info.Picture = ""
            Dim targetPicture As String = ""

            info.Picture = targetPicture
            info.AddDate = Now
            info.AddWho = GlobalData.configSystem.UserName
            info.EditDate = Now
            info.EditWho = GlobalData.configSystem.UserName
            GlobalData.STRERROR = ""
            SystemUserCtrl.InsertEmployee(info, GlobalData.STRERROR)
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

    Private Sub txtFirstName_TextChanged(sender As Object, e As EventArgs) Handles txtLastName.TextChanged, txtFirstName.TextChanged
        Try
            txtFullName.Text = String.Format("{0} {1}", txtLastName.Text.Trim, txtFirstName.Text.Trim)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As XtraBars.ItemClickEventArgs) Handles BarButtonItem1.ItemClick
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
End Class