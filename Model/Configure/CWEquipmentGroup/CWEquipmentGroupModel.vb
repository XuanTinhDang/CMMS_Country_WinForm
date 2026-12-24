Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class CWEquipmentGroupModel
    Inherits DataProvider

    Dim strSQL As String = ""

    Public Function GetList(level As String, parentCode As String, ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            Dim lstPara As New List(Of SqlParameter)
            If parentCode <> "" Then
                strSQL = "SELECT * FROM CWEquipmentGroup WHERE GroupCode=@GroupCode AND [Description]=@ParentCode ORDER BY Name"
                lstPara.Add(New SqlParameter("@GroupCode", level))
                lstPara.Add(New SqlParameter("@ParentCode", parentCode))
            Else
                strSQL = "SELECT * FROM CWEquipmentGroup WHERE GroupCode=@GroupCode ORDER BY Name"
                lstPara.Add(New SqlParameter("@GroupCode", level))
            End If
            dataSource = MyBase.ExecuteSelectQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=GetList(level As String, parentCode As String,  ByRef strError As String) ], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    Public Function CheckCodeIsExist(code As String, level As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            strSQL = "SELECT Code FROM CWEquipmentGroup WHERE [Code]=@Code AND GroupCode=@GroupCode"
            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@Code", code))
            lstPara.Add(New SqlParameter("@GroupCode", level))
            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    result = True
                End If
            End Using

        Catch ex As System.Exception
            strError = String.Format("[Action=CheckCodeIsExist(code As String,level As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function

    Public Sub PostData(info As CWEquipmentGroupInfo, ByRef strError As String)
        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            If info.IdRow > 0 Then 'update
                strSQL = "UPDATE CWEquipmentGroup SET [Name]=@Name,EditWho=@EditWho,EditDate=GETDATE() WHERE [IdRow]=@IdRow"
                lstPara.Add(New SqlParameter("@Name", info.Name))
                lstPara.Add(New SqlParameter("@EditWho", info.EditWho))
                lstPara.Add(New SqlParameter("@IdRow", info.IdRow))
            Else
                strSQL = "INSERT INTO CWEquipmentGroup(Code,GroupCode,[Name],[Description],AddWho,AddDate,EditWho,EditDate) VALUES (@Code,@GroupCode,@Name,@Description,@AddWho,GETDATE(),@EditWho,GETDATE())"
                lstPara.Add(New SqlParameter("@Code", info.Code))
                lstPara.Add(New SqlParameter("@GroupCode", info.GroupCode))
                lstPara.Add(New SqlParameter("@Name", info.Name))
                lstPara.Add(New SqlParameter("@Description", info.Description))
                lstPara.Add(New SqlParameter("@AddWho", info.AddWho))
                lstPara.Add(New SqlParameter("@EditWho", info.EditWho))

            End If
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")
        Catch ex As Exception
            strError = String.Format("[Action=PostData(info As CWEquipmentGroupInfo, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub

    Public Sub Delete(idRow As Integer, ByRef strError As String)
        strError = ""
        Try
            Dim lstPara As New List(Of SqlParameter)
            strSQL = "DELETE FROM CWEquipmentGroup WHERE [IdRow]=@IdRow"
            lstPara.Add(New SqlParameter("@IdRow", idRow))
            MyBase.ExecuteNoneQuery(strSQL, lstPara, "")

        Catch ex As Exception
            strError = String.Format("[Action= Delete(idRow As Integer, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
    End Sub

    Public Function CheckRelationship(code As String, level As String, ByRef strError As String) As Boolean
        Dim result As Boolean = False
        Try
            Select Case level
                Case "1"

                    strSQL = "SELECT TOP 1 Code FROM CWEquipmentGroup WHERE Description=@ParentCode AND GroupCode='2'"
                    Dim lstPara As New List(Of SqlParameter)
                    lstPara.Add(New SqlParameter("@ParentCode", code))
                    Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                        If reader.Read() Then
                            result = True
                            Return result
                        End If
                    End Using

                    strSQL = "SELECT TOP 1 EquipID FROM CWEquipment WHERE EquipGroup1=@EquipGroup1"
                    lstPara = New List(Of SqlParameter)
                    lstPara.Add(New SqlParameter("@EquipGroup1", code))
                    Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                        If reader.Read() Then
                            result = True
                            Return result
                        End If
                    End Using

                Case "2"
                    strSQL = "SELECT TOP 1 EquipID FROM CWEquipment WHERE EquipGroup2=@EquipGroup2"
                    Dim lstPara As New List(Of SqlParameter)
                    lstPara.Add(New SqlParameter("@EquipGroup2", code))
                    Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                        If reader.Read() Then
                            result = True
                            Return result
                        End If
                    End Using
            End Select
        Catch ex As System.Exception
            strError = String.Format("[Action=CheckRelationship(code As String,level As String, ByRef strError As String)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
End Class
