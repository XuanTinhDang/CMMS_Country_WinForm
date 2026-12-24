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
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraBars
Imports DevExpress.LookAndFeel

Public Class frmMain
    Dim timerTicket As New Timer
    'Dim frmZoom As New FrmZoomDevice
    Dim CurrentCultureName As String = ""
    Dim UseUserOverride As Boolean = False
    Dim ShortDatePattern As String = "dd/MM/yyyy"
    Sub New()
        InitializeComponent()
        InitForm()
    End Sub

    Private Sub InitForm()
        Try
            DevExpress.Skins.SkinManager.EnableFormSkins()
            UserLookAndFeel.Default.SetSkinStyle(My.Settings.Default.skin.ToString())

            GlobalData.dlgFormMain = Me
            ''Set date format
            Me.CurrentCultureName = System.Globalization.CultureInfo.CurrentCulture.Name
            Me.UseUserOverride = System.Globalization.CultureInfo.CurrentCulture.UseUserOverride
            Me.ShortDatePattern = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern
            Dim ci As New System.Globalization.CultureInfo("en-US", True)
            ci.NumberFormat.NumberGroupSeparator = ","
            ci.NumberFormat.NumberDecimalSeparator = "."
            System.Threading.Thread.CurrentThread.CurrentCulture = ci
            System.Threading.Thread.CurrentThread.CurrentUICulture = ci
            Microsoft.Win32.Registry.SetValue("HKEY_CURRENT_USER\Control Panel\International", "sShortDate", "MM/dd/yyyy")
            Microsoft.Win32.Registry.SetValue("HKEY_CURRENT_USER\Control Panel\International", "sLongDate", "MM/dd/yyyy")

            Untils.ShowWaitDialog(Me, "Loading...")
            GetConfigurationInfo()
            GetConfigurationSystemOther()
            EventGetListBarButtonItem()
            AddHandler Me.FormClosed, AddressOf Form_Closed
            GlobalData.LANGUAGE = "EN"


            RibbonControl1.Visible = False
            'check new version application 122121
            
            If GlobalData.configSystem.AutoUpdate = 1 Then
                Me.CheckVersion()
            End If
            frmLogin.OUT_RESULT = False
            Dim frm As New frmLogin
            frm.BringToFront()
            frm.ShowDialog()
            If frmLogin.OUT_RESULT = False Then
                Me.Close()
                Me.Dispose()
            Else
                RibbonControl1.Visible = True
                GlobalData.STRERROR = ""

                Me.bbiUser.Caption = GlobalData.configSystem.UserName
                Me.bbiVersion.Caption = String.Format("Version: {0}", Application.ProductVersion)
                InitConfigData()
                ''' goi danh sach thiet bi cua Scada chua cai dat lien ket voi CMMS
                'listEquipSCADANotInCMMS()
                Dim Factory As String = "" ''CompanyCtrl.GetFactory(GlobalData.PLANT_ID, GlobalData.STRERROR)
                If GlobalData.STRERROR <> "" Then
                    Untils.ShowMessageBox(GlobalData.STRERROR)
                    Return
                End If
                Me.Text = String.Format("CMMS Country")
            End If

            timerTicket.Interval = 2000
            timerTicket.Enabled = True
            timerTicket.Start()
            AddHandler Me.bbiLanguageVN.ItemClick, AddressOf Language_Change
            AddHandler Me.bbiLanguageEN.ItemClick, AddressOf Language_Change

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub GetConfigurationInfo()
        Try
            Dim pathXml As String = Application.StartupPath + "\config.xml"
            Dim temp As String = ""

            Dim items = (From nodes In System.Xml.Linq.XDocument.Load(pathXml).Descendants("configuration") Select nodes)
            Dim nItems As Integer = CInt(items.Count())
            If nItems <= 0 Then
                Untils.ShowMessageBox("Error File Config")
                Environment.Exit(0)
            End If
            For Each i In items
                GlobalData.configSystem = New ConfigInfo()
                GlobalData.configSystem.TimeOut = Integer.Parse(i.Element("timeout").Value.Trim())
                GlobalData.configSystem.ServerName = coreBase.Security.DecryptString(i.Element("server").Value.Trim())
                GlobalData.configSystem.DataBase = coreBase.Security.DecryptString(i.Element("database").Value.Trim())
                GlobalData.configSystem.User = coreBase.Security.DecryptString(i.Element("uid").Value.Trim())
                GlobalData.configSystem.PassWord = coreBase.Security.DecryptString(i.Element("pwd").Value.Trim())
                GlobalData.configSystem.PageRecords = Integer.Parse(i.Element("pagerecords").Value.Trim())
                GlobalData.configSystem.UserName = i.Element("username").Value.Trim()
                GlobalData.configSystem.VPN = i.Element("vpn").Value.Trim()
                GlobalData.configSystem.Website = i.Element("website").Value.Trim()
                GlobalData.configSystem.DataBaseVersion = i.Element("dbversion").Value.Trim()
                GlobalData.configSystem.BackupData = i.Element("backupdata").Value.Trim()
                GlobalData.configSystem.Version = i.Element("version").Value.Trim()
                GlobalData.configSystem.LicenseNo = coreBase.Security.DecryptString(i.Element("license").Value.Trim())
                GlobalData.configSystem.PathHandHeld = i.Element("pathhandheld").Value.Trim()
                GlobalData.configSystem.AutoUpdate = Convert.ToInt16(i.Element("autoupdate").Value.Trim())
                GlobalData.configSystem.FTPAddress = Untils.Null2Empty(IIf((i.Element("ftp").Value.Trim() <> ""), coreBase.Security.DecryptString(i.Element("ftp").Value.Trim()), ""))
                GlobalData.configSystem.FtpUser = Untils.Null2Empty(IIf((i.Element("ftpuid").Value.Trim() <> ""), coreBase.Security.DecryptString(i.Element("ftpuid").Value.Trim()), ""))
                GlobalData.configSystem.FtpPwd = Untils.Null2Empty(IIf((i.Element("ftppwd").Value.Trim() <> ""), coreBase.Security.DecryptString(i.Element("ftppwd").Value.Trim()), ""))
                'GlobalData.configSystem.BranchID = i.Element("branchid").Value.Trim()
                'GlobalData.configSystem.BranchCode = i.Element("branchcode").Value.Trim()
                temp = coreBase.Security.DecryptString(i.Element("expirydate").Value.Trim())
            Next

            If Not String.IsNullOrEmpty(temp) Then
                Dim strTemp As String() = temp.Split(New Char() {"|"c})
                If strTemp.Length = 3 Then
                    Dim iDay As Integer = Convert.ToInt32(strTemp(0))
                    Dim iMonth As Integer = Convert.ToInt32(strTemp(1))
                    Dim iYear As Integer = Convert.ToInt32(strTemp(2))
                    Dim expiryDate As New DateTime(iYear, iMonth, iDay)
                    GlobalData.configSystem.ExpiryDate = expiryDate
                End If
            End If

            Select Case (GlobalData.configSystem.DataBaseVersion.ToLower().Trim())
                Case "ex"
                    DataProvider.ConnectionString = String.Format("server={0}\SQLExpress;database={1};trusted_connection=False;uid={2};pwd={3}", GlobalData.configSystem.ServerName, GlobalData.configSystem.DataBase, GlobalData.configSystem.User, GlobalData.configSystem.PassWord)
                    Exit Select
                Case Else
                    ' sql enterprise
                    DataProvider.ConnectionString = String.Format("Integrated Security=false;timeout={0};Server={1};Database={2};Uid={3};Pwd={4}", GlobalData.configSystem.TimeOut, GlobalData.configSystem.ServerName, GlobalData.configSystem.DataBase, GlobalData.configSystem.User, GlobalData.configSystem.PassWord)
                    Exit Select
            End Select
            'Me.lblVersion.Text = String.Format("Version {0}", GlobalData.configSystem.Version)
            'Me.txtUserName.Text = My.Settings.Default.UserName.ToString()
            'Me.txtPassword.Focus()
        Catch
            Untils.ShowMessageBox("Read Config File Error")
            Environment.Exit(0)
        End Try
    End Sub

    Private Sub GetConfigurationSystemOther()
        Try
            Dim pathXml As String = Application.StartupPath + "\configSystemOther.xml"
            Dim temp As String = ""

            Dim items = (From nodes In System.Xml.Linq.XDocument.Load(pathXml).Descendants("configuration").Elements() Select nodes)
            Dim nItems As Integer = CInt(items.Count())
            If nItems <= 0 Then
                Untils.ShowMessageBox("File Cấu Hình Hệ Thống Bị Lỗi")
                Environment.Exit(0)
            End If
            For Each i In items
                Dim groupName As String = i.FirstAttribute.Value
                Dim timeOut As Integer = Untils.Null2ZeroInt(i.Element("timeout").Value.Trim())
                Dim serverName As String = coreBase.Security.DecryptString(i.Element("server").Value.Trim())
                Dim dbName As String = coreBase.Security.DecryptString(i.Element("database").Value.Trim())
                Dim userName As String = coreBase.Security.DecryptString(i.Element("uid").Value.Trim())
                Dim pass As String = coreBase.Security.DecryptString(i.Element("pwd").Value.Trim())
                Dim versionDB As String = i.Element("dbversion").Value.Trim()
                If versionDB.ToLower() = "ex" Then 'database express
                    Select Case (groupName.ToLower().Trim())
                        'Case "country"
                        '    CountryProvider.ConnectionString = String.Format("server={0};database={1};trusted_connection=False;uid={2};pwd={3}", serverName, dbName, userName, pass)
                        'Case "pcs1"
                        '    PcsProvider.ConnectionString = String.Format("server={0};database={1};trusted_connection=False;uid={2};pwd={3}", serverName, dbName, userName, pass)
                        'Case "mobilecloud"
                        '    CWCloudProvider.ConnectionString = String.Format("Integrated Security=false;timeout={0};Server={1};Database={2};Uid={3};Pwd={4}", timeOut, serverName, dbName, userName, pass)
                    End Select
                Else
                    Select Case (groupName.ToLower().Trim())
                        'Case "country"
                        '    CountryProvider.ConnectionString = String.Format("Integrated Security=false;timeout={0};Server={1};Database={2};Uid={3};Pwd={4}", timeOut, serverName, dbName, userName, pass)
                        '    Exit Select
                        'Case "pcs1"
                        '    PcsProvider.ConnectionString = String.Format("Integrated Security=false;timeout={0};Server={1};Database={2};Uid={3};Pwd={4}", timeOut, serverName, dbName, userName, pass)
                        '    Exit Select
                        'Case "mobilecloud"
                        '    CWCloudProvider.ConnectionString = String.Format("Integrated Security=false;timeout={0};Server={1};Database={2};Uid={3};Pwd={4}", timeOut, serverName, dbName, userName, pass)
                        'Exit Select
                    End Select
                End If
            Next

        Catch
            Untils.ShowMessageBox("Lỗi Khi Đọc File Cấu Hình Của Các Hệ Thống Khác")
            Environment.Exit(0)
        End Try
    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Untils.ChangeLanguage(Me)

            'If GlobalData.configSystem.PostingGroup <> "KHO" Then
            '    Dim frmDashboard As New frmDashboard_Cwork
            '    Untils.ShowForm(frmDashboard)
            'End If
            GlobalData.STRERROR = ""
            Dim tblPermission As New DataTable
            tblPermission = SystemPermissionCtrl.GetListPermissionByGroupUser(GlobalData.configSystem.PostingGroup, GlobalData.STRERROR)

            Dim visiblePages As ArrayList = RibbonControl1.TotalPageCategory.GetVisiblePages()
            For Each page As RibbonPage In visiblePages
                Dim pageName As String = page.Name
                Dim pageCaption As String = String.Format("{0}", page.Text)

                For Each pageGroup As RibbonPageGroup In page.Groups
                    Dim groupName As String = pageGroup.Name
                    Dim groupCaption As String = String.Format("{0}", pageGroup.Text)

                    For Each item As BarItemLink In pageGroup.ItemLinks
                        Dim itemName As String = item.Item.Name
                        Dim itemCaption As String = item.Caption
                        item.Item.Enabled = Me.ItemVisible(tblPermission, itemName)
                    Next
                Next
            Next
            ' If GlobalData.LANGUAGE = "VN" Then

            Timer_Out.Enabled = True
            Me.bbiUser.Caption = GlobalData.configSystem.UserName
            Me.bbiVersion.Caption = String.Format("Version: {0}", Application.ProductVersion)
        Catch ex As Exception

        End Try
    End Sub

    Private Function ItemVisible(tblPermission As DataTable, itemName As String) As Boolean
        Dim result As Boolean = False
        Try
            Dim rowSelected As DataRow() = tblPermission.Select(String.Format("ObjectName='{0}' AND IsVisible=1", itemName))

            If rowSelected.Length > 0 Then
                result = True
            Else
                result = False
            End If
        Catch ex As Exception

        End Try
        Return result
    End Function

    Private Sub InitConfigData()
        Try

            Dim tblConfig As New DataTable
            tblConfig = CWConfigureCtrl.GetAllConfig(GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            Else
                For Each row As DataRow In tblConfig.Rows
                    Dim key As String = Untils.Null2Empty(row("Ckey")).ToUpper
                    Dim value As String = Untils.Null2Empty(row("CValue"))
                    Select Case key
                        Case "EQUIP_PATH_ATTACH_FILE"
                            GlobalData.PATH_FILE_ATTACH = value
                            GlobalData.PATH_LOG_FILE = String.Format("{0}\Log.txt", value)
                        Case "EQUIP_PATH_PICTURE"
                            GlobalData.PATH_PICTURE_EQUIP = value
                        Case "FACTORY_ID"
                            GlobalData.PLANT_ID = value
                        Case "TICKET_PATH_PICTURE"
                            GlobalData.PATH_PICTURE_TICKET = value
                        Case "ITEM_PATH_PICTURE"
                            GlobalData.PATH_PICTURE_ITEM = value
                            'Case "HELP_PATH_PDF"
                            '    GlobalData.HELP_PATH_PDF = value
                            'Case "EMPLOYEE_PATH_PICTURE"
                            '    GlobalData.EMPLOYEE_PATH_PICTURE = value
                            'Case "APROVERED_QUOTATION"
                            '    GlobalData.APROVERED_QUOTATION = value
                            'Case "FTP_HOST_MAIL"
                            '    GlobalData.FTP_HOST_MAIL = value
                            'Case "FTP_HOST"
                            '    GlobalData.FTP_HOST = value
                            'Case "FTP_PORT"
                            '    GlobalData.FTP_PORT = Untils.Null2ZeroInt(value)
                            'Case "WEB_PORT"
                            '    GlobalData.WEB_PORT = Untils.Null2ZeroInt(value)
                            'Case "FTP_USER"
                            '    GlobalData.FTP_USER = value
                            'Case "FTP_USER"
                            '    GlobalData.FTP_USER = value
                    End Select
                Next
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub CheckVersion()
        Try
            Dim clientVersion As String = GlobalData.configSystem.Version

            Dim pattern As String = "."
            Dim myRegex As New Regex(pattern)
            Dim arrVersion As String() = clientVersion.Split("."c)
            If arrVersion.Length = 4 Then
                clientVersion = String.Format("{0}.{1}.{2}", arrVersion(1), arrVersion(2), arrVersion(3)).ToString.ToUpper
            End If

            If clientVersion = "" Then
                Return
            End If

            GlobalData.STRERROR = ""

            Dim newVersion As String = SystemVersionCtrl.GetInfo(GlobalData.STRERROR).ToString.ToUpper

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox("Can't Get Version Number!")
                Me.Close()
            End If

            If clientVersion < newVersion Then
                Dim myProcess As New System.Diagnostics.Process()
                Try
                    myProcess.StartInfo.UseShellExecute = False
                    ' You can start any process, HelloWorld is a do-nothing example.
                    myProcess.StartInfo.FileName = String.Format("{0}\{1}", Application.StartupPath, "AutoUpdateVersionApplication.exe")
                    myProcess.StartInfo.CreateNoWindow = True
                    myProcess.Start()
                    Me.Dispose()
                    Me.Close()
                    Dim pro As System.Diagnostics.Process = System.Diagnostics.Process.GetCurrentProcess()
                    pro.Kill()
                Catch ex As Exception
                End Try
            End If

        Catch ex As System.Exception
        End Try
    End Sub

    Private Sub TimerOut_Tick(sender As Object, e As EventArgs) Handles Timer_Out.Tick
        Try
            Timer_Out.Interval = 60000
            If GlobalData.configSystem.AutoUpdate = 1 Then
                CheckUpdateVersion()
            End If

        Catch ex As Exception
        Finally
            Me.Timer_Out.Start()
        End Try
    End Sub

    Private Sub CheckUpdateVersion()
        Try
            Dim clientVersion As String = GlobalData.configSystem.Version
            Dim pattern As String = "."
            Dim myRegex As New Regex(pattern)
            Dim arrVersion As String() = clientVersion.Split("."c)
            If arrVersion.Length = 4 Then
                clientVersion = String.Format("{0}.{1}.{2}", arrVersion(1), arrVersion(2), arrVersion(3)).ToString.ToUpper
            End If
            If clientVersion = "" Then
                Return
            End If
            GlobalData.STRERROR = ""
            Dim newVersion As String = SystemVersionCtrl.GetInfo(GlobalData.STRERROR).ToString.ToUpper
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(String.Format("{1}", GlobalData.STRERROR))
                Me.Close()
            End If
            If clientVersion < newVersion Then
                Dim frm As New frmMessageUpdate
                frm.ShowDialog()
            End If

        Catch ex As System.Exception
        End Try
    End Sub

    Private Sub UpdatePathFolderUpdateVersion(path As String, currentVersion As String)
        Try
            Dim m_xmld As New XmlDocument()
            Dim m_nodelist As XmlNodeList
            Dim pathXml As String = Application.StartupPath + "\config.xml"
            m_xmld.Load(pathXml)

            If GlobalData.configSystem.FTPAddress <> path Then
                m_nodelist = m_xmld.SelectNodes("/configuration/ftp")
                For Each m_node As XmlNode In m_nodelist
                    m_node.InnerText = coreBase.Security.EncryptString(path)

                Next
            End If

            m_nodelist = m_xmld.SelectNodes("/configuration/version")
            For Each m_node As XmlNode In m_nodelist
                m_node.InnerText = currentVersion
            Next

            m_xmld.Save(pathXml)
            m_xmld = Nothing
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub Form_Closed(sender As Object, e As FormClosedEventArgs)
        ExitSystem()
    End Sub

    Private Sub ExitSystem()
        Try
            System.Threading.Thread.CurrentThread.CurrentCulture = New System.Globalization.CultureInfo(CurrentCultureName, UseUserOverride)
            Microsoft.Win32.Registry.SetValue("HKEY_CURRENT_USER\Control Panel\International", "sShortDate", ShortDatePattern)
            Microsoft.Win32.Registry.SetValue("HKEY_CURRENT_USER\Control Panel\International", "sLongDate", ShortDatePattern)

            My.Settings.Default.skin = WindowsFormsSettings.DefaultLookAndFeel.SkinName
            'My.Settings.Default.Skin = DefaultLookAndFeel1.LookAndFeel.SkinName
            My.Settings.Default.UserName = GlobalData.configSystem.UserName
            'Restore system default
            My.Settings.Default.skin = Me.LookAndFeel.ActiveLookAndFeel.SkinName 'WindowsFormsSettings.DefaultLookAndFeel.SkinName
            My.Settings.Default.Save()

            If GlobalData.sysLog IsNot Nothing AndAlso GlobalData.sysLog.UserName <> "" Then
                GlobalData.sysLog.Action = "Logout"
                SystemLogCtrl.UserLogout(GlobalData.sysLog, GlobalData.STRERROR)
            End If
            Me.Dispose()
            Me.Close()
            Dim pro As System.Diagnostics.Process = System.Diagnostics.Process.GetCurrentProcess()
            pro.Kill()
        Catch ex As Exception

        End Try
    End Sub

#Region "Language"
    Dim tblLanguage As DataTable = Nothing
    Dim lstNewLanguage As List(Of LanguageInfo) = Nothing

    Private Sub Language_Change(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        Dim bbi As BarButtonItem = TryCast(e.Item, BarButtonItem)
        Untils.CloseAllFormChild()
        ''lstNewLanguage = New List(Of LanguageInfo)
        ''tblLanguage = New DataTable()
        ''tblLanguage = LanguageCtrl.GetData(GlobalData.STRERROR)
        Dim languageType As String = e.Item.Caption
        'If languageType = GlobalData.LANGUAGE Then Return
        Select Case languageType
            Case "VN"
                GlobalData.LANGUAGE = "VN"
            Case "EN"
                GlobalData.LANGUAGE = "EN"
        End Select
        Untils.ChangeLanguage(Me)

    End Sub

    Private Sub TranslateLanguage()
        Dim formName As String = Me.Name
        For Each page As DevExpress.XtraBars.Ribbon.RibbonPage In Me.RibbonControl1.Pages
            Dim pageName As String = page.Name
            Dim strTranslate As String = Untils.Null2Empty(Translate(formName, pageName, "Menu", page.Text))
            If strTranslate <> "" Then
                page.Text = strTranslate
            End If

            Me.TranslatePageGroup(page)
        Next
        If Me.lstNewLanguage.Count > 0 Then
            GlobalData.STRERROR = ""
            LanguageCtrl.PostData(Me.lstNewLanguage, GlobalData.STRERROR)
        End If
    End Sub

    Private Function Translate(ownerName As String, objectName As String, objectType As String, caption As String)
        Dim strTranslate As String = ""
        Try
            Dim rowSelected() As DataRow = Me.tblLanguage.Select(String.Format("OwnerName='{0}' AND ObjectName='{1}'", ownerName, objectName))
            Dim info As LanguageInfo = Nothing

            If rowSelected Is Nothing OrElse rowSelected.Length <= 0 Then
                info = New LanguageInfo()
                info.OwnerName = ownerName
                info.ObjectName = objectName
                info.ObjectType = objectType
                info.VN = caption
                info.EN = caption
                info.Language1 = ""
                info.Language2 = ""
                info.Language3 = ""
                Me.lstNewLanguage.Add(info)
            Else
                Select Case GlobalData.LANGUAGE
                    Case "VN"
                        strTranslate = Untils.Null2Empty(rowSelected(0)("VN"))
                    Case "EN"
                        strTranslate = Untils.Null2Empty(rowSelected(0)("EN"))
                End Select
            End If
        Catch ex As Exception

        End Try

        Return strTranslate
    End Function

    Private Sub TranslatePageGroup(page As DevExpress.XtraBars.Ribbon.RibbonPage)

        For Each pageGroup As DevExpress.XtraBars.Ribbon.RibbonPageGroup In page.Groups
            Dim strTranslate As String = Untils.Null2Empty(Translate(Me.Name, pageGroup.Name, "Menu", pageGroup.Text))
            If strTranslate <> "" Then
                pageGroup.Text = strTranslate
            End If

            TranslateItem(pageGroup)
        Next
    End Sub

    Private Sub TranslateItem(pageGroup As DevExpress.XtraBars.Ribbon.RibbonPageGroup)
        For Each items As DevExpress.XtraBars.BarButtonItemLink In pageGroup.ItemLinks
            Dim strTranslate As String = Untils.Null2Empty(Translate(Me.Name, items.Item.Name, "Menu", items.Caption))
            If strTranslate <> "" Then
                items.Caption = strTranslate
            End If
        Next

    End Sub
#End Region

    Private Sub XtraTabbedMdiManager1_PageRemoved(sender As Object, e As DevExpress.XtraTabbedMdi.MdiTabPageEventArgs) Handles XtraTabbedMdiManager1.PageRemoved
        Untils.ShowBanner()
    End Sub

    Private Sub EventGetListBarButtonItem()
        Try
            'Dim ribbonPage As DevExpress.XtraBars.Ribbon.RibbonPage
            For Each page As DevExpress.XtraBars.Ribbon.RibbonPage In RibbonControl1.Pages
                For Each pg As DevExpress.XtraBars.Ribbon.RibbonPageGroup In page.Groups
                    For Each bbi As BarButtonItemLink In pg.ItemLinks
                        AddHandler bbi.Item.ItemClick, AddressOf bbi_ItemClick
                        'If bbi.Name <> "" Then
                        '    AddHandler bbi.ItemClick, AddressOf bbi_ItemClick
                        'End If
                    Next
                Next
            Next

            'For Each bbi As BarButtonItem In RibbonControl1.Items.Cast(Of BarButtonItem)
            '    'AddHandler bbi.ItemClick, AddressOf bbi_ItemClick
            '    Try
            '        Dim ttt As String = Untils.Null2Empty(bbi.GetType).ToUpper
            '        If Untils.Null2Empty(bbi.GetType).ToUpper = "DEVEXPRESS.XTRABARS.BARBUTTONITEM" Then
            '            AddHandler bbi.ItemClick, AddressOf bbi_ItemClick
            '        End If
            '    Catch ex As Exception
            '        Continue For
            '    End Try
            'Next
        Catch ex As Exception

        End Try

    End Sub

    Private Sub bbi_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs)
        Try
            Dim ObjectName As String = e.Item.Name
            GlobalData.PAGENAME = ObjectName
            Dim FormName As String = ""
            FormName = SystemPermissionCtrl.GetFormNameByObjectName(ObjectName, GlobalData.STRERROR)
            If FormName = "" Then
                FormName = e.Item.AccessibleDescription
            End If
            If FormName <> "" Then
                Dim frm As New DevExpress.XtraEditors.XtraForm()
                Dim assemblyName As String = System.Reflection.Assembly.GetEntryAssembly().GetName().Name.Replace(" ", "_")
                Dim myType As Type = Type.[GetType](Convert.ToString(assemblyName & Convert.ToString(".")) & FormName)
                frm = DirectCast(Activator.CreateInstance(myType), DevExpress.XtraEditors.XtraForm)
                Untils.ShowForm(frm)
            End If

        Catch ex As Exception

        End Try
    End Sub

End Class