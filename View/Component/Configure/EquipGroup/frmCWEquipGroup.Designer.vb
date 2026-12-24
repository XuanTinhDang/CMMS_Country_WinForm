<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmCWEquipGroup
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.gridLevel01 = New DevExpress.XtraGrid.GridControl()
        Me.viewLevel01 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.StackPanel1 = New DevExpress.Utils.Layout.StackPanel()
        Me.btnDelete = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAdd = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.lblTitle = New DevExpress.XtraEditors.LabelControl()
        Me.SplitContainerControl1 = New DevExpress.XtraEditors.SplitContainerControl()
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.PanelControl3 = New DevExpress.XtraEditors.PanelControl()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.PanelControl4 = New DevExpress.XtraEditors.PanelControl()
        Me.gridLevel02 = New DevExpress.XtraGrid.GridControl()
        Me.viewLevel02 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PanelControl5 = New DevExpress.XtraEditors.PanelControl()
        Me.StackPanel2 = New DevExpress.Utils.Layout.StackPanel()
        Me.btnDeleteLevel2 = New DevExpress.XtraEditors.SimpleButton()
        Me.btnAddLevel2 = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.gridLevel01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.viewLevel01, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StackPanel1.SuspendLayout()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainerControl1.SuspendLayout()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl3.SuspendLayout()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl4.SuspendLayout()
        CType(Me.gridLevel02, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.viewLevel02, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl5, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl5.SuspendLayout()
        CType(Me.StackPanel2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StackPanel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'gridLevel01
        '
        Me.gridLevel01.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridLevel01.Location = New System.Drawing.Point(0, 0)
        Me.gridLevel01.MainView = Me.viewLevel01
        Me.gridLevel01.Name = "gridLevel01"
        Me.gridLevel01.Size = New System.Drawing.Size(634, 558)
        Me.gridLevel01.TabIndex = 0
        Me.gridLevel01.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.viewLevel01})
        '
        'viewLevel01
        '
        Me.viewLevel01.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel01.Appearance.FocusedRow.Options.UseFont = True
        Me.viewLevel01.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel01.Appearance.FooterPanel.Options.UseFont = True
        Me.viewLevel01.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel01.Appearance.HeaderPanel.Options.UseFont = True
        Me.viewLevel01.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel01.Appearance.Row.Options.UseFont = True
        Me.viewLevel01.GridControl = Me.gridLevel01
        Me.viewLevel01.IndicatorWidth = 40
        Me.viewLevel01.Name = "viewLevel01"
        Me.viewLevel01.OptionsView.ColumnAutoWidth = False
        Me.viewLevel01.OptionsView.ShowFooter = True
        Me.viewLevel01.OptionsView.ShowGroupPanel = False
        Me.viewLevel01.RowHeight = 20
        '
        'PanelControl1
        '
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.StackPanel1)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl1.Location = New System.Drawing.Point(2, 580)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(634, 40)
        Me.PanelControl1.TabIndex = 1
        '
        'StackPanel1
        '
        Me.StackPanel1.Controls.Add(Me.btnDelete)
        Me.StackPanel1.Controls.Add(Me.btnAdd)
        Me.StackPanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.StackPanel1.Location = New System.Drawing.Point(294, 0)
        Me.StackPanel1.Name = "StackPanel1"
        Me.StackPanel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StackPanel1.Size = New System.Drawing.Size(340, 40)
        Me.StackPanel1.TabIndex = 3
        '
        'btnDelete
        '
        Me.btnDelete.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.Appearance.Options.UseFont = True
        Me.btnDelete.Location = New System.Drawing.Point(248, 6)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(89, 27)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "Delete"
        '
        'btnAdd
        '
        Me.btnAdd.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAdd.Appearance.Options.UseFont = True
        Me.btnAdd.Location = New System.Drawing.Point(153, 6)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(89, 27)
        Me.btnAdd.TabIndex = 1
        Me.btnAdd.Tag = "1"
        Me.btnAdd.Text = "Add"
        '
        'PanelControl2
        '
        Me.PanelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl2.Controls.Add(Me.lblTitle)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl2.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(1500, 32)
        Me.PanelControl2.TabIndex = 3
        '
        'lblTitle
        '
        Me.lblTitle.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTitle.Appearance.Options.UseFont = True
        Me.lblTitle.Location = New System.Drawing.Point(9, 7)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(98, 19)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "LabelControl1"
        '
        'SplitContainerControl1
        '
        Me.SplitContainerControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainerControl1.Location = New System.Drawing.Point(0, 32)
        Me.SplitContainerControl1.Name = "SplitContainerControl1"
        Me.SplitContainerControl1.Panel1.Controls.Add(Me.GroupControl1)
        Me.SplitContainerControl1.Panel1.Text = "Panel1"
        Me.SplitContainerControl1.Panel2.Controls.Add(Me.GroupControl2)
        Me.SplitContainerControl1.Panel2.Text = "Panel2"
        Me.SplitContainerControl1.Size = New System.Drawing.Size(1500, 622)
        Me.SplitContainerControl1.SplitterPosition = 638
        Me.SplitContainerControl1.TabIndex = 4
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.PanelControl3)
        Me.GroupControl1.Controls.Add(Me.PanelControl1)
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(638, 622)
        Me.GroupControl1.TabIndex = 5
        Me.GroupControl1.Text = "Level 1"
        '
        'PanelControl3
        '
        Me.PanelControl3.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl3.Controls.Add(Me.gridLevel01)
        Me.PanelControl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl3.Location = New System.Drawing.Point(2, 22)
        Me.PanelControl3.Name = "PanelControl3"
        Me.PanelControl3.Size = New System.Drawing.Size(634, 558)
        Me.PanelControl3.TabIndex = 1
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.PanelControl4)
        Me.GroupControl2.Controls.Add(Me.PanelControl5)
        Me.GroupControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl2.Location = New System.Drawing.Point(0, 0)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(858, 622)
        Me.GroupControl2.TabIndex = 6
        Me.GroupControl2.Text = "Level 2"
        '
        'PanelControl4
        '
        Me.PanelControl4.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl4.Controls.Add(Me.gridLevel02)
        Me.PanelControl4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelControl4.Location = New System.Drawing.Point(2, 22)
        Me.PanelControl4.Name = "PanelControl4"
        Me.PanelControl4.Size = New System.Drawing.Size(854, 558)
        Me.PanelControl4.TabIndex = 1
        '
        'gridLevel02
        '
        Me.gridLevel02.Dock = System.Windows.Forms.DockStyle.Fill
        Me.gridLevel02.Location = New System.Drawing.Point(0, 0)
        Me.gridLevel02.MainView = Me.viewLevel02
        Me.gridLevel02.Name = "gridLevel02"
        Me.gridLevel02.Size = New System.Drawing.Size(854, 558)
        Me.gridLevel02.TabIndex = 0
        Me.gridLevel02.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.viewLevel02})
        '
        'viewLevel02
        '
        Me.viewLevel02.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel02.Appearance.FocusedRow.Options.UseFont = True
        Me.viewLevel02.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel02.Appearance.FooterPanel.Options.UseFont = True
        Me.viewLevel02.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel02.Appearance.HeaderPanel.Options.UseFont = True
        Me.viewLevel02.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.viewLevel02.Appearance.Row.Options.UseFont = True
        Me.viewLevel02.GridControl = Me.gridLevel02
        Me.viewLevel02.IndicatorWidth = 40
        Me.viewLevel02.Name = "viewLevel02"
        Me.viewLevel02.OptionsView.ColumnAutoWidth = False
        Me.viewLevel02.OptionsView.ShowFooter = True
        Me.viewLevel02.OptionsView.ShowGroupPanel = False
        Me.viewLevel02.RowHeight = 20
        '
        'PanelControl5
        '
        Me.PanelControl5.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl5.Controls.Add(Me.StackPanel2)
        Me.PanelControl5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl5.Location = New System.Drawing.Point(2, 580)
        Me.PanelControl5.Name = "PanelControl5"
        Me.PanelControl5.Size = New System.Drawing.Size(854, 40)
        Me.PanelControl5.TabIndex = 1
        '
        'StackPanel2
        '
        Me.StackPanel2.Controls.Add(Me.btnDeleteLevel2)
        Me.StackPanel2.Controls.Add(Me.btnAddLevel2)
        Me.StackPanel2.Dock = System.Windows.Forms.DockStyle.Right
        Me.StackPanel2.Location = New System.Drawing.Point(514, 0)
        Me.StackPanel2.Name = "StackPanel2"
        Me.StackPanel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.StackPanel2.Size = New System.Drawing.Size(340, 40)
        Me.StackPanel2.TabIndex = 4
        '
        'btnDeleteLevel2
        '
        Me.btnDeleteLevel2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDeleteLevel2.Appearance.Options.UseFont = True
        Me.btnDeleteLevel2.Location = New System.Drawing.Point(248, 6)
        Me.btnDeleteLevel2.Name = "btnDeleteLevel2"
        Me.btnDeleteLevel2.Size = New System.Drawing.Size(89, 27)
        Me.btnDeleteLevel2.TabIndex = 2
        Me.btnDeleteLevel2.Text = "Delete"
        '
        'btnAddLevel2
        '
        Me.btnAddLevel2.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAddLevel2.Appearance.Options.UseFont = True
        Me.btnAddLevel2.Location = New System.Drawing.Point(153, 6)
        Me.btnAddLevel2.Name = "btnAddLevel2"
        Me.btnAddLevel2.Size = New System.Drawing.Size(89, 27)
        Me.btnAddLevel2.TabIndex = 1
        Me.btnAddLevel2.Tag = "1"
        Me.btnAddLevel2.Text = "Add"
        '
        'frmCWEquipGroup
        '
        Me.AccessibleDescription = "frmCWEquipGroup"
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1500, 654)
        Me.Controls.Add(Me.SplitContainerControl1)
        Me.Controls.Add(Me.PanelControl2)
        Me.IconOptions.ShowIcon = False
        Me.Name = "frmCWEquipGroup"
        Me.Text = "Equipment Group"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.gridLevel01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.viewLevel01, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StackPanel1.ResumeLayout(False)
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        Me.PanelControl2.PerformLayout()
        CType(Me.SplitContainerControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainerControl1.ResumeLayout(False)
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.PanelControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl3.ResumeLayout(False)
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        CType(Me.PanelControl4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl4.ResumeLayout(False)
        CType(Me.gridLevel02, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.viewLevel02, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl5, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl5.ResumeLayout(False)
        CType(Me.StackPanel2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StackPanel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents gridLevel01 As DevExpress.XtraGrid.GridControl
    Friend WithEvents viewLevel01 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents btnAdd As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents lblTitle As DevExpress.XtraEditors.LabelControl
    Friend WithEvents SplitContainerControl1 As DevExpress.XtraEditors.SplitContainerControl
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents PanelControl3 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents PanelControl4 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents gridLevel02 As DevExpress.XtraGrid.GridControl
    Friend WithEvents viewLevel02 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents PanelControl5 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents btnAddLevel2 As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents StackPanel1 As DevExpress.Utils.Layout.StackPanel
    Friend WithEvents btnDelete As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents StackPanel2 As DevExpress.Utils.Layout.StackPanel
    Friend WithEvents btnDeleteLevel2 As DevExpress.XtraEditors.SimpleButton
End Class
