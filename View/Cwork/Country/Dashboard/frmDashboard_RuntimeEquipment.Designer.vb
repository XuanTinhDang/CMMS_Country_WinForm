<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard_RuntimeEquipment
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDashboard_RuntimeEquipment))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.PanelControl4 = New DevExpress.XtraEditors.PanelControl()
        Me.LayoutControl1 = New DevExpress.XtraLayout.LayoutControl()
        Me.dtpFFToDate = New DevExpress.XtraEditors.DateEdit()
        Me.dtpFFFromDate = New DevExpress.XtraEditors.DateEdit()
        Me.Root = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.EmptySpaceItem7 = New DevExpress.XtraLayout.EmptySpaceItem()
        Me.EmptySpaceItem2 = New DevExpress.XtraLayout.EmptySpaceItem()
        Me.LayoutControlItem15 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlItem5 = New DevExpress.XtraLayout.LayoutControlItem()
        Me.gridTicket = New DevExpress.XtraGrid.GridControl()
        Me.viewTicket = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.StackPanel1 = New DevExpress.Utils.Layout.StackPanel()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.ImageCollection1 = New DevExpress.Utils.ImageCollection(Me.components)
        Me.imgCollectionStatus = New DevExpress.Utils.ImageCollection(Me.components)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl4.SuspendLayout()
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.LayoutControl1.SuspendLayout()
        CType(Me.dtpFFToDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpFFToDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpFFFromDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtpFFFromDate.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Root, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmptySpaceItem2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem15, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gridTicket, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.viewTicket, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StackPanel1.SuspendLayout()
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgCollectionStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.PanelControl4)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1235, 80)
        Me.GroupControl1.TabIndex = 7
        Me.GroupControl1.Text = "Filters:"
        '
        'PanelControl4
        '
        Me.PanelControl4.Controls.Add(Me.LayoutControl1)
        Me.PanelControl4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl4.Location = New System.Drawing.Point(2, 22)
        Me.PanelControl4.Name = "PanelControl4"
        Me.PanelControl4.Size = New System.Drawing.Size(1231, 56)
        Me.PanelControl4.TabIndex = 8
        '
        'LayoutControl1
        '
        Me.LayoutControl1.Controls.Add(Me.dtpFFToDate)
        Me.LayoutControl1.Controls.Add(Me.dtpFFFromDate)
        Me.LayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LayoutControl1.Location = New System.Drawing.Point(2, 2)
        Me.LayoutControl1.Name = "LayoutControl1"
        Me.LayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(255, 58, 650, 400)
        Me.LayoutControl1.Padding = New System.Windows.Forms.Padding(20)
        Me.LayoutControl1.Root = Me.Root
        Me.LayoutControl1.Size = New System.Drawing.Size(1227, 52)
        Me.LayoutControl1.TabIndex = 4
        Me.LayoutControl1.Text = "LayoutControl1"
        '
        'dtpFFToDate
        '
        Me.dtpFFToDate.EditValue = Nothing
        Me.dtpFFToDate.Location = New System.Drawing.Point(178, 23)
        Me.dtpFFToDate.Name = "dtpFFToDate"
        Me.dtpFFToDate.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFFToDate.Properties.Appearance.Options.UseFont = True
        Me.dtpFFToDate.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpFFToDate.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpFFToDate.Properties.Mask.EditMask = "dd/MM/yyyy"
        Me.dtpFFToDate.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.dtpFFToDate.Size = New System.Drawing.Size(154, 20)
        Me.dtpFFToDate.StyleController = Me.LayoutControl1
        Me.dtpFFToDate.TabIndex = 14
        '
        'dtpFFFromDate
        '
        Me.dtpFFFromDate.EditValue = Nothing
        Me.dtpFFFromDate.Location = New System.Drawing.Point(6, 23)
        Me.dtpFFFromDate.Name = "dtpFFFromDate"
        Me.dtpFFFromDate.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFFFromDate.Properties.Appearance.Options.UseFont = True
        Me.dtpFFFromDate.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpFFFromDate.Properties.CalendarTimeProperties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.dtpFFFromDate.Properties.Mask.EditMask = "dd/MM/yyyy"
        Me.dtpFFFromDate.Properties.Mask.UseMaskAsDisplayFormat = True
        Me.dtpFFFromDate.Size = New System.Drawing.Size(154, 20)
        Me.dtpFFFromDate.StyleController = Me.LayoutControl1
        Me.dtpFFFromDate.TabIndex = 14
        '
        'Root
        '
        Me.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.Root.GroupBordersVisible = False
        Me.Root.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.EmptySpaceItem7, Me.EmptySpaceItem2, Me.LayoutControlItem15, Me.LayoutControlItem5})
        Me.Root.Name = "Root"
        Me.Root.Padding = New DevExpress.XtraLayout.Utils.Padding(2, 2, 2, 2)
        Me.Root.Size = New System.Drawing.Size(1227, 52)
        Me.Root.TextVisible = False
        '
        'EmptySpaceItem7
        '
        Me.EmptySpaceItem7.AllowHotTrack = False
        Me.EmptySpaceItem7.Location = New System.Drawing.Point(162, 0)
        Me.EmptySpaceItem7.Name = "EmptySpaceItem7"
        Me.EmptySpaceItem7.Size = New System.Drawing.Size(10, 48)
        Me.EmptySpaceItem7.TextSize = New System.Drawing.Size(0, 0)
        '
        'EmptySpaceItem2
        '
        Me.EmptySpaceItem2.AllowHotTrack = False
        Me.EmptySpaceItem2.Location = New System.Drawing.Point(334, 0)
        Me.EmptySpaceItem2.Name = "EmptySpaceItem2"
        Me.EmptySpaceItem2.Size = New System.Drawing.Size(889, 48)
        Me.EmptySpaceItem2.TextSize = New System.Drawing.Size(0, 0)
        '
        'LayoutControlItem15
        '
        Me.LayoutControlItem15.AppearanceItemCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LayoutControlItem15.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem15.Control = Me.dtpFFFromDate
        Me.LayoutControlItem15.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlItem15.Name = "LayoutControlItem15"
        Me.LayoutControlItem15.Padding = New DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4)
        Me.LayoutControlItem15.Size = New System.Drawing.Size(162, 48)
        Me.LayoutControlItem15.Text = "From date:"
        Me.LayoutControlItem15.TextLocation = DevExpress.Utils.Locations.Top
        Me.LayoutControlItem15.TextSize = New System.Drawing.Size(60, 14)
        '
        'LayoutControlItem5
        '
        Me.LayoutControlItem5.AppearanceItemCaption.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LayoutControlItem5.AppearanceItemCaption.Options.UseFont = True
        Me.LayoutControlItem5.Control = Me.dtpFFToDate
        Me.LayoutControlItem5.Location = New System.Drawing.Point(172, 0)
        Me.LayoutControlItem5.Name = "LayoutControlItem5"
        Me.LayoutControlItem5.Padding = New DevExpress.XtraLayout.Utils.Padding(4, 4, 4, 4)
        Me.LayoutControlItem5.Size = New System.Drawing.Size(162, 48)
        Me.LayoutControlItem5.Text = "To date:"
        Me.LayoutControlItem5.TextLocation = DevExpress.Utils.Locations.Top
        Me.LayoutControlItem5.TextSize = New System.Drawing.Size(60, 14)
        '
        'gridTicket
        '
        Me.gridTicket.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridTicket.Location = New System.Drawing.Point(0, 80)
        Me.gridTicket.MainView = Me.viewTicket
        Me.gridTicket.Name = "gridTicket"
        Me.gridTicket.Size = New System.Drawing.Size(1235, 553)
        Me.gridTicket.TabIndex = 5
        Me.gridTicket.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.viewTicket})
        '
        'viewTicket
        '
        Me.viewTicket.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewTicket.Appearance.FocusedRow.Options.UseFont = True
        Me.viewTicket.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewTicket.Appearance.FooterPanel.Options.UseFont = True
        Me.viewTicket.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewTicket.Appearance.HeaderPanel.Options.UseFont = True
        Me.viewTicket.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewTicket.Appearance.Row.Options.UseFont = True
        Me.viewTicket.GridControl = Me.gridTicket
        Me.viewTicket.IndicatorWidth = 40
        Me.viewTicket.Name = "viewTicket"
        Me.viewTicket.OptionsView.ColumnAutoWidth = False
        Me.viewTicket.OptionsView.ShowAutoFilterRow = True
        Me.viewTicket.OptionsView.ShowFooter = True
        Me.viewTicket.OptionsView.ShowGroupPanel = False
        Me.viewTicket.RowHeight = 20
        '
        'PanelControl1
        '
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.StackPanel1)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl1.Location = New System.Drawing.Point(0, 633)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(1235, 40)
        Me.PanelControl1.TabIndex = 6
        '
        'StackPanel1
        '
        Me.StackPanel1.Controls.Add(Me.btnClose)
        Me.StackPanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.StackPanel1.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft
        Me.StackPanel1.Location = New System.Drawing.Point(562, 0)
        Me.StackPanel1.Name = "StackPanel1"
        Me.StackPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StackPanel1.Size = New System.Drawing.Size(673, 40)
        Me.StackPanel1.TabIndex = 3
        '
        'btnClose
        '
        Me.btnClose.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Appearance.Options.UseFont = True
        Me.btnClose.Location = New System.Drawing.Point(3, 6)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(95, 27)
        Me.btnClose.TabIndex = 1
        Me.btnClose.Text = "Close"
        '
        'ImageCollection1
        '
        Me.ImageCollection1.ImageStream = CType(resources.GetObject("ImageCollection1.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.ImageCollection1.Images.SetKeyName(0, "Low.png")
        Me.ImageCollection1.Images.SetKeyName(1, "Med.png")
        Me.ImageCollection1.Images.SetKeyName(2, "High.png")
        Me.ImageCollection1.Images.SetKeyName(3, "Like.png")
        Me.ImageCollection1.Images.SetKeyName(4, "Dislike.png")
        Me.ImageCollection1.Images.SetKeyName(5, "exclamation-mark.png")
        '
        'imgCollectionStatus
        '
        Me.imgCollectionStatus.ImageStream = CType(resources.GetObject("imgCollectionStatus.ImageStream"), DevExpress.Utils.ImageCollectionStreamer)
        Me.imgCollectionStatus.Images.SetKeyName(0, "circle (1).png")
        Me.imgCollectionStatus.Images.SetKeyName(1, "checked.png")
        '
        'frmDashboard_RuntimeEquipment
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1235, 673)
        Me.Controls.Add(Me.gridTicket)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.PanelControl1)
        Me.IconOptions.ShowIcon = False
        Me.Name = "frmDashboard_RuntimeEquipment"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "frmDashboard_RuntimeEquipment"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl4.ResumeLayout(False)
        CType(Me.LayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.LayoutControl1.ResumeLayout(False)
        CType(Me.dtpFFToDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpFFToDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpFFFromDate.Properties.CalendarTimeProperties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtpFFFromDate.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Root, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmptySpaceItem2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem15, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlItem5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gridTicket, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.viewTicket, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StackPanel1.ResumeLayout(False)
        CType(Me.ImageCollection1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgCollectionStatus, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents PanelControl4 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents LayoutControl1 As DevExpress.XtraLayout.LayoutControl
    Friend WithEvents dtpFFToDate As DevExpress.XtraEditors.DateEdit
    Friend WithEvents dtpFFFromDate As DevExpress.XtraEditors.DateEdit
    Friend WithEvents Root As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents EmptySpaceItem7 As DevExpress.XtraLayout.EmptySpaceItem
    Friend WithEvents EmptySpaceItem2 As DevExpress.XtraLayout.EmptySpaceItem
    Friend WithEvents LayoutControlItem15 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlItem5 As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents gridTicket As DevExpress.XtraGrid.GridControl
    Friend WithEvents viewTicket As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents StackPanel1 As DevExpress.Utils.Layout.StackPanel
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ImageCollection1 As DevExpress.Utils.ImageCollection
    Friend WithEvents imgCollectionStatus As DevExpress.Utils.ImageCollection
End Class
