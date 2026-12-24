<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmDashboard_CW_LookupRuntimeInMonth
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
        Me.panelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.btnSelect = New DevExpress.XtraEditors.SimpleButton()
        Me.panelControl2 = New DevExpress.XtraEditors.PanelControl()
        Me.grid = New DevExpress.XtraGrid.GridControl()
        Me.view = New DevExpress.XtraGrid.Views.Grid.GridView()
        CType(Me.panelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelControl1.SuspendLayout()
        CType(Me.panelControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelControl2.SuspendLayout()
        CType(Me.grid, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.view, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'panelControl1
        '
        Me.panelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.panelControl1.Controls.Add(Me.btnClose)
        Me.panelControl1.Controls.Add(Me.btnSelect)
        Me.panelControl1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.panelControl1.Location = New System.Drawing.Point(0, 542)
        Me.panelControl1.Name = "panelControl1"
        Me.panelControl1.Size = New System.Drawing.Size(934, 43)
        Me.panelControl1.TabIndex = 30
        '
        'btnClose
        '
        Me.btnClose.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.btnClose.Appearance.Options.UseFont = True
        Me.btnClose.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnClose.Location = New System.Drawing.Point(475, 6)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(113, 29)
        Me.btnClose.TabIndex = 6
        Me.btnClose.Text = "Close"
        '
        'btnSelect
        '
        Me.btnSelect.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.btnSelect.Appearance.Options.UseFont = True
        Me.btnSelect.ImageOptions.Location = DevExpress.XtraEditors.ImageLocation.MiddleLeft
        Me.btnSelect.Location = New System.Drawing.Point(351, 6)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Size = New System.Drawing.Size(113, 29)
        Me.btnSelect.TabIndex = 6
        Me.btnSelect.Text = "Export Excel"
        '
        'panelControl2
        '
        Me.panelControl2.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.panelControl2.Controls.Add(Me.grid)
        Me.panelControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelControl2.Location = New System.Drawing.Point(0, 0)
        Me.panelControl2.Name = "panelControl2"
        Me.panelControl2.Size = New System.Drawing.Size(934, 542)
        Me.panelControl2.TabIndex = 31
        '
        'grid
        '
        Me.grid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grid.Location = New System.Drawing.Point(0, 0)
        Me.grid.MainView = Me.view
        Me.grid.Name = "grid"
        Me.grid.Size = New System.Drawing.Size(934, 542)
        Me.grid.TabIndex = 3
        Me.grid.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.view})
        '
        'view
        '
        Me.view.Appearance.FocusedRow.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.view.Appearance.FocusedRow.Options.UseFont = True
        Me.view.Appearance.FooterPanel.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.view.Appearance.FooterPanel.Options.UseFont = True
        Me.view.Appearance.HeaderPanel.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.view.Appearance.HeaderPanel.Options.UseFont = True
        Me.view.Appearance.Row.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.view.Appearance.Row.Options.UseFont = True
        Me.view.DetailHeight = 377
        Me.view.GridControl = Me.grid
        Me.view.IndicatorWidth = 35
        Me.view.Name = "view"
        Me.view.OptionsView.ShowFooter = True
        Me.view.OptionsView.ShowGroupPanel = False
        '
        'frmDashboard_CW_LookupRuntimeInMonth
        '
        Me.Appearance.Options.UseFont = True
        Me.AutoScaleDimensions = New System.Drawing.SizeF(7.0!, 14.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(934, 585)
        Me.Controls.Add(Me.panelControl2)
        Me.Controls.Add(Me.panelControl1)
        Me.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.KeyPreview = True
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmDashboard_CW_LookupRuntimeInMonth"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Drill down"
        CType(Me.panelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelControl1.ResumeLayout(False)
        CType(Me.panelControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelControl2.ResumeLayout(False)
        CType(Me.grid, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.view, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Private WithEvents panelControl1 As DevExpress.XtraEditors.PanelControl
    Private WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Private WithEvents btnSelect As DevExpress.XtraEditors.SimpleButton
    Private WithEvents panelControl2 As DevExpress.XtraEditors.PanelControl
    Private WithEvents grid As DevExpress.XtraGrid.GridControl
    Private WithEvents view As DevExpress.XtraGrid.Views.Grid.GridView
End Class
