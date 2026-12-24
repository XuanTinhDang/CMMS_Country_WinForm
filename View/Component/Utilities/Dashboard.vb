Imports DevExpress.XtraCharts
Imports DevExpress.XtraGauges
Imports System.Linq
Imports DevExpress.Utils
Imports DevExpress.XtraGrid.Views.Grid

Public Class Dashboard
    Private Shared toolTip As New ToolTipController()

#Region "Chart 2D"

#Region "Line chart"
    'Table Source có 3 cột: [SeriesNo],[PointNo],[Value]
    Public Shared Sub LineChart_2D(chart As ChartControl, chartTilte As String, tblSource As DataTable, isVisibleLegend As Boolean, ByRef strError As String)
        Try
            chart.Series.Clear()

            Try
                chart.PaletteName = "Default" ' GetPaleteName()
            Catch ex As Exception
                chart.PaletteName = "Opulent"
            End Try


            Dim tblSeries As New DataTable

            If tblSource.Rows.Count > 0 Then
                tblSeries = tblSource.DefaultView.ToTable(True, "SeriesNo")
            Else
                Return
            End If


            For Each rowSeries As DataRow In tblSeries.Rows
                Dim seriesNo As String = Null2Empty(rowSeries("SeriesNo"))
                Dim series As New Series(seriesNo, ViewType.Line)
                series.LegendText = seriesNo
                series.ArgumentScaleType = ScaleType.Auto

                Dim rowSelect As DataRow() = tblSource.Select(String.Format("SeriesNo='{0}'", seriesNo))
                For Each rowPoint As DataRow In rowSelect
                    Dim pointNo As String = Null2Empty(rowPoint("PointNo"))
                    Dim pointName As String = Null2Empty(rowPoint("PointName"))
                    Dim value As Decimal = Null2Zero(rowPoint("Value"))
                    Dim point As New SeriesPoint(pointName, value)
                    point.Tag = pointNo
                    series.Points.Add(point)
                Next

                series.Label.PointOptions.PointView = PointView.Values
                series.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number
                series.Label.PointOptions.ValueNumericOptions.Precision = 0
                'series.Label.PointOptions.ValueNumericOptions.Precision = 3
                series.LabelsVisibility = DefaultBoolean.False
                'series.Label.TextOrientation = TextOrientation.TopToBottom

                DirectCast(series.View, LineSeriesView).MarkerVisibility = DevExpress.Utils.DefaultBoolean.True
                DirectCast(series.View, LineSeriesView).LineMarkerOptions.Kind = MarkerKind.Circle
                ' CType(series.View, LineSeriesView).LineStyle.DashStyle = DashStyle.Dash

                'Access the type-specific options of the diagra
                'CType(chart.Diagram, XYDiagram).EnableAxisXZooming = True
                series.Label.ResolveOverlappingMode = ResolveOverlappingMode.JustifyAllAroundPoint
                'góc thể hiện nhãn thông tin
                DirectCast(series.Label, PointSeriesLabel).Angle = 45

                chart.Series.Add(series)
            Next

            ' Access the type-specific options of the diagram.
            DirectCast(chart.Diagram, XYDiagram).Rotated = False
            DirectCast(chart.Diagram, XYDiagram).EnableAxisXZooming = True
            chart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False
            'Add a title to the chart (if necessary).
            If chartTilte <> "" Then
                chart.Titles.Add(New ChartTitle())
                chart.Titles(0).Text = chartTilte
            End If



            ' Cast the chart's diagram to the XYDiagram type, to access its axes.
            Dim diagram As XYDiagram = DirectCast(chart.Diagram, XYDiagram)

            diagram.AxisY.NumericOptions.Format = NumericFormat.Number
            'diagram.AxisX.DateTimeOptions.FormatString = "###,###,###,###0.###"
            diagram.AxisX.DateTimeOptions.FormatString = "###,###,###,###0"
            diagram.AxisY.NumericOptions.Precision = 0
            'diagram.AxisY.NumericOptions.Precision = 3'hiển phần thập phân trên cột y

            'định dạng màu từng khu vực background trên biểu đồ
            diagram.AxisY.Interlaced = True

            diagram.AxisX.Label.ResolveOverlappingOptions.AllowRotate = True

            ' tự động co các nhãn thông tin lại khi thực hiện co/dãn form
            diagram.AxisY.Label.ResolveOverlappingOptions.AllowRotate = True
            diagram.AxisY.Label.ResolveOverlappingOptions.AllowStagger = True
            diagram.AxisY.Label.ResolveOverlappingOptions.AllowStagger = True
            diagram.AxisY.Label.ResolveOverlappingOptions.MinIndent = 5



            diagram.EnableAxisXScrolling = True
            diagram.EnableAxisYScrolling = True

            '''/ Hide the legend (if necessary).
            chart.Legend.Visible = isVisibleLegend

            chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right
            chart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside
            chart.Legend.Direction = LegendDirection.RightToLeft
            chart.CrosshairEnabled = DefaultBoolean.[True]
            chart.CrosshairOptions.ShowArgumentLine = True
            chart.CrosshairOptions.ShowValueLine = True
            ''chart.CrosshairOptions.ShowArgumentLabels = True
            chart.CrosshairOptions.ShowValueLabels = True


            'chart.RuntimeHitTesting = true;
        Catch ex As Exception

        End Try
    End Sub

#End Region

#Region "Bar Chart"
    'Table Source có 3 cột: [SeriesNo],[PointNo],[Value]
    Public Shared Sub BarChart_2D(barChart As ChartControl, chartTilte As String, tblSource As DataTable, isVisibleLegend As Boolean, isRotate As Boolean, precision As Integer, Optional PaleteName As String = "Default")
        Try
            barChart.Series.Clear()
            Try
                barChart.PaletteName = PaleteName 'GetPaleteName()
            Catch ex As Exception
                barChart.PaletteName = "Opulent"
            End Try


            Dim tblSeries As New DataTable
            If tblSource.Rows.Count > 0 Then
                tblSeries = tblSource.DefaultView.ToTable(True, "SeriesNo", "SeriesName")
                tblSeries.DefaultView.Sort = "SeriesNo"
                tblSeries = tblSeries.DefaultView.ToTable
            Else
                Return
            End If


            For Each rowSeries As DataRow In tblSeries.Rows
                Dim seriesNo As String = Null2Empty(rowSeries("SeriesNo"))
                Dim seriesName As String = Null2Empty(rowSeries("SeriesName"))
                Dim series As New Series(seriesName, ViewType.Bar)
                series.Tag = seriesNo
                Dim rowSelect As DataRow() = tblSource.Select(String.Format("SeriesNo='{0}'", seriesNo))

                For Each row As DataRow In rowSelect
                    Dim pointNo As String = Null2Empty(row("PointNo"))
                    Dim pointName As String = Null2Empty(row("PointName"))
                    Dim value As Decimal = Null2Zero(row("Value"))

                    Dim point As New SeriesPoint(pointName, value)
                    point.Tag = pointNo
                    series.Points.Add(point)

                    ''series.Points.Add(New SeriesPoint(pointName, amt))
                    'revenus += amt
                Next

                series.Label.PointOptions.PointView = PointView.Values
                series.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number
                series.Label.PointOptions.ValueNumericOptions.Precision = precision 'định dạng hiển thị số thập phân trên các bar
                series.LabelsVisibility = DefaultBoolean.True
                series.Label.TextOrientation = TextOrientation.Horizontal

                'series.Label.TextAlignment = StringAlignment.
                ''series.ToolTipEnabled=DefaultBoolean.False;
                barChart.Series.Add(series)

            Next
            DirectCast(barChart.Series(0).Label, BarSeriesLabel).Position = BarSeriesLabelPosition.Auto

            ' Cast the chart's diagram to the XYDiagram type, to access its axes.
            Dim diagram As XYDiagram = DirectCast(barChart.Diagram, XYDiagram)
            diagram.AxisY.NumericOptions.Format = NumericFormat.Number

            'diagram.AxisX.DateTimeOptions.FormatString = "###,###,###,###,###,###0.0##"
            diagram.AxisY.NumericOptions.Precision = 0

            'diagram.AxisX.
            'diagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Month
            'diagram.AxisX.Label.TextPattern = "{A:MMMM yyyy}"

            'xoay theo cot y, x
            'diagram.AxisY.Label.Angle = 35
            'diagram.AxisX.Label.Angle = 35

            diagram.EnableAxisXScrolling = True
            diagram.EnableAxisYScrolling = True
            diagram.Rotated = isRotate

            ' Hide the legend (if necessary).
            barChart.Legend.Visible = isVisibleLegend
            barChart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right
            barChart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside
            barChart.Legend.Direction = LegendDirection.RightToLeft

            barChart.CrosshairEnabled = DefaultBoolean.False
            barChart.RuntimeHitTesting = True



            'Add a title to the chart (if necessary).
            If chartTilte <> "" Then
                barChart.Titles.Clear()
                barChart.Titles.Add(New ChartTitle())
                barChart.Titles(0).Text = chartTilte
            End If

            'CType(barChart.Diagram, DevExpress.XtraCharts.XYDiagram).Rotated = isRotate

            'AddHandler barChart.ObjectSelected, AddressOf BarChartByMonth_ObjectSelected
            AddHandler barChart.ObjectHotTracked, AddressOf BarChartByMonth_ObjectHotTracked
        Catch ex As Exception

        End Try

    End Sub

    Private Shared Sub BarChartByMonth_ObjectHotTracked(sender As Object, e As HotTrackEventArgs)
        'toolTip = New ToolTipController()
        If e.HitInfo.InSeries AndAlso e.AdditionalObject IsNot Nothing Then
            Cursor.Current = Cursors.Hand
            Dim point As SeriesPoint = TryCast(e.AdditionalObject, SeriesPoint)
            Dim seriesSelect As Series = TryCast(e.[Object], Series)
            If seriesSelect Is Nothing OrElse point Is Nothing Then Return
            Dim strMessage As String = String.Format("{0} - {1}: {2:###,###,###,###,###,##0.###}", point.Argument, seriesSelect.Name, point.Values(0))

            toolTip.ShowHint(strMessage)
        Else
            toolTip.HideHint()
            Cursor.Current = Cursors.Default
        End If
    End Sub
#End Region

#Region "Doughnut Chart"

    'Table Source có 2 cột: [PointNo],[Value]
    Public Shared Sub DoughnutChart_2D(doughnutChart As ChartControl, chartTilte As String, tblSource As DataTable, isVisibleLegend As Boolean, isVisibleLabel As Boolean)
        Try

            doughnutChart.Series.Clear()
            Try
                doughnutChart.PaletteName = "Metro" ' GetPaleteName()
            Catch ex As Exception
                doughnutChart.PaletteName = "Opulent"
            End Try

            Dim series1 As New Series("Doughnut Series 1", ViewType.Doughnut)
            series1.ArgumentScaleType = ScaleType.Qualitative
            series1.ValueScaleType = ScaleType.Numerical
            series1.LabelsVisibility = DefaultBoolean.[False]
            For Each row As DataRow In tblSource.Rows
                Dim pointNo As String = Null2Empty(row("PointNo"))
                Dim pointName As String = Null2Empty(row("PointName"))
                Dim amt As Decimal = Null2Zero(row("Value"))

                Dim point As New SeriesPoint(pointName, amt)
                point.Tag = pointNo
                series1.Points.Add(point)

                If isVisibleLabel = True Then
                    series1.LabelsVisibility = DefaultBoolean.True
                Else
                    series1.LabelsVisibility = DefaultBoolean.False
                End If

            Next

            ' Add the series to the chart.
            doughnutChart.Series.Add(series1)

            series1.Label.TextPattern = "{A}: {V:###,###,##0.###} ({VP:p0})"


            'Adjust the view-type-specific options of the series.
            'DirectCast(series1.View, DoughnutSeriesView).HoleRadiusPercent = 50
            'do rong cua vong tron ben trong

            ''If series1.Points.Count > 0 Then
            ''    DirectCast(series1.View, DoughnutSeriesView).ExplodedPoints.Add(series1.Points(series1.Points.Count - 1))
            ''    'explode series cuoi cung
            ''End If


            'Specify label behavior.
            DirectCast(series1.Label, DoughnutSeriesLabel).Position = PieSeriesLabelPosition.TwoColumns
            CType(series1.Label, PieSeriesLabel).ResolveOverlappingMode = ResolveOverlappingMode.Default

            '' Adjust the point options of the series.
            'series1.Label.PointOptions.PointView = PointView.ArgumentAndValues
            'series1.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number
            'series1.Label.PointOptions.ValueNumericOptions.Precision = 0
            'DirectCast(series1.Label.PointOptions, PiePointOptions).PercentOptions.ValueAsPercent = False

            'DirectCast(series1.LegendPointOptions, PiePointOptions).PercentOptions.ValueAsPercent = False
            'DirectCast(series1.LegendPointOptions, PiePointOptions).ValueNumericOptions.Format = NumericFormat.Number


            'series1.Label.ResolveOverlappingMode = ResolveOverlappingMode.Default

            doughnutChart.Legend.AlignmentHorizontal = DevExpress.XtraCharts.LegendAlignmentHorizontal.Center
            doughnutChart.Legend.AlignmentVertical = DevExpress.XtraCharts.LegendAlignmentVertical.BottomOutside
            doughnutChart.Legend.Direction = DevExpress.XtraCharts.LegendDirection.LeftToRight

            ' Hide the legend (if necessary).
            If isVisibleLegend = True Then
                doughnutChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True
            Else
                doughnutChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False
            End If

            'Add a title to the chart (if necessary).
            If chartTilte <> "" Then
                doughnutChart.Titles.Clear()
                doughnutChart.Titles.Add(New ChartTitle())
                doughnutChart.Titles(0).Text = chartTilte
            End If

        Catch ex As System.Exception

        End Try

    End Sub
#End Region

#Region "Pie Chart"
    Public Shared Sub PieChart_2D(pieChart As ChartControl, chartTilte As String, tblSource As DataTable, isVisibleLabel As Boolean, isVisibleLegend As Boolean, isExplodeMaxValue As Boolean, Optional PaleteName As String = "")
        Try
            ' Create an empty chart.
            If pieChart Is Nothing Then
                pieChart = New ChartControl
            Else
                pieChart.Series.Clear()
            End If

            Try
                If PaleteName = "" Then
                    pieChart.PaletteName = "Green" ' GetPaleteName()
                Else
                    pieChart.PaletteName = PaleteName
                End If

            Catch ex As Exception
                pieChart.PaletteName = "Opulent"
            End Try


            ' Create a pie series.
            Dim series1 As New Series("Pie Series 1", ViewType.Pie)



            For Each row As DataRow In tblSource.Rows
                Dim amt As Decimal = Null2Zero(row("Value"))
                Dim pointNo As String = Null2Empty(row("PointNo"))
                Dim pointName As String = Null2Empty(row("PointName"))

                If amt >= 0 Then
                    Dim point As New SeriesPoint(pointName, amt)
                    point.Tag = pointNo
                    If PaleteName = "Default" Then '"RequestStatus"
                        Select Case pointNo
                            Case "1"
                                point.Color = Color.Navy
                            Case "2"
                                point.Color = Color.Orange
                            Case "3"
                                point.Color = Color.DarkCyan
                            Case "4"
                                point.Color = Color.LimeGreen
                            Case "10"
                                point.Color = Color.LimeGreen
                        End Select
                    End If
                    series1.Points.Add(point)

                    If isVisibleLabel = True Then
                        series1.LabelsVisibility = DefaultBoolean.True
                    Else
                        series1.LabelsVisibility = DefaultBoolean.False
                    End If

                End If
            Next


            ' Add the series to the chart.
            pieChart.Series.Add(series1)

            ''''Adjust the point options of the series.
            '''series1.Label.PointOptions.PointView = PointView.ArgumentAndValues
            '''series1.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number
            ''''series1.Label.PointOptions.ValueNumericOptions.Precision = 3
            '''DirectCast(series1.Label.PointOptions, PiePointOptions).PercentOptions.ValueAsPercent = False


            series1.Label.TextPattern = "{A}: {V:###,###,##0.###} ({VP:p0})"
            ' Adjust the position of series labels. 
            CType(series1.Label, PieSeriesLabel).Position = PieSeriesLabelPosition.TwoColumns
            ' Detect overlapping of series labels.
            CType(series1.Label, PieSeriesLabel).ResolveOverlappingMode = ResolveOverlappingMode.Default


            'Dim legendPoint As PiePointOptions = DirectCast(series1.LegendPointOptions, PiePointOptions)
            'legendPoint.PointView = PointView.ArgumentAndValues 'hiển thị cả số và giá trị lên legend
            'legendPoint.PercentOptions.ValueAsPercent = False
            'legendPoint.ValueNumericOptions.Format = NumericFormat.Number
            'legendPoint.ValueNumericOptions.Precision = 0


            ''Access the view-type-specific options of the series.

            If isExplodeMaxValue = True Then
                Dim myView As PieSeriesView = DirectCast(series1.View, PieSeriesView)

                ''Specify a data filter to explode points.
                ''myView.ExplodedPointsFilters.Add(New SeriesPointFilter(SeriesPointKey.Value_1, DataFilterCondition.GreaterThan, 6));
                ''myView.ExplodedPointsFilters.Add(New SeriesPointFilter(SeriesPointKey.Argument, DataFilterCondition.GreaterThan, "Others"));
                'myView.ExplodeMode = PieExplodeMode.UseFilters
                'myView.ExplodedDistancePercentage = 6
                'myView.RuntimeExploding = True
                'myView.HeightToWidthRatio = 99

                myView.ExplodeMode = PieExplodeMode.MaxValue
            End If


            If chartTilte <> "" Then
                pieChart.Titles.Clear()
                pieChart.Titles.Add(New ChartTitle())
                pieChart.Titles(0).Text = chartTilte
                'pieChart.Titles(0).Dock = ChartTitleDockStyle.Bottom
            End If

            If isVisibleLegend = True Then
                pieChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True
            Else
                pieChart.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False
            End If
        Catch ex As Exception

        End Try





    End Sub
