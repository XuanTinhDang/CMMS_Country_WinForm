Imports Controller
Imports coreBase
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.BandedGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraPrinting
Imports DevExpress.XtraPrintingLinks
Imports Spire.Xls
Imports System.Data
Public Class FrmSynDataInventory
    Dim tblSource As New DataTable
    Dim bandedView As BandedGridView
    Sub New()
        InitializeComponent()
        InitForm()
    End Sub

    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            InitGrid()
            InitFilter()
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub

    Private Sub InitGrid()
        Try
            GlobalData.STRERROR = ""

            Me.tblSource = New System.Data.DataTable()
            Me.GetData()

            Me.bandedView.Columns("ItemNo").Caption = "Item Code"
            Me.bandedView.Columns("Code2").Caption = "Ref Code"
            Me.bandedView.Columns("ItemName").Caption = "Item Name"
            Me.bandedView.Columns("ExtCode").Caption = "Ext Code"
            Me.bandedView.Columns("UOM").Caption = "Unit"
            Me.bandedView.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()

            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("RemainTime"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("WarningTime"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("TotalTimeEquipment"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("LifeTime"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("RunTime"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("LastTotalTimeElement"), False)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub

    Private Sub GetData()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            tblSource.Rows.Clear()
            Dim itemNo As String = Me.txtFFItemNo.Text.Trim()
            Dim itemNo2 As String = Me.txtFFItemCode2.Text.Trim
            Dim itemName As String = Me.txtFFItemName.Text
            Me.controlSparePart.DataSource = Nothing
            Me.viewSparePart.Columns.Clear()
            bandedView = New BandedGridView

            Dim TotalQty As Decimal = 0
            Dim totalValue As Decimal = 0
            If chkByMoneyValue.Checked = False Then
                tblSource = WMSStockCtrl.ReportGeneralStock(Now, Now, itemNo, itemNo2, "", itemName, GlobalData.STRERROR)
                controlSparePart.MainView = GetBandedGridViewNoPrice()
                Me.controlSparePart.DataSource = Me.tblSource
                Me.bandedView.BestFitColumns()
            Else
                tblSource = WMSStockCtrl.ReportGeneralStock_Value(Now, Now, itemNo, itemNo2, "", itemName, GlobalData.STRERROR)
                controlSparePart.MainView = GetBandedGridView()
                Me.controlSparePart.DataSource = Me.tblSource
            End If

            Me.bandedView.Columns("UOM").ColumnEdit = CodeUnit.InitItemLookupEdit_UOM()
            Me.bandedView.IndicatorWidth = 35
            Me.bandedView.OptionsView.ShowGroupPanel = False
            Me.bandedView.OptionsView.ShowFooter = True
            Me.bandedView.OptionsBehavior.ReadOnly = True
            Me.bandedView.OptionsView.RowAutoHeight = False
            AddHandler Me.bandedView.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            Untils.ChangeLanguage(Me)
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try

    End Sub

#Region "Filter Data"
    Private Sub InitFilter()
        Try
            AddHandler Me.txtFFItemNo.KeyDown, AddressOf FilterData_KeyDown
            AddHandler Me.txtFFItemCode2.KeyDown, AddressOf FilterData_KeyDown
            AddHandler Me.txtFFItemName.KeyDown, AddressOf FilterData_KeyDown
        Catch ex As Exception

        End Try
    End Sub

    Private Sub FilterData_KeyDown(sender As Object, e As KeyEventArgs)
        Try
            If e.KeyCode = Keys.Enter Then
                Me.SearchData()
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub SearchData()
        Try
            controlSparePart.DataSource = Nothing
            viewSparePart.Columns.Clear()
            Me.tblSource.Rows.Clear()
            Me.GetData()
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        End Try
    End Sub
#End Region

#Region "Button Event"
    Private Sub btnExcel_Click(sender As Object, e As EventArgs) Handles btnExcel.Click
        Try
            Dim tblFactories As DataTable = CWFactoryCtrl.GetListFactory(GlobalData.STRERROR)
            If chkExportAll.Checked = False Then
                Untils.ExportData(Me.viewSparePart, "Inventory_general", 1)
                Untils.ExportData(Me.GridView1, String.Format("Stock {0} {1} {2}", tblFactories.Rows(0)("Code"), Now.ToString("MMMM"), Now.Year), 1)
                Untils.ExportData(Me.GridView2, String.Format("Stock {0} {1} {2}", tblFactories.Rows(1)("Code"), Now.ToString("MMMM"), Now.Year), 1)
                Untils.ExportData(Me.GridView3, String.Format("Stock {0} {1} {2}", tblFactories.Rows(2)("Code"), Now.ToString("MMMM"), Now.Year), 1)
                'Untils.ExportData(Me.GridView4, String.Format("Stock {0} {1} {2}", tblFactories.Rows(3)("Code"), Now.ToString("MMMM"), Now.Year), 1)
                'Untils.ExportData(Me.GridView5, String.Format("Stock {0} {1} {2}", tblFactories.Rows(4)("Code"), Now.ToString("MMMM"), Now.Year), 1)
                'Untils.ExportData(Me.GridView6, String.Format("Stock {0} {1} {2}", tblFactories.Rows(5)("Code"), Now.ToString("MMMM"), Now.Year), 1)
            Else

                Dim tblPlant As New DataSet

                If tblFactories.Rows.Count > 0 Then
                    Try
                        For i As Integer = 0 To tblFactories.Rows.Count - 1

                            Dim PlantId As String = Untils.Null2Empty(tblFactories.Rows(i)("Code"))
                            Untils.ShowWaitDialog(Me, "Load data " & tblFactories.Rows(i)("Name").ToString)
                            Dim gridControl As New GridControl()
                            Dim gridView As New GridView(gridControl)
                            GlobalData.STRERROR = ""

                            Dim tbl As DataTable = WMSStockCtrl.ReportPlantStock(PlantId, "", "", "", "", GlobalData.STRERROR)

                            If GlobalData.STRERROR <> "" Then
                                Untils.ShowMessageBox(GlobalData.STRERROR)
                                Continue For
                            End If
                            tbl.TableName = String.Format("Stock {0} {1} {2}", PlantId, Now.ToString("MMMM"), Now.Year)
                            Dim copytable As New DataTable
                            copytable = tbl.Copy
                            tblPlant.Tables.Add(copytable)
                            Select Case i
                                Case 0
                                    GridControl1.DataSource = copytable
                                    GridView1.Tag = tbl.TableName
                                    GridView1.PopulateColumns()
                                    GridView1.OptionsView.ColumnAutoWidth = False
                                    GridView1.BestFitColumns()
                                    GridView1.OptionsPrint.AutoWidth = False
                                Case 1
                                    GridControl2.DataSource = copytable
                                    GridView2.Tag = tbl.TableName
                                    GridView2.PopulateColumns()
                                    GridView2.OptionsView.ColumnAutoWidth = False
                                    GridView2.BestFitColumns()
                                    GridView2.OptionsPrint.AutoWidth = False
                                Case 2
                                    GridControl3.DataSource = copytable
                                    GridView3.Tag = tbl.TableName
                                    GridView3.PopulateColumns()
                                    GridView3.OptionsView.ColumnAutoWidth = False
                                    GridView3.BestFitColumns()
                                    GridView3.OptionsPrint.AutoWidth = False
                                    'Case 3
                                    '    GridControl4.DataSource = copytable
                                    '    GridView4.Tag = tbl.TableName
                                    '    GridView4.PopulateColumns()
                                    '    GridView4.OptionsView.ColumnAutoWidth = False
                                    '    GridView4.BestFitColumns()
                                    '    GridView4.OptionsPrint.AutoWidth = False
                                    'Case 4
                                    '    GridControl5.DataSource = copytable
                                    '    GridView5.Tag = tbl.TableName
                                    '    GridView5.PopulateColumns()
                                    '    GridView5.OptionsView.ColumnAutoWidth = False
                                    '    GridView5.BestFitColumns()
                                    '    GridView5.OptionsPrint.AutoWidth = False
                                    'Case 5
                                    '    GridControl6.DataSource = copytable
                                    '    GridView6.Tag = tbl.TableName
                                    '    GridView6.PopulateColumns()
                                    '    GridView6.OptionsView.ColumnAutoWidth = False
                                    '    GridView6.BestFitColumns()
                                    '    GridView6.OptionsPrint.AutoWidth = False

                            End Select

                        Next
                    Catch ex As Exception
                    Finally
                        Untils.CloseWaitDialog()
                    End Try
                    GridView6.BestFitColumns()
                    viewSparePart.OptionsPrint.AutoWidth = False
                    Dim compLink As CompositeLink = New CompositeLink(printingSystem1)
                    For i As Integer = 0 To tblFactories.Rows.Count - 1
                        Select Case i
                            Case 0
                                Dim link1 = New PrintableComponentLinkBase()
                                link1.Component = controlSparePart
                                link1.PaperName = controlSparePart.DataSource.ToString
                                compLink.Links.Add(link1)
                                Dim link = New PrintableComponentLinkBase()
                                link.Component = GridControl1
                                link.PaperName = GridControl1.DataSource.ToString
                                compLink.Links.Add(link)
                            Case 1
                                Dim link2 = New PrintableComponentLinkBase()
                                link2.Component = GridControl2
                                link2.PaperName = GridControl2.DataSource.ToString
                                compLink.Links.Add(link2)
                            Case 2
                                Dim link3 = New PrintableComponentLinkBase()
                                link3.Component = GridControl3
                                link3.PaperName = GridControl3.DataSource.ToString
                                compLink.Links.Add(link3)
                                'Case 3

                                '    Dim link4 = New PrintableComponentLinkBase()
                                '    link4.Component = GridControl4
                                '    link4.PaperName = GridControl4.DataSource.ToString
                                '    compLink.Links.Add(link4)
                                'Case 4
                                '    Dim link5 = New PrintableComponentLinkBase()
                                '    link5.Component = GridControl5
                                '    link5.PaperName = GridControl5.DataSource.ToString
                                '    compLink.Links.Add(link5)
                                'Case 5
                                '    Dim link6 = New PrintableComponentLinkBase()
                                '    link6.Component = GridControl6
                                '    link6.PaperName = GridControl6.DataSource.ToString
                                '    compLink.Links.Add(link6)

                        End Select

                    Next


                    Dim savedialog As New SaveFileDialog
                    savedialog.ShowDialog()
                    Dim pathFileName As String = savedialog.FileName
                    If pathFileName = "" Then
                        Untils.ShowMessageBox("Please input file name")
                        Return
                    End If
                    compLink.CreatePageForEachLink()
                    Dim options As XlsxExportOptions = New XlsxExportOptions()
                    options.ExportMode = XlsxExportMode.SingleFilePageByPage
                    compLink.ExportToXlsx(pathFileName, options)
                    Dim workbook As New Workbook()
                    workbook.LoadFromFile(pathFileName)
                    For i As Integer = 0 To workbook.Worksheets.Count - 1
                        If i = 0 Then
                            Dim sheet As Worksheet = workbook.Worksheets(i)
                            sheet.Name = "Inventory factories"
                            sheet.TabColor = Color.LightGreen
                            sheet.Activate()
                        Else
                            Dim sheet As Worksheet = workbook.Worksheets(i)
                            sheet.Name = tblPlant.Tables(i - 1).TableName
                            sheet.TabColor = Color.LightYellow

                        End If

                    Next
                    workbook.SaveToFile(pathFileName)
                    workbook.LoadFromFile(pathFileName)
                    Untils.ShowMessageBoxAutoHide("Successfull")
                    If Untils.ShowQuestionMessageBox("Open file?") = False Then Exit Sub
                    Process.Start(pathFileName)
                End If

            End If
        Catch ex As Exception
            Untils.ShowMessageBox(ex.ToString)
        End Try

    End Sub


    Public Sub ExportGridViewsToExcel(tblPlant As DataSet, fileName As String)
        Using printingSystem As New PrintingSystem() ' Create a PrintingSystem object
            Using compositeLink As New CompositeLink(printingSystem) ' Create a CompositeLink
                For i As Integer = 0 To tblPlant.Tables.Count - 1
                    Select Case i
                        Case 0
                            Dim link1 = New PrintableComponentLinkBase()
                            link1.Component = controlSparePart
                            link1.PaperName = controlSparePart.DataSource.ToString
                            compositeLink.Links.Add(link1)
                            Dim link = New PrintableComponentLinkBase()
                            link.Component = GridControl1
                            link.PaperName = GridControl1.DataSource.ToString
                            compositeLink.Links.Add(link)
                        Case 1
                            Dim link2 = New PrintableComponentLinkBase()
                            link2.Component = GridControl2
                            link2.PaperName = GridControl2.DataSource.ToString
                            compositeLink.Links.Add(link2)
                        Case 2
                            Dim link3 = New PrintableComponentLinkBase()
                            link3.Component = GridControl3
                            link3.PaperName = GridControl3.DataSource.ToString
                            compositeLink.Links.Add(link3)
                            'Case 3
                            '    Dim link4 = New PrintableComponentLinkBase()
                            '    link4.Component = GridControl4
                            '    link4.PaperName = GridControl4.DataSource.ToString
                            '    compositeLink.Links.Add(link4)
                            'Case 4
                            '    Dim link5 = New PrintableComponentLinkBase()
                            '    link5.Component = GridControl5
                            '    link5.PaperName = GridControl5.DataSource.ToString
                            '    compositeLink.Links.Add(link5)
                            'Case 5
                            '    Dim link6 = New PrintableComponentLinkBase()
                            '    link6.Component = GridControl6
                            '    link6.PaperName = GridControl6.DataSource.ToString
                            '    compositeLink.Links.Add(link6)
                    End Select

                Next

                compositeLink.CreateDocument() ' Create the document structure

                Dim xlsxOptions As New XlsxExportOptions
                xlsxOptions.ShowGridLines = True
                ' Set sheet names dynamically based on the grid data source (optional)
                For i As Integer = 0 To tblPlant.Tables.Count - 1
                    xlsxOptions.SheetName = GetSheetName(tblPlant.Tables(i).TableName) ' Replace GetSheetName with your logic
                Next

                compositeLink.ExportToXlsx(fileName, xlsxOptions) ' Export the combined content to Excel
            End Using
        End Using
    End Sub

    Private Function GetSheetName(dataSource As Object) As String
        Return dataSource.ToString()
    End Function

    Public Sub ExportGridViewsToExcel(gridViews As List(Of GridView), fileName As String)
        Using printingSystem As New PrintingSystem() ' Create a PrintingSystem object
            Using compositeLink As New CompositeLink(printingSystem) ' Create a CompositeLink
                For Each gridView In gridViews
                    Dim gridLink As New PrintableComponentLink(printingSystem) ' Create a PrintableComponentLink for each GridView
                    gridLink.Component = gridView.GridControl ' Assign the GridControl to the link
                    compositeLink.Links.Add(gridLink) ' Add the PrintableComponentLink to the CompositeLink
                Next

                compositeLink.CreateDocument() ' Create the document structure
                compositeLink.CreatePageForEachLink()

                '''''Dim options = New XlsxExportOptions()
                '''''options.ExportMode = XlsxExportMode.SingleFilePageByPage
                Dim xlsxOptions As New XlsxExportOptions
                xlsxOptions.TextExportMode = TextExportMode.Text
                xlsxOptions.ExportMode = XlsxExportMode.SingleFilePageByPage
                xlsxOptions.ShowGridLines = True
                compositeLink.ExportToXlsx(fileName, xlsxOptions) ' Export the combined content to Excel
            End Using
        End Using
    End Sub
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        GetData()
    End Sub

    Private Sub chkByMoneyValue_CheckedChanged(sender As Object, e As EventArgs) Handles chkByMoneyValue.CheckedChanged
        GetData()
    End Sub
#End Region

#Region "BandView"
    Private Function GetBandedGridView() As BandedGridView
        Try
            SetGridBand(bandedView, "Item information", New String(4) {"ItemNo", "Code2", "ExtCode", "ItemName", "UOM"})
            SetGridBand(bandedView, "Yangon 1", New String(2) {"QtyYG1", "PriceYG1", "ValueYG1"})
            SetGridBand(bandedView, "Yangon 2", New String(2) {"QtyYG2", "PriceYG2", "ValueYG2"})
            SetGridBand(bandedView, "Mandalay", New String(2) {"QtyMTR", "PriceMTR", "ValueMTR"})
            SetGridBand(bandedView, "Grand Total", New String(1) {"QtyTotal", "ValueTotal"})

            Me.bandedView.Columns("ItemNo").Caption = "Item Code"
            Me.bandedView.Columns("Code2").Caption = "Ref Code"
            Me.bandedView.Columns("ItemName").Caption = "Item Name"
            Me.bandedView.Columns("ExtCode").Caption = "Ext Code"
            Me.bandedView.Columns("UOM").Caption = "Unit"

            Me.bandedView.Columns("QtyYG1").Caption = "Qty"
            Me.bandedView.Columns("PriceYG1").Caption = "Price"
            Me.bandedView.Columns("ValueYG1").Caption = "Total"

            Me.bandedView.Columns("QtyYG2").Caption = "Qty"
            Me.bandedView.Columns("PriceYG2").Caption = "Price"
            Me.bandedView.Columns("ValueYG2").Caption = "Total"

            Me.bandedView.Columns("QtyMTR").Caption = "Qty"
            Me.bandedView.Columns("PriceMTR").Caption = "Price"
            Me.bandedView.Columns("ValueMTR").Caption = "Total"

            Me.bandedView.Columns("QtyTotal").Caption = "Grand Total"
            Me.bandedView.Columns("ValueTotal").Caption = "Value Total"

            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyYG1"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("PriceYG1"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("ValueYG1"), True)

            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyYG2"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("PriceYG2"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("ValueYG2"), True)

            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyMTR"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("PriceMTR"), False)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("ValueMTR"), True)

            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyTotal"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("ValueTotal"), False)
            Me.bandedView.OptionsView.ColumnAutoWidth = False
            Me.bandedView.Columns("ItemName").Width = 150

        Catch ex As Exception

        End Try
        Return bandedView
    End Function

    Private Function GetBandedGridViewNoPrice() As BandedGridView
        Try
            Dim ListColumn As New List(Of String)
            Dim ListColumn2 As New List(Of String)
            Dim i As Integer = 0
            For Each column As DataColumn In tblSource.Columns
                If i < 5 Then
                    ListColumn.Add(column.ColumnName)
                Else
                    ListColumn2.Add(column.ColumnName)
                End If
                i += 1
            Next
            SetGridBand(bandedView, "Item information", ListColumn.ToArray)
            SetGridBand(bandedView, "Stock", ListColumn2.ToArray)

            Me.bandedView.Columns("ItemNo").Caption = "Item Code"
            Me.bandedView.Columns("Code2").Caption = "Ref Code"
            Me.bandedView.Columns("ItemName").Caption = "Item Name"
            Me.bandedView.Columns("ExtCode").Caption = "Ext Code"
            Me.bandedView.Columns("UOM").Caption = "Unit"

            Me.bandedView.Columns("QtyYG1").Caption = "Yangon 1"
            Me.bandedView.Columns("QtyYG2").Caption = "Yangon 2"
            Me.bandedView.Columns("QtyMTR").Caption = "Mandalay"
            Me.bandedView.Columns("QtyTotal").Caption = "Total"

            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyYG1"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyYG2"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyMTR"), True)
            Untils.SetGridColumnIsNumberOther(Me.bandedView.Columns("QtyTotal"), True)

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
End Class