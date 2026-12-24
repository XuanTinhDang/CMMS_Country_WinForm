<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmZoomPicture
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
        Me.picEquipment = New DevExpress.XtraEditors.PictureEdit()
        CType(Me.picEquipment.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'picEquipment
        '
        Me.picEquipment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picEquipment.Location = New System.Drawing.Point(0, 0)
        Me.picEquipment.Name = "picEquipment"
        Me.picEquipment.Properties.ShowCameraMenuItem = DevExpress.XtraEditors.Controls.CameraMenuItemVisibility.[Auto]
        Me.picEquipment.Size = New System.Drawing.Size(1193, 988)
        Me.picEquipment.TabIndex = 1
        '
        'FrmZoomDevice
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1193, 988)
        Me.Controls.Add(Me.picEquipment)
        Me.IconOptions.ShowIcon = False
        Me.Name = "FrmZoomDevice"
        Me.Text = "Zoom picture"
        CType(Me.picEquipment.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents picEquipment As DevExpress.XtraEditors.PictureEdit
End Class
