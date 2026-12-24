Imports Controller
Imports System.Data
Public Class FrmSyncDataDiaLog
    Private Sub SynData()
        Try
            Dim flag As Boolean = False
            For i As Integer = 0 To Me.chkFunction.Items.Count - 1
                If Me.chkFunction.Items(i).CheckState = CheckState.Checked Then
                    Dim plant As String = Untils.Null2Empty(Me.chkFunction.Items(i).Value)
                    SynCurrentStockByPlant(plant, flag)
                End If
            Next
            If flag = True Then
                Untils.ShowMessageBox("Synchronized data successfull ")
                Return
            End If

        Catch ex As Exception
        Finally

        End Try
    End Sub

    Private Sub SynCurrentStockByPlant(plants As String, ByRef flag As Boolean)
        Dim watch As New Stopwatch
        Dim plantName As String = ""
        Dim dateStart As DateTime = Now
        Try
            Untils.ShowWaitDialog(Me, String.Format("Synchronize stock {0}...", plants))
            watch.Start()

            GlobalData.STRERROR = ""

            Dim tblStock As New DataTable
            GlobalData.STRERROR = ""
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            WMSStockCtrl.PostData(plants, tblStock, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            flag = True
            Untils.ShowMessageBoxAutoHide(String.Format("synchronized data {0} Factory {1}", Environment.NewLine, plantName))
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
            watch.Stop()
            Dim strMessage As String = ""
            If GlobalData.LANGUAGE = "VN" Then
                strMessage = String.Format("Nhà máy [{0}] lấy dữ liệu tồn kho: time elapsed: {1:00}:{2:00}:{3:00}.{4:00} - Bắt đầu {5}, Kết thúc: {6}", plantName, watch.Elapsed.Hours, watch.Elapsed.Minutes, watch.Elapsed.Seconds, watch.Elapsed.Milliseconds / 10, dateStart, Now)
            Else
                strMessage = String.Format("Factory [{0}] gets inventory data: time elapsed: {1:00}:{2:00}:{3:00}.{4:00} - Start {5}, End: { 6}", plantName, watch.Elapsed.Hours, watch.Elapsed.Minutes, watch.Elapsed.Seconds, watch.Elapsed.Milliseconds / 10, dateStart, Now)
            End If
            coreBase.Components.AppendLogFile(GlobalData.PATH_LOG_FILE, strMessage)
        End Try
    End Sub


    Private Sub btnOK_Click_1(sender As Object, e As EventArgs) Handles btnOK.Click
        SynData()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub FrmSyncDataDiaLog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Untils.ChangeLanguage(Me)
    End Sub
End Class