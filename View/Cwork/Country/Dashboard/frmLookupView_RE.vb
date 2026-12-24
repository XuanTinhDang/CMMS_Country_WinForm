Imports DevExpress.XtraEditors.Repository
Imports Controller
Imports System.Net
Imports DevExpress.XtraGrid.Views.BandedGrid

Public Class frmLookupView_RE

    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared OUTPUT_RESULT As Boolean
    Public Check As Boolean = False
    Public Shared FACTORY As String = ""
    Public Shared WorkOrderNo As Integer
    Dim bandedView As BandedGridView
    Dim tblItem As New DataTable
    Dim tblEmployee As New DataTable
    Dim pathEquipPicture As String = ""
    Dim Exported As Integer = 0
    Dim pathEquipPictureAfter As String = ""
    Dim pathSignature As String = ""
    Dim tblElement As DataTable
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub

    Private Sub InitForm()
        Try

            Untils.ShowWaitDialog(Me, "Loading...")
            WorkOrderNo = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            INPUT_DATA_ROW = PlantCtrl.GetListTicketByWO(FACTORY, WorkOrderNo, GlobalData.STRERROR)

            CodeUnit.InitDateTimeEdit(dtpPostingDate, Convert.ToDateTime(INPUT_DATA_ROW("PostingDate")), False)

            If INPUT_DATA_ROW("StartDate") IsNot DBNull.Value Then
                CodeUnit.InitDateTimeEdit(dtpStartDate, Convert.ToDateTime(INPUT_DATA_ROW("StartDate")), True)
            Else
                CodeUnit.InitDateTimeEdit(dtpStartDate, Now, True)
            End If
            If INPUT_DATA_ROW("EstDueDate") IsNot DBNull.Value Then
                CodeUnit.InitDateTimeEdit(dtpEstDueDate, Convert.ToDateTime(INPUT_DATA_ROW("EstDueDate")), True)
            Else
                CodeUnit.InitDateTimeEdit(dtpEstDueDate, Nothing, True)
            End If

            If INPUT_DATA_ROW("EndDate") IsNot DBNull.Value Then
                CodeUnit.InitDateTimeEdit(dtpEndDate, Convert.ToDateTime(INPUT_DATA_ROW("EndDate")), True)
            Else
                CodeUnit.InitDateTimeEdit(dtpEndDate, Nothing, True)
            End If

            If INPUT_DATA_ROW("StartDate") IsNot DBNull.Value And INPUT_DATA_ROW("EndDate") IsNot DBNull.Value Then
                Dim tt As Long = DateDiff(DateInterval.Minute, Convert.ToDateTime(INPUT_DATA_ROW("StartDate")), Convert.ToDateTime(INPUT_DATA_ROW("EndDate")))
                Dim ts1 As TimeSpan = New TimeSpan(0, Untils.Null2ZeroInt(tt), 0)
                txtTimeCompleted.EditValue = ts1
            End If


            Dim downtime As Decimal = Untils.Null2Zero(INPUT_DATA_ROW("Downtime"))
            Dim ts As TimeSpan = New TimeSpan(0, Untils.Null2ZeroInt(downtime), 0)
            txtDowntime.EditValue = ts
            'Me.txtTimeCompleted.Text = Untils.Null2Empty(INPUT_DATA_ROW("TimeCompleted"))
            Me.txtRequestID.Text = Untils.Null2Empty(INPUT_DATA_ROW("WorkOrderNo"))
            Dim EquipCode As String = PlantCtrl.GetEquipCodeByEquipId(FACTORY, Untils.Null2Empty(INPUT_DATA_ROW("EquipId")), GlobalData.STRERROR)
            Me.txtEquipCode.Text = EquipCode
            Me.txtEquipName.Text = Untils.Null2Empty(INPUT_DATA_ROW("EquipName"))
            Me.txtEquipLocation.Text = Untils.Null2Empty(INPUT_DATA_ROW("EquipLocation"))
            Me.txtDescription.Text = Untils.Null2Empty(INPUT_DATA_ROW("Description"))
            Me.txtCost.EditValue = Untils.Null2Zero(INPUT_DATA_ROW("Cost"))
            imgCmbCCRRemarks.EditValue = CType(Untils.Null2ZeroInt(INPUT_DATA_ROW("CCRConfirm")), Short)
            Me.txtCCRComment.Text = Untils.Null2Empty(INPUT_DATA_ROW("MobileComment"))
            Dim tblStatus As New DataTable
            tblStatus = CWStatusCtrl.GetListStatus_Ticket(GlobalData.STRERROR)
            Me.cmbStatus.Properties.DataSource = tblStatus
            cmbStatus.Properties.NullText = ""
            Me.cmbStatus.Properties.ValueMember = "Code"
            Me.cmbStatus.Properties.DisplayMember = "Name"
            Me.cmbStatus.Properties.ShowHeader = False
            Me.cmbStatus.Properties.ForceInitialize()
            Me.cmbStatus.Properties.PopulateColumns()
            Me.cmbStatus.Properties.Columns("Code").Visible = False
            Me.cmbStatus.EditValue = Untils.Null2ZeroInt(INPUT_DATA_ROW("Status"))

            Dim tblEmployee As New DataTable
            tblEmployee = EmployeeCtrl.GetList(FACTORY, GlobalData.STRERROR)
            Me.cmbRequestor.Properties.DataSource = tblEmployee
            cmbRequestor.Properties.NullText = ""
            Me.cmbRequestor.Properties.ValueMember = "Code"
            Me.cmbRequestor.Properties.DisplayMember = "FullName"
            Me.cmbRequestor.Properties.ShowHeader = False
            Me.cmbRequestor.Properties.ForceInitialize()
            Me.cmbRequestor.Properties.PopulateColumns()
            Me.cmbRequestor.Properties.Columns("Code").Visible = False
            Me.cmbRequestor.EditValue = Untils.Null2Empty(INPUT_DATA_ROW("Requestor"))
            Me.txtRootCase.Text = Untils.Null2Empty(INPUT_DATA_ROW("RootCase"))
            Me.txtSolution.Text = Untils.Null2Empty(INPUT_DATA_ROW("Solution"))
            imgCmbPriority.EditValue = CType(Untils.Null2ZeroInt(INPUT_DATA_ROW("Priority")), Short)
            If Untils.Null2ZeroInt(INPUT_DATA_ROW("MobileConfirm")) = 0 Then
                CheckEdit1.Checked = True
            Else
                CheckEdit1.Checked = False
            End If
            imgCmbRemarks.EditValue = CType(Untils.Null2Empty(INPUT_DATA_ROW("Comments")), String)
            If Untils.Null2Empty(INPUT_DATA_ROW("PathPicture")) <> Nothing Then
                pathEquipPicture = Untils.Null2Empty(INPUT_DATA_ROW("PathPicture"))
            End If
            If pathEquipPicture <> "" Then
                Try
                    If pathEquipPicture.Substring(0, 4).ToUpper <> "HTTP" Then
                        If System.IO.File.Exists(pathEquipPicture) = True Then
                            Me.pctImage.Image = Image.FromFile(pathEquipPicture)
                        End If
                    Else
                        Dim obj As Image = Image.FromStream(WebRequest.Create(pathEquipPicture).GetResponse().GetResponseStream)
                        Me.pctImage.Image = obj
                    End If
                Catch ex As Exception
                End Try
            End If
            Me.pctImage.Tag = pathEquipPicture

            OUTPUT_RESULT = False
            InitGridListItem()
            InitGridListEmployee()
            'InitGridSparePart()
            InitGridLoto()
            InitGridSparePartBandedGridView()
            Exported = Untils.Null2ZeroInt(INPUT_DATA_ROW("Exported"))

            Dim StopEquipment As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("StopEquipment"))
            If StopEquipment = 1 Then
                chkStopEquipment.Checked = True
            Else
                chkStopEquipment.Checked = False
            End If
            'If GlobalData.LANGUAGE = "VN" Then
            If Untils.Null2Empty(INPUT_DATA_ROW("PathPictureFixed")) <> Nothing Then
                pathEquipPictureAfter = Untils.Null2Empty(INPUT_DATA_ROW("PathPictureFixed"))
            End If
            If pathEquipPictureAfter <> "" Then
                Try
                    If pathEquipPictureAfter.Substring(0, 4).ToUpper <> "HTTP" Then
                        If System.IO.File.Exists(pathEquipPictureAfter) = True Then
                            Me.PicAfter.Image = Image.FromFile(pathEquipPictureAfter)
                        End If
                    Else
                        Dim obj As Image = Image.FromStream(WebRequest.Create(pathEquipPictureAfter).GetResponse().GetResponseStream)
                        Me.PicAfter.Image = obj
                    End If
                Catch ex As Exception
                End Try
            End If
            If Untils.Null2Empty(INPUT_DATA_ROW("PathSign")) <> Nothing Then
                pathSignature = Untils.Null2Empty(INPUT_DATA_ROW("PathSign"))
            End If
            If pathSignature <> "" Then
                Try
                    If pathSignature.Substring(0, 4).ToUpper <> "HTTP" Then
                        If System.IO.File.Exists(pathSignature) = True Then
                            Me.PicSignature.Image = Image.FromFile(pathSignature)
                        End If
                    Else
                        Dim obj As Image = Image.FromStream(WebRequest.Create(pathSignature).GetResponse().GetResponseStream)
                        Me.PicSignature.Image = obj
                    End If
                Catch ex As Exception
                End Try
            End If
            Untils.ChangeLanguage(Me)
            ' End If
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()

        End Try
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        OUTPUT_RESULT = True
        Me.Close()
    End Sub


    Private Sub btnBrowsePicture_Click(sender As Object, e As EventArgs)
        Try
            Dim listFileSelected As New List(Of String)

            Dim filterFile As String = "JPEGs|*.jpg|PNG|*.png|GIFs|*.gif|Bitmaps|*.bmp|All Files|*.*"

            Untils.ShowDialogSelectFiles(listFileSelected, filterFile, False)

            If listFileSelected.Count <= 0 Then Return
            Dim fileName As String = listFileSelected(0)

            Me.PicAfter.Image = Image.FromFile(fileName)
            PicAfter.Tag = fileName


        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClearPicture_Click(sender As Object, e As EventArgs)
        Try
            Me.PicAfter.Image = Nothing
            PicAfter.Tag = ""
        Catch ex As Exception

        End Try
    End Sub


