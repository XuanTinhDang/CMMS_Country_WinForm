Public Class FrmListForm
    Dim tblSource As New DataTable
    Dim tblUsers As New DataTable
    '  Dim repositoryItemButtonEdit As New RepositoryItemButtonEdit
    Dim flagForm As Boolean = False
    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub
    Private Sub InitForm()
        Try
            Untils.ShowWaitDialog(Me, "Loading...")
            InitGrid()

        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)

        Finally
            Untils.CloseWaitDialog()
        End Try
    End Sub
    Private Sub InitGrid()
        Try
            tblSource.Columns.Add("FormName", GetType(String))
            tblSource.Columns.Add("Caption", GetType(String))
            tblSource.Columns.Add("Select", GetType(Boolean))

            For Each form As DevExpress.XtraEditors.XtraForm In Me.MdiChildren
                Dim formnama As String = form.Name
                Dim formtext As String = form.Text
            Next




            Dim myAssembly As System.Reflection.Assembly = System.Reflection.Assembly.GetExecutingAssembly()
            Dim types As Type() = myAssembly.GetTypes()
            Dim r As DataRow
            For Each t As Type In types
                'Me.Text = t.BaseType.ToString
                'Me.Text = t.Name
                If UCase(t.BaseType.ToString) = "DevExpress.XtraEditors.XtraForm".ToUpper And (t.Name <> "FrmListForm" And t.Name <> "FrmMain" And t.Name <> "FrmLogin" And t.Name <> "FrmResetPassword" And t.Name IsNot ("FrmDash*")) Then
                    'MessageBox.Show(t.Name)
                    r = tblSource.NewRow
                    r("FormName") = t.Name
                    Dim frm As New DevExpress.XtraEditors.XtraForm()
                    Dim assemblyName As String = System.Reflection.Assembly.GetEntryAssembly().GetName().Name.Replace(" ", "_")
                    Dim myType As Type = Type.[GetType](Convert.ToString(assemblyName & Convert.ToString(".")) & t.Name)
                    frm = DirectCast(Activator.CreateInstance(myType), DevExpress.XtraEditors.XtraForm)

                    Dim caption As String = frm.Text
                    ' CType(Activator.CreateInstance(t), DevExpress.XtraEditors.XtraForm).Text
                    r("Caption") = caption ' CType(Activator.CreateInstance(t), DevExpress.XtraEditors.XtraForm).Text
                    r("Select") = False
                    tblSource.Rows.Add(r)
                End If
            Next
            If tblSource.Rows.Count > 0 Then
                GridControl1.DataSource = tblSource
            End If

        Catch ex As Exception
            Untils.ShowMessageBoxAutoHide(ex.ToString)
            If tblSource.Rows.Count > 0 Then
                GridControl1.DataSource = tblSource
            End If
        End Try
    End Sub
End Class