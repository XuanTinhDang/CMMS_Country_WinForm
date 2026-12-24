Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class ItemModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetNewCode(currentYear As Integer, ByRef strError As String) As Integer
        Dim result As Integer = 1
        Try
            strSQL = "SELECT ISNULL(MAX(DocNumber),0) 'LastNumber' FROM Item WHERE DocYear=@DocYear"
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

    Public Function GetList(code As String, code2 As String, extCode As String, name As String, name2 As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try


            Dim lstPara As New List(Of SqlParameter)
            If code.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Code", code))
            Else
                lstPara.Add(New SqlParameter("@Code", DBNull.Value))
            End If

            If code2.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Code2", code2))
            Else
                lstPara.Add(New SqlParameter("@Code2", DBNull.Value))
            End If

            If extCode.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@ExtCode", extCode))
            Else
                lstPara.Add(New SqlParameter("@ExtCode", DBNull.Value))
            End If

            If name.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Name", name))
            Else
                lstPara.Add(New SqlParameter("@Name", DBNull.Value))
            End If

            If name2.Trim() <> "" Then
                lstPara.Add(New SqlParameter("@Name2", name2))
            Else
                lstPara.Add(New SqlParameter("@Name2", DBNull.Value))
            End If


            dataSource = MyBase.ExecuteSelectQuery("usp_Item_GetList", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(code As String, code2 As String, extCode As String, name As String, name2 As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function


    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = True
        Try
            strSQL = "SELECT TOP 1 Code FROM Item WHERE [Code]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))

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

    Public Function GetItemInfo(code As String, ByRef strError As String) As DataRow
        Dim row As DataRow = Nothing
        Try
            Dim tblSource As New DataTable
            strSQL = "WITH t AS (SELECT ItemNo, SUM(Qty) AS 'Stock' FROM dbo.WMSValueEntry WHERE [ItemNo]=@Code GROUP BY ItemNo)
                       SELECT a.*,b.Stock FROM Item AS a LEFT JOIN t AS b ON a.Code = b.ItemNo WHERE[Code]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))

            tblSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")

            If tblSource.Rows.Count > 0 Then
                row = tblSource.Rows(0)
            End If

        Catch ex As System.Exception
            strError = String.Format("[Action=GetItemInfo(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return row
    End Function


    Public Sub Insert(info As ItemInfo, ByRef strError As String)

        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", info.Code))
            lstPara.Add(New SqlParameter("@Code2", info.Code2))
            lstPara.Add(New SqlParameter("@ExtCode", info.ExtCode))
            lstPara.Add(New SqlParameter("@Name", info.Name))
            lstPara.Add(New SqlParameter("@Name2", info.Name2))
            lstPara.Add(New SqlParameter("@UOM", info.UOM))
            lstPara.Add(New SqlParameter("@ItemCategoryCode", info.ItemCategoryCode))
            lstPara.Add(New SqlParameter("@ItemGroup1", info.ItemGroup1))
            lstPara.Add(New SqlParameter("@ItemGroup2", info.ItemGroup2))
            lstPara.Add(New SqlParameter("@ItemGroup3", info.ItemGroup3))
            lstPara.Add(New SqlParameter("@ItemGroup4", info.ItemGroup4))
            lstPara.Add(New SqlParameter("@Specification", info.Specification))
            lstPara.Add(New SqlParameter("@UnitPrice", info.UnitPrice))
            lstPara.Add(New SqlParameter("@UnitCost", info.UnitCost))
            lstPara.Add(New SqlParameter("@SafetyStock", info.SafetyStock))
            lstPara.Add(New SqlParameter("@Picture", info.Picture))
            lstPara.Add(New SqlParameter("@VAT", info.VAT))
            lstPara.Add(New SqlParameter("@Duration", info.Duration))
            lstPara.Add(New SqlParameter("@DocNumber", info.DocNumber))
            lstPara.Add(New SqlParameter("@DocYear", info.DocYear))
            lstPara.Add(New SqlParameter("@CostCenter", info.CostCenter))
            lstPara.Add(New SqlParameter("@TransactionCode", info.TransactionCode))
            lstPara.Add(New SqlParameter("@ItemField1", info.ItemField1))
            lstPara.Add(New SqlParameter("@ItemField2", info.ItemField2))
            lstPara.Add(New SqlParameter("@ItemField3", info.ItemField3))

            lstPara.Add(New SqlParameter("@Manufacture", info.Manufacture))
            lstPara.Add(New SqlParameter("@OrigrinCode", info.OrigrinCode))
            lstPara.Add(New SqlParameter("@Description", info.Description))
            lstPara.Add(New SqlParameter("@Active", info.Active))
            lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
            lstPara.Add(New SqlParameter("@AddDate", info.AddDate))
            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@EditDate", info.EditDate))

            MyBase.ExecuteNoneQuery("usp_Item_Insert", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Insert(info As ItemInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub

    Public Sub Insert(Lst As List(Of ItemInfo), ByRef strError As String)
        strError = ""
        MyBase.Connect()
        MyBase.BeginTrans()
        Try
            strSQL = "INSERT INTO Item(Code, Code2, ExtCode, Name, Name2, UOM, ItemCategoryCode, ItemGroup1, ItemGroup2, ItemGroup3, ItemGroup4, Specification, UnitPrice, UnitCost, SafetyStock, Picture, VAT, Duration, DocNumber,
		                               DocYear, CostCenter, TransactionCode, ItemField1, ItemField2, ItemField3, Manufacture, OrigrinCode, Description, Active, AddWho, AddDate, EditWho, EditDate)
                                  VALUES(@Code, @Code2, @ExtCode, @Name, @Name2, @UOM, @ItemCategoryCode, @ItemGroup1, @ItemGroup2, @ItemGroup3, @ItemGroup4, @Specification, @UnitPrice, @UnitCost, @SafetyStock, @Picture, @VAT,
		                               @Duration, @DocNumber, @DocYear, @CostCenter, @TransactionCode, @ItemField1, @ItemField2, @ItemField3, @Manufacture, @OrigrinCode, @Description, @Active, @AddWho, @AddDate, @EditWho, @EditDate)"
            For Each info As ItemInfo In Lst
                MyBase.cmd.CommandText = strSQL
                MyBase.cmd.Parameters.Clear()
                'MyBase.cmd.Parameters.Add(New SqlParameter("@WorkOrderNo", info.WorkOrderNo))
                'MyBase.cmd.Parameters.Add(New SqlParameter("@EquipId", infoDetail.EquipId))
                'MyBase.cmd.Parameters.Add(New SqlParameter("@WorkCode", infoDetail.WorkCode))
                'MyBase.cmd.Parameters.Add(New SqlParameter("@WorkType", infoDetail.WorkType))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Code", info.Code))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Code2", info.Code2))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ExtCode", info.ExtCode))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Name", info.Name))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Name2", info.Name2))
                MyBase.cmd.Parameters.Add(New SqlParameter("@UOM", info.UOM))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemCategoryCode", info.ItemCategoryCode))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemGroup1", info.ItemGroup1))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemGroup2", info.ItemGroup2))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemGroup3", info.ItemGroup3))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemGroup4", info.ItemGroup4))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Specification", info.Specification))
                MyBase.cmd.Parameters.Add(New SqlParameter("@UnitPrice", info.UnitPrice))
                MyBase.cmd.Parameters.Add(New SqlParameter("@UnitCost", info.UnitCost))
                MyBase.cmd.Parameters.Add(New SqlParameter("@SafetyStock", info.SafetyStock))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Picture", info.Picture))
                MyBase.cmd.Parameters.Add(New SqlParameter("@VAT", info.VAT))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Duration", info.Duration))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocNumber", info.DocNumber))
                MyBase.cmd.Parameters.Add(New SqlParameter("@DocYear", info.DocYear))
                MyBase.cmd.Parameters.Add(New SqlParameter("@CostCenter", info.CostCenter))
                MyBase.cmd.Parameters.Add(New SqlParameter("@TransactionCode", info.TransactionCode))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemField1", info.ItemField1))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemField2", info.ItemField2))
                MyBase.cmd.Parameters.Add(New SqlParameter("@ItemField3", info.ItemField3))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Manufacture", info.Manufacture))
                MyBase.cmd.Parameters.Add(New SqlParameter("@OrigrinCode", info.OrigrinCode))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Description", info.Description))
                MyBase.cmd.Parameters.Add(New SqlParameter("@Active", info.Active))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddWho", info.AddWho))
                MyBase.cmd.Parameters.Add(New SqlParameter("@AddDate", info.AddDate))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditWho", info.EditWho))
                MyBase.cmd.Parameters.Add(New SqlParameter("@EditDate", info.EditDate))
                MyBase.cmd.ExecuteNonQuery()
            Next

            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=Insert(Lst As List(Of ItemInfo), ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub

    Public Sub Update(info As ItemInfo, ByRef strError As String)

        Try
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", info.Code))
            lstPara.Add(New SqlParameter("@Code2", info.Code2))
            lstPara.Add(New SqlParameter("@ExtCode", info.ExtCode))
            lstPara.Add(New SqlParameter("@Name", info.Name))
            lstPara.Add(New SqlParameter("@Name2", info.Name2))
            lstPara.Add(New SqlParameter("@UOM", info.UOM))
            lstPara.Add(New SqlParameter("@ItemCategoryCode", info.ItemCategoryCode))
            lstPara.Add(New SqlParameter("@ItemGroup1", info.ItemGroup1))
            lstPara.Add(New SqlParameter("@ItemGroup2", info.ItemGroup2))
            lstPara.Add(New SqlParameter("@ItemGroup3", info.ItemGroup3))
            lstPara.Add(New SqlParameter("@ItemGroup4", info.ItemGroup4))
            lstPara.Add(New SqlParameter("@Specification", info.Specification))
            lstPara.Add(New SqlParameter("@UnitPrice", info.UnitPrice))
            lstPara.Add(New SqlParameter("@UnitCost", info.UnitCost))
            lstPara.Add(New SqlParameter("@SafetyStock", info.SafetyStock))
            lstPara.Add(New SqlParameter("@Picture", info.Picture))
            lstPara.Add(New SqlParameter("@VAT", info.VAT))
            lstPara.Add(New SqlParameter("@Duration", info.Duration))

            lstPara.Add(New SqlParameter("@CostCenter", info.CostCenter))
            lstPara.Add(New SqlParameter("@TransactionCode", info.TransactionCode))
            lstPara.Add(New SqlParameter("@ItemField1", info.ItemField1))
            lstPara.Add(New SqlParameter("@ItemField2", info.ItemField2))
            lstPara.Add(New SqlParameter("@ItemField3", info.ItemField3))

            lstPara.Add(New SqlParameter("@Manufacture", info.Manufacture))
            lstPara.Add(New SqlParameter("@OrigrinCode", info.OrigrinCode))
            lstPara.Add(New SqlParameter("@Description", info.Description))
            lstPara.Add(New SqlParameter("@Active", info.Active))

            lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
            lstPara.Add(New SqlParameter("@EditDate", info.EditDate))

            MyBase.ExecuteNoneQuery("usp_Item_Update", lstPara, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=Update(info As ItemInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub
    Public Sub SynData(row As DataRow, ByRef strError As String)
        Try
            MyBase.Connect()
            MyBase.BeginTrans()

            strSQL = "SELECT TOP 1 [Code] FROM Item WHERE [Code]=@Code"
            Dim strSQLItem As String = "Insert into dbo.Item ( Code, Code2, ExtCode, Name, Name2, UOM, ItemCategoryCode, ItemGroup1, ItemGroup2, ItemGroup3, ItemGroup4
	                                    , Specification, UnitPrice, UnitCost, SafetyStock, Picture, VAT, Duration, DocNumber, DocYear, CostCenter
	                                    , TransactionCode, ItemField1, ItemField2, ItemField3, Manufacture, OrigrinCode, Description, Active, AddWho
	                                    , AddDate, EditWho, EditDate) Values ("
            strSQLItem &= "@Code,@Code2,@ExtCode,@Name,@Name2,@UOM,@ItemCategoryCode,@ItemGroup1,@ItemGroup2,@ItemGroup3,@ItemGroup4
	                                    ,@Specification,@UnitPrice,@UnitCost,@SafetyStock,@Picture,@VAT,@Duration,@DocNumber,@DocYear,@CostCenter
	                                    ,@TransactionCode,@ItemField1,@ItemField2,@ItemField3,@Manufacture,@OrigrinCode,@Description,@Active,@AddWho
	                                    ,@AddDate,@EditWho,@EditDate)"
            Dim flag As Boolean = False
            Dim code As String = Untils.Null2Empty(row("Code"))
            MyBase.cmd.Parameters.Clear()
            MyBase.cmd.CommandText = strSQL
            MyBase.cmd.Parameters.Add(New SqlParameter("@Code", code))

            Using reader As SqlDataReader = MyBase.cmd.ExecuteReader()
                If reader.Read() Then
                    flag = True
                End If
            End Using

            If flag = False Then
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQLItem
                With MyBase.cmd
                    .Parameters.Add(New SqlParameter("@Code", Untils.Null2Empty(row("Code"))))
                    .Parameters.Add(New SqlParameter("@Code2", Untils.Null2Empty(row("Code2"))))
                    .Parameters.Add(New SqlParameter("@ExtCode", Untils.Null2Empty(row("CodeERP"))))
                    .Parameters.Add(New SqlParameter("@Name", Untils.Null2Empty(row("Name"))))
                    .Parameters.Add(New SqlParameter("@Name2", Untils.Null2Empty(row("Description2"))))
                    .Parameters.Add(New SqlParameter("@UOM", Untils.Null2Empty(row("BaseUnitofMeasure"))))
                    .Parameters.Add(New SqlParameter("@ItemCategoryCode", ""))
                    .Parameters.Add(New SqlParameter("@ItemGroup1", Untils.Null2Empty(row("ItemGroup1"))))
                    .Parameters.Add(New SqlParameter("@ItemGroup2", "COUNTRY"))
                    .Parameters.Add(New SqlParameter("@ItemGroup3", Untils.Null2Empty(row("ItemGroup3"))))
                    .Parameters.Add(New SqlParameter("@ItemGroup4", Untils.Null2Empty(row("ItemGroup4"))))
                    .Parameters.Add(New SqlParameter("@Specification", Untils.Null2Empty(row("Specifications"))))
                    .Parameters.Add(New SqlParameter("@UnitPrice", Untils.Null2Zero(row("UnitPrice"))))
                    .Parameters.Add(New SqlParameter("@UnitCost", Untils.Null2Zero(row("UnitCost"))))
                    .Parameters.Add(New SqlParameter("@SafetyStock", Untils.Null2Zero(row("SafetyStockQuantity"))))
                    .Parameters.Add(New SqlParameter("@Picture", ""))
                    .Parameters.Add(New SqlParameter("@VAT", 10))
                    .Parameters.Add(New SqlParameter("@Duration", Untils.Null2Zero(row("Reserve")))) 'reserve
                    .Parameters.Add(New SqlParameter("@DocNumber", Untils.Null2Zero(row("DocNumber"))))
                    .Parameters.Add(New SqlParameter("@DocYear", Untils.Null2Zero(Year(Now))))
                    .Parameters.Add(New SqlParameter("@CostCenter", Untils.Null2Empty(row("CountryPurchasedCode"))))
                    .Parameters.Add(New SqlParameter("@TransactionCode", Untils.Null2Empty(row("SalesUnitofMeasure"))))
                    .Parameters.Add(New SqlParameter("@ItemField1", ""))
                    .Parameters.Add(New SqlParameter("@ItemField2", ""))
                    .Parameters.Add(New SqlParameter("@ItemField3", ""))
                    .Parameters.Add(New SqlParameter("@Manufacture", ""))
                    .Parameters.Add(New SqlParameter("@OrigrinCode", ""))
                    .Parameters.Add(New SqlParameter("@Description", Untils.Null2Empty(row("Description"))))
                    .Parameters.Add(New SqlParameter("@Active", 1))
                    .Parameters.Add(New SqlParameter("@AddWho", Untils.Null2Empty(row("AddWho"))))
                    .Parameters.Add(New SqlParameter("@AddDate", Convert.ToDateTime(row("AddDate"))))
                    .Parameters.Add(New SqlParameter("@EditWho", Untils.Null2Empty(row("EditWho"))))
                    .Parameters.Add(New SqlParameter("@EditDate", Convert.ToDateTime(row("EditDate"))))
                End With

                MyBase.cmd.ExecuteNonQuery()
            Else
                strSQL = "UPDATE Item SET [Code2]=@Code2,[ExtCode]=@ExtCode,[Name]=@Name,[Description]=@Description,[Name2]=@Name2,[ItemGroup1]=@ItemGroup1,[ItemGroup2]=@ItemGroup2,"
                strSQL &= "[ItemGroup3]=@ItemGroup3,[UOM]=@UOM,[Specification]=@Specification,[Duration]=@Duration WHERE [Code]=@Code"
                MyBase.cmd.Parameters.Clear()
                MyBase.cmd.CommandText = strSQL
                With MyBase.cmd
                    .Parameters.Add(New SqlParameter("@Code2", Untils.Null2Empty(row("Code2"))))
                    .Parameters.Add(New SqlParameter("@ExtCode", Untils.Null2Empty(row("CodeERP"))))
                    .Parameters.Add(New SqlParameter("@Name", Untils.Null2Empty(row("Name"))))
                    .Parameters.Add(New SqlParameter("@Description", Untils.Null2Empty(row("Description"))))
                    .Parameters.Add(New SqlParameter("@Name2", Untils.Null2Empty(row("Description2"))))
                    .Parameters.Add(New SqlParameter("@ItemGroup1", Untils.Null2Empty(row("ItemGroup1"))))
                    .Parameters.Add(New SqlParameter("@ItemGroup2", "COUNTRY"))
                    .Parameters.Add(New SqlParameter("@ItemGroup3", Untils.Null2Empty(row("ItemGroup3"))))
                    .Parameters.Add(New SqlParameter("@UOM", Untils.Null2Empty(row("BaseUnitofMeasure"))))
                    .Parameters.Add(New SqlParameter("@Specification", Untils.Null2Empty(row("Specifications"))))
                    .Parameters.Add(New SqlParameter("@Duration", Untils.Null2Zero(row("Reserve"))))
                    .Parameters.Add(New SqlParameter("@Code", Untils.Null2Empty(row("Code"))))
                End With
                MyBase.cmd.ExecuteNonQuery()
            End If


            MyBase.CommitTrans()
        Catch ex As Exception
            MyBase.RollbackTrans()
            strError = String.Format("[Action=SynData(row As DataRow, ByRef strError As String)], [Error={0}]", ex.Message)
        Finally
            MyBase.Disconnect()
        End Try
    End Sub

    Public Function GetUnitCost(ItemCode As String, ByRef strError As String) As Integer
        Dim result As Integer = 0
        Try
            strSQL = "SELECT dbo.GetBaseUnitPriceByItem_workOrder(@ItemNo) "
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@ItemNo", ItemCode))

            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = Untils.Null2ZeroInt(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetUnitCost(ItemCode As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function CheckItemInfo(code As String, ByRef strError As String) As DataRow
        Dim row As DataRow = Nothing
        Try
            Dim tblSource As New DataTable
            strSQL = "SELECT * FROM Item WHERE [ExtCode]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))

            tblSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")

            If tblSource.Rows.Count > 0 Then
                row = tblSource.Rows(0)
            End If

        Catch ex As System.Exception
            strError = String.Format("[Action=GetItemInfo(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return row
    End Function
End Class
