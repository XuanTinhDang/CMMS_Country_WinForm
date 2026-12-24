Imports Controller
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.Skins
Imports DevExpress.LookAndFeel
Imports DevExpress.UserSkins
Imports System.Xml
Imports System.Linq
Imports coreBase
Imports System.IO
Imports System.Xml.Linq
Imports Model
Imports System.Text.RegularExpressions
Imports System.Drawing.Imaging
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraTreeList
Public Class frmUserRole
    ''Dim tblSource As New DataTable
    Dim tblSource As New DataTable
    Dim tblUsers As New DataTable
    Dim repositoryItemButtonEdit As New RepositoryItemButtonEdit
    Dim flagForm As Boolean = False
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try

            Untils.ShowWaitDialog(Me, "Loading...")
            Me.lblTitle.Text = Me.Text
            InitGrid()
            Me.treeFunction.Enabled = False
            repositoryItemButtonEdit.AutoHeight = False
            'this.repositoryItemButtonEdit.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton[] {
            'New DevExpress.XtraEditors.Controls.EditorButton()});
            repositoryItemButtonEdit.Name = "repositoryItemButtonEdit"
            repositoryItemButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
            Dim tblGroup As New DataTable
            tblGroup = SystemGroupUserCtrl.GetData(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbUserGroup, tblGroup, "Code", "Name", "", "--- Select user group ---")
            AddHandler cmbUserGroup.EditValueChanged, AddressOf cmbUserGroup_EditValueChanged
            InitTreeList()

        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

