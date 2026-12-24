Imports System.ComponentModel.Design
Imports Model

Public Class WMSStockCtrl

    Private Shared model As New WMSStockModel

    Public Shared Sub PostData(plant As String, tblStock As DataTable, ByRef strError As String)
        model.PostData(plant, tblStock, strError)
    End Sub

    Public Shared Function ReportGeneralStock(FromDate As Date, ToDate As Date, ItemCode As String, ItemCode2 As String, ExtCode As String, ItemName As String, ByRef strError As String) As DataTable
        Return model.ReportGeneralStock(FromDate, ToDate, ItemCode, ItemCode2, ExtCode, ItemName, strError)
    End Function
    Public Shared Function ReportPlantStock(PlantId As String, ItemCode As String, ItemCode2 As String, ExtCode As String, ItemName As String, ByRef strError As String) As DataTable
        Return model.ReportPlantStock(PlantId, ItemCode, ItemCode2, ExtCode, ItemName, strError)
    End Function
    Public Shared Function ReportGeneralStock_Value(FromDate As Date, ToDate As Date, ItemCode As String, ItemCode2 As String, ExtCode As String, ItemName As String, ByRef strError As String) As DataTable
        Return model.ReportGeneralStock_Value(FromDate, ToDate, ItemCode, ItemCode2, ExtCode, ItemName, strError)
    End Function

    Public Shared Function CheckNewInventory(ByRef strError As String) As Date
        Return model.CheckNewInventory(strError)
    End Function
End Class
