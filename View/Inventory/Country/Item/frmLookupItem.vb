Imports System
Imports System.Data
Imports DevExpress.XtraGauges.Core.Base
Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports coreBase
Imports Model
Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo

Public Class frmLookupItem


    Private tblMaster As New DataTable()
    Private strField As String = ""
    Private pageInfo As New PageInfo()
    Private sql As New SqlQuery()
    Public Shared INPUT_MULTISELECT As Boolean = False
    Public Shared INPUT_CONDITION As String = ""
    Public Shared OUTPUT_LIST_DATAROW As List(Of DataRow)
    Private dataSource As New DataTable()

    Public Sub New()
        MyBase.New()
        InitializeComponent()
        Me.InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            Me.InitGrid()
            Me.InitEventMaster()
            Me.InitFilter()
            Me.dataSource = Me.tblMaster.Clone()
            AddHandler Me.Activated, AddressOf Form_Activated
        Finally
            Untils.CloseWaitDialog()
        End Try

    End Sub

    Private Sub Form_Activated(sender As Object, e As EventArgs)


        Me.txtFFCode.Focus()

        '' ''grid.ForceInitialize()
        '' ''grid.Focus()
        '' ''view.FocusedColumn = Me.view.VisibleColumns(0)
        '' ''view.FocusedRowHandle = IIf(Me.view.DataRowCount > 0, 0, GridControl.InvalidRowHandle)
        '' ''view.ShowEditor()
    End Sub

#Region "Init Grid"
#Region "Paging Data"
    Private Sub InitPage(query As SqlQuery, ByRef dataSource As DataTable, pageSetup As PageInfo, Optional isUsesParam As Boolean = True)
        GlobalData.STRERROR = ""
        Dim totalRecord As Integer = 0
        pageSetup.Pages = 0
        totalRecord = CodeUnit.GetQtyRecord(query, isUsesParam)
        If GlobalData.STRERROR <> String.Empty Then
            Untils.ShowMessageBox(GlobalData.STRERROR)
            Me.Close()
        End If

        pageSetup.Pages = IIf(((totalRecord Mod pageSetup.RecordsOfPage) = 0), CInt(totalRecord / pageSetup.RecordsOfPage), Fix(totalRecord / pageSetup.RecordsOfPage) + 1)
        If pageSetup.Pages >= 0 Then
            pageSetup.IndexPage = 1
            Me.GetData(query, dataSource, pageSetup, isUsesParam)
        End If
    End Sub

    Private Sub InitEventsButtonOfNavigator()
        AddHandler Me.btnPrev.Click, AddressOf btnNavigatorOfViewMaster_Click
        AddHandler Me.btnNext.Click, AddressOf btnNavigatorOfViewMaster_Click
        AddHandler Me.btnFirst.Click, AddressOf btnNavigatorOfViewMaster_Click
        AddHandler Me.btnLast.Click, AddressOf btnNavigatorOfViewMaster_Click
        'AddHandler Me.btnRefresh.Click, AddressOf btnRefresh_Click
    End Sub

    Private Sub btnNavigatorOfViewMaster_Click(sender As Object, e As EventArgs)
        Dim btn As DevExpress.XtraEditors.SimpleButton = TryCast(sender, DevExpress.XtraEditors.SimpleButton)
        Dim flag As [Boolean] = False
        Select Case btn.Name.ToString()
            Case "btnPrev"
                Me.pageInfo.IndexPage -= 1
                flag = True
                Exit Select
            Case "btnNext"
                Me.pageInfo.IndexPage += 1
                flag = True
                Exit Select
            Case "btnLast"
                Me.pageInfo.IndexPage = Me.pageInfo.Pages
                flag = True
                Exit Select
            Case "btnFirst"
                Me.pageInfo.IndexPage = 1
                flag = True
                Exit Select
            Case Else
                Untils.ShowMessageBox(String.Format("Navigator [{0}] Không Tồn Tại", btn.Name.ToString()))
                Exit Select
        End Select
        If flag = True Then
            Try
                Untils.ShowWaitDialog(Me, "Loading...")
                Me.GetData(Me.sql, Me.tblMaster, pageInfo)
            Finally
                Untils.CloseWaitDialog()
            End Try
        End If
    End Sub

    Private Sub GetData(query As SqlQuery, ByRef dataSource As DataTable, pageSetup As PageInfo, Optional isUsesParam As Boolean = True)
        CodeUnit.GetDataPagingOnGridView(pageSetup.IndexPage, pageSetup.RecordsOfPage, dataSource, query, isUsesParam)
        pageSetup.Pages = If((pageSetup.Pages = 0), 1, pageSetup.Pages)
        Me.txtPageInfo.Text = String.Format("{0}/{1}", pageSetup.IndexPage, pageSetup.Pages)
        Me.btnNext.Enabled = If((pageSetup.IndexPage = pageSetup.Pages), False, True)
        Me.btnPrev.Enabled = If((pageSetup.IndexPage = 1), False, True)
        Me.btnFirst.Enabled = If((pageSetup.IndexPage = 1), False, True)
        Me.btnLast.Enabled = If((pageSetup.IndexPage = pageSetup.Pages), False, True)
        Me.grid.DataSource = dataSource
        Me.view.BestFitColumns()
    End Sub

