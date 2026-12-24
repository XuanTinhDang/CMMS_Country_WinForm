Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWTicketModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function CheckRequestIDIsExist(requestID As Integer, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "SELECT * FROM CWTicket WHERE DocEntry=@DocEntry"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", requestID))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                    Return result
                End If
            End Using


            result = False
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckRequestIDIsExist(requestID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function




    Public Function GetNewID(ByRef strError As String) As Integer
        Dim result As Integer = 1
        Try
            strSQL = "SELECT ISNULL(MAX(DocEntry),0) FROM CWTicket"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0)) + 1
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetNewID(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function



    Public Sub Insert(info As CWTicketInfo, ByRef strError As String)
        strError = ""
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocEntry", info.DocEntry))
            lstPara.Add(New SqlParameter("@PostingDate", info.PostingDate))
            lstPara.Add(New SqlParameter("@EquipID", info.EquipID))
            lstPara.Add(New SqlParameter("@Description", info.Description))
            lstPara.Add(New SqlParameter("@DocumentType", info.DocumentType))
            lstPara.Add(New SqlParameter("@DownTime", info.DownTime))
            lstPara.Add(New SqlParameter("@Priority", info.Priority))
            lstPara.Add(New SqlParameter("@WorkTime", info.WorkTime))
            lstPara.Add(New SqlParameter("@EstTime", info.EstTime))
            lstPara.Add(New SqlParameter("@Requestor", info.Requestor))
            lstPara.Add(New SqlParameter("@Assignee", info.Assignee))

            lstPara.Add(New SqlParameter("@SourceNo", info.SourceNo))

            lstPara.Add(New SqlParameter("@PathPicture", info.PathPicture))


            If info.StartDate.HasValue Then
                lstPara.Add(New SqlParameter("@StartDate", info.StartDate))
            Else
                lstPara.Add(New SqlParameter("@StartDate", DBNull.Value))

            End If

            If info.EndDate.HasValue Then
                lstPara.Add(New SqlParameter("@EndDate", info.EndDate))
            Else
                lstPara.Add(New SqlParameter("@EndDate", DBNull.Value))
            End If

            lstPara.Add(New SqlParameter("@Comments", info.Comments))
            lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@Status", info.Status))


            MyBase.ExecuteNoneQuery("usp_CWTicket_Insert", lstPara, "sp")

        Catch ex As Exception
            strError = String.Format("[Action=Insert(info As CWTicketInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub


    Public Function GetList(fromDate As DateTime, toDate As DateTime, status As Integer, requestID As Integer, equipCode As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            If status > 0 Then
                lstPara.Add(New SqlParameter("@Status", status))
            Else
                lstPara.Add(New SqlParameter("@Status", DBNull.Value))
            End If

            If requestID > 0 Then
                lstPara.Add(New SqlParameter("@TicketID", requestID))
            Else
                lstPara.Add(New SqlParameter("@TicketID", DBNull.Value))
            End If

            If equipCode <> "" Then
                lstPara.Add(New SqlParameter("@EquidCode", equipCode))
            Else
                lstPara.Add(New SqlParameter("@EquidCode", DBNull.Value))
            End If


            dataSource = MyBase.ExecuteSelectQuery("usp_CW_TicketsList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(fromDate As DateTime, toDate As DateTime, status As Integer, requestID As Integer, equipCode As String, ByRef strError As String) ], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function ReportTicket(fromDate As DateTime, toDate As DateTime, status As Integer, equipCode As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            If status > 0 Then
                lstPara.Add(New SqlParameter("@Status", status))
            Else
                lstPara.Add(New SqlParameter("@Status", DBNull.Value))
            End If


            If equipCode <> "" Then
                lstPara.Add(New SqlParameter("@EquidCode", equipCode))
            Else
                lstPara.Add(New SqlParameter("@EquidCode", DBNull.Value))
            End If


            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Report_TicketsList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=ReportTicket(fromDate As DateTime, toDate As DateTime, status As Integer, equipCode As String, ByRef strError As String), [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function





    Public Sub Post_WorkOrder(info As CWTicketInfo, tblItem As DataTable, tblEmployee As DataTable, docType As String, ByRef strError As String)

        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()


            strSQL = "UPDATE CWTicket SET [Comments]=@Comments,[StartDate]=@StartDate,[EndDate]=@EndDate,[EditWho]=@EditWho,[EditDate]=GETDATE(),[Status]=@Status WHERE [IdRow]=@IdRow AND [DocEntry]=@DocEntry"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@Comments", info.Comments))
            If info.StartDate.HasValue Then
                MyBase.cmd.Parameters.Add(New SqlParameter("@StartDate", info.StartDate))
            Else
                MyBase.cmd.Parameters.Add(New SqlParameter("@StartDate", DBNull.Value))
            End If

            If info.EndDate.HasValue Then
                MyBase.cmd.Parameters.Add(New SqlParameter("@EndDate", info.StartDate))
            Else
                MyBase.cmd.Parameters.Add(New SqlParameter("@EndDate", DBNull.Value))
            End If

            MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", info.EditWho))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Status", info.Status))
            MyBase.cmd.Parameters.Add(New SqlParameter("@IdRow", info.IdRow))
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocEntry", info.DocEntry))
            MyBase.cmd.ExecuteNonQuery()


            strSQL = "DELETE FROM CWTicketItem WHERE [DocEntry]=@DocEntry AND [DocType]=@DocType"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocEntry", info.DocEntry))
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocType", docType))
            MyBase.cmd.ExecuteNonQuery()

            If tblItem.Rows.Count > 0 Then
                strSQL = "INSERT INTO CWTicketItem ([DocEntry],[DocType],[ItemCode],[Unit],[Qty],[UnitCost],[SeriesNo],[Description],[AddWho],[AddDate],[EditWho],[EditDate])"
                strSQL &= " VALUES (@DocEntry,@DocType,@ItemCode,@Unit,@Qty,@UnitCost,@SeriesNo,@Description,@AddWho,@AddDate,@EditWho,@EditDate)"
                MyBase.cmd.CommandText = strSQL
                For Each row As DataRow In tblItem.Rows
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add(New SqlParameter("@DocEntry", info.DocEntry))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@DocType", docType))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ItemCode", Untils.Null2Empty(row("ItemCode"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Unit", Untils.Null2Empty(row("Unit"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Qty", Untils.Null2Zero(row("Qty"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@UnitCost", Untils.Null2Zero(row("UnitCost"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@SeriesNo", Untils.Null2Empty(row("SeriesNo"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Description", Untils.Null2Empty(row("Description"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", Untils.Null2Empty(row("AddWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", Convert.ToDateTime(row("AddDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", Untils.Null2Empty(row("EditWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", Convert.ToDateTime(row("EditDate"))))
                    MyBase.cmd.ExecuteNonQuery()
                Next
            End If

            strSQL = "DELETE FROM CWTicketEmployee WHERE [DocEntry]=@DocEntry AND [DocType]=@DocType"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocEntry", info.DocEntry))
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocType", docType))
            MyBase.cmd.ExecuteNonQuery()

            If tblEmployee.Rows.Count > 0 Then
                strSQL = "INSERT INTO CWTicketEmployee ([DocEntry],[DocType],[EmployeeCode],[KeyPerson],[Qty],[StartDate],[EndDate],[Description],[AddWho],[AddDate],[EditWho],[EditDate])"
                strSQL &= " VALUES (@DocEntry,@DocType,@EmployeeCode,@KeyPerson,@Qty,@StartDate,@EndDate,@Description,@AddWho,@AddDate,@EditWho,@EditDate)"
                MyBase.cmd.CommandText = strSQL
                For Each row As DataRow In tblEmployee.Rows
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add(New SqlParameter("@DocEntry", info.DocEntry))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@DocType", docType))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EmployeeCode", Untils.Null2Empty(row("EmployeeCode"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@KeyPerson", Untils.Null2ZeroInt(row("KeyPerson"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Qty", Untils.Null2Zero(row("Qty"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@StartDate", DBNull.Value))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EndDate", DBNull.Value))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Description", Untils.Null2Empty(row("Description"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", Untils.Null2Empty(row("AddWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", Convert.ToDateTime(row("AddDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", Untils.Null2Empty(row("EditWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", Convert.ToDateTime(row("EditDate"))))
                    MyBase.cmd.ExecuteNonQuery()
                Next
            End If


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=Post_WorkOrder(info As CWTicketInfo, tblItem As DataTable, tblEmployee As DataTable, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try

    End Sub



    Public Function GetQtyTicketIsPending(ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            strSQL = "SELECT dbo.GetTicketIsPending() AS 'iCounter'"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetQtyTicketIsPending(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function



    Public Function Dashboard_WorkOrder(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WorkRequest", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= Dashboard_WorkOrder(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetQtyTicketByDate(fromDate As DateTime, toDate As DateTime, ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            strSQL = "SELECT COUNT(DocEntry) FROM CWTicket WHERE CONVERT(DATE,PostingDate) BETWEEN @FromDate AND @ToDate"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action= GetQtyTicketByDate(fromDate As DateTime, toDate As DateTime, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    Public Function GetHistoryByEquimentID(equipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable

        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CWEquipmentHistory_Ticket_By_EquipID", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetHistoryByEquimentID(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
#Region "thanh modify"
    Public Function Dashboard_Request(PlantId As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@PlantId", PlantId))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_WorkRequest", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action= Dashboard_Request(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function
#End Region
End Class
