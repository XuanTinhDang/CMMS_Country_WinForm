Imports System.Data.SqlClient
Imports System.Data
Imports coreBase

Public Class WMSStockModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetCurrentStock(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            dataSource = MyBase.ExecuteSelectQuery("usp_Report_GetCurrentStock", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetCurrentStock(ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
    Public Sub PostData(plant As String, tblStock As DataTable, ByRef strError As String)
        Try
            MyBase.Connect()
            MyBase.BeginTrans()

            strSQL = "DELETE FROM WMSStock WHERE [Plant]=@Plant"
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.Parameters.Add("@Plant", SqlDbType.NVarChar).Value = plant
            MyBase.cmd.ExecuteNonQuery()

            strSQL = "INSERT INTO WMSStock([DocumentDate],[Plant],[ItemNo],[UOM],[Qty],[UnitPrice],[PostingDate])"
            strSQL &= " VALUES(@DocumentDate,@Plant,@ItemNo,@UOM,@Qty,@UnitPrice,GETDATE())"
            For Each row As DataRow In tblStock.Rows
                MyBase.cmd.CommandText = strSQL
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.Parameters.Add("@DocumentDate", SqlDbType.DateTime).Value = Now.Date
                MyBase.cmd.Parameters.Add("@Plant", SqlDbType.NVarChar).Value = plant
                MyBase.cmd.Parameters.Add("@ItemNo", SqlDbType.NVarChar).Value = Untils.Null2Empty(row("ItemNo"))
                MyBase.cmd.Parameters.Add("@UOM", SqlDbType.NVarChar).Value = Untils.Null2Empty(row("UOM"))
                MyBase.cmd.Parameters.Add("@Qty", SqlDbType.Decimal).Value = Untils.Null2Zero(row("Qty"))
                MyBase.cmd.Parameters.Add("@UnitPrice", SqlDbType.Decimal).Value = Untils.Null2Zero(row("UnitPrice"))
                MyBase.cmd.ExecuteNonQuery()
            Next
            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=PostData(plant As String, tblStock As DataTable, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub

    Public Function ReportGeneralStock(FromDate As Date, ToDate As Date, ItemCode As String, Code2 As String, ExtCode As String, ItemName As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", FromDate))
            lstPara.Add(New SqlParameter("@ToDate", ToDate))

            If ItemCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemCode", ItemCode))
            Else
                lstPara.Add(New SqlParameter("@ItemCode", DBNull.Value))
            End If

            If Code2.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Code2", Code2))
            Else
                lstPara.Add(New SqlParameter("@Code2", DBNull.Value))
            End If

            If ExtCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ExtCode", ExtCode))
            Else
                lstPara.Add(New SqlParameter("@ExtCode", DBNull.Value))
            End If

            If ItemName.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemName", ItemName))
            Else
                lstPara.Add(New SqlParameter("@ItemName", DBNull.Value))
            End If

            dataSource = MyBase.ExecuteSelectQuery("usp_Report_Stock", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=ReportGeneralStock(itemNo As String, itemNo2 As String, itemName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally

        End Try
        Return dataSource
    End Function

    Public Function ReportPlantStock(PlantId As String, ItemCode As String, Code2 As String, ExtCode As String, ItemName As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@PlantId", PlantId))
            If ItemCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemCode", ItemCode))
            Else
                lstPara.Add(New SqlParameter("@ItemCode", DBNull.Value))
            End If

            If Code2.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemCode2", Code2))
            Else
                lstPara.Add(New SqlParameter("@ItemCode2", DBNull.Value))
            End If

            If ExtCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ExtItemCode", ExtCode))
            Else
                lstPara.Add(New SqlParameter("@ExtItemCode", DBNull.Value))
            End If

            If ItemName.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemName", ItemName))
            Else
                lstPara.Add(New SqlParameter("@ItemName", DBNull.Value))
            End If

            dataSource = MyBase.ExecuteSelectQuery("usp_Report_Stock_Plant", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=ReportGeneralStock(itemNo As String, itemNo2 As String, itemName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally

        End Try
        Return dataSource
    End Function

    Public Function CheckNewInventory(ByRef strError As String) As Date
        Dim result As Date
        Try
            strSQL = "SELECT top 1 convert(date,PostingDate) FROM dbo.WMSStock order by PostingDate desc"
            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing, "")
                If reader.Read() Then
                    result = CDate(reader(0))
                Else
                    result = CDate("01/01/1900")
                End If
            End Using
        Catch ex As Exception
            strError = String.Format("[Action=CheckNewInventory(ByRef strError As String)], [Error={0}]", ex.Message)
        Finally

        End Try
        Return result
    End Function

    Public Function ReportGeneralStock_Value(FromDate As Date, ToDate As Date, ItemCode As String, Code2 As String, ExtCode As String, ItemName As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", FromDate))
            lstPara.Add(New SqlParameter("@ToDate", ToDate))

            If ItemCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemCode", ItemCode))
            Else
                lstPara.Add(New SqlParameter("@ItemCode", DBNull.Value))
            End If

            If Code2.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Code2", Code2))
            Else
                lstPara.Add(New SqlParameter("@Code2", DBNull.Value))
            End If

            If ExtCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ExtCode", ExtCode))
            Else
                lstPara.Add(New SqlParameter("@ExtCode", DBNull.Value))
            End If

            If ItemName.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ItemName", ItemName))
            Else
                lstPara.Add(New SqlParameter("@ItemName", DBNull.Value))
            End If
            dataSource = MyBase.ExecuteSelectQuery("usp_Report_Stock_Value", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=ReportGeneralStockByValue(itemNo As String, itemNo2 As String, itemName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally

        End Try
        Return dataSource
    End Function
End Class
