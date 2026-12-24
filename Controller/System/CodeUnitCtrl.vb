Imports Model
Imports System.Data.SqlClient
Imports System.Data

Public Class CodeUnitCtrl

    Private Shared model As New CodeUnitModel

    Public Shared Function CheckRelationshipTables(code As String, arrRelationship As String(,), ByRef strError As String) As Boolean
        Return model.CheckRelationshipTables(code, arrRelationship, strError)
    End Function


    Public Shared Function GetQtyRecord(strSQL As String, lstSqlParam As List(Of SqlParameter), ByRef strError As String) As Integer
        Return model.GetQtyRecord(strSQL, lstSqlParam, strError)
    End Function

    Public Shared Sub UpdateStatusListTableByCode(lstTable As List(Of String), code As String, status As Integer, userName As String, ByRef strError As String)
        model.UpdateStatusListTableByCode(lstTable, code, status, userName, strError)
    End Sub


    Public Shared Function GetDataBySql(strQuery As String, ByRef strError As String) As DataTable
        Return model.GetDataBySql(strQuery, strError)
    End Function


    Public Shared Function GetNewID(name As String, ByRef strError As String) As Integer
        Return model.GetNewID(name, strError)
    End Function

    Public Shared Function GetNewIdFromTableSetup(code As String, ByRef strError As String) As Integer
        Return model.GetNewIdFromTableSetup(code, strError)
    End Function

    Public Shared Function GetNewIDAndUpdate(name As String, ByRef strError As String) As Integer
        Return model.GetNewIDAndUpdate(name, strError)
    End Function

    Public Shared Function GetDateTimeOnServer(ByRef strError As String) As DateTime
        Return model.GetDateTimeOnServer(strError)
    End Function
End Class
