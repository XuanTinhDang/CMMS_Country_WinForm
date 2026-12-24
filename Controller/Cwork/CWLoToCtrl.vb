Imports Model

Public Class CWLoToCtrl

    Private Shared model As New CWLoToModel

    Public Shared Function GetList(ByRef strError As String) As DataTable
        Return model.GetList(strError)
    End Function


    Public Shared Function Report_Loto(fromDate As DateTime, toDate As DateTime, equipCode As String, ByRef strError As String) As DataTable
        Return model.Report_Loto(fromDate, toDate, equipCode, strError)
    End Function
End Class