#End Region

#Region "GridView"

    Private Sub InitGrid()
        Try
            GlobalData.STRERROR = ""
            Me.strField = "[Code],[Code2],[ExtCode],[Name],[Name2],[UOM],ItemGroup4 AS 'Location'"
            If INPUT_MULTISELECT = True Then
                Me.strField = " cast('0' as bit) as IsCheck," + Me.strField
            End If

            Me.tblMaster = New DataTable()
            Me.sql.Field = Me.strField
            Me.sql.Table = "Item"

            Dim para As New SqlParameterInfo
            para.Conditional = "[Active]=1"
            Me.sql.Where.Add(para)

            If INPUT_CONDITION.Trim() <> "" Then
                para = New SqlParameterInfo
                para.Conditional = INPUT_CONDITION
                Me.sql.Where.Add(para)
            End If

            Me.sql.OrderBy = "[EditDate] DESC,[Name]"
            Me.InitPage(sql, Me.tblMaster, Me.pageInfo)
            If GlobalData.STRERROR <> "" Then
                Return
            End If

            Me.view.Columns("Code").Caption = "Item Code"
            Me.view.Columns("Code2").Caption = "Ref"
            Me.view.Columns("ExtCode").Caption = "Ext Code"
            Me.view.Columns("Name").Caption = "Item Name"
            Me.view.Columns("Name2").Caption = "Name_2"
            Me.view.Columns("UOM").Caption = "Unit"
            Me.view.Columns("Location").Caption = "Location"


            Me.view.Columns("Row").Visible = False
            Me.view.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.None
            'Me.view.OptionsView.EnableAppearanceEvenRow = True
            'Me.view.OptionsView.EnableAppearanceOddRow = True
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.IndicatorWidth = 40



            If INPUT_MULTISELECT = True Then
                'view.OptionsSelection.MultiSelect = True
                'view.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect
                'view.Columns.ColumnByFieldName("IsCheck").Visible = False
                'view.OptionsSelection.CheckBoxSelectorField = "IsCheck"


                For i As Integer = 0 To view.Columns.Count - 1
                    view.Columns(i).OptionsColumn.[ReadOnly] = True
                    view.Columns(i).OptionsColumn.AllowEdit = False
                Next
                view.Columns("IsCheck").OptionsColumn.[ReadOnly] = False
                view.Columns("IsCheck").OptionsColumn.AllowEdit = True
            Else
                Me.view.OptionsBehavior.[ReadOnly] = True
            End If

            Me.view.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()

            If INPUT_MULTISELECT = True Then
                Me.view.Columns("IsCheck").Caption = "Check"
                For i As Integer = 0 To view.Columns.Count - 1
                    view.Columns(i).OptionsColumn.[ReadOnly] = True
                    view.Columns(i).OptionsColumn.AllowEdit = False
                Next
                view.Columns("IsCheck").OptionsColumn.[ReadOnly] = False
                view.Columns("IsCheck").OptionsColumn.AllowEdit = True
                Dim cn As DevExpress.XtraGrid.StyleFormatCondition
                Dim c As System.Drawing.Color
                c = Color.LightGreen
                cn = New DevExpress.XtraGrid.StyleFormatCondition(DevExpress.XtraGrid.FormatConditionEnum.NotEqual, Me.view.Columns("IsCheck"), Nothing, 0)
                cn.Appearance.BackColor = c
                cn.ApplyToRow = True
                view.FormatConditions.Add(cn)
            Else
                Me.view.OptionsBehavior.[ReadOnly] = True
            End If
            Me.InitEventsButtonOfNavigator()
            Me.view.BestFitColumns()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    'Private Function GetItemFamilyGroup() As DataTable
    '    Dim tblItemCategory As New DataTable
    '    Dim query As New SqlQuery
    '    query.Field = "[IdFa] as 'Code',[Name]"
    '    query.Table = "Family"
    '    query.OrderBy = "[Name]"
    '    tblItemCategory = query.ExecuteQuery()
    '    Return tblItemCategory
    'End Function

    'Private Function GetItemGroup() As DataTable
    '    Dim tblItemGroup As New DataTable
    '    Dim query As New SqlQuery
    '    query.Field = "[IdGroup] as 'Code',[Name]"
    '    query.Table = "GroupProduct"
    '    query.OrderBy = "[Name]"
    '    tblItemGroup = query.ExecuteQuery()
    '    Return tblItemGroup
    'End Function


