Imports Model
Imports System.Data.SqlClient
Imports Controller
Public Class FrmConfigConnection
    Private Sub btnTestConnect_Click(sender As Object, e As EventArgs) Handles btnTestConnect.Click
        OtherProvider.ConnectionString = String.Format("server={0};database={1};trusted_connection=False;uid={2};pwd={3}", txtServerName.Text, "Master", txtusername.Text, txtpassword.Text)
        GlobalData.STRERROR = ""
        Dim tbl As DataTable = OtherCtrl.GetListDatabase(GlobalData.STRERROR)
        If GlobalData.STRERROR <> "" Then
            Untils.ShowMessageBox(GlobalData.STRERROR)
        Else
            Untils.ShowMessageBox("Connected successfull")
            cmbLookupDatabase.Properties.DataSource = tbl
            cmbLookupDatabase.Properties.DisplayMember = "name"
            cmbLookupDatabase.Properties.ValueMember = "name"

        End If
    End Sub

    Private Sub cmbLookupDatabase_EditValueChanged(sender As Object, e As EventArgs) Handles cmbLookupDatabase.EditValueChanged, rdSelectOption.SelectedIndexChanged
        If cmbLookupDatabase.EditValue Is Nothing Then Exit Sub
        GlobalData.STRERROR = ""
        Dim tbl As DataTable = OtherCtrl.GetListObject(rdSelectOption.SelectedIndex, Untils.Null2Empty(cmbLookupDatabase.EditValue), GlobalData.STRERROR)
        If GlobalData.STRERROR <> "" Then
            Untils.ShowMessageBox(GlobalData.STRERROR)
        Else
            Control.DataSource = tbl
            View.OptionsBehavior.ReadOnly = True
        End If
    End Sub

    Private Sub cmbLookupDatabase_BeforePopup(sender As Object, e As EventArgs) Handles cmbLookupDatabase.BeforePopup
        If cmbLookupDatabase.Properties.DataSource Is Nothing Then
            Untils.ShowMessageBox("Pls Test connection first, before select database name")
            btnTestConnect.Focus()
            Return
        End If
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If cmbLookupDatabase.EditValue Is Nothing Then
            Untils.ShowMessageBox("Pls select database to save")
            cmbLookupDatabase.Focus()
            cmbLookupDatabase.ShowPopup()
            Return

        End If
        If View.FocusedRowHandle < 0 Or View.DataRowCount = 0 Then
            Untils.ShowMessageBox("Pls select object name to save")
            View.Focus()
            View.FocusedRowHandle = 0
            Return
        End If
        Dim IdRow As Integer = 0
        GlobalData.STRERROR = ""
        IdRow = CodeUnitCtrl.CheckKeyIsExit_OtherConfigConnection(txtServerName.Text, GlobalData.STRERROR)
        If GlobalData.STRERROR <> "" Then
            Untils.ShowMessageBox(GlobalData.STRERROR)
            Return
        End If

        CodeUnitCtrl.PostData_OtherConfigConnection(IdRow, txtConnectionName.Text, txtServerName.Text, txtusername.Text, txtpassword.Text, rdSelectOption.SelectedIndex, Untils.Null2Empty(View.GetFocusedRowCellValue("NAME")), GlobalData.configSystem.UserName, GlobalData.STRERROR)
        If GlobalData.STRERROR <> "" Then
            Untils.ShowMessageBox(GlobalData.STRERROR)
            Return
        Else
            Untils.ShowMessageBoxAutoHide("Save successfull")
            Me.Close()
        End If
    End Sub
End Class