#Region "Grid Item"
    Private Sub InitGridListItem()
        Try
            GetListItem()
            Me.viewElement.Columns("IdRow").Visible = False
            Me.viewElement.Columns("DocEntry").Visible = False
            Me.viewElement.Columns("AddWho").Visible = False
            Me.viewElement.Columns("AddDate").Visible = False
            Me.viewElement.Columns("EditWho").Visible = False
            Me.viewElement.Columns("EditDate").Visible = False
            Me.viewElement.Columns("DocType").Visible = False
            Me.viewElement.Columns("ItemCode").Caption = "Item Code (*)"
            Me.viewElement.Columns("ItemCode").OptionsColumn.ReadOnly = True
            Me.viewElement.Columns("ItemCode2").Caption = "Ref"
            Me.viewElement.Columns("ItemCode2").OptionsColumn.ReadOnly = True
            Me.viewElement.Columns("ItemName").Caption = "Item Name (*)"
            Me.viewElement.Columns("ItemName").OptionsColumn.ReadOnly = True
            Me.viewElement.Columns("ExtCode").Caption = "Ext Code"
            Me.viewElement.Columns("ExtCode").OptionsColumn.ReadOnly = True
            Me.viewElement.Columns("Unit").Caption = "Unit"
            Me.viewElement.Columns("Unit").OptionsColumn.ReadOnly = True
            Me.viewElement.Columns("Qty").Caption = "Qty (*)"
            Untils.SetGridColumnIsNumberOther(Me.viewElement.Columns("Qty"), True)
            Me.viewElement.Columns("SeriesNo").Caption = "Series Number"
            Me.viewElement.Columns("UnitCost").Caption = "Unit Cost"
            Untils.SetGridColumnIsNumber(Me.viewElement.Columns("UnitCost"), False)
            Untils.SetGridColumnIsNumber(Me.viewElement.Columns("Total"), True)
            Me.viewElement.Columns("Total").Caption = "Total Cost"
            Me.viewElement.Columns("Description").Caption = "Remarks"
            Me.viewElement.Columns("Unit").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            Me.viewElement.OptionsView.ShowAutoFilterRow = False
            Me.viewElement.OptionsView.EnableAppearanceOddRow = True
            Me.viewElement.OptionsView.EnableAppearanceEvenRow = True
            Me.viewElement.OptionsBehavior.ReadOnly = True
            Me.viewElement.BestFitColumns()
            AddHandler Me.viewElement.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListItem()
        Try
            GlobalData.STRERROR = ""
            Dim WorkOrderNo As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            Me.tblItem = PlantCtrl.GetListItem(FACTORY, WorkOrderNo, GlobalData.CW_DOC_TYPE_REQUEST, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If
            Me.gridElement.DataSource = tblItem
            Me.viewElement.BestFitColumns()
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
            Dim repCheckEdit As New RepositoryItemCheckEdit
            repCheckEdit.ValueChecked = 1
            repCheckEdit.ValueUnchecked = 0
            Me.viewEmployee.Columns("KeyPerson").ColumnEdit = repCheckEdit
            Me.viewEmployee.Columns("EmployeeCode").ColumnEdit = CodeUnit.InitLookupEdit_Employee()
            Me.viewEmployee.OptionsView.ShowAutoFilterRow = False
            Me.viewEmployee.OptionsView.EnableAppearanceOddRow = True
            Me.viewEmployee.OptionsView.EnableAppearanceEvenRow = True
            Me.viewEmployee.OptionsBehavior.ReadOnly = True
            Me.viewEmployee.BestFitColumns()
            AddHandler Me.viewEmployee.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListEmployee()
        Try
            GlobalData.STRERROR = ""
            Dim docEntry As Integer = Untils.Null2ZeroInt(INPUT_DATA_ROW("WorkOrderNo"))
            Me.tblEmployee = PlantCtrl.GetListEmployee(FACTORY, docEntry, GlobalData.CW_DOC_TYPE_REQUEST, GlobalData.STRERROR)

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

    Private Sub InitGridSparePartBandedGridView()
        Try
            GetListElement()

            Me.bandedView.Columns("IdRow").Visible = False
            Me.bandedView.Columns("EquipID").Visible = False
            Me.bandedView.Columns("ParentItemCode").Visible = False
            Me.bandedView.Columns("StartDate").Visible = False
            Me.bandedView.Columns("EndDate").Visible = False
            Me.bandedView.Columns("Specification").Visible = False
            Me.bandedView.Columns("Alarm").Visible = False
            Me.bandedView.Columns("AddWho").Visible = False
            Me.bandedView.Columns("AddDate").Visible = False
            Me.bandedView.Columns("EditWho").Visible = False
            Me.bandedView.Columns("EditDate").Visible = False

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
            Me.bandedView.Columns("TotalTimeEquipment").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("LastToltalTimeEquipment").Visible = False
            Me.bandedView.Columns("RemainTime").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("RunTime").OptionsColumn.ReadOnly = True
            Me.bandedView.Columns("LastTotalTimeElement").Caption = "Last Total Time Element"
            Me.bandedView.Columns("LastToltalTimeEquipment").Caption = "Last Toltal Time Equipment"
            Me.bandedView.Columns("TotalTimeEquipment").Caption = "Total Time Equipment"
            Me.bandedView.Columns("WarningTime").Caption = "Warning Time"
            Me.bandedView.Columns("RemainTime").Caption = "Remain Time"
            Me.bandedView.Columns("RunTime").Caption = "Run Time"
            Me.bandedView.Columns("Location").Caption = "Location"
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("RemainTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("WarningTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("TotalTimeEquipment"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("LifeTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("RunTime"), False)
            Untils.SetGridColumnIsNumber(Me.bandedView.Columns("LastTotalTimeElement"), False)
            Me.bandedView.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            Me.bandedView.OptionsView.ShowAutoFilterRow = True
            Me.bandedView.OptionsView.EnableAppearanceOddRow = True
            Me.bandedView.OptionsView.EnableAppearanceEvenRow = True
            Me.bandedView.OptionsBehavior.ReadOnly = True
            Me.bandedView.BestFitColumns()
            bandedView.IndicatorWidth = 35
            FormatGridViewByConditional()
            Dim counterParts As Integer = 0
            For i As Integer = 0 To bandedView.DataRowCount - 1
                If Untils.Null2ZeroInt(bandedView.GetDataRow(i)("Alarm")) > 0 Then
                    counterParts += 1
                End If
            Next
            If counterParts > 0 Then
                If counterParts = 1 Then
                    xtpPartList.Text = xtpPartList.Text & "(" & counterParts & " part is warning)"
                Else
                    xtpPartList.Text = xtpPartList.Text & "(" & counterParts & " parts is warning)"
                End If

            End If

        Catch ex As Exception

        End Try
    End Sub

    Private Sub GetListElement()
        Try
            GlobalData.STRERROR = ""
            Me.ControlSparePart.DataSource = Nothing
            Me.ViewSparepart.Columns.Clear()
            bandedView = New BandedGridView

            Dim equipID As Integer = 0

            equipID = Untils.Null2ZeroInt(INPUT_DATA_ROW("EquipID"))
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
        ViewSparepart.FormatConditions.Clear()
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
        ViewSparepart.FormatConditions.Add(cnStyle)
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
            Dim linkEdit As New RepositoryItemHyperLinkEdit
            Me.ViewLoto.Columns("EquipCode").ColumnEdit = linkEdit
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
            tblEmployeeBy = EmployeeCtrl.GetList(GlobalData.STRERROR)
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
            Dim tblLoto As DataTable
            tblLoto = PlantCtrl.GetlistLotoByDocEntry(FACTORY, Untils.Null2ZeroInt(txtRequestID.EditValue), Untils.Null2Empty(INPUT_DATA_ROW("DocumentType")), GlobalData.STRERROR)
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

#End Region

    Private Sub dtpEndDate_EditValueChanged(sender As Object, e As EventArgs) Handles dtpEndDate.EditValueChanged
        Try
            Dim tt As Long = DateDiff(DateInterval.Minute, Convert.ToDateTime(dtpStartDate.EditValue), Convert.ToDateTime(dtpEndDate.EditValue))
            If dtpEndDate.Text <> "" Then
                Dim ts As TimeSpan = New TimeSpan(0, Untils.Null2ZeroInt(tt), 0)
                txtTimeCompleted.EditValue = ts
                txtDowntime.EditValue = ts
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dtpStartDate_EditValueChanged(sender As Object, e As EventArgs) Handles dtpStartDate.EditValueChanged
        Try
            Dim tt As Long = DateDiff(DateInterval.Minute, Convert.ToDateTime(dtpStartDate.EditValue), Convert.ToDateTime(dtpEndDate.EditValue))
            If dtpStartDate.Text <> "" And dtpEndDate.Text <> "" Then
                Dim ts As TimeSpan = New TimeSpan(0, Untils.Null2ZeroInt(tt), 0)
                txtTimeCompleted.EditValue = ts
                txtDowntime.EditValue = ts
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PicAfter_DoubleClick(sender As Object, e As EventArgs) Handles PicAfter.DoubleClick
        Try
            If pathEquipPictureAfter = "" Then Exit Sub
            frmZoomPicture.pathEquipPicture = pathEquipPictureAfter
            Dim frm As New frmZoomPicture
            frm.StartPosition = FormStartPosition.CenterParent
            frm.ShowDialog()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub PicSignature_DoubleClick(sender As Object, e As EventArgs) Handles PicSignature.DoubleClick
        Try
            If pathSignature = "" Then Exit Sub
            frmZoomPicture.pathEquipPicture = pathSignature
            Dim frm As New frmZoomPicture
            frm.StartPosition = FormStartPosition.CenterParent
            frm.ShowDialog()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub pctImage_DoubleClick(sender As Object, e As EventArgs) Handles pctImage.DoubleClick
        Try
            If pathEquipPicture = "" Then Exit Sub
            frmZoomPicture.pathEquipPicture = pathEquipPicture
            Dim frm As New frmZoomPicture
            frm.StartPosition = FormStartPosition.CenterParent
            frm.ShowDialog()
        Catch ex As Exception

        End Try
    End Sub
End Class