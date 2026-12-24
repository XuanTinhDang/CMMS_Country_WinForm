Imports System.Data.SqlClient

Public Class CWBusinessPartnerModel
    Inherits DataProvider
    Dim strSQL As String = ""

    Public Function GetList(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            dataSource = MyBase.ExecuteSelectQuery("usp_CW_BusinessPartner_GetList", Nothing, "sp")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Sub PostData(info As BusinessPartnerInfo, ByRef strError As String)
        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            If info.IdRow > 0 Then 'update
                strSQL = "UPDATE BusinessPartner SET Name=@Name,Address=@Address,ContactPhone=@ContactPhone,ContactEmail=@ContactEmail,TaxCode=@TaxCode,Description=@Description,EditWho=@EditWho,EditDate=@EditDate WHERE [IdRow]=@IdRow"
                lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
                lstPara.Add(New SqlParameter("@Name", info.Name))
                lstPara.Add(New SqlParameter("@Address", info.Address))
                lstPara.Add(New SqlParameter("@ContactPhone", info.ContactPhone))
                lstPara.Add(New SqlParameter("@ContactEmail", info.ContactEmail))
                lstPara.Add(New SqlParameter("@TaxCode", info.TaxCode))
                lstPara.Add(New SqlParameter("@Description", info.Description))
                lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
                lstPara.Add(New SqlParameter("@EditDate", info.EditDate))
            Else
                strSQL = "INSERT INTO dbo.BusinessPartner (Code, Code2,Name,Address,ContactPhone,ContactEmail,TaxCode,Description,AddWho,AddDate,EditWho,EditDate,SearchName
                ,GroupCode,City,Country,Phone,Fax,CreditLimit,Website,Contact,Email)
                            VALUES(@Code,@Code2,@Name,@Address,@ContactPhone,@ContactEmail,@TaxCode,@Description,@AddWho,@AddDate,@EditWho,@EditDate,@SearchName
                ,@GroupCode,@City,@Country,@Phone,@Fax,@CreditLimit,@Website,@Contact,@Email)"
                'lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
                lstPara.Add(New SqlParameter("@Code", info.Code))
                lstPara.Add(New SqlParameter("@Code2", info.Code2))
                lstPara.Add(New SqlParameter("@Name", info.Name))
                lstPara.Add(New SqlParameter("@Address", info.Address))
                lstPara.Add(New SqlParameter("@ContactPhone", info.ContactPhone))
                lstPara.Add(New SqlParameter("@ContactEmail", info.ContactEmail))
                lstPara.Add(New SqlParameter("@TaxCode", info.TaxCode))
                lstPara.Add(New SqlParameter("@Description", info.Description))
                lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
                lstPara.Add(New SqlParameter("@AddDate", info.AddDate))
                lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
                lstPara.Add(New SqlParameter("@EditDate", info.EditDate))
                lstPara.Add(New SqlParameter("@SearchName", info.SearchName))
                lstPara.Add(New SqlParameter("@Email", info.Email))
                lstPara.Add(New SqlParameter("@GroupCode", info.GroupCode))
                lstPara.Add(New SqlParameter("@City", info.City))
                lstPara.Add(New SqlParameter("@Country", info.Country))
                lstPara.Add(New SqlParameter("@Phone", info.Phone))
                lstPara.Add(New SqlParameter("@Fax", info.Fax))
                lstPara.Add(New SqlParameter("@CreditLimit", info.CreditLimit))
                lstPara.Add(New SqlParameter("@Website", info.Website))
                lstPara.Add(New SqlParameter("@Contact", info.Contact))

            End If
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=PostData(info As BusinessPartnerInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try

    End Sub

    Public Function CheckCodeIsExist(code As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM BusinessPartner WHERE [Code]=@Code"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckCodeIsExist(code As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
End Class
