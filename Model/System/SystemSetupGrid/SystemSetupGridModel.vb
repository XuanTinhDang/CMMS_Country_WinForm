Imports System.Data.SqlClient
Imports System.Data
Imports coreBase
Public Class SystemSetupGridModel
    Inherits DataProvider

    Dim strSQL As String = ""
    Public Function GetData(ByRef strError As String) As DataTable
        Dim dataSource As New DataTable
        Try
            strSQL = String.Format("SELECT * FROM SystemSetupGrid")
            dataSource = MyBase.ExecuteSelectQuery(strSQL)
        Catch ex As Exception
            strError = String.Format("[Action=GetData(ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return dataSource
    End Function

    'Public Function Insert(info As UserInfo, ByRef strError As String) As Integer
    '    Dim rowID As Integer = -1
    '    Try

    '        Dim para(6) As SqlParameter

    '        para(0) = New SqlParameter("@IdRow", SqlDbType.Int)
    '        para(0).Direction = ParameterDirection.Output
    '        para(1) = New SqlParameter("@IdUser", info.IdUser)
    '        para(2) = New SqlParameter("@IdGroup", info.IdGroup)
    '        para(3) = New SqlParameter("@Name", info.Name)
    '        para(4) = New SqlParameter("@Password", info.Password)
    '        para(5) = New SqlParameter("@UserCode", info.UserCode)
    '        para(6) = New SqlParameter("@Languge", info.Languge)

    '        'end add parameter
    '        'return value [IdRow] row after insert
    '        rowID = MyBase.ExecuteNoneQueryReturnRowID("usp_User_Insert", para, "sp")
    '    Catch ex As Exception
    '        strError = String.Format("[Action=Insert(info As UserInfo, ByRef strError As String)], [Error={0}]", ex.Message)
    '    End Try
    '    Return rowID
    'End Function

    ''Public Sub Update(info As UserInfo, ByRef strError As String)''    Try

    ''        Dim para(6) As SqlParameter

    ''        para(0) = New SqlParameter("@IdRow", info.IdRow)
    ''        para(1) = New SqlParameter("@IdUser", info.IdUser)
    ''        para(2) = New SqlParameter("@IdGroup", info.IdGroup)
    ''        para(3) = New SqlParameter("@Name", info.Name)
    ''        para(4) = New SqlParameter("@Password", info.Password)
    ''        para(5) = New SqlParameter("@UserCode", info.UserCode)
    ''        para(6) = New SqlParameter("@Languge", info.Languge)

    ''        'end add parameter
    ''        MyBase.ExecuteNoneQuery("usp_User_Update", para, "sp")
    ''    Catch ex As Exception
    ''        strError = String.Format("[Action=Update(info As UserInfo, ByRef strError As String)], [Error={0}]", ex.Message)
    ''    End Try
    ''End Sub



    Public Function GetListFieldOnGridView(groupUser As String, formName As String, gridName As String, ByRef strError As String) As String()
        Dim result As String() = Nothing
        Dim strField As String = ""
        Try
            strSQL = "SELECT TOP 1 [FieldsName] FROM SystemViewRule WHERE [GroupName]=@GroupName AND [FormName]=@FormName AND [GridName]=@GridName"

            Dim lstPara As New List(Of SqlParameter)
            lstPara.Add(New SqlParameter("@GroupName", groupUser))
            lstPara.Add(New SqlParameter("@FormName", formName))
            lstPara.Add(New SqlParameter("@GridName", gridName))


            Using reader As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                If reader.Read() Then
                    strField = Untils.Null2Empty(reader("FieldsName"))
                Else
                    strSQL = "SELECT TOP 1 [FieldsName] FROM SystemSetupGrid WHERE [IDForm]=@IDForm AND [GridName]=@GridName"

                    lstPara = New List(Of SqlParameter)
                    lstPara.Add(New SqlParameter("@IDForm", formName))
                    lstPara.Add(New SqlParameter("@GridName", gridName))


                    Using reader1 As SqlDataReader = ExecuteReader(strSQL, lstPara, "")
                        If reader1.Read() Then
                            strField = Untils.Null2Empty(reader1("FieldsName"))
                        End If
                    End Using
                End If
            End Using
            If strField <> "" Then
                result = strField.Split("|"c)
            End If
        Catch ex As System.Exception
            strError = String.Format("[Action=GetListFieldOnGridView(string groupUser,string formName, string gridName,ref string strError)], [Error={0}]", ex.Message)
        End Try
        Return result
    End Function
End Class
