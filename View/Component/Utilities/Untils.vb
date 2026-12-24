Imports System.CodeDom.Compiler
Imports Controller
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraEditors
Imports DevExpress.XtraSplashScreen
Imports System.Xml
Imports System.Linq
Imports DevExpress.XtraGrid.Views
Imports System.Net
Imports System.IO
Imports System.Reflection
Imports Model

Imports System.Text.RegularExpressions

Public Class Untils
#Region "Show Message Box"

    'Show wait dialog
    Public Shared Sub ShowWaitDialog(frm As XtraForm, strMessage As String, Optional strCaption As String = "Please Wait")
        Try
            SplashScreenManager.ShowForm(frm, GetType(frmWaitForm), True, True, False)
            SplashScreenManager.[Default].SetWaitFormCaption(strCaption)
            SplashScreenManager.[Default].SetWaitFormDescription(strMessage)
        Catch
        End Try
    End Sub

    'Close wait dialog
    Public Shared Sub CloseWaitDialog()
        Try
            SplashScreenManager.CloseForm(False)
        Catch ex As System.Exception
        End Try
    End Sub


    'Show question message box
    Public Shared Function ShowQuestionMessageBox(strMessage As String) As Boolean
        Dim dlg As New frmQuestionMessageBox()
        frmQuestionMessageBox.strMessage = strMessage
        dlg.ShowDialog()
        Return frmQuestionMessageBox.isQuestion
    End Function

    'Show message box
    Public Shared Sub ShowMessageBox(strMessage As String)
        Dim dlg As New frmMessageBox()
        frmMessageBox.strMessage = strMessage
        dlg.ShowDialog()
    End Sub


    'Show message box auto hide
    Public Shared Sub ShowMessageBoxAutoHide(strMessage As String)
        Dim dlg As New frmMessageBoxAutoHide()
        frmMessageBoxAutoHide.strMessage = strMessage
        dlg.ShowDialog()
    End Sub


    Public Shared Sub ShowForm(dlg As XtraForm)
        Try
            For Each frm As XtraForm In GlobalData.dlgFormMain.MdiChildren
                If dlg.Name = frm.Name Then
                    frm.Activate()
                    dlg.BringToFront()
                    Return
                End If
            Next
            frmMain.picBanner.SendToBack()
            dlg.MdiParent = GlobalData.dlgFormMain
            If GlobalData.PAGENAME <> "" Then
                If SystemPermissionCtrl.CheckFormNameIsExist(dlg.Name, GlobalData.STRERROR) = False And GlobalData.PAGENAME <> "" And dlg.Text <> "Print Preview" And dlg.Name.ToUpper Like "FRM*" And dlg.AccessibleDescription <> "" Then
                    SystemPermissionCtrl.InsertPermissionForm(GlobalData.PAGENAME, dlg.Name, dlg.Text, GlobalData.configSystem.UserName, GlobalData.STRERROR)
                    If GlobalData.STRERROR <> "" Then
                        Untils.ShowMessageBox(GlobalData.STRERROR)
                    End If
                End If
                PermissionForm(dlg, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
            End If
            'check Form is Exist in Database, if not exist, insert FormName and text to databasei

            dlg.Show()
            dlg.BringToFront()



        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub
    Public Shared Sub ShowFormDialog(dlg As XtraForm)
        Try
            For Each frm As XtraForm In GlobalData.dlgFormMain.MdiChildren
                If dlg.Name = frm.Name Then
                    frm.Activate()
                    dlg.BringToFront()
                    Return
                End If
            Next
            frmMain.picBanner.SendToBack()
            dlg.MdiParent = GlobalData.dlgFormMain
            dlg.Show()
            dlg.BringToFront()
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub
    Public Shared Sub ShowBanner()

        Try
            If GlobalData.dlgFormMain.MdiChildren.Length = 0 Then
                frmMain.picBanner.BringToFront()
                frmMain.picBanner.Properties.SizeMode = Controls.PictureSizeMode.Stretch
            Else
                frmMain.picBanner.SendToBack()
            End If

        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub
    Private Shared Function ShowSaveFileDialog(title As String, filter As String, fileName As String) As String
        Dim dlg As New SaveFileDialog()
        Dim name As String = fileName
        Dim n As Integer = name.LastIndexOf(".") + 1
        If n > 0 Then
            name = name.Substring(n, name.Length - n)
        End If
        dlg.Title = Convert.ToString("Export To ") & title
        dlg.FileName = name
        dlg.Filter = filter
        If dlg.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Return dlg.FileName
        End If
        Return ""
    End Function

    Public Shared Sub OpenFile(fileName As String)
        If Untils.ShowQuestionMessageBox("Open File?") = True Then
            Try
                Dim process As New System.Diagnostics.Process()
                process.StartInfo.FileName = fileName
                process.StartInfo.Verb = "Open"
                process.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Normal
                process.Start()
            Catch
                Untils.ShowMessageBox("Can Not Find App To Open This File!")
            End Try
        End If
    End Sub

#Region "Export GridView"

    Public Shared Sub ExportData(exportView As DevExpress.XtraGrid.Views.Grid.GridView, fileName As String, Optional fileType As Integer = 1)
        Dim exportData__1 As String(,) = {{"HTML Document", "HTML Documents|*.html", "htm"}, {"Microsoft Excel Document", "Microsoft Excel|*.xls", "xls"}, {"Microsoft Excel 2007 Document", "Microsoft Excel|*.xlsx", "xlsx"}, {"RTF Document", "RTF Files|*.rtf", "rtf"}, {"PDF Document", "PDF Files|*.pdf", "pdf"}, {"MHT Document", "MHT Files|*.mht", "mht"},
            {"Text Document", "Text Files|*.txt", "txt"}}
        Dim index As Integer = fileType
        Dim path As String = ShowSaveFileDialog(exportData__1(index, 0).ToString(), exportData__1(index, 1).ToString(), fileName)
        If path = String.Empty Then
            Return
        End If
        Untils.ExportToEx(path, exportData__1(index, 2).ToString(), exportView)
        Untils.OpenFile(path)
    End Sub


    Private Shared Sub ExportToEx(filename As String, ext As String, exportView As DevExpress.XtraGrid.Views.Grid.GridView)
        Dim currentCursor As Cursor = Cursor.Current
        Cursor.Current = Cursors.WaitCursor

        If ext = "rtf" Then
            exportView.ExportToRtf(filename)
        End If
        If ext = "pdf" Then
            exportView.ExportToPdf(filename)
        End If
        If ext = "mht" Then
            exportView.ExportToMht(filename)
        End If
        If ext = "htm" Then
            exportView.ExportToHtml(filename)
        End If
        If ext = "txt" Then
            exportView.ExportToText(filename)
        End If
        If ext = "xls" Then
            exportView.ExportToXls(filename)
        End If
        If ext = "xlsx" Then
            exportView.ExportToXlsx(filename)
        End If
        Cursor.Current = currentCursor
    End Sub

#End Region

    'Public Shared Function ShowDialogSelectFiles(ByRef filesName As String, strFilter As String, multiSelect As [Boolean], Optional pathSelect As String = "C:\") As [Boolean]
    '    Dim result As [Boolean] = False
    '    Try
    '        Dim openFileDialog As New OpenFileDialog()
    '        openFileDialog.InitialDirectory = pathSelect
    '        openFileDialog.Filter = strFilter
    '        openFileDialog.Multiselect = multiSelect
    '        openFileDialog.RestoreDirectory = True
    '        If openFileDialog.ShowDialog() = DialogResult.OK Then
    '            Dim arrPictureSelect As String() = openFileDialog.FileNames
    '            For Each s As String In arrPictureSelect
    '                filesName += System.IO.Path.GetFileName(s) + "|"
    '            Next

    '            If Not filesName.Equals(String.Empty) Then
    '                filesName = filesName.Remove(filesName.LastIndexOf("|"))
    '            End If
    '            result = True
    '        End If
    '    Catch
    '    End Try
    '    Return result
    'End Function
    Private Shared Sub ExportToExFromLayout(filename As String, ext As String, Layout As DevExpress.XtraLayout.LayoutControl)
        Dim currentCursor As Cursor = Cursor.Current
        Cursor.Current = Cursors.WaitCursor

        If ext = "rtf" Then
            Layout.ExportToRtf(filename)
        End If
        If ext = "pdf" Then
            Layout.ExportToPdf(filename)
        End If
        If ext = "mht" Then
            Layout.ExportToMht(filename)
        End If
        If ext = "htm" Then
            Layout.ExportToHtml(filename)
        End If
        If ext = "txt" Then
            Layout.ExportToText(filename)
        End If
        If ext = "xls" Then
            '''///exportView.OptionsPrint.UsePrintStyles = true;

            '  Layout.OptionsPrint.AutoWidth = False
            ' Dim opt As New DevExpress.XtraPrinting.XlsExportOptions()
            '   opt.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Text

            '''///exportView.OptionsPrint.AutoWidth = false;
            '''///exportView.ExportToXls(filename, opt);

            Layout.ExportToXls(filename)
        End If
        If ext = "xlsx" Then
            'exportView.OptionsPrint.AutoWidth = False

            ' Dim opt As New DevExpress.XtraPrinting.XlsxExportOptions()
            ' opt.TextExportMode = DevExpress.XtraPrinting.TextExportMode.Text
            '''/exportView.ExportToXlsx(filename);
            Layout.ExportToXlsx(filename)
        End If
        Cursor.Current = currentCursor
    End Sub
#Region "Export from layout"
    Public Shared Sub ExportData(layoutControl As DevExpress.XtraLayout.LayoutControl, fileName As String, Optional fileType As Integer = 1)
        Dim exportData__1 As String(,) = {{"HTML Document", "HTML Documents|*.html", "htm"}, {"Microsoft Excel Document", "Microsoft Excel|*.xls", "xls"}, {"Microsoft Excel 2007 Document", "Microsoft Excel|*.xlsx", "xlsx"}, {"RTF Document", "RTF Files|*.rtf", "rtf"}, {"PDF Document", "PDF Files|*.pdf", "pdf"}, {"MHT Document", "MHT Files|*.mht", "mht"},
            {"Text Document", "Text Files|*.txt", "txt"}}
        Dim index As Integer = fileType
        Dim path As String = ShowSaveFileDialog(exportData__1(index, 0).ToString(), exportData__1(index, 1).ToString(), fileName)
        If path = String.Empty Then
            Return
        End If
        Untils.ExportToExFromLayout(path, exportData__1(index, 2).ToString(), layoutControl)
        Untils.OpenFile(path)
    End Sub
#End Region
    Public Shared Function ShowDialogSelectFiles(strFilter As String, Optional pathSelect As String = "C:\") As String
        Dim fullFileName As String = ""
        Try
            Dim openFileDialog As New OpenFileDialog()
            openFileDialog.InitialDirectory = pathSelect
            openFileDialog.Filter = strFilter
            openFileDialog.Multiselect = False
            openFileDialog.RestoreDirectory = True
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                fullFileName = openFileDialog.FileName
            End If
        Catch
        End Try
        Return fullFileName
    End Function

    Public Shared Function ShowDialogSelectFiles(ByRef lstFileName As List(Of String), strFilter As String, multiSelect As [Boolean], Optional pathSelect As String = "C:\") As [Boolean]
        Dim result As [Boolean] = False
        Try
            Dim openFileDialog As New OpenFileDialog()
            openFileDialog.InitialDirectory = pathSelect
            openFileDialog.Filter = strFilter
            openFileDialog.Multiselect = multiSelect
            openFileDialog.RestoreDirectory = True
            If openFileDialog.ShowDialog() = DialogResult.OK Then
                Dim arrPictureSelect As String() = openFileDialog.FileNames
                For Each s As String In arrPictureSelect
                    If s.Trim() <> "" Then
                        'filesName += System.IO.Path.GetFileName(s) + "|";
                        lstFileName.Add(s.Trim())

                    End If
                Next
                result = True
            End If
        Catch
        End Try
        Return result
    End Function

#End Region

#Region "Other"

    Public Shared Function GetHeightScreen() As Double
        Dim result As Double = 200
        Dim s As New System.Drawing.Size()
        s = SystemInformation.WorkingArea.Size
        'int width = s.Width;
        result = CDbl(s.Height) / 2 - 60
        Return result
    End Function

    Public Shared Function GetWidthScreen() As Double
        Dim result As Double = 200
        Dim s As New System.Drawing.Size()
        s = SystemInformation.WorkingArea.Size
        'int width = s.Width;
        result = CDbl(s.Width) / 2 - 80
        Return result
    End Function

    Public Shared Function IsNumeric(o As Object) As Boolean
        Dim result As Double
        Return ((o IsNot Nothing) AndAlso Double.TryParse(o.ToString(), result))
    End Function

    Public Shared Function Null2ZeroInt(obj As Object) As Integer
        If (obj Is Nothing) OrElse (IsNumeric(obj) = False) Then
            Return 0
        End If

        Return Convert.ToInt32(obj)
    End Function

    Public Shared Function Null2Zero(obj As Object) As Decimal
        If (obj Is Nothing) OrElse (IsNumeric(obj) = False) Then
            Return 0
        End If

        Return Convert.ToDecimal(obj)
    End Function

    Public Shared Function Null2Empty(obj As Object) As String
        Dim result As String = ""
        If obj Is Nothing Then
            Return result.Trim()
        End If
        Return obj.ToString().Trim()
    End Function

    Public Shared Function ValidateString(obj As Object) As String
        Dim result As String = ""
        If (obj IsNot System.DBNull.Value) AndAlso (obj IsNot Nothing) Then
            result = obj.ToString().Replace("'", "''").Trim()
            result = result.Replace("%", "").Trim()
        End If
        Return result
    End Function


    Public Shared Function CheckValidDateTime(dt As DateTime) As Boolean
        Dim check As Boolean = False
        If dt.Year <= 2099 AndAlso dt.Year >= 1900 Then
            check = True
        End If

        Return check

    End Function


    Public Shared Function GetIPAddress() As String
        Dim result As String = ""
        Dim obj As Object
        ' '' ''Try
        ' '' ''    Dim doc As New XmlDocument()
        ' '' ''    doc.Load("http://www.freegeoip.net/xml")
        ' '' ''    Dim nodeLstCity As XmlNodeList = doc.GetElementsByTagName("City")
        ' '' ''    Dim nodeLstIP As XmlNodeList = doc.GetElementsByTagName("IP")
        ' '' ''    Dim nodeLstLatitude As XmlNodeList = doc.GetElementsByTagName("Latitude")
        ' '' ''    Dim nodeLstLongitude As XmlNodeList = doc.GetElementsByTagName("Longitude")
        ' '' ''    result = String.Format("{0}|{1}|Latitude={2},Longitude={3}|{4}", nodeLstCity(0).InnerText.ToString(), nodeLstIP(0).InnerText.ToString(), nodeLstLatitude(0).InnerText.ToString(), nodeLstLongitude(0).InnerText.ToString(), computerName)
        ' '' ''Catch ex As Exception
        ' '' ''    result = "NoConnectInternet"
        ' '' ''    Using client As New WebClient()
        ' '' ''        Try
        ' '' ''            result = client.DownloadString("http://canihazip.com/s")
        ' '' ''        Catch e As WebException
        ' '' ''            Try
        ' '' ''                result = client.DownloadString("http://ip.telize.com/")
        ' '' ''            Catch e1 As WebException
        ' '' ''            End Try
        ' '' ''        End Try
        ' '' ''    End Using
        ' '' ''    result &= String.Format("|{0}", computerName)
        ' '' ''End Try
        'Using wClient As New WebClient
        '    obj = IPAddress.Parse(Regex.Match(wClient.DownloadString("http://www.ip-adress.com/"), "(?<=<h2>My IP address is: )[0-9.]*?(?=</h2>)", RegexOptions.Compiled).Value)
        'End Using


        Dim WC As New System.Net.WebClient

        obj = System.Text.Encoding.ASCII.GetString((WC.DownloadData("http://whatismyip.com/automation/n09230945.asp")))

        WC.Dispose()


        result = "NoConnectInternet"
        Using client As New WebClient()
            Try
                result = client.DownloadString("http://canihazip.com/s")
            Catch e As WebException
                Try
                    result = client.DownloadString("http://ip.telize.com/")
                Catch e1 As WebException
                End Try
            End Try
        End Using

        Return result
    End Function

    Public Shared Function GetIPLAN() As String
        Dim result As String = ""

        Dim hostName As String = System.Net.Dns.GetHostName()
        Dim myIPs As System.Net.IPHostEntry = System.Net.Dns.GetHostByName(hostName)
        If myIPs.AddressList.Length > 0 Then
            result = myIPs.AddressList(0).ToString()
        End If

        Return result
    End Function

    Public Shared Function GetHostName() As String
        Return Dns.GetHostName()
    End Function

    Public Shared Function PingIP(ipAddress As String) As Boolean
        Dim result As Boolean = False
        Try
            Dim ping As New System.Net.NetworkInformation.Ping()
            Dim pingresult As System.Net.NetworkInformation.PingReply = ping.Send(ipAddress)
            If pingresult.Status = System.Net.NetworkInformation.IPStatus.Success Then
                result = True
            End If
        Catch ex As Exception

        End Try

        Return result
    End Function


    Public Shared Function GetLogoCompany() As Image
        Dim imgLogo As Image = Nothing
        Try
            Dim pathLogo As String = String.Format("{0}\Image\{1}", Application.StartupPath, "logo.jpg")
            imgLogo = Image.FromFile(pathLogo)
        Catch ex As Exception

        End Try
        Return imgLogo
    End Function

    Public Shared Sub CloseAllFormChild()
        For Each frm As DevExpress.XtraEditors.XtraForm In GlobalData.dlgFormMain.MdiChildren
            frm.Dispose()
            frm.Close()
        Next
        Return
    End Sub



    Public Shared Function CrossTabDataTable(dataSource As DataTable, columnName As String, Optional docType As String = "string") As String
        Dim result As String = ""
        For i As Integer = 0 To dataSource.Rows.Count - 1
            Dim r As DataRow = dataSource.Rows(i)

            If docType = "string" Then
                result &= String.Format("N'{0}'", r(columnName))
            Else
                result &= String.Format("{0}", r(columnName))
            End If
            If i < dataSource.Rows.Count - 1 Then
                result &= ","
            End If
        Next

        Return result
    End Function


#End Region

#Region "Binary Images"
    'convert file to binary (picture => binary)
    Public Shared Function ReadFile2Binary(filePath As String) As Byte()
        Dim fs As New FileStream(filePath, FileMode.Open, FileAccess.Read)
        Dim br As New BinaryReader(fs)
        Dim photo As Byte() = br.ReadBytes(CInt(fs.Length))
        br.Close()
        fs.Close()
        Return photo
    End Function

    'convert binary to image (binary from database => image )
    Public Shared Function ConvertBinary2Image(byteArrayIn As Byte()) As Image
        If byteArrayIn Is Nothing Then
            Return Nothing
        End If
        Dim ms As New MemoryStream(byteArrayIn)
        Dim returnImage As Image = Image.FromStream(ms)
        Return returnImage
    End Function
#End Region

#Region "Language"
    Public Shared Sub ChangeLanguage(frmOwner As DevExpress.XtraEditors.XtraForm)
        'If GlobalData.LANGUAGE = "EN" Then Return
        If GlobalData.ALLOW_CHANGE_LANGUAGE = False Then Return
        Try
            ShowWaitDialog(frmOwner, "Translate...")
            Language.Translate(frmOwner, frmOwner)
        Catch ex As Exception
        Finally
            CloseWaitDialog()
        End Try

    End Sub


#End Region

#Region "Grid"

    Public Shared Function SetGridColumnDateEdit() As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit
        Dim riDate As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit = New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
        riDate.ShowClear = False
        riDate.ShowToday = True
        riDate.EditMask = "dd/MM/yyyy"
        riDate.MinValue = Convert.ToDateTime("01/01/1900")
        riDate.Mask.UseMaskAsDisplayFormat = True
        riDate.AllowMouseWheel = False
        Return riDate
    End Function

    Public Shared Function SetGridColumnTime() As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit
        Dim riDate As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit = New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
        riDate.ShowClear = False
        riDate.ShowToday = True
        riDate.EditMask = "HH:mm"
        riDate.MinValue = Convert.ToDateTime("01/01/1900")
        riDate.Mask.UseMaskAsDisplayFormat = True
        riDate.AllowMouseWheel = False
        Return riDate
    End Function

    Public Shared Function SetGridColumnDateTimeEdit() As DevExpress.XtraEditors.Repository.RepositoryItemDateEdit
        Dim riDate As New DevExpress.XtraEditors.Repository.RepositoryItemDateEdit()
        riDate.ShowClear = False
        riDate.ShowToday = True
        riDate.EditMask = "dd/MM/yyyy HH:mm"
        riDate.MinValue = Convert.ToDateTime("01/01/1900")
        riDate.Mask.UseMaskAsDisplayFormat = True
        riDate.AllowMouseWheel = False
        Return riDate
    End Function

    Public Shared Sub SetGridColumnIsNumberOther(ByVal col As DevExpress.XtraGrid.Columns.GridColumn, ByVal Optional showSummary As Boolean = False)
        If col Is Nothing Then
            Return
        End If
        Dim textEdit As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        textEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        textEdit.Mask.UseMaskAsDisplayFormat = True
        textEdit.Mask.IgnoreMaskBlank = False
        textEdit.Mask.EditMask = "###,###,###,###,###,###,###,###,###,##0"
        textEdit.AllowMouseWheel = False
        col.ColumnEdit = textEdit

        If showSummary = True Then
            col.SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Sum, "{0:###,###,###,###,###,###,###,###,###,##0}")
        End If
    End Sub
    Public Shared Sub SetGridColumnIsNumber(ByVal col As DevExpress.XtraGrid.Columns.GridColumn, ByVal Optional showSummary As Boolean = False)
        If col Is Nothing Then
            Return
        End If
        Dim textEdit As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        textEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric
        textEdit.Mask.UseMaskAsDisplayFormat = True
        textEdit.Mask.IgnoreMaskBlank = False
        textEdit.Mask.EditMask = "###,###,###,###,###,###,###,###,###,##0.0####"
        textEdit.AllowMouseWheel = False
        col.ColumnEdit = textEdit

        If showSummary = True Then
            col.SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Sum, "{0:###,###,###,###,###,###,###,###,###,##0.0####}")
        End If
    End Sub

    Public Shared Sub view_CustomDrawRowIndicator(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Grid.RowIndicatorCustomDrawEventArgs)
        Try
            Dim view As DevExpress.XtraGrid.Views.Grid.GridView = CType(sender, DevExpress.XtraGrid.Views.Grid.GridView)

            If e.Info.IsRowIndicator = True And e.RowHandle >= 0 Then
                e.Info.DisplayText = (e.RowHandle + 1).ToString()
            End If

        Catch ex As Exception

        End Try
    End Sub

#End Region
#Region "Permission Form"
    Public Shared Sub LoadPermission(groupUser As String, objectName As String, ByRef visible As Integer, ByRef read As Integer, ByRef insert As Integer, ByRef update As Integer, ByRef delete As Integer, ByRef print As Integer)
        Try
            visible = 0
            read = 0
            insert = 0
            update = 0
            delete = 0
            print = 0
            GlobalData.STRERROR = ""
            Dim row As DataRow = SystemPermissionCtrl.GetPermissionByGroupUser(groupUser, objectName, GlobalData.STRERROR)
            If row Is Nothing Then Return
            visible = Untils.Null2ZeroInt(row("IsVisible"))
            read = Untils.Null2ZeroInt(row("IsReadonly"))
            insert = Untils.Null2ZeroInt(row("IsInsert"))
            update = Untils.Null2ZeroInt(row("IsUpdate"))
            delete = Untils.Null2ZeroInt(row("IsDelete"))
            print = Untils.Null2ZeroInt(row("IsPrint"))

        Catch ex As Exception

        End Try


    End Sub
    Public Shared Sub PermissionForm(obj As Object, PageName As String, groupUser As String)
        Try
            Dim visible As Integer = 0
            Dim read As Integer = 0
            Dim insert As Integer = 0
            Dim update As Integer = 0
            Dim delete As Integer = 0
            Dim print As Integer = 0
            Untils.LoadPermission(groupUser, PageName, visible, read, insert, update, delete, print)
            Dim objType As String = TypeName(obj)
            For Each c As Object In obj.Controls
                objType = UCase(TypeName(c))

                Select Case objType
                    Case "GROUPCONTROL", "SPLITCONTAINERCONTROL", "SPLITGROUPPANEL", "PANELCONTROL", "LAYOUTCONTROL", "XTRATABPAGE", "XTRATABCONTROL", "USCDAY"
                        PermissionForm(c, PageName, groupUser)

                    Case "SIMPLEBUTTON", "BUTTONEDIT"
                        'PermissionForm(c, PageName, groupUser)
                        If Untils.Null2ZeroInt(c.Tag) <> 0 Then
                            If read = 1 Then
                                c.Enabled = False
                                Exit For
                            Else
                                Select Case Untils.Null2ZeroInt(c.Tag)
                                    Case 1
                                        If insert = 0 Then
                                            c.Enabled = False
                                        End If
                                    Case 2
                                        If update = 0 Then
                                            c.Enabled = False
                                        End If
                                    Case 3
                                        If delete = 0 Then
                                            c.Enabled = False
                                        End If
                                    Case 4
                                        If print = 0 Then
                                            c.Enabled = False
                                        End If
                                End Select
                            End If

                        End If
                End Select

            Next
        Catch ex As Exception
            Untils.ShowMessageBox(ex.ToString)
        End Try
    End Sub
#End Region

End Class


