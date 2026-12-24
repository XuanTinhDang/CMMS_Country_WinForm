Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class StNoSeriesDetailModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetNewNumber(seriesCode As String, periodYear As Integer, ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            Dim flag As Boolean = False
            strSQL = "SELECT MAX(LastNoUsed) 'LastNumber' FROM StNoSeriesDetail WHERE [SeriesCode]=@SeriesCode AND PeriodYear=@PeriodYear"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@PeriodYear", periodYear))
            lstPara.Add(New SqlParameter("@SeriesCode", seriesCode))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    If reader(0) IsNot DBNull.Value Then
                        result = Untils.Null2ZeroInt(reader(0)) + 1
                        flag = False
                    Else
                        result = 1
                        flag = True
                    End If

                End If
            End Using

            If flag = True Then
                result = 1
                strSQL = "INSERT INTO StNoSeriesDetail ([SeriesCode],[PeriodYear],[LastNoUsed],[LastDateUsed])"
                strSQL &= " VALUES (@SeriesCode,@PeriodYear,@LastNoUsed,GETDATE())"
                lstPara = New List(Of SqlParameter)
                lstPara.Add(New SqlParameter("@SeriesCode", seriesCode.ToUpper))
                lstPara.Add(New SqlParameter("@PeriodYear", periodYear))
                lstPara.Add(New SqlParameter("@LastNoUsed", result))
                MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
            Else
                strSQL = "UPDATE StNoSeriesDetail SET [LastNoUsed]=[LastNoUsed]+1,[LastDateUsed]=GETDATE()"
                strSQL &= " WHERE SeriesCode=@SeriesCode AND PeriodYear=@PeriodYear"
                lstPara = New List(Of SqlParameter)
                lstPara.Add(New SqlParameter("@SeriesCode", seriesCode.ToUpper))
                lstPara.Add(New SqlParameter("@PeriodYear", periodYear))
                MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
            End If

        Catch ex As System.Exception
            strError = String.Format("[Action=GetNewNumber(seriesCode As String, periodYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


End Class
