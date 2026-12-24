<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmListEmployee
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
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.StackPanel1 = New DevExpress.Utils.Layout.StackPanel()
        Me.btnExit = New DevExpress.XtraEditors.SimpleButton()
        Me.btnRefresh = New DevExpress.XtraEditors.SimpleButton()
        Me.btnExportExcel = New DevExpress.XtraEditors.SimpleButton()
        Me.btnNew = New DevExpress.XtraEditors.SimpleButton()
        Me.ControlEmployee = New DevExpress.XtraGrid.GridControl()
        Me.viewEmployee = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.PanelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.lblTitle = New DevExpress.XtraEditors.LabelControl()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StackPanel1.SuspendLayout()
        CType(Me.ControlEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.viewEmployee, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl2.SuspendLayout()
        Me.SuspendLayout()
        '
        'PanelControl1
        '
        Me.PanelControl1.Controls.Add(Me.StackPanel1)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelControl1.Location = New System.Drawing.Point(0, 547)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(908, 40)
        Me.PanelControl1.TabIndex = 0
        '
        'StackPanel1
        '
        Me.StackPanel1.Controls.Add(Me.btnExit)
        Me.StackPanel1.Controls.Add(Me.btnRefresh)
        Me.StackPanel1.Controls.Add(Me.btnExportExcel)
        Me.StackPanel1.Controls.Add(Me.btnNew)
        Me.StackPanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.StackPanel1.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft
        Me.StackPanel1.Location = New System.Drawing.Point(443, 2)
        Me.StackPanel1.Name = "StackPanel1"
        Me.StackPanel1.Size = New System.Drawing.Size(463, 36)
        Me.StackPanel1.TabIndex = 3
        '
        'btnExit
        '
        Me.btnExit.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.btnExit.Appearance.Options.UseFont = True
        Me.btnExit.Location = New System.Drawing.Point(370, 4)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(90, 27)
        Me.btnExit.TabIndex = 0
        Me.btnExit.Text = "Exit"
        '
        'btnRefresh
        '
        Me.btnRefresh.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRefresh.Appearance.Options.UseFont = True
        Me.btnRefresh.Location = New System.Drawing.Point(274, 4)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(90, 27)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "Refresh"
        '
        'btnExportExcel
        '
        Me.btnExportExcel.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.btnExportExcel.Appearance.Options.UseFont = True
        Me.btnExportExcel.Location = New System.Drawing.Point(178, 4)
        Me.btnExportExcel.Name = "btnExportExcel"
        Me.btnExportExcel.Size = New System.Drawing.Size(90, 27)
        Me.btnExportExcel.TabIndex = 0
        Me.btnExportExcel.Text = "Export excels"
        '
        'btnNew
        '
        Me.btnNew.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.btnNew.Appearance.Options.UseFont = True
        Me.btnNew.Location = New System.Drawing.Point(50, 4)
        Me.btnNew.Name = "btnNew"
        Me.btnNew.Size = New System.Drawing.Size(122, 27)
        Me.btnNew.TabIndex = 0
        Me.btnNew.Text = "New employee"
        '
        'ControlEmployee
        '
        Me.ControlEmployee.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ControlEmployee.Location = New System.Drawing.Point(0, 32)
        Me.ControlEmployee.MainView = Me.viewEmployee
        Me.ControlEmployee.Name = "ControlEmployee"
        Me.ControlEmployee.Size = New System.Drawing.Size(908, 515)
        Me.ControlEmployee.TabIndex = 1
        Me.ControlEmployee.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.viewEmployee})
        '
        'viewEmployee
        '
        Me.viewEmployee.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.viewEmployee.Appearance.FocusedRow.Options.UseFont = True
        Me.viewEmployee.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.viewEmployee.Appearance.FooterPanel.Options.UseFont = True
        Me.viewEmployee.Appearance.GroupPanel.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.viewEmployee.Appearance.GroupPanel.Options.UseFont = True
        Me.viewEmployee.Appearance.GroupRow.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.viewEmployee.Appearance.GroupRow.Options.UseFont = True
        Me.viewEmployee.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.viewEmployee.Appearance.HeaderPanel.Options.UseFont = True
        Me.viewEmployee.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.viewEmployee.Appearance.Row.Options.UseFont = True
        Me.viewEmployee.GridControl = Me.ControlEmployee
        Me.viewEmployee.IndicatorWidth = 35
        Me.viewEmployee.Name = "viewEmployee"
        Me.viewEmployee.OptionsView.ShowAutoFilterRow = True
        Me.viewEmployee.OptionsView.ShowGroupPanel = False
        '
        'PanelControl2
        '
        Me.PanelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl2.Controls.Add(Me.lblTitle)
        Me.PanelControl2.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl2.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl2.Name = "PanelControl2"
        Me.PanelControl2.Size = New System.Drawing.Size(908, 32)
        Me.PanelControl2.TabIndex = 4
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
        'FrmListEmployee
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(908, 587)
        Me.Controls.Add(Me.ControlEmployee)
        Me.Controls.Add(Me.PanelControl1)
        Me.Controls.Add(Me.PanelControl2)
        Me.IconOptions.ShowIcon = False
        Me.Name = "FrmListEmployee"
        Me.Text = "Employees list"
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StackPanel1.ResumeLayout(False)
        CType(Me.ControlEmployee, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.viewEmployee, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PanelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl2.ResumeLayout(False)
        Me.PanelControl2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents btnExit As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnExportExcel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnNew As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnRefresh As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents ControlEmployee As DevExpress.XtraGrid.GridControl
    Friend WithEvents viewEmployee As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents StackPanel1 As DevExpress.Utils.Layout.StackPanel
    Friend WithEvents PanelControl2 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents lblTitle As DevExpress.XtraEditors.LabelControl
End Class
