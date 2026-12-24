Imports System
Imports Model

Public Class GlobalData

    Public Shared sysLog As SystemLogInfo
    Public Shared dlgFormMain As frmMain
    Public Shared configSystem As ConfigInfo
    Public Shared STRERROR As String
    Public Shared PAGENAME As String
    Public Shared LANGUAGE As String = "VN"

    Public Shared IP_ADDRESS As String
    Public Shared PATH_LOG_FILE As String = String.Format("{0}\Log.txt", Application.StartupPath)


    Public Shared tblRouteStatus As DataTable


    Public Shared PATH_FILE_ATTACH As String

    Public Shared PATH_PICTURE_EQUIP As String

    Public Shared PLANT_ID As String

    Public Shared PATH_PICTURE_TICKET As String
    Public Shared PATH_PICTURE_ITEM As String

    Public Const CW_DOC_TYPE_REQUEST As String = "RE"
    Public Const CW_DOC_TYPE_WO As String = "WO"
    Public Shared ALLOW_CHANGE_LANGUAGE As Boolean = True ' cho phép thay đổi ngôn ngữ theo user: true=cho phép, false=không cho phép
End Class
