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
Public Class frmSystemGroupUser_Add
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

            Dim tblGroup As New DataTable
            tblGroup = SystemGroupUserCtrl.GetData(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbCopyFrom, tblGroup, "Code", "Name", "", "--- chọn nhóm nhân viên ---")
            OUTPUT_RESULT = False
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub

#Region "Save data"
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            OUTPUT_RESULT = False
            If CheckDataIsValid() = False Then Return
            If Untils.ShowQuestionMessageBox("Save") = False Then Exit Sub
            Untils.ShowWaitDialog(Me, "Saving...")
            GlobalData.STRERROR = ""
            Dim code As String = Me.txtCode.Text.Trim.ToUpper
            Dim name As String = Me.txtName.Text.Trim

            Dim copyFromGroup As String = Untils.Null2Empty(cmbCopyFrom.EditValue)

            SystemGroupUserCtrl.Insert(code, name, copyFromGroup, GlobalData.configSystem.UserName, GlobalData.STRERROR)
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
                Untils.ShowMessageBox("Mã nhóm không được để trống")
                Me.txtCode.Focus()
                Return result
            End If

            Dim code As String = txtCode.Text.Trim
            GlobalData.STRERROR = ""
            If SystemGroupUserCtrl.CheckCodeIsExist(code, GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Copy mã nhóm")
                Me.txtCode.Focus()
                Me.txtCode.SelectAll()
                Return result
            End If


            If Me.txtName.Text.Trim() = "" Then
                Untils.ShowMessageBox("Tên nhóm không được để trống")
                Me.txtName.Focus()
                Return result
            End If

            Dim name As String = txtName.Text.Trim
            GlobalData.STRERROR = ""
            If SystemGroupUserCtrl.CheckNameIsExist(name, GlobalData.STRERROR) = True Then
                Untils.ShowMessageBox("Copy tên nhóm")
                Me.txtName.Focus()
                Me.txtName.SelectAll()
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

    Private Sub cmbCopyFrom_ButtonClick(sender As Object, e As XtraEditors.Controls.ButtonPressedEventArgs) Handles cmbCopyFrom.ButtonClick
        Select Case e.Button.Caption
            Case "delete"
                Me.cmbCopyFrom.EditValue = Nothing
        End Select
    End Sub





#End Region

End Class