#Region "Event GridView"
    Private Sub InitEventMaster()
        Try
            AddHandler view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            'AddHandler view.DoubleClick, AddressOf view_DoubleClick
            AddHandler view.CellValueChanged, AddressOf view_CellValueChanged

        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub view_DoubleClick(sender As Object, e As EventArgs)
        Dim v As GridView = TryCast(sender, GridView)
        Dim point As Point = v.GridControl.PointToClient(Control.MousePosition)
        Me.DoRowDoubleClick(v, point)
    End Sub

    Private Sub DoRowDoubleClick(v As GridView, point As Point)
        Dim info As GridHitInfo = v.CalcHitInfo(point)
        If info.InRow Or info.InRowCell Then
            GetRowSelect()
        End If
    End Sub
    'Private Sub view_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs)

    Private Sub view_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs)

        If e.Column.FieldName = "IsCheck" Then
            Dim isChecked As [Boolean] = DirectCast(e.Value, [Boolean])
            Dim row As DataRow = Me.view.GetFocusedDataRow()
            Dim code As String = Untils.Null2Empty(row("Code")).Trim()
            If isChecked = True Then
                Dim lstRows As DataRow() = Me.dataSource.[Select]((Convert.ToString("Code='") & code) + "'")
                If lstRows.Length = 0 Then
                    Me.dataSource.ImportRow(row)
                End If
            Else
                For i As Integer = 0 To Me.dataSource.Rows.Count - 1
                    If code = Untils.Null2Empty(Me.dataSource.Rows(i)("Code")).ToString().Trim() Then
                        Me.dataSource.Rows.RemoveAt(i)
                        Exit For
                    End If
                Next
            End If
        End If

        'Dim rowSelected As Integer() = Me.view.GetSelectedRows

        'For i = 0 To rowSelected.Length - 1
        '    Dim row As DataRow = view.GetDataRow(i)
        '    Dim code As String = Untils.Null2Empty(row("Code"))

        '    Dim lstRows As DataRow() = Me.dataSource.Select(String.Format("Code='{0}'", code))
        '    If lstRows.Length = 0 Then
        '        Me.dataSource.ImportRow(row)
        '    End If
        'Next





    End Sub