#End Region

#Region "TOP List Item"
    Public Shared Sub TopListItem(view As GridView)
        Try
            view.OptionsView.ColumnAutoWidth = False
            view.OptionsView.NewItemRowPosition = NewItemRowPosition.None
            view.OptionsBehavior.Editable = False
            view.OptionsBehavior.[ReadOnly] = True
            view.IndicatorWidth = 35

            view.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None
            view.OptionsSelection.EnableAppearanceFocusedRow = False
            view.OptionsSelection.EnableAppearanceFocusedCell = False
            view.OptionsSelection.EnableAppearanceHideSelection = False

            view.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.[False]
            view.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.[False]
            AddHandler view.CustomDrawRowIndicator, AddressOf Untils.view_CustomDrawRowIndicator
            AddHandler view.RowStyle, AddressOf viewItem_RowStyle
            view.BestFitColumns()


        Catch ex As System.Exception
        End Try
    End Sub

    Private Shared Sub viewItem_RowStyle(sender As Object, e As RowStyleEventArgs)
        Dim v As GridView = TryCast(sender, GridView)
        If e.RowHandle >= 0 Then
            If e.RowHandle Mod 2 = 0 Then
                e.Appearance.BackColor = Color.LightGreen
                e.Appearance.BackColor2 = Color.Snow
            End If
        End If
    End Sub
