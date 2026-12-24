<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        Me.txtUserName = New DevExpress.XtraEditors.TextEdit()
        Me.txtPassword = New DevExpress.XtraEditors.TextEdit()
        Me.btnSignIn = New DevExpress.XtraEditors.SimpleButton()
        Me.chkRemember = New DevExpress.XtraEditors.CheckEdit()
        Me.lblMessage = New DevExpress.XtraEditors.LabelControl()
        Me.linkResetPass = New DevExpress.XtraEditors.HyperlinkLabelControl()
        CType(Me.txtUserName.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.txtPassword.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.chkRemember.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtUserName
        '
        Me.txtUserName.EditValue = "Admin"
        Me.txtUserName.EnterMoveNextControl = True
        Me.txtUserName.Location = New System.Drawing.Point(54, 34)
        Me.txtUserName.Name = "txtUserName"
        Me.txtUserName.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtUserName.Properties.Appearance.Options.UseFont = True
        Me.txtUserName.Properties.ContextImageOptions.Image = CType(resources.GetObject("txtUserName.Properties.ContextImageOptions.Image"), System.Drawing.Image)
        Me.txtUserName.Properties.NullValuePrompt = "User name"
        Me.txtUserName.Size = New System.Drawing.Size(367, 30)
        Me.txtUserName.TabIndex = 0
        '
        'txtPassword
        '
        Me.txtPassword.EditValue = "i@s"
        Me.txtPassword.EnterMoveNextControl = True
        Me.txtPassword.Location = New System.Drawing.Point(54, 76)
        Me.txtPassword.Name = "txtPassword"
        Me.txtPassword.Properties.Appearance.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtPassword.Properties.Appearance.Options.UseFont = True
        Me.txtPassword.Properties.ContextImageOptions.Image = CType(resources.GetObject("txtPassword.Properties.ContextImageOptions.Image"), System.Drawing.Image)
        Me.txtPassword.Properties.NullValuePrompt = "Password"
        Me.txtPassword.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtPassword.Size = New System.Drawing.Size(367, 30)
        Me.txtPassword.TabIndex = 1
        '
        'btnSignIn
        '
        Me.btnSignIn.Appearance.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSignIn.Appearance.Options.UseFont = True
        Me.btnSignIn.Location = New System.Drawing.Point(54, 177)
        Me.btnSignIn.Name = "btnSignIn"
        Me.btnSignIn.Size = New System.Drawing.Size(367, 39)
        Me.btnSignIn.TabIndex = 2
        Me.btnSignIn.Text = "Sign in"
        '
        'chkRemember
        '
        Me.chkRemember.Location = New System.Drawing.Point(54, 114)
        Me.chkRemember.Name = "chkRemember"
        Me.chkRemember.Properties.Caption = "Remember me"
        Me.chkRemember.Size = New System.Drawing.Size(92, 19)
        Me.chkRemember.TabIndex = 5
        '
        'lblMessage
        '
        Me.lblMessage.Appearance.ForeColor = System.Drawing.Color.Red
        Me.lblMessage.Appearance.Options.UseForeColor = True
        Me.lblMessage.Location = New System.Drawing.Point(54, 138)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(173, 13)
        Me.lblMessage.TabIndex = 6
        Me.lblMessage.Text = "(*) Incorrect username or password"
        Me.lblMessage.Visible = False
        '
        'linkResetPass
        '
        Me.linkResetPass.Location = New System.Drawing.Point(315, 120)
        Me.linkResetPass.Name = "linkResetPass"
        Me.linkResetPass.Size = New System.Drawing.Size(102, 13)
        Me.linkResetPass.TabIndex = 8
        Me.linkResetPass.Text = "Reset your password"
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(473, 228)
        Me.Controls.Add(Me.linkResetPass)
        Me.Controls.Add(Me.lblMessage)
        Me.Controls.Add(Me.chkRemember)
        Me.Controls.Add(Me.btnSignIn)
        Me.Controls.Add(Me.txtPassword)
        Me.Controls.Add(Me.txtUserName)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.IconOptions.ShowIcon = False
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmLogin"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sign in"
        CType(Me.txtUserName.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.txtPassword.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.chkRemember.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtUserName As DevExpress.XtraEditors.TextEdit
    Friend WithEvents txtPassword As DevExpress.XtraEditors.TextEdit
    Friend WithEvents btnSignIn As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents chkRemember As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents lblMessage As DevExpress.XtraEditors.LabelControl
    Friend WithEvents linkResetPass As DevExpress.XtraEditors.HyperlinkLabelControl
End Class
