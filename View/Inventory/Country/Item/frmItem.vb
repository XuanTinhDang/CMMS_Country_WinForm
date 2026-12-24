Imports System
Imports System.Data

Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Utils
Imports Controller
Imports coreBase
Imports Model

Public Class frmItem
    Dim tblSource As New DataTable

    Dim tblRoute As New DataTable
    Dim flagForm As Boolean = False
    Sub New()
        InitializeComponent()
        InitForm()
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")

            Me.lblTitle.Text = Me.Text

            InitGrid()
            InitFilter()

            AddHandler Me.Activated, AddressOf Form_Activated
            If GlobalData.LANGUAGE = "VN" Then
                Untils.ChangeLanguage(Me)
            End If

        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub Form_Activated(sender As Object, e As EventArgs)
        Try
            If Me.flagForm = False Then
                Me.flagForm = True
            Else
                Me.RefreshData()
            End If
        Catch ex As Exception

        End Try
    End Sub


    Private Sub InitGrid()
        Try
            GetData()
            Me.view.Columns("IdRow").Visible = False
            Me.view.Columns("Picture").Visible = False
            Me.view.Columns("TransactionCode").Visible = False
            Me.view.Columns("Manufacture").Visible = False
            Me.view.Columns("UOM").Visible = False
            Me.view.Columns("ItemGroup4").Visible = False
            Me.view.Columns("Code").Caption = "Item Code (*)"
            Me.view.Columns("Code2").Caption = "Ref Code"
            Me.view.Columns("ExtCode").Caption = "Ext Code"
            Me.view.Columns("Name").Caption = "Description Local Language (*)"
            Me.view.Columns("Name2").Caption = "Description English"
            Me.view.Columns("OUMName").Caption = "Unit (*)"
            Me.view.Columns("ItemCategoryCode").Caption = "Item Category (*)"
            Me.view.Columns("ItemGroup1").Visible = False
            Me.view.Columns("Specification").Caption = "Specification"
            Me.view.Columns("SafetyStock").Caption = "Safety Stock"
            Me.view.Columns("Duration").Caption = "Duration (Months)"
            Me.view.Columns("CostCenter").Caption = "Item Cost Group"
            Me.view.Columns("UnitPrice").Caption = "Max Stock"
            Me.view.Columns("Description").Caption = "Remarks"
            Me.view.Columns("Active").Caption = "Active"
            Me.view.Columns("ItemGroup4").Caption = "Location"
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Untils.SetGridColumnIsNumber(Me.view.Columns("SafetyStock"), False)
            Untils.SetGridColumnIsNumber(Me.view.Columns("UnitPrice"), False)
            Me.view.Columns("EditWho").Visible = False
            Me.view.Columns("EditDate").Visible = False
            Me.view.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            'Me.view.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            Me.view.Columns("ItemCategoryCode").ColumnEdit = CodeUnit.InitItemLookupEdit_ItemCategory
            Me.view.Columns("CostCenter").ColumnEdit = CodeUnit.InitItemLookupEdit_ItemCostCenter
            'Me.view.OptionsBehavior.Editable = False
            Me.view.OptionsBehavior.ReadOnly = True
            view.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            Me.view.IndicatorWidth = 50
            view.Columns("Code").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "{0:###,###,###,##0}")

            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("Code").ColumnEdit = linkEdit

            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            'Me.view.BestFitColumns()
            '
            'AssignColumnWidth()
            Me.view.Columns("Name2").Width = 150
            Me.view.Columns("Name").Width = 150
            Me.view.Columns("Specification").Width = 300
            AssignColumnWidth()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub AssignColumnWidth()
        Try
            Me.view.Columns("Code2").Width = 80
            Me.view.Columns("ExtCode").Width = 80
            Me.view.Columns("Description").Width = 80
            Me.view.Columns("Name2").Width = 150
            Me.view.Columns("Name").Width = 150
            Me.view.Columns("CostCenter").Width = 100
            Me.view.Columns("ItemGroup1").Width = 100
            Me.view.Columns("Specification").Width = 300
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.view.FocusedRowHandle < 0 Then Return

            Dim row As DataRow = Me.view.GetFocusedDataRow
            frmItem_Update.OUTPUT_RESULT = False
            frmItem_Update.INPUT_DATA_ROW = row
            Dim dlg As New frmItem_Update
            dlg.ShowDialog()
            If frmItem_Update.OUTPUT_RESULT = True Then
                RefreshData()
            End If

        Catch ex As Exception

        End Try
    End Sub


    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""

            Dim code As String = Untils.Null2Empty(Me.txtFFCode.Text)
            Dim code2 As String = Untils.Null2Empty(Me.txtFFCode2.Text)
            Dim extCode As String = Untils.Null2Empty(Me.txtFFExtCode.Text)
            Dim name As String = Untils.Null2Empty(Me.txtFFName.Text)
            Dim name2 As String = Untils.Null2Empty(Me.txtFFName2.Text)

            tblSource = ItemCtrl.GetList(code, code2, extCode, name, name2, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = tblSource
            Me.view.BestFitColumns()

        Catch ex As Exception

        End Try
    End Sub


    Private Sub RefreshData()
        SearchData()
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Untils.ExportData(Me.view, "Item List")
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        frmItem_Add.OUTPUT_RESULT = False
        Dim dlg As New frmItem_Add
        dlg.ShowDialog()

        If frmItem_Add.OUTPUT_RESULT = True Then
            Me.RefreshData()
        End If
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshData()
    End Sub


#Region "Filter Data"

    Private Sub InitFilter()
        AddHandler Me.txtFFCode.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFCode2.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFName.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFName2.EditValueChanged, AddressOf FilterData_EditValueChanged
        AddHandler Me.txtFFExtCode.EditValueChanged, AddressOf FilterData_EditValueChanged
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
            GetData()

            AssignColumnWidth()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub btnImportExcel_Click(sender As Object, e As EventArgs) Handles btnImportExcel.Click
        Try
            ImportDateFromClipboard()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub ImportDateFromClipboard()
        Dim DocNumber As Integer = 0
        Dim DocYear As Integer = 0
        Dim lst As New List(Of ItemInfo)
        Try
            Dim dataClipboard As String = ""
            If My.Computer.Clipboard.ContainsText Then
                dataClipboard = My.Computer.Clipboard.GetText
            End If
            Untils.ShowWaitDialog(Me, "Loading...")

            GlobalData.STRERROR = ""
            DocNumber = 1
            DocYear = Now.Date.Year

            Dim codeNew As String = ""
            DocNumber = ItemCtrl.GetNewCode(DocYear, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            codeNew = String.Format("{0}{1:0000#}", DocYear.ToString().Substring(2), DocNumber).Trim.ToUpper

            Dim j As Integer = 0
            For Each strData As String In dataClipboard.Split(ControlChars.Lf)
                If Not String.IsNullOrEmpty(strData) Then

                    Dim i As Integer = 0

                    Dim nCol As Integer = strData.Split(ControlChars.Tab).Length
                    If nCol <> 5 Then
                        Untils.CloseWaitDialog()
                        Untils.ShowMessageBox("Clipboard Data Must 9 Column: Item code 2, Ext code, Item name, Item name 2,  Unti, Safety stock, Max stock, Item category, Specification")
                        Return
                    End If

                    'Dim itemNo As String = ""
                    'Dim qty As Decimal = 0
                    Dim Code2 As String = ""
                    Dim ExtCode As String = ""
                    Dim Name As String = ""
                    Dim Name2 As String = ""
                    Dim UOM As String = ""
                    Dim SafetyStock As Decimal = 0
                    Dim UnitPrice As Decimal = 0
                    Dim ItemCategoryCode As String = ""
                    Dim Specification As String = ""
                    'Dim ItemGroup4 As String = ""

                    For Each cell As String In strData.Split(ControlChars.Tab)
                        Select Case i

                            Case 0
                                Code2 = Untils.Null2Empty(cell.Trim())
                            Case 1
                                ExtCode = Untils.Null2Empty(cell.Trim())
                            Case 2
                                Name = Untils.Null2Empty(cell.Trim())
                            Case 3
                                Name2 = Untils.Null2Empty(cell.Trim())
                            Case 4
                                UOM = Untils.Null2Empty(cell.Trim())
                            Case 5
                                If Untils.Null2Empty(cell.Trim()) <> "" And IsNumeric(Untils.Null2Zero(cell.Trim())) = True Then
                                    Try
                                        SafetyStock = Untils.Null2Zero(cell.Trim())
                                    Catch ex As Exception
                                        SafetyStock = 2
                                    End Try
                                End If
                            Case 6
                                If Untils.Null2Empty(cell.Trim()) <> "" And IsNumeric(Untils.Null2Zero(cell.Trim())) = True Then
                                    Try
                                        UnitPrice = Untils.Null2Zero(cell.Trim())
                                    Catch ex As Exception
                                        UnitPrice = 10
                                    End Try
                                End If
                            Case 7
                                ItemCategoryCode = Untils.Null2Empty(cell.Trim())
                            Case 8
                                Specification = Untils.Null2Empty(cell.Trim())
                                'Case 9
                                '    ItemGroup4 = Untils.Null2Empty(cell.Trim())

                        End Select
                        i += 1
                    Next

                    Dim Code As String = String.Format("{0}{1:0000#}", DocYear.ToString().Substring(2), DocNumber + j).Trim.ToUpper
                    If Code <> "" Then
                        Dim row As DataRow = ItemCtrl.CheckItemInfo(ExtCode, GlobalData.STRERROR)
                        If GlobalData.STRERROR <> "" Then
                            Untils.ShowMessageBox(GlobalData.STRERROR)
                            Continue For
                        End If

                        If row IsNot Nothing Then
                            Untils.ShowMessageBox(String.Format("Mã [{0}] Đã Tồn Tại", ExtCode))
                            Continue For
                        End If

                        Dim info As New ItemInfo
                        info.Code = Code
                        info.Code2 = Code2
                        info.ExtCode = ExtCode
                        info.Name = Name
                        info.Name2 = Name2
                        info.UOM = UOM
                        info.ItemCategoryCode = ItemCategoryCode
                        info.ItemGroup1 = ""
                        info.ItemGroup2 = ""
                        info.ItemGroup3 = ""
                        info.ItemGroup4 = ""
                        info.Specification = Specification
                        info.UnitPrice = UnitPrice
                        info.UnitCost = 0
                        info.SafetyStock = SafetyStock
                        info.VAT = 0
                        info.Duration = 0
                        info.DocNumber = DocNumber + j
                        info.DocYear = Now.Year
                        info.CostCenter = "" '' Untils.Null2Empty(cmbCostCenter.EditValue)
                        info.TransactionCode = ""
                        info.ItemField1 = ""
                        info.ItemField2 = ""
                        info.ItemField3 = ""
                        info.Manufacture = ""
                        info.OrigrinCode = ""
                        info.Description = ""
                        info.Active = 1
                        info.AddWho = GlobalData.configSystem.UserName
                        info.AddDate = Now
                        info.EditWho = GlobalData.configSystem.UserName
                        info.EditDate = Now
                        info.Picture = ""
                        lst.Add(info)
                        j += 1
                    End If
                End If
            Next
            GlobalData.STRERROR = ""
            If lst.Count > 0 Then
                ItemCtrl.Insert(lst, GlobalData.STRERROR)
                If GlobalData.STRERROR <> "" Then
                    Untils.ShowMessageBox(GlobalData.STRERROR)
                    Return
                Else
                    Untils.ShowMessageBox("Done")
                End If
                Me.view.BestFitColumns()
            End If
        Catch ex As Exception
            Untils.CloseWaitDialog()
            Untils.ShowMessageBox(ex.Message)
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
#End Region
End Class

