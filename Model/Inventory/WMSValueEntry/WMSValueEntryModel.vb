Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class WMSValueEntryModel
    Inherits DataProvider

    Dim strSQL As String = ""


    Public Function GetItemStockByDate(itemNo As String, documentDate As DateTime, ByRef strError As String) As Decimal
        Dim result As Decimal = 0
        Try
            strSQL = "SELECT dbo.GetItemStockByDate(@ItemNo,@DocumentDate) AS 'QtyStock'"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@ItemNo", itemNo))
            lstPara.Add(New SqlParameter("@DocumentDate", documentDate.Date))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2Zero(reader(0))
                End If
            End Using

        Catch ex As Exception
            strError = String.Format("[Action=GetItemStockByDate(itemNo As String, documentDate As DateTime, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


End Class
