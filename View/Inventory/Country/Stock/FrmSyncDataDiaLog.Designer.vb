<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSyncDataDiaLog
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
        Me.chkFunction = New DevExpress.XtraEditors.CheckedListBoxControl()
        Me.grpButton = New DevExpress.XtraEditors.PanelControl()
        Me.btnOK = New DevExpress.XtraEditors.SimpleButton()
        Me.btnClose = New DevExpress.XtraEditors.SimpleButton()
        Me.PanelControl1 = New DevExpress.XtraEditors.PanelControl()
        Me.lblFormName = New DevExpress.XtraEditors.LabelControl()
        Me.StackPanel1 = New DevExpress.Utils.Layout.StackPanel()
        CType(Me.chkFunction, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grpButton, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpButton.SuspendLayout()
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.PanelControl1.SuspendLayout()
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.StackPanel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'chkFunction
        '
        Me.chkFunction.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.chkFunction.Appearance.Options.UseFont = True
        Me.chkFunction.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chkFunction.Items.AddRange(New DevExpress.XtraEditors.Controls.CheckedListBoxItem() {New DevExpress.XtraEditors.Controls.CheckedListBoxItem("BH", "ProConCo Biên Hoà", System.Windows.Forms.CheckState.Checked), New DevExpress.XtraEditors.Controls.CheckedListBoxItem("DN", "Premix Đồng Nai", System.Windows.Forms.CheckState.Checked), New DevExpress.XtraEditors.Controls.CheckedListBoxItem("NA", "AnCo Nghệ An", System.Windows.Forms.CheckState.Checked), New DevExpress.XtraEditors.Controls.CheckedListBoxItem("HG", "AnCo Hậu Giang", System.Windows.Forms.CheckState.Checked), New DevExpress.XtraEditors.Controls.CheckedListBoxItem("HP", "ProConCo Hải Phòng", System.Windows.Forms.CheckState.Checked), New DevExpress.XtraEditors.Controls.CheckedListBoxItem("VP", "Deheus Vĩnh Phúc", System.Windows.Forms.CheckState.Checked)})
        Me.chkFunction.Location = New System.Drawing.Point(0, 29)
        Me.chkFunction.Name = "chkFunction"
        Me.chkFunction.Size = New System.Drawing.Size(791, 268)
        Me.chkFunction.TabIndex = 14
        '
        'grpButton
        '
        Me.grpButton.Controls.Add(Me.StackPanel1)
        Me.grpButton.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.grpButton.Location = New System.Drawing.Point(0, 297)
        Me.grpButton.Name = "grpButton"
        Me.grpButton.Size = New System.Drawing.Size(791, 40)
        Me.grpButton.TabIndex = 13
        '
        'btnOK
        '
        Me.btnOK.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnOK.Appearance.Options.UseFont = True
        Me.btnOK.Location = New System.Drawing.Point(141, 4)
        Me.btnOK.Name = "btnOK"
        Me.btnOK.Size = New System.Drawing.Size(95, 27)
        Me.btnOK.TabIndex = 8
        Me.btnOK.Text = "synchronized"
        '
        'btnClose
        '
        Me.btnClose.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClose.Appearance.Options.UseFont = True
        Me.btnClose.Location = New System.Drawing.Point(242, 4)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(95, 27)
        Me.btnClose.TabIndex = 7
        Me.btnClose.Text = "Close"
        '
        'PanelControl1
        '
        Me.PanelControl1.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder
        Me.PanelControl1.Controls.Add(Me.lblFormName)
        Me.PanelControl1.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelControl1.Location = New System.Drawing.Point(0, 0)
        Me.PanelControl1.Name = "PanelControl1"
        Me.PanelControl1.Size = New System.Drawing.Size(791, 29)
        Me.PanelControl1.TabIndex = 12
        '
        'lblFormName
        '
        Me.lblFormName.Appearance.Font = New System.Drawing.Font("Tahoma", 9.0!)
        Me.lblFormName.Appearance.Options.UseFont = True
        Me.lblFormName.Location = New System.Drawing.Point(11, 6)
        Me.lblFormName.Name = "lblFormName"
        Me.lblFormName.Size = New System.Drawing.Size(213, 14)
        Me.lblFormName.TabIndex = 2
        Me.lblFormName.Text = "Synchronize inventory data of factories"
        '
        'StackPanel1
        '
        Me.StackPanel1.Controls.Add(Me.btnClose)
        Me.StackPanel1.Controls.Add(Me.btnOK)
        Me.StackPanel1.Dock = System.Windows.Forms.DockStyle.Right
        Me.StackPanel1.LayoutDirection = DevExpress.Utils.Layout.StackPanelLayoutDirection.RightToLeft
        Me.StackPanel1.Location = New System.Drawing.Point(449, 2)
        Me.StackPanel1.Name = "StackPanel1"
        Me.StackPanel1.Size = New System.Drawing.Size(340, 36)
        Me.StackPanel1.TabIndex = 9
        '
        'FrmSyncDataDiaLog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(791, 337)
        Me.Controls.Add(Me.chkFunction)
        Me.Controls.Add(Me.grpButton)
        Me.Controls.Add(Me.PanelControl1)
        Me.IconOptions.ShowIcon = False
        Me.Name = "FrmSyncDataDiaLog"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Synchronize inventory data of factories"
        CType(Me.chkFunction, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grpButton, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpButton.ResumeLayout(False)
        CType(Me.PanelControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.PanelControl1.ResumeLayout(False)
        Me.PanelControl1.PerformLayout()
        CType(Me.StackPanel1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.StackPanel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents chkFunction As DevExpress.XtraEditors.CheckedListBoxControl
    Friend WithEvents grpButton As DevExpress.XtraEditors.PanelControl
    Friend WithEvents btnOK As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents btnClose As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents PanelControl1 As DevExpress.XtraEditors.PanelControl
    Friend WithEvents lblFormName As DevExpress.XtraEditors.LabelControl
    Friend WithEvents StackPanel1 As DevExpress.Utils.Layout.StackPanel
End Class
