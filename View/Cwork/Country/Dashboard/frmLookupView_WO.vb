Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.Utils
Imports Controller
Imports System.Net
Imports DevExpress.XtraGrid.Views.BandedGrid

Public Class frmLookupView_WO

    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared OUTPUT_RESULT As Boolean
    Public Shared FACTORY As String = ""
    Dim tblWorks As New DataTable
    Dim tblItem As New DataTable
    Dim tblEmployee As New DataTable
    Dim tblLoto As DataTable
    Dim exported As Integer = 0
    Dim pathEquipPicture As String = ""
    Dim pathPathSign As String = ""
    Dim pathAfterPic As String = ""
    Dim bandedView As BandedGridView
    Dim tblElement As DataTable
    Dim fileName As String
    Dim WorkOrderNo As Integer
    Sub New()
        InitializeComponent()
        Untils.ChangeLanguage(Me)
        InitForm()
    End Sub

    Private Sub InitForm()
        Try


            Untils.ShowWaitDialog(Me, "Loading...")
            WorkOrderNo = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            INPUT_DATA_ROW = PlantCtrl.GetListMaintenanceWorkOrder(FACTORY, WorkOrderNo, GlobalData.STRERROR)
            CodeUnit.InitDateTimeEdit(dtpCreatedDate, Convert.ToDateTime(INPUT_DATA_ROW("DocumentDate")), False)
            If INPUT_DATA_ROW("StartDate") IsNot DBNull.Value Then
                CodeUnit.InitDateTimeEdit(dtpStartDate, Convert.ToDateTime(INPUT_DATA_ROW("StartDate")), True)
            Else
                CodeUnit.InitDateTimeEdit(dtpStartDate, Nothing, True)
            End If

            If INPUT_DATA_ROW("DueDate") IsNot DBNull.Value Then
                CodeUnit.InitDateEdit(dtpDueDate, Convert.ToDateTime(INPUT_DATA_ROW("DueDate")), True)
            Else
                CodeUnit.InitDateEdit(dtpDueDate, Nothing, True)
            End If

            If INPUT_DATA_ROW("EndDate") IsNot DBNull.Value Then
                CodeUnit.InitDateTimeEdit(dtpEndDate, Convert.ToDateTime(INPUT_DATA_ROW("EndDate")), False)
            Else
                CodeUnit.InitDateTimeEdit(dtpEndDate, Nothing, True)
            End If

            Me.Text = String.Format("{0}: WO #{1}", Me.Text, WorkOrderNo)

            Me.txtWorkOrderNo.Text = WorkOrderNo.ToString
            Me.txtDescription.Text = Untils.Null2Empty(INPUT_DATA_ROW("Description"))
            Me.txtRemarks.Text = Untils.Null2Empty(INPUT_DATA_ROW("Remarks"))
            If dtpEndDate.EditValue IsNot Nothing Then
                Dim tt As Long = DateDiff(DateInterval.Minute, Convert.ToDateTime(dtpStartDate.EditValue), Convert.ToDateTime(dtpEndDate.EditValue))
                Dim ts1 As TimeSpan = New TimeSpan(0, Untils.Null2ZeroInt(tt), 0)
                txtTimeCompleted.EditValue = ts1
                Dim downtime As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("Downtime"))
                Dim ts As TimeSpan = New TimeSpan(0, downtime, 0)
                txtDowntime.EditValue = ts1
            Else
                txtDowntime.EditValue = 0
                txtTimeCompleted.EditValue = 0
            End If

            If Untils.Null2ZeroInt(INPUT_DATA_ROW("MobileConfirm")) = 0 Then
                CheckEdit11.Checked = True
            Else
                CheckEdit11.Checked = False
            End If
            Dim tblStatus As New DataTable
            tblStatus = CWStatusCtrl.GetListStatus_WO(GlobalData.STRERROR)
            Me.cmbStatus.Properties.DataSource = tblStatus
            cmbStatus.Properties.NullText = ""
            Me.cmbStatus.Properties.ValueMember = "Code"
            Me.cmbStatus.Properties.DisplayMember = "Name"
            Me.cmbStatus.Properties.ShowHeader = False
            Me.cmbStatus.Properties.ForceInitialize()
            Me.cmbStatus.Properties.PopulateColumns()
            Me.cmbStatus.Properties.Columns("Code").Visible = False
            Me.cmbStatus.EditValue = Untils.Null2ZeroInt(INPUT_DATA_ROW("Status"))

            imgCmbPriority.EditValue = CType(Untils.Null2ZeroInt(INPUT_DATA_ROW("Priority")), Short)
            OUTPUT_RESULT = False
            InitGridListWorks()
            InitGridListItem()
            InitGridListEmployee()
            AddHandler cmbStatus.EditValueChanged, AddressOf cmbStatus_EditValueChanged
            If viewWork.DataRowCount > 0 Then
                viewWork.FocusedRowHandle = 0
            End If
            Me.txtEquipCode.Text = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("EquipCode"))
            Me.txtEquipName.Text = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("EquipName"))
            Me.txtEquipLocation.Text = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("EquipLocation"))
            pathEquipPicture = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("PathPicture"))
            If pathEquipPicture <> "" Then
                Try
                    If System.IO.File.Exists(pathEquipPicture) = True Then
                        Me.pctImage.Image = Image.FromFile(pathEquipPicture)
                    End If
                Catch ex As Exception
                End Try
            End If
            Me.pctImage.Tag = pathEquipPicture

            pathPathSign = Untils.Null2Empty(INPUT_DATA_ROW("PathSign"))
            If pathPathSign <> "" Then

                Try
                    If pathPathSign.Substring(0, 4).ToUpper <> "HTTP" Then
                        If System.IO.File.Exists(pathPathSign) = True Then
                            Me.pctSignature.Image = Image.FromFile(pathPathSign)
                        End If
                    Else
                        Dim obj As Image = Image.FromStream(WebRequest.Create(pathPathSign).GetResponse().GetResponseStream)
                        Me.pctSignature.Image = obj
                    End If

                Catch ex As Exception
                End Try
            End If
            exported = Untils.Null2ZeroInt(INPUT_DATA_ROW("Exported"))

            InitGridSparePart()
            InitGridLoto()
            If GlobalData.LANGUAGE = "VN" Then
                Untils.ChangeLanguage(Me)
            End If
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.ToString)
        Finally

            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub cmbStatus_EditValueChanged(sender As Object, e As EventArgs)
        Try
            Dim status As Integer = Untils.Null2ZeroInt(cmbStatus.EditValue)
            Select Case status
                Case 1
                    Me.txtRemarks.Text = ""
                    Me.txtRemarks.ReadOnly = True
                Case >= 10
                    Me.txtRemarks.ReadOnly = False
                    txtRemarks.Focus()
            End Select

        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        OUTPUT_RESULT = True
        Me.Close()
    End Sub

