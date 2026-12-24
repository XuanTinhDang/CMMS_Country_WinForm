Imports Model

Public Class CWEquipmentCtrl

    Private Shared model As New CWEquipmentModel

    Public Shared Function GetEquipmentList(ByRef strError As String) As DataTable
        Return model.GetEquipmentList(strError)
    End Function

    Public Shared Function GetNewEquipID(ByRef strError As String) As Integer
        Return model.GetNewEquipID(strError)
    End Function


    Public Shared Function GetListFactory(ByRef strError As String) As DataTable
        Return model.GetListFactory(strError)
    End Function

    Public Shared Function GetListCategory(ByRef strError As String) As DataTable
        Return model.GetListCategory(strError)
    End Function

    Public Shared Function GetListGroup(groupLevel As String, ByRef strError As String) As DataTable
        Return model.GetListGroup(groupLevel, strError)
    End Function

    Public Shared Function CheckEquipIDIsExist(equipID As Integer, qrCode As String, ByRef strError As String) As Boolean
        Return model.CheckEquipIDIsExist(equipID, qrCode, strError)
    End Function

    Public Shared Sub InsertEquip(info As CWEquipmentInfo, tblElement As DataTable, tblAttachFile As DataTable, ByRef strError As String)
        model.InsertEquip(info, tblElement, tblAttachFile, strError)
    End Sub

    Public Shared Sub UpdateEquip(info As CWEquipmentInfo, tblElement As DataTable, tblAttachFile As DataTable, ByRef strError As String)
        model.UpdateEquip(info, tblElement, tblAttachFile, strError)
    End Sub


    Public Shared Function GetEquipmentHistory(ByRef strError As String) As DataTable
        Return model.GetEquipmentHistory(strError)
    End Function

    Public Shared Function ReportListOfEquipment(ByRef strError As String) As DataTable
        Return model.ReportListOfEquipment(strError)
    End Function

    Public Shared Function GetRunningTime(equipID As Integer, ByRef strError As String) As String
        Return model.GetRunningTime(equipID, strError)
    End Function

    Public Shared Function ReportRuntime_GetEquipmentList(ByRef strError As String) As DataTable
        Return model.ReportRuntime_GetEquipmentList(strError)
    End Function

    Public Shared Sub GetRunningTime(equipID As Integer, ByRef runtime As String, ByRef downtime As String, ByRef numberOfStart As Integer, ByRef strError As String)
        model.GetRunningTime(equipID, runtime, downtime, numberOfStart, strError)
    End Sub

    Public Shared Function Dashboard_CW_EquipmentRuntim_ByMonth(scadaEquipID As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_EquipmentRuntim_ByMonth(scadaEquipID, strError)
    End Function

    Public Shared Function Dashboard_CW_EquipmentRuntimeDetail_ByMonth(iMonth As Integer, iYear As Integer, scadaEquipID As Integer, ByRef strError As String) As DataTable
        Return model.Dashboard_CW_EquipmentRuntimeDetail_ByMonth(iMonth, iYear, scadaEquipID, strError)
    End Function

    'Public Shared Function Dashboard_EquipmentTotalRuntime(fromDate As DateTime, toDate As DateTime, ByRef runtime As Decimal, ByRef downtime As Decimal, ByRef strError As String) As DataTable
    '     Return model.Dashboard_EquipmentTotalRuntime(fromDate, toDate, runtime, downtime, strError)
    ' End Function
End Class
