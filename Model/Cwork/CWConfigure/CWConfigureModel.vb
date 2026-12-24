Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWConfigureModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function Equipment_GetPathAttachFile(ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT TOP 1 CValue FROM CWConfigure WHERE CKey='EQUIP_PATH_ATTACH_FILE' AND ISNULL(CValue,'')<>''"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=Equipment_GetPathAttachFile(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function


    Public Function GetFactoryID(ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT TOP 1 CValue FROM CWConfigure WHERE CKey='FACTORY_ID' AND ISNULL(CValue,'')<>''"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=GetFactoryID(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function Equipment_GetPathPicture(ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT TOP 1 CValue FROM CWConfigure WHERE CKey='EQUIP_PATH_PICTURE' AND ISNULL(CValue,'')<>''"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=Equipment_GetPathPicture(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Function Ticket_GetPathPicture(ByRef strError As String) As String
        Dim result As String = ""
        Try
            strSQL = "SELECT TOP 1 CValue FROM CWConfigure WHERE CKey='TICKET_PATH_PICTURE' AND ISNULL(CValue,'')<>''"

            Using reader As SqlDataReader = ExecuteReader(strSQL, Nothing)
                If reader.Read() Then
                    result = Untils.Null2Empty(reader(0))
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=Ticket_GetPathPicture(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function



    Public Function GetAllConfig(ByRef strError As String) As DataTable
        Dim tlbSource As New DataTable
        Try

            strSQL = "SELECT * FROM CWConfigure WHERE ISNULL(CValue,'')<>''"
            tlbSource = MyBase.ExecuteSelectQuery(strSQL, Nothing, "")

        Catch ex As System.Exception
            strError = String.Format("[Action=GetAllConfig(ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return tlbSource
    End Function


End Class