#Region "Grid Works"
    Private Sub InitGridListWorks()
        Try
            GetListWorks()
            Me.viewWork.Columns("IdRow").Visible = False
            Me.viewWork.Columns("WorkOrderNo").Visible = False
            Me.viewWork.Columns("WorkType").Visible = False
            Me.viewWork.Columns("AddWho").Visible = False
            Me.viewWork.Columns("AddDate").Visible = False
            Me.viewWork.Columns("EditWho").Visible = False
            Me.viewWork.Columns("EditDate").Visible = False
            Me.viewWork.Columns("Status").Visible = False
            Me.viewWork.Columns("Remarks").Caption = "Description"
            Me.viewWork.Columns("LastDate").Visible = False
            Me.viewWork.Columns("NextDate").Visible = False
            Me.viewWork.Columns("ISODate").Visible = False
            Me.viewWork.Columns("OriginWO").Visible = False
            Me.viewWork.Columns("LOTO1").Visible = False
            Me.viewWork.Columns("LOTO2").Visible = False
            Me.viewWork.Columns("LOTO3").Visible = False
            Me.viewWork.Columns("LOTO4").Visible = False
            Me.viewWork.Columns("LOTO5").Visible = False
            Me.viewWork.Columns("LOTO6").Visible = False
            Me.viewWork.Columns("LOTO7").Visible = False
            Me.viewWork.Columns("LOTO8").Visible = False
            Me.viewWork.Columns("LOTO9").Visible = False
            Me.viewWork.Columns("LOTO_LockedBy").Visible = False
            Me.viewWork.Columns("LOTO_UnLockedBy").Visible = False
            Me.viewWork.Columns("LOTO_LockDate").Visible = False
            Me.viewWork.Columns("LOTO_UnLockDate").Visible = False
            Me.viewWork.Columns("EquipId").Visible = False
            Me.viewWork.Columns("EquipName").Caption = "Equip Name"
            Me.viewWork.Columns("WorkName").Caption = "Description Local Language"
            Me.viewWork.Columns("WorkCode").Caption = "Maintenance Code (*)"
            Me.viewWork.Columns("RateRemark").Caption = "Rate Remark"
            Me.viewWork.Columns("Rate").Caption = "Rate"
            Me.viewWork.Columns("StartDate").Caption = "Start Date (*)"
            Me.viewWork.Columns("StartDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.viewWork.Columns("EndDate").Caption = "Finish Date (*)"
            Me.viewWork.Columns("EndDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.viewWork.Columns("Frequency").Caption = "Frequency (Days)"
            Untils.SetGridColumnIsNumber(Me.viewWork.Columns("Frequency"), True)
            Me.viewWork.Columns("PlannedDowntime").Visible = False ''.Caption = "Planned Downtime (Hours)"
            Untils.SetGridColumnIsNumber(Me.viewWork.Columns("PlannedDowntime"), True)
            Me.viewWork.Columns("EstWorkTime").Visible = False ''.Caption = "Est Work Time (Hours)"
            Untils.SetGridColumnIsNumber(Me.viewWork.Columns("EstWorkTime"), True)
            Me.viewWork.Columns("Cost").Visible = False ''.Caption = "Cost"
            Untils.SetGridColumnIsNumber(Me.viewWork.Columns("Cost"), True)
            Me.viewWork.Columns("Description").Visible = False
            Me.viewWork.Columns("MobileConfirm").Visible = False
            Me.viewWork.Columns("PathPictureAfter").Visible = False
            Me.viewWork.Columns("PathPicture").Visible = False
            Me.viewWork.Columns("EquipCode").Caption = "Equip Code"
            Me.viewWork.Columns("EquipLocation").Visible = False
            Me.viewWork.OptionsView.ShowAutoFilterRow = False
            Me.viewWork.OptionsView.EnableAppearanceOddRow = True
            Me.viewWork.OptionsView.EnableAppearanceEvenRow = True
            Me.viewWork.OptionsBehavior.ReadOnly = True
            Me.viewWork.OptionsView.NewItemRowPosition = NewItemRowPosition.None
            Me.viewWork.Columns("EquipCode").Group()
            Me.viewWork.Columns("PathPictureAfter").OptionsColumn.AllowMerge = DefaultBoolean.True
            Me.viewWork.OptionsView.AllowCellMerge = True
            Me.viewWork.ExpandAllGroups()
            Me.viewWork.BestFitColumns()
            Me.viewWork.BestFitColumns()
            AddHandler Me.viewWork.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListWorks()
        Try
            GlobalData.STRERROR = ""
            Dim workOrderNo As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            Me.tblWorks = PlantCtrl.GetListWODetail(FACTORY, workOrderNo, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.gridWork.DataSource = tblWorks
            Me.viewWork.BestFitColumns()
            Me.viewWork.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "Grid Item"
    Private Sub InitGridListItem()
        Try
            GetListItem()
            Me.viewItem.Columns("IdRow").Visible = False
            Me.viewItem.Columns("DocEntry").Visible = False
            Me.viewItem.Columns("AddWho").Visible = False
            Me.viewItem.Columns("AddDate").Visible = False
            Me.viewItem.Columns("EditWho").Visible = False
            Me.viewItem.Columns("EditDate").Visible = False
            Me.viewItem.Columns("DocType").Visible = False
            Me.viewItem.Columns("ItemCode").Caption = "Item Code (*)"
            Me.viewItem.Columns("ItemCode").OptionsColumn.ReadOnly = True
            Me.viewItem.Columns("ItemCode2").Caption = "Ref"
            Me.viewItem.Columns("ItemCode2").OptionsColumn.ReadOnly = True
            Me.viewItem.Columns("ItemName").Caption = "Item Name (*)"
            Me.viewItem.Columns("ItemName").OptionsColumn.ReadOnly = True
            Me.viewItem.Columns("ExtCode").Caption = "Ext Code"
            Me.viewItem.Columns("ExtCode").OptionsColumn.ReadOnly = True
            Me.viewItem.Columns("Unit").Caption = "Unit"
            Me.viewItem.Columns("Unit").OptionsColumn.ReadOnly = True
            Me.viewItem.Columns("Qty").Caption = "Qty (*)"
            Untils.SetGridColumnIsNumberOther(Me.viewItem.Columns("Qty"), True)
            Me.viewItem.Columns("SeriesNo").Visible = False
            Me.viewItem.Columns("UnitCost").Caption = "Unit Cost"
            Untils.SetGridColumnIsNumber(Me.viewItem.Columns("UnitCost"), False)
            Untils.SetGridColumnIsNumber(Me.viewItem.Columns("Total"), True)
            Me.viewItem.Columns("Total").Caption = "Total Cost"
            Me.viewItem.Columns("Description").Caption = "Remarks"
            Me.viewItem.Columns("Unit").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            Me.viewItem.OptionsBehavior.ReadOnly = True
            Me.viewItem.OptionsView.ShowAutoFilterRow = False
            Me.viewItem.OptionsView.EnableAppearanceOddRow = True
            Me.viewItem.OptionsView.EnableAppearanceEvenRow = True
            Me.viewItem.BestFitColumns()
            AddHandler Me.viewItem.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListItem()
        Try
            GlobalData.STRERROR = ""
            Dim workOrderNo As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            Me.tblItem = PlantCtrl.GetListItem(FACTORY, workOrderNo, GlobalData.CW_DOC_TYPE_WO, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.gridElement.DataSource = tblItem
            Me.viewItem.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "Grid Employee"
    Private Sub InitGridListEmployee()
        Try
            GetListEmployee()
            Me.viewEmployee.Columns("IdRow").Visible = False
            Me.viewEmployee.Columns("DocEntry").Visible = False
            Me.viewEmployee.Columns("AddWho").Visible = False
            Me.viewEmployee.Columns("AddDate").Visible = False
            Me.viewEmployee.Columns("EditWho").Visible = False
            Me.viewEmployee.Columns("EditDate").Visible = False
            Me.viewEmployee.Columns("Qty").Visible = False
            Me.viewEmployee.Columns("DocType").Visible = False
            Me.viewEmployee.Columns("EmployeeCode").Caption = "Full Name (*)"
            Me.viewEmployee.Columns("KeyPerson").Visible = False
            Me.viewEmployee.Columns("Description").Caption = "Remarks"
            Me.viewEmployee.Columns("EmployeeCode").ColumnEdit = CodeUnit.InitLookupEdit_Employee()
            Me.viewEmployee.OptionsBehavior.ReadOnly = True
            Me.viewEmployee.OptionsView.ShowAutoFilterRow = False
            Me.viewEmployee.OptionsView.EnableAppearanceOddRow = True
            Me.viewEmployee.OptionsView.EnableAppearanceEvenRow = True
            Me.viewEmployee.BestFitColumns()
            AddHandler Me.viewEmployee.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListEmployee()
        Try
            GlobalData.STRERROR = ""
            Dim workOrderNo As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            Me.tblEmployee = PlantCtrl.GetListEmployee(FACTORY, workOrderNo, GlobalData.CW_DOC_TYPE_WO, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            Me.gridEmployee.DataSource = tblEmployee

            Me.viewEmployee.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
#End Region

#Region "Spare Part"
    Private Sub InitGridSparePart()
        Try
            GetListElement()

            Me.bandedView.Columns("IdRow").Visible = False
            Me.bandedView.Columns("EquipID").Visible = False
            Me.bandedView.Columns("ParentItemCode").Visible = False
            Me.bandedView.Columns("StartDate").Visible = False
            Me.bandedView.Columns("EndDate").Visible = False
            Me.bandedView.Columns("Specification").Visible = False
            Me.bandedView.Columns("Alarm").Visible = False
            Me.bandedView.Columns("ItemCode").Caption = "Item Code (*)"
            Me.bandedView.Columns("ItemCode").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("ItemCode2").Caption = "Ref"
            Me.bandedView.Columns("ItemCode2").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("ItemName").Caption = "Item Name (*)"
            Me.bandedView.Columns("ItemName").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("ExtCode").Caption = "Ext Code"
            Me.bandedView.Columns("ExtCode").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("UOM").Caption = "Unit"
            Me.bandedView.Columns("UOM").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("Qty").Caption = "Qty (*)"
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("Qty"), True)
            Me.bandedView.Columns("SeriesNumber").Caption = "Series Number"
            Me.bandedView.Columns("LifeTime").Caption = "Life Time"
            Me.bandedView.Columns("Description").Caption = "Remarks"
            Me.bandedView.Columns("AddWho").Visible = False
            Me.bandedView.Columns("AddWho").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("AddDate").Visible = False
            Me.bandedView.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.bandedView.Columns("AddDate").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("EditWho").Visible = False
            Me.bandedView.Columns("EditWho").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("EditDate").Visible = False
            Me.bandedView.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.bandedView.Columns("EditDate").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("LastTotalTimeElement").Caption = "Last Total Time Element"
            Me.bandedView.Columns("LastToltalTimeEquipment").Caption = "Last Toltal Time Equipment"
            Me.bandedView.Columns("TotalTimeEquipment").Caption = "Total Time Equipment"
            Me.bandedView.Columns("WarningTime").Caption = "Warning Time"
            Me.bandedView.Columns("RemainTime").Caption = "Remain Time"
            Me.bandedView.Columns("RunTime").Caption = "Run Time"
            Me.bandedView.Columns("Location").Caption = "Location"
            Me.bandedView.Columns("TotalTimeEquipment").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("LastToltalTimeEquipment").Visible = False
            Me.bandedView.Columns("RemainTime").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("RunTime").OptionsColumn.ReadOnly = True
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("RemainTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("WarningTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("TotalTimeEquipment"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("LifeTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("RunTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("LastTotalTimeElement"), False)

            Me.bandedView.OptionsBehavior.ReadOnly = True
            Me.bandedView.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            FormatGridViewByConditional()
            Dim counterParts As Integer = 0
            For i As Integer = 0 To bandedView.DataRowCount - 1
                If Untils.Null2ZeroInt(bandedView.GetDataRow(i)("Alarm")) > 0 Then
                    counterParts += 1
                End If
            Next

            If counterParts > 0 Then
                If counterParts = 1 Then
                    xtpElement.Text = xtpElement.Text & "(" & counterParts & " part is warning)"
                Else
                    xtpElement.Text = xtpElement.Text & "(" & counterParts & " parts is warning)"
                End If

            End If
            Me.bandedView.OptionsBehavior.ReadOnly = True
            Me.bandedView.OptionsView.ShowAutoFilterRow = True
            Me.bandedView.OptionsView.EnableAppearanceOddRow = True
            Me.bandedView.OptionsView.EnableAppearanceEvenRow = True
            Me.bandedView.BestFitColumns()
            Me.bandedView.IndicatorWidth = 35
        Catch ex As Exception

        End Try
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub GetListElement()
        Try
            GlobalData.STRERROR = ""
            Me.ControlSparePart.DataSource = Nothing
            Me.ViewSparepart.Columns.Clear()
            bandedView = New BandedGridView
            Dim equipID As Integer = 0
            equipID = PlantCtrl.GetEquipIdByEquipCode(FACTORY, Untils.Null2Empty(txtEquipCode.EditValue), GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            tblElement = PlantCtrl.GetListElement(FACTORY, equipID, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            ControlSparePart.MainView = GetBandedGridViewNoPrice()

            ControlSparePart.DataSource = tblElement
            Me.bandedView.BestFitColumns()
            Me.bandedView.OptionsBehavior.ReadOnly = True
            bandedView.OptionsView.ShowFooter = True
            bandedView.OptionsView.ShowGroupPanel = False
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FormatGridViewByConditional()
        bandedView.FormatConditions.Clear()
        Dim lstColor As Color(,) = {{Color.SandyBrown, Color.Tomato}, {Color.Yellow, Color.GreenYellow}, {Color.Yellow, Color.Orange}}
        Dim cnStyle As New DevExpress.XtraGrid.StyleFormatCondition()
        cnStyle.ApplyToRow = True
        cnStyle.Appearance.Options.UseBackColor = True
        cnStyle.Appearance.Options.UseForeColor = True
        cnStyle.Appearance.BackColor = lstColor(0, 0)
        cnStyle.Appearance.BackColor2 = lstColor(0, 1)
        cnStyle.Appearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical
        cnStyle.Appearance.ForeColor = Color.DarkMagenta
        cnStyle.Condition = DevExpress.XtraGrid.FormatConditionEnum.Expression
        cnStyle.Expression = "Alarm=1"
        bandedView.FormatConditions.Add(cnStyle)

    End Sub
#Region "BandedGridView"
    Private Function GetBandedGridViewNoPrice() As BandedGridView
        Try
            Dim ListColumn As New List(Of String)
            Dim ListColumn2 As New List(Of String)
            Dim i As Integer = 0
            For Each column As DataColumn In tblElement.Columns
                If i < 8 Then
                    ListColumn.Add(column.ColumnName)
                Else
                    ListColumn2.Add(column.ColumnName)
                End If
                i += 1
            Next
            SetGridBand(bandedView, "Item information", ListColumn.ToArray)
            SetGridBand(bandedView, "Time (hour)", ListColumn2.ToArray)
        Catch ex As Exception

        End Try

        Return bandedView
    End Function

    Private Sub SetGridBand(ByVal bandedView As BandedGridView, ByVal gridBandCaption As String, ByVal columnNames As String())
        Dim gridBand = New GridBand()
        gridBand.Caption = gridBandCaption
        gridBand.AppearanceHeader.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold)
        gridBand.AppearanceHeader.Options.UseFont = True
        gridBand.AppearanceHeader.Options.UseTextOptions = True
        gridBand.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center
        Dim nrOfColumns As Integer = columnNames.Length
        Dim bandedColumns As BandedGridColumn() = New BandedGridColumn(nrOfColumns - 1) {}
        For i As Integer = 0 To nrOfColumns - 1
            bandedColumns(i) = CType(bandedView.Columns.AddField(columnNames(i)), BandedGridColumn)
            bandedColumns(i).OwnerBand = gridBand
            bandedColumns(i).Visible = True
        Next
    End Sub
#End Region
#End Region

#Region "Grid Loto "
    Private Sub InitGridLoto()
        Try
            GetlistLoto()
            Me.ViewLoto.Columns("IdRow").Visible = False
            Me.ViewLoto.Columns("EquipCode").Caption = "Equip Code"
            Me.ViewLoto.Columns("DocType").Visible = False
            Me.ViewLoto.Columns("EquipId").Visible = False
            Me.ViewLoto.Columns("LOTO1").Visible = False
            Me.ViewLoto.Columns("LOTO2").Visible = False
            Me.ViewLoto.Columns("LOTO3").Visible = False
            Me.ViewLoto.Columns("LOTO4").Visible = False
            Me.ViewLoto.Columns("LOTO5").Visible = False
            Me.ViewLoto.Columns("Description").Caption = "Remarks"
            Me.ViewLoto.Columns("AddWho").Visible = False
            Me.ViewLoto.Columns("AddWho").OptionsColumn.ReadOnly = True
            Me.ViewLoto.Columns("AddDate").Visible = False
            Me.ViewLoto.Columns("AddDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.ViewLoto.Columns("AddDate").OptionsColumn.ReadOnly = True
            Me.ViewLoto.Columns("EditWho").Visible = False
            Me.ViewLoto.Columns("EditWho").OptionsColumn.ReadOnly = True
            Me.ViewLoto.Columns("EditDate").Visible = False
            Me.ViewLoto.Columns("EditDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.ViewLoto.Columns("EditDate").OptionsColumn.ReadOnly = True
            Me.ViewLoto.Columns("DocEntry").Caption = "Work Order"
            Me.ViewLoto.Columns("LOTO_LockBy").Caption = "Locked By"
            Me.ViewLoto.Columns("LOTO_LockDate").Caption = "Locked Date"
            Me.ViewLoto.Columns("LOTO_UnlockBy").Caption = "UnLocked By"
            Me.ViewLoto.Columns("LOTO_UnlockDate").Caption = "UnLocked Date"
            Dim tblEmployeeBy As New DataTable
            tblEmployeeBy = EmployeeCtrl.GetList(FACTORY, GlobalData.STRERROR)
            Me.ViewLoto.Columns("LOTO_LockBy").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee(tblEmployeeBy, "")
            Me.ViewLoto.Columns("LOTO_UnlockBy").ColumnEdit = CodeUnit.InitItemLookupEdit_Employee(tblEmployeeBy, "")
            Me.ViewLoto.Columns("LOTO_LockDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.ViewLoto.Columns("LOTO_UnlockDate").ColumnEdit = Untils.SetGridColumnDateTimeEdit()
            Me.ViewLoto.OptionsView.ShowAutoFilterRow = False
            Me.ViewLoto.OptionsView.EnableAppearanceOddRow = True
            Me.ViewLoto.OptionsView.EnableAppearanceEvenRow = True
            Me.ViewLoto.OptionsBehavior.ReadOnly = True
            Me.ViewLoto.BestFitColumns()

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetlistLoto()
        Try
            GlobalData.STRERROR = ""
            Dim DocEntry As Integer = 0

            tblLoto = PlantCtrl.GetlistLotoByDocEntry(FACTORY, Untils.Null2ZeroInt(txtWorkOrderNo.EditValue), "WO", GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            Me.ControlLoto.DataSource = tblLoto
            Me.ViewLoto.BestFitColumns()
            Me.ViewLoto.OptionsBehavior.ReadOnly = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dtpEndDate_EditValueChanged(sender As Object, e As EventArgs) Handles dtpEndDate.EditValueChanged
        Try
            Dim tt As Long = DateDiff(DateInterval.Minute, Convert.ToDateTime(dtpStartDate.EditValue), Convert.ToDateTime(dtpEndDate.EditValue))
            If dtpEndDate.EditValue Is Nothing Then Exit Sub
            Dim ts As TimeSpan = New TimeSpan(0, Untils.Null2ZeroInt(tt), 0)
            txtTimeCompleted.EditValue = ts
            txtDowntime.EditValue = ts
        Catch ex As Exception

        End Try
    End Sub

    Private Sub viewWork_FocusedRowChanged(sender As Object, e As Views.Base.FocusedRowChangedEventArgs) Handles viewWork.FocusedRowChanged
        If viewWork.DataRowCount > 0 Then
            If viewWork.FocusedRowHandle >= 0 Then
                Me.txtEquipCode.Text = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("EquipCode"))
                Me.txtEquipName.Text = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("EquipName"))
                Me.txtEquipLocation.Text = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("EquipLocation"))
                pathEquipPicture = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("PathPicture"))
                If pathEquipPicture <> "" Then
                    Try
                        If System.IO.File.Exists(pathEquipPicture) = True Then
                            Me.pctImage.Image = Image.FromFile(pathEquipPicture)
                        End If
                    Catch ex As Exception
                    End Try
                End If
                If pathEquipPicture = "" Then
                    Me.pctImage.Image = Nothing
                End If
                Me.pctImage.Tag = pathEquipPicture

                pathAfterPic = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("PathPictureAfter"))

                If pathAfterPic <> "" Then
                    If pathAfterPic <> "" Then
                        Try
                            If System.IO.File.Exists(pathAfterPic) = True Then
                                Me.PicAfter.Image = Image.FromFile(pathAfterPic)
                            End If
                        Catch ex As Exception
                        End Try
                    End If
                Else
                    Me.PicAfter.Image = Nothing
                End If

                PicAfter.Tag = PicAfter
                InitGridSparePart()
            End If
        End If
    End Sub

    Private Sub viewWork_Click(sender As Object, e As EventArgs) Handles viewWork.Click
        viewWork_FocusedRowChanged(Nothing, Nothing)
    End Sub

    Private Sub btnViewImage_Click(sender As Object, e As EventArgs)
        Try
            Dim pathEquipPicture As String = Untils.Null2Empty(viewWork.GetFocusedRowCellValue("PathPictureAfter"))
            If pathEquipPicture = "" Then Exit Sub
            frmZoomPicture.pathEquipPicture = pathEquipPicture
            Dim frm As New frmZoomPicture
            frm.StartPosition = FormStartPosition.CenterParent
            frm.ShowDialog()
        Catch ex As Exception

        End Try

    End Sub

    Private Sub PicAfter_DoubleClick(sender As Object, e As EventArgs) Handles PicAfter.DoubleClick
        If pathAfterPic = "" Then Exit Sub
        frmZoomPicture.pathEquipPicture = pathAfterPic
        Dim frm As New frmZoomPicture
        frm.StartPosition = FormStartPosition.CenterParent
        frm.ShowDialog()
    End Sub

    Private Sub pctImage_Click(sender As Object, e As EventArgs) Handles pctImage.DoubleClick
        If pathEquipPicture = "" Then Exit Sub
        frmZoomPicture.pathEquipPicture = pathEquipPicture
        Dim frm As New frmZoomPicture
        frm.StartPosition = FormStartPosition.CenterParent
        frm.ShowDialog()
    End Sub

    Private Sub pctSignature_Click(sender As Object, e As EventArgs) Handles pctSignature.DoubleClick
        If pathPathSign = "" Then Exit Sub
        frmZoomPicture.pathEquipPicture = pathPathSign
        Dim frm As New frmZoomPicture
        frm.StartPosition = FormStartPosition.CenterParent
        frm.ShowDialog()
    End Sub

    Private Sub OnDeleteRowLoto(ByVal sender As Object, ByVal e As EventArgs)
        Try
            If Me.ViewLoto.FocusedRowHandle < 0 Then Return
            Me.ViewLoto.DeleteSelectedRows()
            Me.ViewLoto.RefreshData()
            Me.tblLoto.AcceptChanges()
            Me.ViewLoto.BestFitColumns()
        Catch ex As Exception

        End Try
    End Sub
#End Region
End Class