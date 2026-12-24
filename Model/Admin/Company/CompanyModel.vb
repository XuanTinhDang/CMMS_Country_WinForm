Imports System.Data.SqlClient
Imports System.Data
Imports coreBase

Public Class CompanyModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetInfo(ByRef strError As String) As CompanyInfo
        Dim info As New CompanyInfo
        Try
            strSQL = "SELECT TOP 1 [Name],[Address],[Address2],[PhoneNo],[FaxNo],[EMail],[HomePage] FROM StCompanyInformation"
            Using reader As SqlDataReader = ExecuteReader(strSQL)
                If reader.Read() Then
                    info.Name = Untils.Null2Empty(reader("Name"))
                    info.Address = Untils.Null2Empty(reader("Address"))
                    info.Address2 = Untils.Null2Empty(reader("Address2"))
                    info.PhoneNo = Untils.Null2Empty(reader("PhoneNo"))
                    info.FaxNo = Untils.Null2Empty(reader("FaxNo"))
                    info.Email = Untils.Null2Empty(reader("EMail"))
                    info.HomePage = Untils.Null2Empty(reader("HomePage"))
                End If
            End Using
        Catch ex As System.Exception
            strError = String.Format("[Action=GetInfo(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return info
    End Function

End Class
