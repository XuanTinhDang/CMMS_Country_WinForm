Public Class CWFactoryModel
    Inherits DataProvider
    Dim strSQL As String = ""

    Public Function GetListFactory(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = "SELECT Code, Name FROM  dbo.CWFactory ORDER BY Code"
            dataSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetListStatus_Ticket(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

End Class
