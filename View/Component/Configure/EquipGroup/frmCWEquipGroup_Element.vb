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
Public Class frmCWEquipGroup_Element

    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared INPUT_TYPE As String
    Public Shared INPUT_LEVEL As String
    Public Shared INPUT_PARENT_CODE As String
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
                Me.Text = String.Format("Edit Equipment Group - Level {0}", INPUT_LEVEL)
                Me.txtCode.Text = Untils.Null2Empty(INPUT_DATA_ROW("Code"))
                Me.txtName.Text = Untils.Null2Empty(INPUT_DATA_ROW("Name"))
                Me.txtCode.Properties.ReadOnly = True
                btnSave.Focus()

            Else
                Me.Text = String.Format("Add Equipment Group - Level {0}", INPUT_LEVEL)
            End If

            Untils.ChangeLanguage(Me)
            If GlobalData.LANGUAGE = "VN" Then
                If INPUT_TYPE = "U" Then
                    Me.Text = String.Format("Điều Chỉnh Nhóm SDCN - Cấp {0}", INPUT_LEVEL)
                Else
                    Me.Text = String.Format("Thêm Nhóm SDCN - Cấp {0}", INPUT_LEVEL)
                End If
            Else
                If INPUT_TYPE = "U" Then
                    Me.Text = String.Format("Edit Equipment Group - Level {0}", INPUT_LEVEL)
                Else
                    Me.Text = String.Format("Add Equipment Group - Level {0}", INPUT_LEVEL)
                End If
            End If

            OUTPUT_RESULT = False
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

            Dim info As New CWEquipmentGroupInfo

            If INPUT_TYPE = "I" Then 'insert
                info.IdRow = -1
                info.Code = Me.txtCode.Text.Trim
                info.Name = Me.txtName.Text.Trim

                If INPUT_LEVEL = "2" Then
                    info.Description = INPUT_PARENT_CODE
                Else
                    info.Description = ""
                End If
                info.GroupCode = INPUT_LEVEL
                info.AddWho = GlobalData.configSystem.UserName
                info.AddDate = Now
                info.EditWho = GlobalData.configSystem.UserName
                info.EditDate = Now

            Else 'update
                info.IdRow = Untils.Null2ZeroInt(INPUT_DATA_ROW("IdRow"))
                info.Name = Me.txtName.Text.Trim

                info.EditWho = GlobalData.configSystem.UserName
                info.EditDate = Now

            End If

            CWEquipmentGroupCtrl.PostData(info, GlobalData.STRERROR)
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
                If CWEquipmentGroupCtrl.CheckCodeIsExist(code, INPUT_LEVEL, GlobalData.STRERROR) = True Then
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

    Private Sub frmCWEquipGroup_Element_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated

        If INPUT_TYPE = "U" Then

            Me.btnSave.Focus()
        Else
            Me.txtCode.Focus()
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs)
        Try
            GlobalData.STRERROR = ""
            Dim code As String = Untils.Null2Empty(INPUT_DATA_ROW("Code"))
            Dim idRow As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("IdRow"))

            If CWEquipmentGroupCtrl.CheckRelationship(code, INPUT_LEVEL, GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Không thể xóa")
                Return
            End If
            If Untils.ShowQuestionMessageBox("Delete") = False Then Exit Sub

            Untils.ShowWaitDialog(Me, "Deleting...")
            GlobalData.STRERROR = ""

            CWEquipmentGroupCtrl.Delete(idRow, GlobalData.STRERROR)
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
#End Region
End Class