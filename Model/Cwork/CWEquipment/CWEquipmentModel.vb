Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWEquipmentModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetPathAttachFile(ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT TOP 1 CValue FROM CWConfigure WHERE CKey='EQUIP_PATH_ATTACH_FILE' AND ISNULL(CValue,'')<>''"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetPathAttachFile(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetEquipmentList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_GetEquipmentList", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetEquipmentList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetEquipmentHistory(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_GetEquipmentHistory", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetEquipmentHistory(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetNewEquipID(ByRef strError As String) As Integer
        Dim result As Integer = 1
        Try
            strSQL = "SELECT ISNULL(MAX(EquipID),0) AS 'LastEquipID' FROM CWEquipment"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0)) + 1
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetNewEquipID(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetListCategory(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT Code,Name FROM CWEquipmentCategory"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListCategory(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function GetListFactory(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT Code,Name,LoadDefault FROM CWFactory"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListFactory(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function GetListGroup(groupLevel As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)

            strSQL = "SELECT Code,Name FROM CWEquipmentGroup WHERE [GroupCode]=@GroupCode ORDER BY [Name]"
            lstPara.Add(New SqlParameter("@GroupCode", groupLevel))

            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListGroup(groupLevel As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function



    Public Function CheckEquipIDIsExist(equipID As Integer, qrCode As String, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "SELECT TOP 1 EquipID FROM CWEquipment WHERE EquipID=@EquipID"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                    Return result
                End If
            End Using

            strSQL = "SELECT TOP 1 QRCode FROM CWEquipment WHERE QRCode=@QRCode"
            lstPara = New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@QRCode", qrCode))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                    Return result
                End If
            End Using

            result = False
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckEquipIDIsExist(equipID As Integer, qrCode As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function



    Public Sub InsertEquip(info As CWEquipmentInfo, tblElement As DataTable, tblAttachFile As DataTable, ByRef strError As String)

        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()


            strSQL = "INSERT INTO CWEquipment ([EquipID],[Code],[Name],[Name2],[ExtEquipID],[QRCode],[EquipCategory],[EquipGroup1],[EquipGroup2],[Factory],[Zone],[Location],[ManufacturedBy],[ManufactureDate],[WarrantyDate],[UnitPrice],[Specification],[Description],[PathPicture],[AddWho],[AddDate],[EditWho],[EditDate],[Status])"
            strSQL &= " VALUES (@EquipID,@Code,@Name,@Name2,@ExtEquipID,@QRCode,@EquipCategory,@EquipGroup1,@EquipGroup2,@Factory,@Zone,@Location,@ManufacturedBy,@ManufactureDate,@WarrantyDate,@UnitPrice,@Specification,@Description,@PathPicture,@AddWho,GETDATE(),@EditWho,GETDATE(),@Status)"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL

            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Code", info.Code))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Name", info.Name))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Name2", info.Name2))

            MyBase.cmd.Parameters.Add(New SqlParameter("@ExtEquipID", info.ExtEquipID))
            MyBase.cmd.Parameters.Add(New SqlParameter("@QRCode", info.QRCode))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipCategory", info.EquipCategory))

            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipGroup1", info.EquipGroup1))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipGroup2", info.EquipGroup2))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Factory", info.Factory))

            MyBase.cmd.Parameters.Add(New SqlParameter("@Zone", info.Zone))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Location", info.Location))
            MyBase.cmd.Parameters.Add(New SqlParameter("@ManufacturedBy", info.ManufacturedBy))

            If info.ManufactureDate.HasValue Then
                MyBase.cmd.Parameters.Add(New SqlParameter("@ManufactureDate", info.ManufactureDate))
            Else
                MyBase.cmd.Parameters.Add(New SqlParameter("@ManufactureDate", DBNull.Value))
            End If

            If info.WarrantyDate.HasValue Then
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarrantyDate", info.WarrantyDate))
            Else
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarrantyDate", DBNull.Value))
            End If

            MyBase.cmd.Parameters.Add(New SqlParameter("@UnitPrice", info.UnitPrice))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Specification", info.Specification))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Description", info.Description))
            MyBase.cmd.Parameters.Add(New SqlParameter("@PathPicture", info.PathPicture))
            MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", info.AddWho))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", info.EditWho))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Status", info.Status))

            MyBase.cmd.ExecuteNonQuery()


            If tblElement.Rows.Count > 0 Then
                strSQL = "INSERT INTO CWEquipmentElement ([EquipID],[ItemCode],[Unit],[Qty],[SeriesNumber],[ServiceTime],[ParentItemCode],[StartDate],[EndDate],[Specification],[Description],[AddWho],[AddDate],[EditWho],[EditDate],[Status])"
                strSQL &= " VALUES (@EquipID,@ItemCode,@Unit,@Qty,@SeriesNumber,@ServiceTime,@ParentItemCode,@StartDate,@EndDate,@Specification,@Description,@AddWho,@AddDate,@EditWho,@EditDate,@Status)"

                MyBase.cmd.CommandText = strSQL
                For Each row As DataRow In tblElement.Rows
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ItemCode", Untils.Null2Empty(row("ItemCode"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Unit", Untils.Null2Empty(row("UOM"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Qty", Untils.Null2Zero(row("Qty"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@SeriesNumber", Untils.Null2Empty(row("SeriesNumber"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ServiceTime", Untils.Null2Zero(row("ServiceTime"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ParentItemCode", Untils.Null2Empty(row("ParentItemCode"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@StartDate", Convert.ToDateTime(row("StartDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EndDate", Convert.ToDateTime(row("EndDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Specification", Untils.Null2Empty(row("Specification"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Description", Untils.Null2Empty(row("Description"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", Untils.Null2Empty(row("AddWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", Convert.ToDateTime(row("AddDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", Untils.Null2Empty(row("EditWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", Convert.ToDateTime(row("EditDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Status", 1))
                    MyBase.cmd.ExecuteNonQuery()
                Next
            End If


            If tblAttachFile.Rows.Count > 0 Then
                strSQL = "INSERT INTO CWEquimentAttachFile ([EquipID],[SourcePath],[TargetPath],[FileName],[FileExt],[PostingDate],[UserName])"
                strSQL &= " VALUES (@EquipID,@SourcePath,@TargetPath,@FileName,@FileExt,@PostingDate,@UserName)"

                MyBase.cmd.CommandText = strSQL
                For Each row As DataRow In tblAttachFile.Rows
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@SourcePath", Untils.Null2Empty(row("SourcePath"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@TargetPath", Untils.Null2Empty(row("TargetPath"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@FileName", Untils.Null2Empty(row("FileName"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@FileExt", Untils.Null2Empty(row("FileExt"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@PostingDate", Convert.ToDateTime(row("PostingDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@UserName", Untils.Null2Empty(row("UserName"))))
                    MyBase.cmd.ExecuteNonQuery()
                Next
            End If


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=InsertEquip(info As CWEquipmentInfo, tblElement As DataTable, tblAttachFile As DataTable, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try

    End Sub


    Public Sub UpdateEquip(info As CWEquipmentInfo, tblElement As DataTable, tblAttachFile As DataTable, ByRef strError As String)

        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()


            strSQL = "UPDATE CWEquipment SET [Code]=@Code,[Name]=@Name,[Name2]=@Name2,[ExtEquipID]=@ExtEquipID,[QRCode]=@QRCode,[EquipCategory]=@EquipCategory,[EquipGroup1]=@EquipGroup1,[EquipGroup2]=@EquipGroup2,[Factory]=@Factory,[Zone]=@Zone,[Location]=@Location,[ManufacturedBy]=@ManufacturedBy,[ManufactureDate]=@ManufactureDate,[WarrantyDate]=@WarrantyDate,[UnitPrice]=@UnitPrice,[Specification]=@Specification,[Description]=@Description,[PathPicture]=@PathPicture,[EditWho]=@EditWho,[EditDate]=GETDATE(),[Status]=@Status"
            strSQL &= " WHERE EquipID=@EquipID AND [IdRow]=@IdRow"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
            MyBase.cmd.Parameters.Add(New SqlParameter("@IdRow", info.IdRow))

            MyBase.cmd.Parameters.Add(New SqlParameter("@Code", info.Code))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Name", info.Name))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Name2", info.Name2))

            MyBase.cmd.Parameters.Add(New SqlParameter("@ExtEquipID", info.ExtEquipID))
            MyBase.cmd.Parameters.Add(New SqlParameter("@QRCode", info.QRCode))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipCategory", info.EquipCategory))

            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipGroup1", info.EquipGroup1))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipGroup2", info.EquipGroup2))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Factory", info.Factory))

            MyBase.cmd.Parameters.Add(New SqlParameter("@Zone", info.Zone))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Location", info.Location))
            MyBase.cmd.Parameters.Add(New SqlParameter("@ManufacturedBy", info.ManufacturedBy))

            If info.ManufactureDate.HasValue Then
                MyBase.cmd.Parameters.Add(New SqlParameter("@ManufactureDate", info.ManufactureDate))
            Else
                MyBase.cmd.Parameters.Add(New SqlParameter("@ManufactureDate", DBNull.Value))
            End If

            If info.WarrantyDate.HasValue Then
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarrantyDate", info.WarrantyDate))
            Else
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarrantyDate", DBNull.Value))
            End If
            MyBase.cmd.Parameters.Add(New SqlParameter("@UnitPrice", info.UnitPrice))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Specification", info.Specification))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Description", info.Description))
            MyBase.cmd.Parameters.Add(New SqlParameter("@PathPicture", info.PathPicture))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", info.EditWho))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Status", info.Status))
            MyBase.cmd.ExecuteNonQuery()


            strSQL = "DELETE FROM CWEquipmentElement WHERE EquipID=@EquipID"
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
            MyBase.cmd.ExecuteNonQuery()

            If tblElement.Rows.Count > 0 Then
                strSQL = "INSERT INTO CWEquipmentElement ([EquipID],[ItemCode],[Unit],[Qty],[SeriesNumber],[ServiceTime],[ParentItemCode],[StartDate],[EndDate],[Specification],[Description],[AddWho],[AddDate],[EditWho],[EditDate],[Status])"
                strSQL &= " VALUES (@EquipID,@ItemCode,@Unit,@Qty,@SeriesNumber,@ServiceTime,@ParentItemCode,@StartDate,@EndDate,@Specification,@Description,@AddWho,@AddDate,@EditWho,@EditDate,@Status)"

                MyBase.cmd.CommandText = strSQL
                For Each row As DataRow In tblElement.Rows
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ItemCode", Untils.Null2Empty(row("ItemCode"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Unit", Untils.Null2Empty(row("UOM"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Qty", Untils.Null2Zero(row("Qty"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@SeriesNumber", Untils.Null2Empty(row("SeriesNumber"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ServiceTime", Untils.Null2Zero(row("ServiceTime"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ParentItemCode", Untils.Null2Empty(row("ParentItemCode"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@StartDate", Convert.ToDateTime(row("StartDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EndDate", Convert.ToDateTime(row("EndDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Specification", Untils.Null2Empty(row("Specification"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Description", Untils.Null2Empty(row("Description"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", Untils.Null2Empty(row("AddWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", Convert.ToDateTime(row("AddDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", Untils.Null2Empty(row("EditWho"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", Convert.ToDateTime(row("EditDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@Status", 1))
                    MyBase.cmd.ExecuteNonQuery()
                Next
            End If

            strSQL = "DELETE FROM CWEquimentAttachFile WHERE EquipID=@EquipID"
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
            MyBase.cmd.ExecuteNonQuery()

            If tblAttachFile.Rows.Count > 0 Then
                strSQL = "INSERT INTO CWEquimentAttachFile ([EquipID],[SourcePath],[TargetPath],[FileName],[FileExt],[PostingDate],[UserName])"
                strSQL &= " VALUES (@EquipID,@SourcePath,@TargetPath,@FileName,@FileExt,@PostingDate,@UserName)"

                MyBase.cmd.CommandText = strSQL
                For Each row As DataRow In tblAttachFile.Rows
                    MyBase.cmd.Parameters.Clear()
                    MyBase.cmd.Parameters.Add(New SqlParameter("@EquipID", info.EquipID))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@SourcePath", Untils.Null2Empty(row("SourcePath"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@TargetPath", Untils.Null2Empty(row("TargetPath"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@FileName", Untils.Null2Empty(row("FileName"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@FileExt", Untils.Null2Empty(row("FileExt"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@PostingDate", Convert.ToDateTime(row("PostingDate"))))
                    MyBase.cmd.Parameters.Add(New SqlParameter("@UserName", Untils.Null2Empty(row("UserName"))))
                    MyBase.cmd.ExecuteNonQuery()
                Next
            End If


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=UpdateEquip(info As CWEquipmentInfo, tblElement As DataTable, tblAttachFile As DataTable, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try

    End Sub

    Public Function ReportListOfEquipment(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try

            dataSource = MyBase.ExecuteSelectQuery("usp_CW_ListOfEquipment", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=ReportListOfEquipment(ByRef strError As String), [Error={0}]", ex.Message)
        End Try
        Return dataSource

    End Function

    Public Function GetRunningTime(equipID As Integer, ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT dbo.[CW_EquipmentRuntime] (@EquipID)"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                    Return result
                End If
            End Using

            result = False
        Catch ex As System.Exception
            strError = String.Format("[Action=GetRunningTime(equipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function ReportRuntime_GetEquipmentList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_ReportRuntime_GetListEquipment", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=ReportRuntime_GetEquipmentList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Sub GetRunningTime(equipID As Integer, ByRef runtime As String, ByRef downtime As String, ByRef numberOfStart As Integer, ByRef strError As String)

        Try
            strSQL = "SELECT dbo.CW_EquipmentRuntime(@EquipID) AS 'Runtime',dbo.CW_EquipmentDowntime(@EquipID) AS 'Downtime',dbo.CW_EquipmentNumberOfStart (@EquipID) AS 'NumberOfStart'"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", equipID))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    runtime = Untils.Null2Empty(reader("Runtime"))
                    downtime = Untils.Null2Empty(reader("Downtime"))
                    numberOfStart = Untils.Null2ZeroInt(reader("NumberOfStart"))
                End If
            End Using


        Catch ex As System.Exception
            strError = String.Format("[Action=GetRunningTime(equipID As Integer, ByRef runtime As String, ByRef downtime As String, ByRef numberOfStart As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub


    Public Function Dashboard_CW_EquipmentRuntim_ByMonth(scadaEquipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@EquipID", scadaEquipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_EquipRuntime_ByMonth", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_EquipmentRuntim_ByMonth(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function Dashboard_CW_EquipmentRuntimeDetail_ByMonth(iMonth As Integer, iYear As Integer, scadaEquipID As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@iMonth", iMonth))
            lstPara.Add(New SqlParameter("@iYear", iYear))
            lstPara.Add(New SqlParameter("@PcsEquipID", scadaEquipID))
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_Dashboard_Runtime_GetDataByMonth", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Dashboard_CW_EquipmentRuntimeDetail_ByMonth(iMonth As Integer, iYear As Integer, scadaEquipID As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Sub Dashboard_EquipmentTotalRuntime(fromDate As DateTime, toDate As DateTime, ByRef runtime As Decimal, ByRef downtime As Decimal, ByRef strError As String)
        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            Using reader As SqlDataReader = ExecuteReader("usp_CW_Dashboard_Equipment_Downtime", lstPara, "sp")
                If reader.Read() Then
                    runtime = Untils.Null2Zero(reader("TotalRunTime"))
                    downtime = Untils.Null2Zero(reader("TotalStopTime"))
                End If
            End Using
        Catch ex As System.Exception
            strError = String.Format("[Action=Dashboard_EquipmentTotalRuntime(fromDate As DateTime, toDate As DateTime, ByRef runtime As Decimal, downtime As Decimal, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try


    End Sub

End Class
