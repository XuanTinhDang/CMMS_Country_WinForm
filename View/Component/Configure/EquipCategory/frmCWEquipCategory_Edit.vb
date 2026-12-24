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
Public Class frmCWEquipCategory_Edit
    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared INPUT_TYPE As String
    Public Shared OUTPUT_RESULT As Boolean
    Sub New()
        InitializeComponent()
        Untils.ChangeLanguage(Me)
        InitForm()
    End Sub

    Private Sub InitForm()
        Try

            Untils.ShowWaitDialog(Me, "Loading...")

            If INPUT_TYPE = "U" Then
                Me.Text = "Edit Equipment Category"
                Me.txtCode.Text = Untils.Null2Empty(INPUT_DATA_ROW("Code"))
                Me.txtName.Text = Untils.Null2Empty(INPUT_DATA_ROW("Name"))
                Me.txtDescription.Text = Untils.Null2Empty(INPUT_DATA_ROW("Description"))

                Me.txtCode.Properties.ReadOnly = True
                btnSave.Focus()

            Else
                Me.Text = "Add Equipment Category"
            End If

            OUTPUT_RESULT = False
            Untils.ChangeLanguage(Me)
            If GlobalData.LANGUAGE = "VN" Then

                If INPUT_TYPE = "U" Then
                    Me.Text = "Cập Nhật Loại Thiết Bị"
                Else
                    Me.Text = "Tạo Mới Loại Thiết Bị"
                End If
            Else
                If INPUT_TYPE = "U" Then
                    Me.Text = "Edit Equipment Category"
                Else
                    Me.Text = "Add Equipment Category"
                End If
            End If
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

#Region "Save data"
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            If CheckDataIsValid() = False Then Return
            If Untils.ShowQuestionMessageBox("Save") = False Then Exit Sub

            Untils.ShowWaitDialog(Me, "Saving...")
            GlobalData.STRERROR = ""

            Dim info As New CWEquipmentCategoryInfo

            If INPUT_TYPE = "I" Then 'insert
                info.IdRow = -1
                info.Code = Me.txtCode.Text.Trim
                info.Name = Me.txtName.Text.Trim
                info.Description = Me.txtDescription.Text.Trim
                info.AddWho = GlobalData.configSystem.UserName
                info.AddDate = Now
                info.EditWho = GlobalData.configSystem.UserName
                info.EditDate = Now

            Else 'update
                info.IdRow = Untils.Null2ZeroInt(INPUT_DATA_ROW("IdRow"))
                info.Name = Me.txtName.Text.Trim
                info.Description = Me.txtDescription.Text.Trim
                info.EditWho = GlobalData.configSystem.UserName
                info.EditDate = Now

            End If

            CWEquipmentCategoryCtrl.PostData(info, GlobalData.STRERROR)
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
            If Me.txtCode.Text.Trim() = "" Then
                Untils.ShowMessageBox("Mã không được để trống")
                Me.txtCode.Focus()
                Return result
            End If

            Dim code As String = txtCode.Text.Trim
            If INPUT_TYPE = "I" Then
                GlobalData.STRERROR = ""
                If CWEquipmentCategoryCtrl.CheckCodeIsExist(code, GlobalData.STRERROR) = True Then
                    Untils.ShowMessageBox("Mã đã tồn tại")
                    Me.txtCode.Focus()
                    Me.txtCode.SelectAll()
                    Return result
                End If
            End If

            If Me.txtName.Text.Trim() = "" Then
                Untils.ShowMessageBox("Tên không được để trống")
                Me.txtName.Focus()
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
#End Region
End Class