#Region "Users"
    Private Sub InitGrid()
        Try
            GetData()
            'UserName,Pass,EmployeeNo,GroupUser,BranchID,IsUsed,IsActived,AddWho,AddDate,EditWho,EditDate,AllowChangeLanguage,DefaultLanguage
            Me.view.Columns("IdRow").Visible = False
            ' Me.view.Columns("DefaultLanguage").Visible = False
            Me.view.Columns("BranchID").Visible = False
            Me.view.Columns("AllowChangeLanguage").Visible = False

            Me.view.Columns("UserName").Caption = "User Name (*)"

            Me.view.Columns("Pass").Caption = "Pass"
            ''Me.view.Columns("PasswordMobile").Caption = "Password Mobile App"
            Me.view.Columns("EmployeeNo").Caption = "Employee"
            Me.view.Columns("GroupUser").Caption = "User Group"
            Me.view.Columns("IsUsed").Caption = "Is Used"

            Me.view.Columns("IsActived").Caption = "Is Online"
            Me.view.Columns("AddWho").Visible = False
            Me.view.Columns("AddDate").Visible = False
            Me.view.Columns("DefaultLanguage").Visible = False
            Me.view.Columns("PasswordMobile").Visible = False
            Me.view.Columns("Exported").Visible = False

            Me.view.Columns("EditWho").Caption = "Add Who"
            Me.view.Columns("EditDate").Caption = "Add Date"

            Dim rptxtPasswordMobile As New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
            rptxtPasswordMobile.PasswordChar = "*"

            Me.view.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.view.GridControl.RepositoryItems.Add(rptxtPasswordMobile)
            ''Me.view.Columns("PasswordMobile").ColumnEdit = rptxtPasswordMobile
            'Me.view.OptionsBehavior.Editable = False
            Me.view.OptionsBehavior.ReadOnly = True

            view.OptionsView.ShowFooter = True
            Me.view.OptionsView.ColumnAutoWidth = False
            view.Columns("UserName").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "{0:###,###,###,##0}")
            Dim repCheckList As New RepositoryItemCheckEdit()
            repCheckList.ValueChecked = 1
            repCheckList.ValueUnchecked = 0
            repCheckList.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked
            repCheckList.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.SvgRadio2
            view.Columns("IsUsed").ColumnEdit = repCheckList
            view.Columns("IsActived").ColumnEdit = repCheckList
            Me.view.Columns("EmployeeNo").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee()
            Me.view.Columns("GroupUser").ColumnEdit = CodeUnit.InitItemLookupEdit_SystemGroupUser
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.view.Columns("UserName").ColumnEdit = linkEdit
            AddHandler Me.view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.view.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            If Me.view.FocusedRowHandle < 0 Then Return
            Dim row As DataRow = Me.view.GetFocusedDataRow
            Dim idRow As Integer = Untils.Null2ZeroInt(row("IdRow"))
            frmSystemUser_Edit.INPUT_DATA_ROW = row
            Dim dlg As New frmSystemUser_Edit
            dlg.ShowDialog()
            If frmSystemUser_Edit.OUTPUT_RESULT = True Then
                RefreshListUser()
                Dim iRow As Integer = view.LocateByValue("IdRow", idRow)
                Me.view.FocusedRowHandle = DevExpress.XtraGrid.GridControl.InvalidRowHandle
                Me.view.FocusedRowHandle = iRow
                Me.view.UnselectRow(Me.view.FocusedRowHandle)
                Me.view.FocusedRowHandle = iRow
                Me.view.SelectRow(iRow)

                Me.view.BestFitColumns()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            tblUsers = SystemUserCtrl.GetListUsers(GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.grid.DataSource = tblUsers
            Me.view.BestFitColumns()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub RefreshListUser()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            GetData()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
#End Region

#Region "Role"
    Private Sub InitTreeList()
        Try
            tblSource.Columns.Add("Code", GetType(String))
            'tblSource.Columns.Add("Image", GetType(Byte()))
            tblSource.Columns.Add("Caption", GetType(String))
            tblSource.Columns.Add("ParentCode", GetType(String))
            tblSource.Columns.Add("ObjectType", GetType(Integer))
            tblSource.Columns.Add("Index", GetType(Integer))
            tblSource.Columns.Add("Visible", GetType(Integer))
            tblSource.Columns.Add("Readonly", GetType(Integer))
            tblSource.Columns.Add("Insert", GetType(Integer))
            tblSource.Columns.Add("Update", GetType(Integer))
            tblSource.Columns.Add("Delete", GetType(Integer))
            tblSource.Columns.Add("Print", GetType(Integer))
            PermissionRibbon(tblSource)
            treeFunction.DataSource = tblSource
            treeFunction.KeyFieldName = "Code"
            treeFunction.ParentFieldName = "ParentCode"
            treeFunction.Columns("ObjectType").Visible = False
            treeFunction.Columns("Index").Visible = False
            treeFunction.Columns("Readonly").Caption = "Read Only"
            Dim repCheckList As New RepositoryItemCheckEdit()
            repCheckList.ValueChecked = 1
            repCheckList.ValueUnchecked = 0
            repCheckList.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked
            repCheckList.CheckBoxOptions.Style = DevExpress.XtraEditors.Controls.CheckBoxStyle.SvgRadio2
            treeFunction.Columns("Visible").ColumnEdit = repCheckList
            treeFunction.Columns("Readonly").ColumnEdit = repCheckList
            treeFunction.Columns("Print").ColumnEdit = repCheckList
            treeFunction.Columns("Insert").ColumnEdit = repCheckList
            treeFunction.Columns("Update").ColumnEdit = repCheckList
            treeFunction.Columns("Delete").ColumnEdit = repCheckList

            For i As Integer = 0 To treeFunction.VisibleColumns.Count - 1
                Dim colName As String = Untils.Null2Empty(treeFunction.Columns(i).FieldName)
                If colName = "Caption" Then
                    treeFunction.Columns(i).OptionsColumn.ReadOnly = True
                    treeFunction.Columns(i).OptionsColumn.AllowEdit = False
                End If
            Next
            AddHandler treeFunction.CellValueChanged, AddressOf treeFunction_CellValueChanged
            AddHandler treeFunction.CustomNodeCellEdit, AddressOf treeFunction_CustomNodeCellEdit
            treeFunction.BestFitColumns()
            treeFunction.ExpandAll()

        Catch ex As Exception
            Untils.ShowMessageBox(ex.ToString)
        End Try
    End Sub

    Private Sub treeFunction_CellValueChanged(sender As Object, e As DevExpress.XtraTreeList.CellValueChangedEventArgs)
        Try
            Dim columnName As String = e.Column.FieldName
            Dim list As TreeList = TryCast(sender, TreeList)
            Dim groupUser As String = Untils.Null2Empty(Me.cmbUserGroup.EditValue)
            Dim row As DataRow = list.GetFocusedDataRow()
            If row Is Nothing Then Return
            GlobalData.STRERROR = ""
            Select Case columnName
                Case "Visible", "Readonly", "Print", "Insert", "Update", "Delete"
                    SystemPermissionCtrl.PostData(groupUser, row, GlobalData.configSystem.UserName, GlobalData.STRERROR)
            End Select

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub treeFunction_CustomNodeCellEdit(sender As Object, e As GetCustomNodeCellEditEventArgs)
        Try
            Dim columnName As String = e.Column.FieldName
            If columnName = "Visible" Or columnName = "Readonly" Or columnName = "Print" Or columnName = "Insert" Or columnName = "Update" Or columnName = "Delete" Then
                If e.Node.Level < 2 Then
                    e.RepositoryItem = repositoryItemButtonEdit
                End If
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbUserGroup_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            tblSource.Rows.Clear()

            PermissionRibbon(tblSource)
            treeFunction.DataSource = tblSource


            If cmbUserGroup.ItemIndex >= 0 Then
                Me.treeFunction.Enabled = True
            Else
                Me.treeFunction.Enabled = False
            End If

            treeFunction.BestFitColumns()
            treeFunction.ExpandAll()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub PermissionRibbon(ByRef tblRibbonStructure As DataTable)
        Try
            treeFunction.ClearNodes()
            Dim groupUser As String = Untils.Null2Empty(Me.cmbUserGroup.EditValue)

            Dim visiblePages As ArrayList = GlobalData.dlgFormMain.RibbonControl1.TotalPageCategory.GetVisiblePages()
            For Each page As RibbonPage In visiblePages
                Dim pageName As String = page.Name
                Dim pageCaption As String = String.Format("{0}", page.Text)

                Dim img As Image = Me.imgCollection.Images.Item(0)
                imgTree.Images.Add(img, pageName)

                Dim visible As Integer = 0
                Dim read As Integer = 0
                Dim insert As Integer = 0
                Dim update As Integer = 0
                Dim delete As Integer = 0
                Dim print As Integer = 0

                Me.LoadPermission(groupUser, pageName, visible, read, insert, update, delete, print)

                tblRibbonStructure.Rows.Add(pageName, pageCaption, "", 1, imgTree.Images.Count - 1, visible, read, insert, update, delete, print)

                For Each pageGroup As RibbonPageGroup In page.Groups
                    Dim groupName As String = pageGroup.Name
                    Dim groupCaption As String = String.Format("{0}", pageGroup.Text)
                    img = Me.imgCollection.Images.Item(1)
                    imgTree.Images.Add(img, pageName)

                    Me.LoadPermission(groupUser, groupName, visible, read, insert, update, delete, print)
                    tblRibbonStructure.Rows.Add(groupName, groupCaption, pageName, 2, imgTree.Images.Count - 1, visible, read, insert, update, delete, print)

                    For Each item As BarItemLink In pageGroup.ItemLinks
                        Dim itemName As String = item.Item.Name
                        Dim itemCaption As String = item.Caption

                        If item.ImageOptions.HasImage Then
                            img = item.ImageOptions.Image
                            imgTree.Images.Add(img, itemName)

                            Me.LoadPermission(groupUser, itemName, visible, read, insert, update, delete, print)
                            tblRibbonStructure.Rows.Add(itemName, itemCaption, groupName, 3, imgTree.Images.Count - 1, visible, read, insert, update, delete, print)
                        End If
                    Next
                Next
            Next

            Dim hh As String = ""

        Catch ex As Exception

        End Try
    End Sub

    Public Sub LoadPermission(groupUser As String, objectName As String, ByRef visible As Integer, ByRef read As Integer, ByRef insert As Integer, ByRef update As Integer, ByRef delete As Integer, ByRef print As Integer)
        Try
            visible = 0
            read = 0
            insert = 0
            update = 0
            delete = 0
            print = 0
            GlobalData.STRERROR = ""
            Dim row As DataRow = SystemPermissionCtrl.GetPermissionByGroupUser(groupUser, objectName, GlobalData.STRERROR)
            If row Is Nothing Then Return

            visible = Untils.Null2ZeroInt(row("IsVisible"))
            read = Untils.Null2ZeroInt(row("IsReadonly"))
            insert = Untils.Null2ZeroInt(row("IsInsert"))
            update = Untils.Null2ZeroInt(row("IsUpdate"))
            delete = Untils.Null2ZeroInt(row("IsDelete"))
            print = Untils.Null2ZeroInt(row("IsPrint"))

        Catch ex As Exception

        End Try
    End Sub

    Public Function GetBinary(ByVal image As Image, ByVal format As ImageFormat) As Byte()
        Using ms As New System.IO.MemoryStream
            If (format Is Nothing) Then
                format = image.RawFormat ' use image original format
            End If
            image.Save(ms, format)
            Return ms.ToArray()
        End Using
    End Function
#End Region


    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmUserRole_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub treeFunction_GetStateImage(sender As Object, e As DevExpress.XtraTreeList.GetStateImageEventArgs) Handles treeFunction.GetStateImage
        Try
            Dim index As Integer = CInt(e.Node("Index"))

            If index >= 0 Then
                e.NodeImageIndex = index
            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub cmbUserGroup_ButtonClick(sender As Object, e As DevExpress.XtraEditors.Controls.ButtonPressedEventArgs) Handles cmbUserGroup.ButtonClick
        Select Case e.Button.Caption
            Case "add"
                frmSystemGroupUser_Add.OUTPUT_RESULT = False
                Dim dlg As New frmSystemGroupUser_Add
                dlg.ShowDialog()

                If frmSystemGroupUser_Add.OUTPUT_RESULT = True Then
                    Dim tblGroup As New DataTable
                    tblGroup = SystemGroupUserCtrl.GetData(GlobalData.STRERROR)
                    cmbUserGroup.Properties.DataSource = tblGroup

                    cmbUserGroup.EditValue = Nothing
                End If

            Case "edit"

                If cmbUserGroup.ItemIndex < 0 Then Return

                frmSystemGroupUser_Edit.INPUT_CODE = Untils.Null2Empty(cmbUserGroup.EditValue)
                frmSystemGroupUser_Edit.INPUT_NAME = Untils.Null2Empty(cmbUserGroup.Text)

                frmSystemGroupUser_Edit.OUTPUT_RESULT = False
                Dim dlg As New frmSystemGroupUser_Edit
                dlg.ShowDialog()

                If frmSystemGroupUser_Edit.OUTPUT_RESULT = True Then
                    Dim tblGroup As New DataTable
                    tblGroup = SystemGroupUserCtrl.GetData(GlobalData.STRERROR)
                    cmbUserGroup.Properties.DataSource = tblGroup

                    cmbUserGroup.EditValue = Nothing
                End If
        End Select
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            frmSystemUser_Add.OUTPUT_RESULT = False
            Dim dlg As New frmSystemUser_Add
            dlg.ShowDialog()

            If frmSystemUser_Add.OUTPUT_RESULT = True Then
                RefreshListUser()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnExportExcel_Click(sender As Object, e As EventArgs) Handles btnExportExcel.Click
        Untils.ExportData(Me.view, "List Users")
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Me.RefreshListUser()
    End Sub

    Private Sub treeFunction_DoubleClick(sender As Object, e As EventArgs) Handles treeFunction.DoubleClick
        Try
            If GlobalData.configSystem.UserName.ToUpper <> "ADMIN" Then Return
            Dim frm As New FrmListForm
            frm.ShowDialog()
        Catch ex As Exception

        End Try

    End Sub
End Class