#End Region

#End Region

#End Region

#Region "Event Button"
    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.ExitForm()
    End Sub

    Private Sub grid_DoubleClick(sender As Object, e As EventArgs)
        Me.GetRowSelect()
    End Sub

    Private Sub grid_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Me.GetRowSelect()
        End If
    End Sub

    Private Sub frmLookupCustomer_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Escape Then
            Me.Close()
        End If
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        Me.GetRowSelect()
    End Sub

    Private Sub GetRowSelect()
        Try
            OUTPUT_LIST_DATAROW = New List(Of DataRow)()
            If INPUT_MULTISELECT = True Then
                For Each row As DataRow In Me.dataSource.Rows
                    OUTPUT_LIST_DATAROW.Add(row)
                Next
            Else
                Dim iRow As Integer = Me.view.FocusedRowHandle
                If iRow < 0 Then
                    Return
                End If
                OUTPUT_LIST_DATAROW.Add(Me.view.GetDataRow(iRow))
            End If
            Me.Close()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try

    End Sub


    Private Sub frmLookupItem_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        If e.KeyCode = Keys.Escape Then
            Me.ExitForm()
        End If
    End Sub

    Private Sub ExitForm()
        OUTPUT_LIST_DATAROW.Clear()
        Me.Close()
    End Sub
#End Region

#Region "Filter Data"

    Private Sub InitFilter()
        AddHandler Me.txtFFCode.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFCode_2.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFName.EditValueChanged, AddressOf FilterData_EditValueChanged

    End Sub

    Private Sub FilterData_EditValueChanged(sender As Object, e As EventArgs)
        Me.SearchData()
    End Sub

    Private Sub FilterData_KeyDown(sender As Object, e As KeyEventArgs)
        If e.KeyCode = Keys.Enter Then
            Me.SearchData()
        End If
    End Sub

    Private Sub SearchData()
        Untils.ShowWaitDialog(Me, "Loading...")
        Try

            Me.tblMaster.Rows.Clear()
            Dim para As SqlParameterInfo = Nothing
            Me.sql.Where.Clear()
            If txtFFCode.Text.Trim() <> "" Then
                para = New SqlParameterInfo()
                para.FieldName = "[Code]"
                para.OperatorName = "LIKE"
                para.FieldType = SqlParameterType.StrChar
                'para.Value1 = coreBase.Components.ConvertToUnSign(txtFFCode.Text.Trim());
                para.Value1 = txtFFCode.Text.Trim()
                Me.sql.Where.Add(para)
            End If
            If txtFFCode_2.Text.Trim() <> "" Then
                para = New SqlParameterInfo()
                para.FieldName = "[Code2]"
                para.OperatorName = "LIKE"
                para.FieldType = SqlParameterType.StrChar
                'para.Value1 = coreBase.Components.ConvertToUnSign(txtFFCode.Text.Trim());
                para.Value1 = txtFFCode_2.Text.Trim()
                Me.sql.Where.Add(para)
            End If
            If txtFFName.Text.Trim() <> "" Then
                para = New SqlParameterInfo()
                para.FieldName = "[Name]"
                para.OperatorName = "LIKE"
                para.FieldType = SqlParameterType.StrChar
                'para.Value1 = coreBase.Components.ConvertToUnSign(txtFFName.Text.Trim());
                para.Value1 = txtFFName.Text.Trim()
                Me.sql.Where.Add(para)
            End If


            para = New SqlParameterInfo
            para.Conditional = "[Active]=1"
            Me.sql.Where.Add(para)

            If Not String.IsNullOrEmpty(INPUT_CONDITION) Then
                para = New SqlParameterInfo()
                para.Conditional = INPUT_CONDITION
                Me.sql.Where.Add(para)
            End If
            Me.InitPage(Me.sql, Me.tblMaster, Me.pageInfo, True)
            Me.grid.DataSource = Me.tblMaster
            Me.view.BestFitColumns()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub

#End Region


End Class