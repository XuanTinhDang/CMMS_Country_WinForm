Imports Controller
Imports System.Data
Imports System.Data.SqlClient
Imports System
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Grid
Imports System.Linq


Public Class CodeUnit


#Region "GridView"
    'get total quantity record
    Public Shared Function GetQtyRecord(sql As SqlQuery, Optional isUsedParam As Boolean = False) As Integer
        Dim qtyRecord As Integer = 0
        GlobalData.STRERROR = String.Empty
        Try
            Dim lstParameter As New List(Of SqlParameter)()
            Dim strSQL As String = String.Format("SELECT COUNT(0) AS 'Amount' FROM (SELECT {0} FROM {1}", sql.Field, sql.Table)
            ParseSqlQuery(sql, strSQL, lstParameter)
            strSQL &= ") as x"
            strSQL &= " OPTION (RECOMPILE);"
            qtyRecord = CodeUnitCtrl.GetQtyRecord(strSQL, lstParameter, GlobalData.STRERROR)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return qtyRecord
    End Function

    'get data on gridview
    Public Shared Sub GetDataPagingOnGridView(pageIndex As Integer, pageSize As Integer, ByRef dataSource As DataTable, sql As SqlQuery, Optional param As Boolean = False)
        Dim indexStart As Integer = 0
        Dim indexEnd As Integer = 0
        GlobalData.STRERROR = String.Empty
        Dim lstParameter As New List(Of SqlParameter)()
        Try
            indexStart = (pageIndex - 1) * pageSize + 1
            indexEnd = pageIndex * pageSize
            Dim strSQL As String = "SELECT *"
            strSQL &= [String].Format(" FROM (SELECT ROW_NUMBER() OVER (ORDER BY {0}) AS Row,{1}", sql.OrderBy, sql.Field)
            strSQL &= " FROM " & sql.Table
            ParseSqlQuery(sql, strSQL, lstParameter)
            strSQL &= " ) AS TablePaging"
            strSQL &= [String].Format(" WHERE (Row BETWEEN {0} AND {1})", indexStart, indexEnd)
            strSQL &= " OPTION (RECOMPILE);"
            dataSource = SqlQueryCtrl.ExecuteQueryByStringSQL(strSQL, lstParameter, GlobalData.STRERROR)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
    End Sub

    'get list field select on gridview
    Public Shared Function GetListFieldOnGridView(formName As String, gridName As String) As String()
        GlobalData.STRERROR = ""
        Dim result As String() = Nothing
        result = SystemSetupGridCtrl.GetListFieldOnGridView(GlobalData.configSystem.PostingGroup, formName, gridName, GlobalData.STRERROR)
        Return result
    End Function



    'Private Shared Sub ParseSqlQuery(query As SqlQuery, ByRef strSQL As String, ByRef lstSqlParameter As List(Of SqlParameter), Optional param As Boolean = False)
    '    If param = True Then
    '        Dim index As Integer = 1
    '        If (query.Where IsNot Nothing) AndAlso (query.Where.Count > 0) Then
    '            strSQL &= " WHERE "
    '            Dim para As SqlParameter = Nothing
    '            Dim info As SqlParameterInfo = Nothing
    '            For i As Integer = 0 To query.Where.Count - 1
    '                info = New SqlParameterInfo()
    '                info = DirectCast(query.Where(i), SqlParameterInfo)
    '                If info.Conditional <> String.Empty Then
    '                    strSQL &= info.Conditional
    '                Else
    '                    Dim paraName As String = String.Format("@AA{0}{1}", i, index)

    '                    Select Case info.OperatorName.ToUpper().Trim()
    '                        Case "LIKE"
    '                            strSQL &= info.FieldName
    '                            Dim temp As String = info.Value1.ToString().Trim()

    '                            strSQL &= [String].Format(" LIKE '%'+{0}+'%'", paraName)
    '                            'updated by Nhan Nguyen - Oct 23 2013
    '                            para = New SqlParameter(paraName, temp)
    '                            lstSqlParameter.Add(para)
    '                            Exit Select
    '                        Case "BETWEEN"
    '                            Dim paraName2 As String = String.Format("@AA{0}{1}", i, index + 1)
    '                            strSQL &= [String].Format("({0} BETWEEN {1} AND {2})", info.FieldName, paraName, paraName2)
    '                            para = New SqlParameter(paraName, info.Value1)
    '                            lstSqlParameter.Add(para)
    '                            para = New SqlParameter(paraName2, info.Value2)
    '                            lstSqlParameter.Add(para)
    '                            Exit Select
    '                        Case Else
    '                            '"=", ">", "<", "<=", ">=","IN","NOT IN"
    '                            strSQL &= [String].Format("{0}{1}{2}", info.FieldName, info.OperatorName.ToUpper(), paraName)
    '                            para = New SqlParameter(paraName, info.Value1)
    '                            lstSqlParameter.Add(para)
    '                            Exit Select
    '                    End Select
    '                    index += 1
    '                End If
    '                If i < query.Where.Count - 1 Then
    '                    strSQL &= " AND "
    '                End If
    '            Next
    '        End If

    '    Else
    '        If (query.Where IsNot Nothing) AndAlso query.Where.Count > 0 Then
    '            strSQL &= " WHERE "
    '            For i As Integer = 0 To query.Where.Count - 1
    '                Dim hh As Object = query.Where(i)

    '                strSQL &= query.Where(i)
    '                If i < query.Where.Count - 1 Then
    '                    strSQL &= " AND "
    '                End If
    '            Next

    '        End If
    '    End If

    '    If query.GroupBy <> String.Empty Then
    '        strSQL &= " GROUP BY " + query.GroupBy
    '    End If

    '    If query.HavingBy <> String.Empty Then
    '        strSQL &= " HAVING " + query.HavingBy
    '    End If

    '    If query.OrderBy <> String.Empty Then
    '        strSQL &= " ORDER BY " + query.OrderBy
    '    End If
    'End Sub


    Private Shared Sub ParseSqlQuery(query As SqlQuery, ByRef strSQL As String, ByRef lstSqlParameter As List(Of SqlParameter))

        ParseSqlQuery_WHERE(query.Where, strSQL, lstSqlParameter)

        If query.GroupBy <> String.Empty Then
            strSQL &= " GROUP BY " + query.GroupBy
        End If

        If query.HavingBy <> String.Empty Then
            strSQL &= " HAVING " + query.HavingBy
        End If

        'If query.OrderBy <> String.Empty Then
        '    strSQL &= " ORDER BY " + query.OrderBy
        'End If
    End Sub

    Private Shared Sub ParseSqlQuery_WHERE(arrCondiction As ArrayList, ByRef strSQL As String, ByRef lstSqlParameter As List(Of SqlParameter))

        If (arrCondiction Is Nothing) Or (arrCondiction.Count <= 0) Then Return

        strSQL &= " WHERE "
        Dim para As SqlParameter = Nothing
        Dim info As SqlParameterInfo = Nothing
        For i As Integer = 0 To arrCondiction.Count - 1
            Dim strType As String = arrCondiction(i).GetType().ToString()
            If strType.Contains("SqlParameterInfo") = True Then
                info = New SqlParameterInfo()
                info = DirectCast(arrCondiction(i), SqlParameterInfo)
                If info.Conditional <> String.Empty Then
                    strSQL &= info.Conditional
                Else
                    Dim paraName As String = String.Format("@AA{0}", i)
                    Select Case info.OperatorName.ToUpper().Trim()
                        Case "LIKE"
                            strSQL &= info.FieldName
                            Dim temp As String = Untils.Null2Empty(info.Value1)

                            strSQL &= [String].Format(" LIKE '%'+{0}+'%'", paraName)
                            'updated by Nhan Nguyen - Oct 23 2013
                            para = New SqlParameter(paraName, temp)
                            lstSqlParameter.Add(para)
                            Exit Select
                        Case "BETWEEN"

                            Dim paraName2 As String = String.Format("@BB{0}", i)
                            strSQL &= [String].Format("({0} BETWEEN {1} AND {2})", info.FieldName, paraName, paraName2)
                            para = New SqlParameter(paraName, info.Value1)
                            lstSqlParameter.Add(para)
                            para = New SqlParameter(paraName2, info.Value2)
                            lstSqlParameter.Add(para)
                            Exit Select
                        Case Else
                            '"=", ">", "<", "<=", ">=","IN","NOT IN"
                            strSQL &= [String].Format("{0}{1}{2}", info.FieldName, info.OperatorName.ToUpper(), paraName)
                            para = New SqlParameter(paraName, info.Value1)
                            lstSqlParameter.Add(para)
                            Exit Select
                    End Select
                End If
            Else
                strSQL &= arrCondiction(i)
            End If

            If i < arrCondiction.Count - 1 Then
                strSQL &= " AND "
            End If
        Next
    End Sub