#End Region

#End Region

#Region "Convert Data Type"
    Private Shared Function Null2ZeroInt(obj As Object) As Integer
        If (obj Is Nothing) OrElse (IsNumeric(obj) = False) Then
            Return 0
        End If

        Return Convert.ToInt32(obj)
    End Function

    Private Shared Function Null2Zero(obj As Object) As Decimal
        If (obj Is Nothing) OrElse (IsNumeric(obj) = False) Then
            Return 0
        End If

        Return Convert.ToDecimal(obj)
    End Function

    Private Shared Function Null2Empty(obj As Object) As String
        Dim result As String = ""
        If obj Is Nothing Then
            Return result.Trim()
        End If
        Return obj.ToString().Trim()
    End Function
#End Region


    Private Shared Function GetPaleteName() As String
        Dim paleteName As String = ""
        Try
            Dim arrListPalet As New ArrayList
            arrListPalet.Add("Apex")
            arrListPalet.Add("Aspect")
            arrListPalet.Add("Black And White")
            arrListPalet.Add("Chameleon")
            arrListPalet.Add("Civic")
            arrListPalet.Add("Concourse")
            arrListPalet.Add("Equity")
            arrListPalet.Add("Flow")
            arrListPalet.Add("Foundry")
            arrListPalet.Add("Grayscale")
            arrListPalet.Add("In A Fog")
            arrListPalet.Add("Median")
            arrListPalet.Add("Metro")
            arrListPalet.Add("Module")
            arrListPalet.Add("Nature Colors")
            arrListPalet.Add("Northern Lights")
            arrListPalet.Add("Office")
            arrListPalet.Add("Opulent")
            arrListPalet.Add("Oriel")
            arrListPalet.Add("Origin")
            arrListPalet.Add("Paper")
            arrListPalet.Add("Pastel Kit")
            arrListPalet.Add("Solstice")
            arrListPalet.Add("Technic")
            arrListPalet.Add("Terracotta Pie")
            arrListPalet.Add("The Mixed")
            arrListPalet.Add("The Trees")
            arrListPalet.Add("Trek")
            arrListPalet.Add("Urban")
            arrListPalet.Add("Verve")

            Dim r As Random = New Random
            Dim index As Integer = r.Next(0, arrListPalet.Count - 1)


            paleteName = arrListPalet(index)
        Catch ex As Exception

        End Try
        Return paleteName
    End Function


    Public Shared Sub StackedBarChart_2D(stackBarChart As ChartControl, chartTilte As String, tblSource As DataTable, isVisibleLegend As Boolean, isRotate As Boolean, precision As Integer)
        Try
            stackBarChart.Series.Clear()
            Try
                stackBarChart.PaletteName = GetPaleteName()
            Catch ex As Exception
                stackBarChart.PaletteName = "Opulent"
            End Try


            Dim tblSeries As New DataTable
            If tblSource.Rows.Count > 0 Then
                tblSeries = tblSource.DefaultView.ToTable(True, "SeriesNo", "SeriesName")
                tblSeries.DefaultView.Sort = "SeriesNo"
                tblSeries = tblSeries.DefaultView.ToTable
            Else
                Return
            End If


            For Each rowSeries As DataRow In tblSeries.Rows
                Dim seriesNo As String = Null2Empty(rowSeries("SeriesNo"))
                Dim seriesName As String = Null2Empty(rowSeries("SeriesName"))
                Dim series As New Series(seriesName, ViewType.StackedBar)
                series.Tag = seriesNo
                Dim rowSelect As DataRow() = tblSource.Select(String.Format("SeriesNo='{0}'", seriesNo))

                For Each row As DataRow In rowSelect
                    Dim pointNo As String = Null2Empty(row("PointNo"))
                    Dim pointName As String = Null2Empty(row("PointName"))
                    Dim value As Decimal = Null2Zero(row("Value"))

                    Dim point As New SeriesPoint(pointName, value)
                    point.Tag = pointNo
                    series.Points.Add(point)

                    ''series.Points.Add(New SeriesPoint(pointName, amt))
                    'revenus += amt
                Next


                series.Label.PointOptions.PointView = PointView.Values
                series.Label.PointOptions.ValueNumericOptions.Format = NumericFormat.Number
                series.Label.PointOptions.ValueNumericOptions.Precision = precision 'định dạng hiển thị số thập phân trên các bar
                series.LabelsVisibility = DefaultBoolean.True
                series.Label.TextOrientation = TextOrientation.Horizontal

                'series.Label.TextAlignment = StringAlignment.
                ''series.ToolTipEnabled=DefaultBoolean.False;
                stackBarChart.Series.Add(series)
                '''DirectCast(series.Label, BarSeriesLabel).Position = BarSeriesLabelPosition.Top
            Next

            '' Access the view-type-specific options of the series.
            'CType(series1.View, StackedBarSeriesView).BarWidth = 0.8

            ' Access the type-specific options of the diagram.
            'CType(stackBarChart.Diagram, XYDiagram).EnableAxisXZooming = True


            ' Hide the legend (if necessary).
            stackBarChart.Legend.Visible = isVisibleLegend
            stackBarChart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Right

            stackBarChart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside


            stackBarChart.Legend.Direction = LegendDirection.RightToLeft
            stackBarChart.Legend.Border.Visibility = DefaultBoolean.False


            'Add a title to the chart (if necessary).
            If chartTilte <> "" Then
                stackBarChart.Titles.Clear()
                stackBarChart.Titles.Add(New ChartTitle())
                stackBarChart.Titles(0).Text = chartTilte
            End If

            CType(stackBarChart.Diagram, DevExpress.XtraCharts.XYDiagram).Rotated = isRotate

            'AddHandler barChart.ObjectSelected, AddressOf BarChartByMonth_ObjectSelected
            'AddHandler stackBarChart.ObjectHotTracked, AddressOf BarChartByMonth_ObjectHotTracked
        Catch ex As Exception

        End Try

    End Sub

End Class
