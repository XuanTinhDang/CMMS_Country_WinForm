Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class WMSAdjustOrderHeaderModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetNewCode(currentYear As Integer, ByRef strError As String) As Integer
        Dim result As Integer = 1
        Try
            strSQL = "SELECT ISNULL(MAX(DocNumber),0) 'LastNumber' FROM WMSAdjustOrderHeader WHERE DocYear=@DocYear"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocYear", currentYear))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0)) + 1
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetNewCode(currentYear As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function GetList(fromDate As DateTime, toDate As DateTime, documentNo As String, extDocNo As String, status As Integer, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@FromDate", fromDate))
            lstPara.Add(New SqlParameter("@ToDate", toDate))

            If documentNo.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@DocumentNo", documentNo))
            Else
                lstPara.Add(New SqlParameter("@DocumentNo", DBNull.Value))
            End If

            If extDocNo.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ExtDocNo", extDocNo))
            Else
                lstPara.Add(New SqlParameter("@ExtDocNo", DBNull.Value))
            End If

            If status = 0 Then

                lstPara.Add(New SqlParameter("@Status", DBNull.Value))
            Else
                lstPara.Add(New SqlParameter("@Status", status))
            End If

            dataSource = MyBase.ExecuteSelectQuery("usp_WMS_AdjustOrder_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(code As String, code2 As String, extCode As String, name As String, name2 As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "SELECT TOP 1 DocumentNo FROM WMSAdjustOrderHeader WHERE [DocumentNo]=@DocumentNo"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocumentNo", code))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                    Return result
                End If
            End Using


            result = False
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckCodeIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Sub PostData(info As WMSAdjustmentOrderHeaderInfo, lstItem As List(Of WMSAdjustmentOrderLineInfo), userName As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()



            strSQL = "DELETE FROM WMSAdjustmentOrderLine WHERE [DocumentNo]=@DocumentNo"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", info.DocumentNo))
            MyBase.cmd.ExecuteNonQuery()

            strSQL = "DELETE FROM WMSValueEntry WHERE [DocumentNo]=@DocumentNo"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", info.DocumentNo))
            MyBase.cmd.ExecuteNonQuery()


            strSQL = "INSERT INTO WMSAdjustmentOrderLine ([DocumentNo],[LineNo],[ItemNo],[DocumentType],[UOM],[QtyReal],[QtyCwork],[QtyAdjust],[UnitPrice],[DiscountRate],[DiscountAmt],[CommissionRate],[CommissionAmt],[SubUnitPrice],[SubAmount],[VATRate],[VATAmount],[AmountFCY],[AmountLCY],[LotNo],[SeriesNo],[BarCode],[ExpiryDate],[Packing],[Netweight],[WarehouseNo],[LocationNo],[Description],[AddWho],[AddDate],[EditWho],[EditDate],[Status])"
            strSQL &= " VALUES (@DocumentNo,@LineNo,@ItemNo,@DocumentType,@UOM,@QtyReal,@QtyCwork,@QtyAdjust,@UnitPrice,@DiscountRate,@DiscountAmt,@CommissionRate,@CommissionAmt,@SubUnitPrice,@SubAmount,@VATRate,@VATAmount,@AmountFCY,@AmountLCY,@LotNo,@SeriesNo,@BarCode,@ExpiryDate,@Packing,@Netweight,@WarehouseNo,@LocationNo,@Description,@AddWho,@AddDate,@EditWho,@EditDate,@Status)"

            Dim strValueEntry As String = "INSERT INTO WMSValueEntry([PeriodYear],[DocumentNo],[LineNo],[DocumentType],[DocumentDate],[BaseDocumentNo],[ExtDocNo],[ItemNo],[UOM],[Qty],[UnitPrice],[CurrencyNo],[ExchangeRate],[DiscountRate],[DiscountAmt],[CommissionRate],[CommissionAmt],[SubUnitPrice],[SubAmount],[VATRate],[VATAmount],[AmountFCY],[AmountLCY],[LotNo],[SeriesNo],[BarCode],[ExpiryDate],[NetWeight],[GrossWeight],[Packing],[WarehouseNo],[BranchNo],[LocationNo],[CustomerNo],[VendorNo],[EmployeeNo],[Description],[AddWho],[AddDate],[Status])"
            strValueEntry &= " VALUES(@PeriodYear,@DocumentNo,@LineNo,@DocumentType,@DocumentDate,@BaseDocumentNo,@ExtDocNo,@ItemNo,@UOM,@Qty,@UnitPrice,@CurrencyNo,@ExchangeRate,@DiscountRate,@DiscountAmt,@CommissionRate,@CommissionAmt,@SubUnitPrice,@SubAmount,@VATRate,@VATAmount,@AmountFCY,@AmountLCY,@LotNo,@SeriesNo,@BarCode,@ExpiryDate,@NetWeight,@GrossWeight,@Packing,@WarehouseNo,@BranchNo,@LocationNo,@CustomerNo,@VendorNo,@EmployeeNo,@Description,@AddWho,GETDATE(),@Status)"
            For Each infoDetail As WMSAdjustmentOrderLineInfo In lstItem

                MyBase.cmd.CommandText = strSQL
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", infoDetail.DocumentNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@LineNo", infoDetail.LineNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemNo", infoDetail.ItemNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentType", infoDetail.DocumentType))
                MyBase.cmd.Parameters.Add(New SqlParameter("@UOM", infoDetail.UOM))
                MyBase.cmd.Parameters.Add(New SqlParameter("@QtyReal", infoDetail.QtyReal))
                MyBase.cmd.Parameters.Add(New SqlParameter("@QtyCwork", infoDetail.QtyCwork))
                MyBase.cmd.Parameters.Add(New SqlParameter("@QtyAdjust", infoDetail.QtyAdjust))
                MyBase.cmd.Parameters.Add(New SqlParameter("@UnitPrice", infoDetail.UnitPrice))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DiscountRate", infoDetail.DiscountRate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DiscountAmt", infoDetail.DiscountAmt))
                MyBase.cmd.Parameters.Add(New SqlParameter("@CommissionRate", infoDetail.CommissionRate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@CommissionAmt", infoDetail.CommissionAmt))
                MyBase.cmd.Parameters.Add(New SqlParameter("@SubUnitPrice", infoDetail.SubUnitPrice))
                MyBase.cmd.Parameters.Add(New SqlParameter("@SubAmount", infoDetail.SubAmount))
                MyBase.cmd.Parameters.Add(New SqlParameter("@VATRate", infoDetail.VATRate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@VATAmount", infoDetail.VATAmount))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AmountFCY", infoDetail.AmountFCY))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AmountLCY", infoDetail.AmountLCY))
                MyBase.cmd.Parameters.Add(New SqlParameter("@LotNo", infoDetail.LotNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@SeriesNo", infoDetail.SeriesNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@BarCode", infoDetail.BarCode))

                If infoDetail.ExpiryDate.HasValue Then
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ExpiryDate", infoDetail.ExpiryDate))
                Else
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ExpiryDate", DBNull.Value))
                End If

                MyBase.cmd.Parameters.Add(New SqlParameter("@Packing", infoDetail.Packing))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Netweight", infoDetail.Netweight))
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarehouseNo", infoDetail.WarehouseNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@LocationNo", infoDetail.LocationNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Description", infoDetail.Description))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", infoDetail.AddWho))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", infoDetail.AddDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", infoDetail.EditWho))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", infoDetail.EditDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Status", infoDetail.Status))
                MyBase.cmd.ExecuteNonQuery()

                'Post data to [WMSValueEntry]
                If info.Status = 10 Then
                    If infoDetail.QtyAdjust > 0 Then

                        Dim docType As Integer = infoDetail.DocumentType
                        Dim description As String = ""
                        Dim isNegative As Integer = 1
                        If docType < 0 Then
                            isNegative = -1
                            description = String.Format("Điều chỉnh giảm: Cwork=[{0:###,###,##0.###}] -> Real=[{1:###,###,##0.###}]", infoDetail.QtyCwork, infoDetail.QtyReal)
                        Else
                            description = String.Format("Điều chỉnh tăng: Cwork=[{0:###,###,##0.###}] -> Real=[{1:###,###,##0.###}]", infoDetail.QtyCwork, infoDetail.QtyReal)
                        End If

                        MyBase.cmd.CommandText = strValueEntry
                        MyBase.cmd.Parameters.Clear()
                        MyBase.cmd.Parameters.Add(New SqlParameter("@PeriodYear", info.DocumentDate.Year))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", info.DocumentNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@LineNo", infoDetail.LineNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentType", docType))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentDate", info.DocumentDate))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@BaseDocumentNo", info.BaseDocumentNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@ExtDocNo", info.ExtDocNo))

                        MyBase.cmd.Parameters.Add(New SqlParameter("@ItemNo", infoDetail.ItemNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@UOM", infoDetail.UOM))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@Qty", infoDetail.QtyAdjust * isNegative))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@UnitPrice", infoDetail.UnitPrice))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@CurrencyNo", info.CurrencyNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@ExchangeRate", info.ExchangeRate))

                        MyBase.cmd.Parameters.Add(New SqlParameter("@DiscountRate", infoDetail.DiscountRate))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@DiscountAmt", infoDetail.DiscountAmt))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@CommissionRate", infoDetail.CommissionRate))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@CommissionAmt", infoDetail.CommissionAmt))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@SubUnitPrice", infoDetail.SubUnitPrice))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@SubAmount", infoDetail.SubAmount))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@VATRate", infoDetail.VATRate))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@VATAmount", infoDetail.VATAmount))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@AmountFCY", infoDetail.AmountFCY))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@AmountLCY", infoDetail.AmountLCY))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@LotNo", infoDetail.LotNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@SeriesNo", infoDetail.SeriesNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@BarCode", infoDetail.BarCode))

                        If infoDetail.ExpiryDate.HasValue Then
                            MyBase.cmd.Parameters.Add(New SqlParameter("@ExpiryDate", infoDetail.ExpiryDate))
                        Else
                            MyBase.cmd.Parameters.Add(New SqlParameter("@ExpiryDate", DBNull.Value))
                        End If
                        MyBase.cmd.Parameters.Add(New SqlParameter("@Netweight", infoDetail.Netweight))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@GrossWeight", 0))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@Packing", infoDetail.Packing))

                        MyBase.cmd.Parameters.Add(New SqlParameter("@WarehouseNo", infoDetail.WarehouseNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@BranchNo", info.BranchNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@LocationNo", infoDetail.LocationNo))

                        MyBase.cmd.Parameters.Add(New SqlParameter("@CustomerNo", ""))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@VendorNo", info.VendorNo))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@EmployeeNo", info.EmployeeNo))

                        MyBase.cmd.Parameters.Add(New SqlParameter("@Description", description))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", userName))
                        MyBase.cmd.Parameters.Add(New SqlParameter("@Status", infoDetail.Status))
                        MyBase.cmd.ExecuteNonQuery()
                    End If

                End If
            Next


            If info.IdRow <= 0 Then 'insert
                strSQL = "INSERT INTO WMSAdjustmentOrderHeader([DocumentNo],[Code2],[DocumentDate],[DocumentType],[BaseDocumentNo],[ExtDocNo],[InvoiceForm],[InvoiceSerial],[InvoiceNumber],[InvoiceDate],[VendorNo],[Shipper],[Receiver],[DriverName],[LicenseNo],[WarehouseNo],[BranchNo],[EmployeeNo],[CurrencyNo],[ExchangeRate],[Amount],[Description],[AddWho],[AddDate],[ApproveWho],[ApproveDate],[EditWho],[EditDate],[Export],[Status])"
                strSQL &= " VALUES (@DocumentNo,@Code2,@DocumentDate,@DocumentType,@BaseDocumentNo,@ExtDocNo,@InvoiceForm,@InvoiceSerial,@InvoiceNumber,@InvoiceDate,@VendorNo,@Shipper,@Receiver,@DriverName,@LicenseNo,@WarehouseNo,@BranchNo,@EmployeeNo,@CurrencyNo,@ExchangeRate,@Amount,@Description,@AddWho,@AddDate,@ApproveWho,@ApproveDate,@EditWho,@EditDate,@Export,@Status)"
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQL

                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", info.DocumentNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Code2", info.Code2))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentDate", info.DocumentDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentType", info.DocumentType))
                MyBase.cmd.Parameters.Add(New SqlParameter("@BaseDocumentNo", info.BaseDocumentNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ExtDocNo", info.ExtDocNo))

                MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceForm", info.InvoiceForm))
                MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceSerial", info.InvoiceSerial))
                MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceNumber", info.InvoiceNumber))

                If info.InvoiceDate.HasValue Then
                    MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceDate", info.InvoiceDate))
                Else
                    MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceDate", DBNull.Value))
                End If

                MyBase.cmd.Parameters.Add(New SqlParameter("@VendorNo", info.VendorNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Shipper", info.Shipper))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Receiver", info.Receiver))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DriverName", info.DriverName))
                MyBase.cmd.Parameters.Add(New SqlParameter("@LicenseNo", info.LicenseNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarehouseNo", info.WarehouseNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@BranchNo", info.BranchNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EmployeeNo", info.EmployeeNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@CurrencyNo", info.CurrencyNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ExchangeRate", info.ExchangeRate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Amount", info.Amount))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Description", info.Description))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", info.AddWho))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", info.AddDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ApproveWho", info.ApproveWho))

                If info.ApproveDate.HasValue Then
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ApproveDate", info.ApproveDate))
                Else
                    MyBase.cmd.Parameters.Add(New SqlParameter("@ApproveDate", DBNull.Value))
                End If
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", info.EditWho))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", info.EditDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Export", info.Export))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Status", info.Status))
                MyBase.cmd.ExecuteNonQuery()
            Else 'update
                strSQL = "UPDATE WMSAdjustmentOrderHeader SET [DocumentDate]=@DocumentDate,[DocumentType]=@DocumentType,[BaseDocumentNo]=@BaseDocumentNo,[ExtDocNo]=@ExtDocNo,[InvoiceForm]=@InvoiceForm,[InvoiceSerial]=@InvoiceSerial,[InvoiceNumber]=@InvoiceNumber,[InvoiceDate]=@InvoiceDate,[VendorNo]=@VendorNo,[WarehouseNo]=@WarehouseNo,[EmployeeNo]=@EmployeeNo,[CurrencyNo]=@CurrencyNo,[ExchangeRate]=@ExchangeRate,[Amount]=@Amount,[Description]=@Description,[ApproveWho]=@ApproveWho,[ApproveDate]=GETDATE(),[EditWho]=@EditWho,[EditDate]=GETDATE(),[Status]=@Status"
                strSQL &= " WHERE [DocumentNo]=@DocumentNo"
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQL

                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", info.DocumentNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentDate", info.DocumentDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentType", info.DocumentType))
                MyBase.cmd.Parameters.Add(New SqlParameter("@BaseDocumentNo", info.BaseDocumentNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ExtDocNo", info.ExtDocNo))

                MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceForm", info.InvoiceForm))
                MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceSerial", info.InvoiceSerial))
                MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceNumber", info.InvoiceNumber))

                If info.InvoiceDate.HasValue Then
                    MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceDate", info.InvoiceDate))
                Else
                    MyBase.cmd.Parameters.Add(New SqlParameter("@InvoiceDate", DBNull.Value))
                End If

                MyBase.cmd.Parameters.Add(New SqlParameter("@VendorNo", info.VendorNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@WarehouseNo", info.WarehouseNo))

                MyBase.cmd.Parameters.Add(New SqlParameter("@EmployeeNo", info.EmployeeNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@CurrencyNo", info.CurrencyNo))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ExchangeRate", info.ExchangeRate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Amount", info.Amount))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Description", info.Description))

                MyBase.cmd.Parameters.Add(New SqlParameter("@ApproveWho", info.ApproveWho))

                MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", info.EditWho))

                MyBase.cmd.Parameters.Add(New SqlParameter("@Status", info.Status))
                MyBase.cmd.ExecuteNonQuery()

            End If



            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=PostData(info As WMSAdjustmentOrderHeaderInfo, lstItem As List(Of WMSAdjustmentOrderLineInfo), ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub

    Public Sub ReopenDocument(documentNo As String, newStatus As Integer, userName As String, ByRef strError As String)
        Try
            strError = ""
            MyBase.Connect()
            MyBase.BeginTrans()

            strSQL = "DELETE FROM WMSValueEntry WHERE [DocumentNo]=@DocumentNo"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", documentNo))
            MyBase.cmd.ExecuteNonQuery()

            strSQL = "UPDATE WMSAdjustmentOrderLine SET [DocumentType]=0,[QtyCwork]=0,[QtyAdjust]=0,[Status]=@Status,[EditWho]=@EditWho,[EditDate]=GETDATE() WHERE [DocumentNo]=@DocumentNo"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", documentNo))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Status", newStatus))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", userName))
            MyBase.cmd.ExecuteNonQuery()

            strSQL = "UPDATE WMSAdjustmentOrderHeader SET [Status]=@Status,[EditWho]=@EditWho,[EditDate]=GETDATE() WHERE [DocumentNo]=@DocumentNo"
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@DocumentNo", documentNo))
            MyBase.cmd.Parameters.Add(New SqlParameter("@Status", newStatus))
            MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", userName))
            MyBase.cmd.ExecuteNonQuery()

            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=ReopenDocument(documentNo As String, newStatus As Integer, userName As String, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub





    Public Sub Print_Document(documentNo As String, ByRef row As DataRow, ByRef tblItem As DataTable, ByRef strError As String)
        Try
            Dim ds As New DataSet
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@DocumentNo", documentNo))
            ds = MyBase.ExecuteQueryReturnDataSet("usp_Report_AdjustmentOrder", lstPara, "sp")

            If ds.Tables.Count = 2 Then
                row = ds.Tables(0)(0)
                tblItem = ds.Tables(1)
            End If
        Catch ex As Exception
            strError = String.Format("[Action=Print_Document(documentNo As String, ByRef row As DataRow, ByRef tblItem As DataTable, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub
End Class