#End Region

#Region "Devexpress Item Lookup Edit"
    Public Shared Function InitRepositoryLookupEdit(dataSource As DataTable, valueMember As String, displayMember As String, Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            cmbItemLookup.AppearanceDropDown.Options.UseFont = True
            cmbItemLookup.AppearanceDropDown.Font = New Font(cmbItemLookup.AppearanceDropDown.Font.FontFamily, 9)
            cmbItemLookup.DataSource = dataSource
            cmbItemLookup.PopulateColumns()
            cmbItemLookup.NullText = ""
            cmbItemLookup.DisplayMember = displayMember
            cmbItemLookup.ValueMember = valueMember
            cmbItemLookup.Columns(valueMember).Visible = False
            cmbItemLookup.ShowHeader = False

            cmbItemLookup.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            If buttonType.ToLower().Equals("delete") Then
                Dim bt As New DevExpress.XtraEditors.Controls.EditorButton()
                bt.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Delete
                bt.Caption = "delete"
                cmbItemLookup.Buttons.Add(bt)
                RemoveHandler cmbItemLookup.ButtonClick, AddressOf riComboItemLookupEdit_EventButtonClick
                AddHandler cmbItemLookup.ButtonClick, AddressOf riComboItemLookupEdit_EventButtonClick
            End If
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    'Public Shared Sub InitLookupEdit(cmbItemLookup As DevExpress.XtraEditors.LookUpEdit, dataSource As DataTable, valueMember As String, displayMember As String, Optional buttonType As String = "")
    '    Try
    '        cmbItemLookup.Properties.Columns.Clear()
    '        cmbItemLookup.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo(valueMember))
    '        cmbItemLookup.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo(displayMember))
    '        cmbItemLookup.Properties.AppearanceDropDown.Options.UseFont = True
    '        cmbItemLookup.Properties.AppearanceDropDown.Font = New Font(cmbItemLookup.Properties.AppearanceDropDown.Font.FontFamily, 9)
    '        cmbItemLookup.Properties.DataSource = Nothing
    '        cmbItemLookup.Properties.DataSource = dataSource
    '        ''///cmbItemLookup.Properties.PopulateColumns();//khong can dong nay, neu co dong nay se bao loi
    '        cmbItemLookup.Properties.NullText = " "
    '        cmbItemLookup.Properties.DisplayMember = displayMember
    '        cmbItemLookup.Properties.ValueMember = valueMember
    '        cmbItemLookup.Properties.Columns(valueMember).Visible = False
    '        cmbItemLookup.Properties.ShowHeader = False
    '        cmbItemLookup.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    '        'Enable auto completion search mode.
    '        cmbItemLookup.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete
    '        'Specify the column against which to perform the search.
    '        cmbItemLookup.Properties.AutoSearchColumnIndex = 1
    '        If buttonType.ToLower().Equals("delete") Then
    '            Dim flagExist As Boolean = False
    '            For i As Integer = 0 To cmbItemLookup.Properties.Buttons.Count - 1
    '                Dim captionButton As String = cmbItemLookup.Properties.Buttons(i).Caption.Trim()
    '                If captionButton <> "" AndAlso captionButton = buttonType Then
    '                    flagExist = True
    '                    Exit For
    '                End If
    '            Next
    '            If flagExist = False Then
    '                Dim bt As New DevExpress.XtraEditors.Controls.EditorButton()
    '                bt.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Clear
    '                bt.Caption = "delete"
    '                bt.ToolTip = "Clear"
    '                cmbItemLookup.Properties.Buttons.Add(bt)
    '                RemoveHandler cmbItemLookup.ButtonClick, AddressOf riComboItemLookupEdit_EventButtonClick
    '                AddHandler cmbItemLookup.ButtonClick, AddressOf riComboItemLookupEdit_EventButtonClick
    '            End If

    '        End If

    '    Catch ex As Exception
    '        GlobalData.STRERROR = ex.Message
    '    End Try
    '    Return
    'End Sub

    Public Shared Sub InitLookupEdit(cmbItemLookup As DevExpress.XtraEditors.LookUpEdit, dataSource As DataTable, valueMember As String, displayMember As String, Optional buttonType As String = "0", Optional nullText As String = " ")
        Try
            cmbItemLookup.Properties.Columns.Clear()
            cmbItemLookup.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo(valueMember))
            cmbItemLookup.Properties.Columns.Add(New DevExpress.XtraEditors.Controls.LookUpColumnInfo(displayMember))
            cmbItemLookup.Properties.AppearanceDropDown.Options.UseFont = True
            cmbItemLookup.Properties.AppearanceDropDown.Font = New Font(cmbItemLookup.Properties.AppearanceDropDown.Font.FontFamily, 9)
            cmbItemLookup.Properties.DataSource = Nothing
            cmbItemLookup.Properties.DataSource = dataSource
            ''///cmbItemLookup.Properties.PopulateColumns();//khong can dong nay, neu co dong nay se bao loi
            cmbItemLookup.Properties.NullText = nullText
            cmbItemLookup.Properties.DisplayMember = displayMember
            cmbItemLookup.Properties.ValueMember = valueMember
            cmbItemLookup.Properties.Columns(valueMember).Visible = False
            cmbItemLookup.Properties.ShowHeader = False
            cmbItemLookup.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            'Enable auto completion search mode.
            cmbItemLookup.Properties.SearchMode = DevExpress.XtraEditors.Controls.SearchMode.AutoComplete
            'Specify the column against which to perform the search.
            cmbItemLookup.Properties.AutoSearchColumnIndex = 1
            If buttonType.ToLower().Equals("delete") Then
                Dim flagExist As Boolean = False
                For i As Integer = 0 To cmbItemLookup.Properties.Buttons.Count - 1
                    Dim captionButton As String = cmbItemLookup.Properties.Buttons(i).Caption.Trim()
                    If captionButton <> "" AndAlso captionButton = buttonType Then
                        flagExist = True
                        Exit For
                    End If
                Next
                If flagExist = False Then
                    Dim bt As New DevExpress.XtraEditors.Controls.EditorButton()
                    bt.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Clear
                    bt.Caption = "delete"
                    bt.ToolTip = "Clear"
                    cmbItemLookup.Properties.Buttons.Add(bt)
                    RemoveHandler cmbItemLookup.ButtonClick, AddressOf riComboItemLookupEdit_EventButtonClick
                    AddHandler cmbItemLookup.ButtonClick, AddressOf riComboItemLookupEdit_EventButtonClick
                End If

            End If

        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return
    End Sub

    Private Shared Sub riComboItemLookupEdit_EventButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs)
        Dim riCombo As DevExpress.XtraEditors.LookUpEdit = TryCast(sender, DevExpress.XtraEditors.LookUpEdit)
        Select Case e.Button.Caption
            Case "delete"
                riCombo.EditValue = Nothing
                Exit Select
        End Select
    End Sub

    Public Shared Function InitLookupEdit_Employee(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            'Dim scond As String = String.Format("[Code]=N'{0}'", GlobalData.configSystem.EmployeeNo)
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[FullName]"
            query.Table = "Employee Where Department in ('4', '3') "
            query.OrderBy = "FirstName"
            'query.Where.Add(scond)
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "FullName", buttonType)
            cmbItemLookup.ShowHeader = False
            cmbItemLookup.Columns("Code").Visible = False
            cmbItemLookup.Columns("Code").Caption = "Code"
            cmbItemLookup.Columns("FullName").Caption = "Full name"
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Sub InitDateTimeEdit(ByRef dtEdit As DateEdit, dteValue As Nullable(Of DateTime), clearButton As Boolean)

        dtEdit.Properties.Mask.EditMask = "dd/MM/yyyy HH:mm"
        dtEdit.Properties.Mask.UseMaskAsDisplayFormat = True
        If clearButton = True Then
            dtEdit.Properties.ShowClear = True
        Else
            dtEdit.Properties.ShowClear = False
        End If
        dtEdit.Properties.ShowToday = True
        dtEdit.Properties.MinValue = Convert.ToDateTime("01/01/1900")
        dtEdit.EditValue = dteValue

        'If clearButton = True Then
        '    Dim bt As New DevExpress.XtraEditors.Controls.EditorButton()
        '    bt.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Clear
        '    bt.Caption = "Clear"
        '    bt.Caption = "Clear"
        '    dtEdit.Properties.Buttons.Add(bt)
        '    RemoveHandler dtEdit.ButtonClick, AddressOf dateEdit_EventButtonClick
        '    AddHandler dtEdit.ButtonClick, AddressOf dateEdit_EventButtonClick
        'End If

    End Sub

    Public Shared Sub InitDateEdit(ByRef dtEdit As DateEdit, dteValue As Nullable(Of DateTime), clearButton As Boolean)

        dtEdit.Properties.Mask.EditMask = "dd/MM/yyyy"

        dtEdit.Properties.Mask.UseMaskAsDisplayFormat = True
        If clearButton = True Then
            dtEdit.Properties.ShowClear = True
        Else
            dtEdit.Properties.ShowClear = False
        End If

        dtEdit.Properties.ShowToday = True
        dtEdit.Properties.MinValue = Convert.ToDateTime("01/01/1900")
        dtEdit.EditValue = dteValue


        'If clearButton = True Then
        '    Dim bt As New DevExpress.XtraEditors.Controls.EditorButton()
        '    bt.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Clear
        '    bt.Caption = "Clear"
        '    bt.Caption = "Clear"
        '    dtEdit.Properties.Buttons.Add(bt)
        '    RemoveHandler dtEdit.ButtonClick, AddressOf dateEdit_EventButtonClick
        '    AddHandler dtEdit.ButtonClick, AddressOf dateEdit_EventButtonClick
        'End If

    End Sub

    Private Shared Sub dateEdit_EventButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs)
        Dim dte As DevExpress.XtraEditors.DateEdit = TryCast(sender, DevExpress.XtraEditors.DateEdit)
        Select Case e.Button.Caption.ToLower
            Case "clear"
                dte.EditValue = Nothing

                Exit Select
        End Select
    End Sub

    Public Shared Function InitItemLookupEdit_SystemGroupUser(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            'Dim scond As String = String.Format("[Code]=N'{0}'", GlobalData.configSystem.EmployeeNo)
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "SystemGroupUser"
            'query.Where.Add(scond)
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
            cmbItemLookup.ShowHeader = False
            cmbItemLookup.Columns("Code").Visible = False
            cmbItemLookup.Columns("Code").Caption = "Code"
            cmbItemLookup.Columns("Name").Caption = "Name"


        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

#End Region

    '#Region "Devexpress Grid Lookup Edit"
    '    Public Shared Function InitRepositoryItemGridLookupEdit(dataSource As DataTable, valueMember As String, displayMember As String, Optional buttonType As String = "") As RepositoryItemGridLookUpEdit
    '        Dim cmbItemLookup As New RepositoryItemGridLookUpEdit()
    '        Try
    '            GlobalData.STRERROR = ""
    '            cmbItemLookup.DataSource = dataSource
    '            cmbItemLookup.PopulateViewColumns()
    '            cmbItemLookup.NullText = ""
    '            cmbItemLookup.DisplayMember = displayMember
    '            cmbItemLookup.ValueMember = valueMember
    '            cmbItemLookup.View.Columns(valueMember).Visible = False
    '            cmbItemLookup.View.OptionsView.ShowAutoFilterRow = True

    '            cmbItemLookup.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
    '            If buttonType.ToLower().Equals("delete") Then
    '                Dim bt As New DevExpress.XtraEditors.Controls.EditorButton()
    '                bt.Kind = DevExpress.XtraEditors.Controls.ButtonPredefines.Delete
    '                bt.Caption = "delete"
    '                cmbItemLookup.Buttons.Add(bt)
    '                RemoveHandler cmbItemLookup.ButtonClick, AddressOf riComboItemGridLookupEdit_EventButtonClick
    '                AddHandler cmbItemLookup.ButtonClick, AddressOf riComboItemGridLookupEdit_EventButtonClick
    '            End If
    '        Catch ex As Exception
    '            GlobalData.STRERROR = ex.Message
    '        End Try
    '        Return cmbItemLookup
    '    End Function
    '    Private Shared Sub riComboItemGridLookupEdit_EventButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs)
    '        Dim riCombo As DevExpress.XtraEditors.GridLookUpEdit = TryCast(sender, DevExpress.XtraEditors.GridLookUpEdit)
    '        Select Case e.Button.Caption
    '            Case "delete"
    '                riCombo.EditValue = Nothing
    '                Exit Select
    '        End Select
    '    End Sub
    '#End Region
    '#End Region

#Region "Shared Data"

    Public Shared Function InitItemLookupEdit_City(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "City"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_GroupUser(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "SystemGroupUser"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)


        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_Employee(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            'Dim scond As String = String.Format("[Code]=N'{0}'", GlobalData.configSystem.EmployeeNo)
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[FullName]"
            query.Table = "Employee"
            'query.Where.Add(scond)
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "FullName", buttonType)
            cmbItemLookup.ShowHeader = False
            cmbItemLookup.Columns("Code").Visible = False
            cmbItemLookup.Columns("Code").Caption = "Code"
            cmbItemLookup.Columns("FullName").Caption = "Full name"


        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_Currency(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "Currency"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_UOM(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "UnitOfMeasure"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function



    Public Shared Function InitItemLookupEdit_VAT(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Rate],[Name]"
            query.Table = "VAT"
            query.OrderBy = "[Rate]"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Rate", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_Location(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "Location"
            query.OrderBy = "[Code]"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_ItemCategory(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "ItemCategory"
            query.OrderBy = "[Name]"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_ItemType(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "ItemType"
            query.OrderBy = "[Name]"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_ItemCostCenter(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "ItemCostCenter"
            query.OrderBy = "[Name]"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function


    Public Shared Function InitItemLookupEdit_EquipCategory(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "CWEquipmentCategory"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function



    Public Shared Function InitItemLookupEdit_TicketStatus(tblSource As DataTable, Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            'Dim tblRef As New DataTable
            'Dim query As New SqlQuery
            'query.Field = "[Code],[Name]"
            'query.Table = "CWStatus"
            'query.Where.Add("[Owner]='CWTicket'")
            'tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function


    Public Shared Function InitItemLookupEdit_Employee(tblSource As DataTable, Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            'Dim tblRef As New DataTable
            'Dim query As New SqlQuery
            'query.Field = "[Code],[Name]"
            'query.Table = "CWStatus"
            'query.Where.Add("[Owner]='CWTicket'")
            'tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "FullName", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function


    Public Shared Sub InitItemLookupEdit_Employee(ByRef lookupEdit As LookUpEdit, Optional buttonType As String = "")
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            Dim tblRef As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[FullName]"
            query.Table = "Employee"
            query.OrderBy = "FullName"
            tblRef = query.ExecuteQuery()

            lookupEdit.Properties.DataSource = tblRef
            lookupEdit.Properties.NullText = ""
            lookupEdit.Properties.ValueMember = "Code"
            lookupEdit.Properties.DisplayMember = "FullName"
            lookupEdit.Properties.ShowHeader = False
            lookupEdit.Properties.ForceInitialize()
            lookupEdit.Properties.PopulateColumns()
            lookupEdit.Properties.Columns("Code").Visible = False
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub

    Public Shared Sub InitItemLookupEdit_Inventory_Status(ByRef lookupEdit As LookUpEdit, Optional buttonType As String = "")
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            Dim tblRef As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "CWStatus"
            query.Where.Add("[Owner]='INVENTORY'")
            query.OrderBy = "Code"
            tblRef = query.ExecuteQuery()

            lookupEdit.Properties.DataSource = tblRef
            lookupEdit.Properties.NullText = ""
            lookupEdit.Properties.ValueMember = "Code"
            lookupEdit.Properties.DisplayMember = "Name"
            lookupEdit.Properties.ShowHeader = False
            lookupEdit.Properties.ForceInitialize()
            lookupEdit.Properties.PopulateColumns()
            lookupEdit.Properties.Columns("Code").Visible = False
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub

    Public Shared Sub InitItemLookupEdit_Inventory_DocumentType(groupCode As String, ByRef lookupEdit As LookUpEdit, Optional buttonType As String = "")
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            Dim tblRef As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "WMSDocumentType"
            query.Where.Add(String.Format("[Group]='{0}'", groupCode))
            query.OrderBy = "Code"
            tblRef = query.ExecuteQuery()

            lookupEdit.Properties.DataSource = tblRef
            lookupEdit.Properties.NullText = ""
            lookupEdit.Properties.ValueMember = "Code"
            lookupEdit.Properties.DisplayMember = "Name"
            lookupEdit.Properties.ShowHeader = False
            lookupEdit.Properties.ForceInitialize()
            lookupEdit.Properties.PopulateColumns()
            lookupEdit.Properties.Columns("Code").Visible = False
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub

    Public Shared Sub InitItemLookupEdit_Inventory_Currency(ByRef lookupEdit As LookUpEdit, Optional buttonType As String = "")
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            Dim tblRef As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "Currency"
            query.OrderBy = "Code"
            tblRef = query.ExecuteQuery()

            lookupEdit.Properties.DataSource = tblRef
            lookupEdit.Properties.NullText = ""
            lookupEdit.Properties.ValueMember = "Code"
            lookupEdit.Properties.DisplayMember = "Name"
            lookupEdit.Properties.ShowHeader = False
            lookupEdit.Properties.ForceInitialize()
            lookupEdit.Properties.PopulateColumns()
            lookupEdit.Properties.Columns("Code").Visible = False
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub

    Public Shared Sub InitItemLookupEdit_Inventory_Warehouse(ByRef lookupEdit As LookUpEdit, Optional buttonType As String = "")
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try

            GlobalData.STRERROR = ""
            Dim tblRef As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "Warehouse"
            query.OrderBy = "Code"
            tblRef = query.ExecuteQuery()

            lookupEdit.Properties.DataSource = tblRef
            lookupEdit.Properties.NullText = ""
            lookupEdit.Properties.ValueMember = "Code"
            lookupEdit.Properties.DisplayMember = "Name"
            lookupEdit.Properties.ShowHeader = False
            lookupEdit.Properties.ForceInitialize()
            lookupEdit.Properties.PopulateColumns()
            lookupEdit.Properties.Columns("Code").Visible = False
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try

    End Sub


    Public Shared Function InitItemLookupEdit_EquipGroup(groupCode As String, Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "CWEquipmentGroup"
            query.Where.Add(String.Format("[GroupCode]='{0}'", groupCode))
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_CWFactory(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "CWFactory"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_Warehouse(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "Warehouse"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function InitItemLookupEdit_WMSDocumentType(Optional groupCode As String = "", Optional buttonType As String = "", Optional sortBy As String = "ASC") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "WMSDocumentType"
            If groupCode <> "" Then
                query.Where.Add(String.Format("[Group]='{0}'", groupCode))
            End If
            query.OrderBy = String.Format("[Code] {0}", sortBy)
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function


    Public Shared Function InitItemLookupEdit_VendorCategory(Optional buttonType As String = "") As RepositoryItemLookUpEdit
        Dim cmbItemLookup As New RepositoryItemLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "VendorCategory"
            tblSource = query.ExecuteQuery()
            cmbItemLookup = CodeUnit.InitRepositoryLookupEdit(tblSource, "Code", "Name", buttonType)
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbItemLookup
    End Function

    Public Shared Function GetDocumentType(Optional documentType As String = "") As DataTable
        Dim tblSource As New DataTable()
        Try
            GlobalData.STRERROR = ""
            Dim query As New SqlQuery
            query.Field = "[Code],[Name]"
            query.Table = "WMSDocumentType"
            If documentType <> "" Then
                query.Where.Add(String.Format("[Code] IN ({0})", documentType))
            End If
            tblSource = query.ExecuteQuery()

        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return tblSource
    End Function


    Public Shared Function GetNewIdFromTableSetup(code As String, ByRef strError As String) As Integer
        Return CodeUnitCtrl.GetNewIdFromTableSetup(code, strError)
    End Function


    Public Shared Function InitItemGridLookUpEdit_ListForm(Optional buttonType As String = "") As RepositoryItemGridLookUpEdit
        Dim cmbLookup As New RepositoryItemGridLookUpEdit()
        Try
            GlobalData.STRERROR = ""
            Dim tblSource As New DataTable
            Dim query As New SqlQuery
            query.Field = "[IdForm],[FormName]"
            query.Table = "SystemForms"
            query.OrderBy = "FormName"
            tblSource = query.ExecuteQuery()
            cmbLookup.DataSource = tblSource
            cmbLookup.PopulateViewColumns()
            cmbLookup.NullText = ""
            cmbLookup.DisplayMember = "IdForm"
            cmbLookup.ValueMember = "IdForm"
            cmbLookup.View.Columns("IdForm").Caption = "Mã"
            cmbLookup.View.Columns("FormName").Caption = "Tên"
            cmbLookup.PopupFilterMode = PopupFilterMode.StartsWith
            cmbLookup.View.OptionsView.ShowAutoFilterRow = True
            cmbLookup.View.OptionsView.ColumnAutoWidth = False
            cmbLookup.View.OptionsView.EnableAppearanceEvenRow = True
            cmbLookup.View.OptionsView.EnableAppearanceOddRow = True
            cmbLookup.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup
            AddHandler cmbLookup.Popup, AddressOf ItemGridLookup_Popup
        Catch ex As Exception
            GlobalData.STRERROR = ex.Message
        End Try
        Return cmbLookup
    End Function

    Private Shared Sub ItemGridLookup_Popup(sender As Object, e As EventArgs)
        Dim cmbLookup = TryCast(sender, GridLookUpEdit)
        cmbLookup.Properties.View.ClearColumnsFilter()


    End Sub


#End Region

    '#Region "Security"
    '    'get total quantity record
    '    Public Shared Sub SecurityOnForm(formName As DevExpress.XtraEditors.XtraForm)
    '        GlobalData.STRERROR = String.Empty
    '        Try
    '            Dim row As DataRow = SystemGroupRuleCtrl.GetDataRowInfoOfFunction(GlobalData.configSystem.PostingGroup, formName.Name, GlobalData.STRERROR)
    '            If GlobalData.STRERROR <> "" Then
    '                Untils.ShowMessageBox(GlobalData.STRERROR)
    '                Return
    '            End If

    '            ' phân quyền trên nút nhấn
    '            Dim strButtonSecurity As String = Untils.Null2Empty(row("SecurityButton"))
    '            If strButtonSecurity <> "" Then
    '                Dim rowSelect As String() = strButtonSecurity.Split("|"c)
    '                For Each btnName As String In rowSelect
    '                    Dim aoControls = formName.Controls.Find(btnName, True)
    '                    If (aoControls IsNot Nothing) AndAlso (aoControls.Length <> 0) Then
    '                        Dim foundControl As Control = aoControls(0)
    '                        foundControl.Enabled = False
    '                    End If
    '                Next
    '            End If

    '            'phân quyền chỉ đọc
    '            Dim isReadOnly As Integer = Untils.Null2ZeroInt(row("IsReadOnly"))
    '            If isReadOnly = 1 Then
    '                Dim listGridControl = GetAll(formName, GetType(DevExpress.XtraGrid.GridControl))
    '                For Each grid As DevExpress.XtraGrid.GridControl In listGridControl
    '                    Dim v As GridView = DirectCast(grid.MainView, GridView)
    '                    v.OptionsBehavior.[ReadOnly] = True
    '                    v.OptionsView.NewItemRowPosition = NewItemRowPosition.None
    '                Next

    '            End If
    '        Catch ex As Exception
    '            GlobalData.STRERROR = ex.Message
    '        End Try
    '    End Sub

    '    Public Shared Function GetAll(control As Control, Optional type As Type = Nothing) As IEnumerable(Of Control)
    '        Dim controls = control.Controls.Cast(Of Control)()
    '        'check the all value, if true then get all the controls
    '        'otherwise get the controls of the specified type
    '        If type Is Nothing Then
    '            Return controls.SelectMany(Function(ctrl) GetAll(ctrl, type)).Concat(controls)
    '        Else
    '            Return controls.SelectMany(Function(ctrl) GetAll(ctrl, type)).Concat(controls).Where(Function(c) c.GetType().Equals(type))
    '        End If
    '    End Function

    '#End Region


End Class
