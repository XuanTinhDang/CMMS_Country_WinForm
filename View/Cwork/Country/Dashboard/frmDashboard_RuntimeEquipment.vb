Imports Controller
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository

Public Class frmDashboard_RuntimeEquipment
    Dim tblSource As New DataTable
    Public DueDate As DateTime
    Dim flagForm As Boolean = False
    Dim tblStatus As New DataTable

    Public Shared INPUT_FROM_DATE As Date
    Public Shared INPUT_TO_DATE As Date
    Public Shared INPUT_GROUP As String = ""
    Public Shared INPUT_NAME As String = ""
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            If GlobalData.LANGUAGE = "VN" Then
                Me.Text = String.Format("Thời gian dừng máy vì sự cố của nhóm {0} từ ngày {1:dd/MM/yyyy} đến ngày {2:dd/MM/yyyy}", INPUT_NAME, INPUT_FROM_DATE, INPUT_TO_DATE)
            Else
                Me.Text = String.Format("Machine downtime due to error {0} from date {1:dd/MM/yyyy} to date {2:dd/MM/yyyy}", INPUT_NAME, INPUT_FROM_DATE, INPUT_TO_DATE)
            End If
            CodeUnit.InitDateEdit(dtpFFFromDate, INPUT_FROM_DATE, False)
            CodeUnit.InitDateEdit(dtpFFToDate, INPUT_TO_DATE, False)
            tblStatus = CWStatusCtrl.GetListStatus_Ticket(GlobalData.STRERROR)
            InitGrid()
            InitEventFilter()
            AddHandler Me.Activated, AddressOf Form_Activated
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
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
            Me.viewTicket.Focus()
        Catch ex As Exception

        End Try
    End Sub


    Private Sub InitGrid()
        Try
            GetData()
            Me.viewTicket.Columns("DocumentType").Visible = False
            Me.viewTicket.Columns("WorkTime").Visible = False
            Me.viewTicket.Columns("EstTime").Visible = False
            Me.viewTicket.Columns("EquipID").Visible = False
            Me.viewTicket.Columns("StopEquipment").Visible = False
            Me.viewTicket.Columns("Exported").Visible = False
            Me.viewTicket.Columns("PathPicture").Visible = False
            Me.viewTicket.Columns("StartDate").Visible = False
            Me.viewTicket.Columns("EndDate").Visible = False
            Me.viewTicket.Columns("PathSign").Visible = False
            Me.viewTicket.Columns("DateCompleted").Caption = "Date Completed"
            Me.viewTicket.Columns("Priority").Caption = "Priority (*)"
            Dim imageCombo As RepositoryItemImageComboBox = TryCast(gridTicket.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            Dim images As New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(0))
            images.AddImage(ImageCollection1.Images(1))
            images.AddImage(ImageCollection1.Images(2))
            imageCombo.SmallImages = images
            imageCombo.Items.Add(New ImageComboBoxItem("Low", 1, 0))
            imageCombo.Items.Add(New ImageComboBoxItem("Medium", 2, 1))
            imageCombo.Items.Add(New ImageComboBoxItem("High", 3, 2))
            imageCombo.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            gridTicket.RepositoryItems.Add(imageCombo)
            viewTicket.Columns("Priority").ColumnEdit = imageCombo
            Me.viewTicket.Columns("Status").Caption = "Status"


            Me.viewTicket.Columns("WorkOrderNo").Caption = "Request ID (*)"
            Me.viewTicket.Columns("PostingDate").Caption = "Posting Date (*)"
            Me.viewTicket.Columns("PostingDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit
            Me.viewTicket.Columns("EquipCode").Caption = "Equip Code (*)"
            Me.viewTicket.Columns("EquipName").Caption = "Description Local Language"
            Me.viewTicket.Columns("EquipLocation").Caption = "Location"
            Me.viewTicket.Columns("Description").Caption = "Description (*)"
            Me.viewTicket.Columns("Cost").Visible = False
            Me.viewTicket.Columns("Solution").Caption = "Solution"
            Me.viewTicket.Columns("RootCase").Caption = "Root Case"
            Me.viewTicket.Columns("MobileConfirm").Visible = False
            Me.viewTicket.Columns("MobileComment").Visible = False
            Me.viewTicket.Columns("SourceNo").Visible = False
            Me.viewTicket.Columns("DocEntry").Visible = False
            Me.viewTicket.Columns("CCRConfirm").Visible = False
            Untils.SetGridColumnIsNumber(Me.viewTicket.Columns("Cost"), True)

            Me.viewTicket.Columns("Comments").Visible = False
            Dim imageComboRemarks As RepositoryItemImageComboBox = TryCast(gridTicket.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            images = New DevExpress.Utils.ImageCollection()
            images.AddImage(ImageCollection1.Images(3))
            images.AddImage(ImageCollection1.Images(4))
            imageComboRemarks.SmallImages = images
            imageComboRemarks.Items.Add(New ImageComboBoxItem("Good", "Good", 0))
            imageComboRemarks.Items.Add(New ImageComboBoxItem("Not Good", "Not Good", 1))
            imageComboRemarks.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            gridTicket.RepositoryItems.Add(imageComboRemarks)
            viewTicket.Columns("Comments").ColumnEdit = imageComboRemarks



            Me.viewTicket.Columns("Downtime").Caption = "Downtime (Minutes)"
            Untils.SetGridColumnIsNumber(Me.viewTicket.Columns("Downtime"), True)

            Dim memoEdit As New RepositoryItemMemoEdit
            memoEdit.WordWrap = True
            Me.viewTicket.Columns("Description").ColumnEdit = memoEdit
            Me.viewTicket.Columns("RootCase").ColumnEdit = memoEdit
            Me.viewTicket.Columns("Solution").ColumnEdit = memoEdit
            'Me.view.OptionsBehavior.Editable = False
            Me.viewTicket.OptionsBehavior.ReadOnly = True

            viewTicket.OptionsView.ShowFooter = True
            Me.viewTicket.OptionsView.ColumnAutoWidth = False
            viewTicket.OptionsView.RowAutoHeight = True
            Me.viewTicket.Columns("Status").ColumnEdit = CodeUnit.InitItemLookupEdit_TicketStatus(Me.tblStatus, "")
            viewTicket.Columns("DocEntry").SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Total: {0:###,###,###,##0}")
            Dim tblEmployee As New DataTable
            tblEmployee = EmployeeCtrl.GetList(GlobalData.STRERROR)
            Me.viewTicket.Columns("Assignee").Visible = False
            Me.viewTicket.Columns("Requestor").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee(tblEmployee, "")
            Me.viewTicket.Columns("Requestor").Caption = "Requestor"
            'Me.view.Columns("EquipGroup1").ColumnEdit = CodeUnit.InitItemLookupEdit_EquipGroup("1")
            'Me.view.Columns("EquipGroup2").ColumnEdit = CodeUnit.InitItemLookupEdit_EquipGroup("2")
            'Me.view.Columns("Factory").ColumnEdit = CodeUnit.InitItemLookupEdit_CWFactory()
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            AddHandler linkEdit.OpenLink, AddressOf linkEdit_OpenLink
            Me.viewTicket.Columns("DocEntry").ColumnEdit = linkEdit
            AddHandler Me.viewTicket.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Me.viewTicket.Columns("PathPictureAfter").Visible = False
            Dim imageComboStatus As RepositoryItemImageComboBox = TryCast(gridTicket.RepositoryItems.Add("ImageComboBoxEdit"), RepositoryItemImageComboBox)
            images = New DevExpress.Utils.ImageCollection()
            images.AddImage(imgCollectionStatus.Images(0))
            images.AddImage(imgCollectionStatus.Images(1))
            images.AddImage(imgCollectionStatus.Images(2))
            images.AddImage(imgCollectionStatus.Images(3))
            images.AddImage(imgCollectionStatus.Images(4))
            imageComboStatus.SmallImages = images
            For i As Integer = 0 To Me.tblStatus.Rows.Count - 1
                Dim r As DataRow = tblStatus.Rows(i)
                Dim description As String = Untils.Null2Empty(r("Name"))
                Dim value As Integer = Untils.Null2ZeroInt(r("Code"))
                If value = 10 Then
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 1))
                Else
                    imageComboStatus.Items.Add(New ImageComboBoxItem(description, value, 0))
                End If
            Next
            imageComboStatus.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near
            Me.gridTicket.RepositoryItems.Add(imageComboStatus)
            Me.viewTicket.Columns("Status").ColumnEdit = imageComboStatus
            Me.viewTicket.BestFitColumns()
            Me.viewTicket.Columns("Description").Width = 200
            Me.viewTicket.Columns("RootCase").Width = 200
            Me.viewTicket.Columns("Solution").Width = 200
        Catch ex As Exception

        End Try
    End Sub

    Private Sub linkEdit_OpenLink(sender As Object, e As DevExpress.XtraEditors.Controls.OpenLinkEventArgs)
        Try
            'If Me.viewTicket.FocusedRowHandle < 0 Then Return
            'Dim row As DataRow = Me.viewTicket.GetFocusedDataRow
            'CWTicketCtrl.UpdateIsSeen(Untils.Null2ZeroInt(Me.viewTicket.GetFocusedRowCellValue("DocEntry")), GlobalData.STRERROR)
            'frmCWWorkOrder_Edit.INPUT_DATA_ROW = row
            'Dim frm As New frmCWWorkOrder_Edit
            ''frm.btnSave.Enabled = False
            'frm.ShowDialog()
            'If frmCWWorkOrder_Edit.OUTPUT_RESULT = True Then
            '    RefreshData()
            'End If
            ''Dim res As New RepositoryItemImageComboBox

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetData()
        Try
            GlobalData.STRERROR = ""
            Dim fromDate As DateTime = Convert.ToDateTime(Me.dtpFFFromDate.EditValue).Date
            Dim toDate As DateTime = Convert.ToDateTime(Me.dtpFFToDate.EditValue).Date
            Dim groupCode As String = INPUT_GROUP

            'tblSource = CWEquipmentCtrl.Dashboard_RuntimeEquipment(fromDate, toDate, groupCode, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.gridTicket.DataSource = tblSource
            Me.viewTicket.BestFitColumns()
            Me.viewTicket.Columns("Description").Width = 200
            Me.viewTicket.Columns("RootCase").Width = 200
            Me.viewTicket.Columns("Solution").Width = 200
        Catch ex As Exception

        End Try
    End Sub

    Private Sub RefreshData()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            GetData()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub InitEventFilter()
        Try
            AddHandler Me.dtpFFFromDate.EditValueChanged, AddressOf FilterData_EditValue
            AddHandler Me.dtpFFToDate.EditValueChanged, AddressOf FilterData_EditValue
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_EditValue(sender As Object, e As EventArgs)
        RefreshData()
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class