Imports System.Data.SqlClient
Imports System.Data
Imports coreBase

Public Class SystemVersionModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetInfo(ByRef strError As String) As String
        Dim currentVersion As String = ""
        Try
            strSQL = "SELECT TOP 1 concat([MajorVersion],'.',[MinorVersion],'.',[Revision]) as 'CurrentVersion',[PathFolder] FROM SystemVersion"
            Using reader As SqlDataReader = ExecuteReader(strSQL)
                If reader.Read() Then
                    currentVersion = Untils.Null2Empty(reader("CurrentVersion"))
                End If
            End Using
        Catch ex As System.Exception
            strError = String.Format("[Action=GetInfo(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return currentVersion
    End Function


    Public Function GetInfo(ByRef pathFolder As String, ByRef strError As String) As String
        Dim currentVersion As String = ""
        Try
            strSQL = "SELECT TOP 1 concat([MajorVersion],'.',[MinorVersion],'.',[Revision]) as 'CurrentVersion',[PathFolder] FROM SystemVersion"
            Using reader As SqlDataReader = ExecuteReader(strSQL)
                If reader.Read() Then
                    currentVersion = Untils.Null2Empty(reader("CurrentVersion"))
                    pathFolder = Untils.Null2Empty(reader("PathFolder"))
                End If
            End Using
        Catch ex As System.Exception
            strError = String.Format("[Action=GetInfo(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return currentVersion
    End Function
End Class
