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
Public Class frmItemCategory_Add
    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared OUTPUT_RESULT As Boolean
    Sub New()
        InitializeComponent()
        Untils.ChangeLanguage(Me)
        InitForm()
    End Sub
    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            OUTPUT_RESULT = False
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        OUTPUT_RESULT = False
        Me.Close()
    End Sub
#Region "Save data"
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If CheckDataIsValid() = False Then Return
            Untils.ShowWaitDialog(Me, "Saving...")
            Dim info As New ItemCategoryInfo
            info.Code = Untils.Null2Empty(txtCode.Text)
            info.Name = Untils.Null2Empty(txtName.Text)
            info.Description = Untils.Null2Empty(txtDescription.Text)
            info.AddWho = GlobalData.configSystem.UserName
            info.AddDate = Now
            info.EditWho = GlobalData.configSystem.UserName
            info.EditDate = Now
            GlobalData.STRERROR = ""
            ItemCategoryCtrl.Modify("Insert", info, GlobalData.STRERROR)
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
            Dim code As String = Untils.Null2Empty(Me.txtCode.Text)

            GlobalData.STRERROR = ""
            Dim flag As Boolean = ItemCategoryCtrl.CheckCodeIsExist(code, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return result
            End If
            If code = "" Then
                Untils.ShowMessageBox("Code Is Required")
                Me.txtCode.Focus()
                Return result
            End If

            If Me.txtName.Text.Trim() = "" Then
                Untils.ShowMessageBox("Item Name Is Required")
                Me.txtName.Focus()
                Return result
            End If
            result = True
        Catch ex As Exception

        End Try

        Return result
    End Function
#End Region

End Class