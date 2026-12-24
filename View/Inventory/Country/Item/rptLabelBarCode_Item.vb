Imports DevExpress.XtraReports
Imports Model
Imports Controller
Public Class rptLabelBarCode_Item
    Public Sub ShowReport(code As String, code2 As String, name As String)
        Dim dlg As New frmShowReport()
        Untils.ShowWaitDialog(dlg, "Loading...")
        Try

            Me.cellBarcode.Text = code.ToUpper
            Me.cellCode.Text = String.Format("Code: {0}", code)
            Me.cellItemCode2.Text = String.Format("Ref code: {0}", code2)
            Me.cellItemName.Text = String.Format("Name: {0}", name)

            Me.CreateDocument()

            dlg.PrintControl1.PrintingSystem = Me.PrintingSystem
            dlg.Name = System.Reflection.MethodBase.GetCurrentMethod().ReflectedType.FullName
            dlg.Text = "Print Barcode"
            Untils.ShowForm(dlg)
        Catch ex As Exception
            Untils.ShowMessageBox(ex.Message)
        Finally
            Untils.CloseWaitDialog()
        End Try

    End Sub
End Class