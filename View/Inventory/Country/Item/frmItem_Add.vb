Imports System
Imports System.Data

Imports DevExpress
Imports DevExpress.XtraGrid
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraGrid.Views.Grid.ViewInfo
Imports DevExpress.XtraEditors.Repository
Imports DevExpress.XtraGrid.Columns
Imports DevExpress.Utils
Imports Controller
Imports Model
Imports coreBase
Public Class frmItem_Add

    Public Shared INPUT_DATA_ROW As DataRow


    Public Shared OUTPUT_RESULT As Boolean

    Dim DocNumber As Integer
    Dim DocYear As Integer


    Sub New()
        InitializeComponent()
        Untils.ChangeLanguage(Me)
        InitForm()
    End Sub


    Private Sub InitForm()
        Try

            Untils.ShowWaitDialog(Me, "Loading...")

            Me.chkActive.Checked = True

            Dim tblCategory As New DataTable
            tblCategory = ItemCategoryCtrl.GetList("", "", GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbCategory, tblCategory, "Code", "Name")


            Dim tblGroup1 As New DataTable
            tblGroup1 = ItemTypeCtrl.GetList("", "", GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbItemGroup1, tblGroup1, "Code", "Name")

            Dim tblCostCenter As New DataTable
            tblCostCenter = ItemCostCenterCtrl.GetList("", "", "", GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbCostCenter, tblCostCenter, "Code", "Name")


            Dim tblUnit As New DataTable
            tblUnit = UnitCtrl.GetList(GlobalData.STRERROR)
            CodeUnit.InitLookupEdit(cmbUnit, tblUnit, "Code", "Name")


            GetNewItemCode()


            OUTPUT_RESULT = False
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub


    Private Sub GetNewItemCode()
        Try

            GlobalData.STRERROR = ""
            Me.DocNumber = 1
            Me.DocYear = Now.Date.Year

            Dim code As String = ""
            Me.DocNumber = ItemCtrl.GetNewCode(Me.DocYear, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            code = String.Format("{0}{1:0000#}", Me.DocYear.ToString().Substring(2), Me.DocNumber).Trim.ToUpper
            Me.txtCode.Text = code.ToString
            bccQRCode.Text = code

        Catch ex As Exception

        End Try
    End Sub



    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        OUTPUT_RESULT = False
        Me.Close()
    End Sub




    Private Sub btnBrowsePicture_Click(sender As Object, e As EventArgs) Handles btnBrowsePicture.Click
        Try
            Dim listFileSelected As New List(Of String)

            Dim filterFile As String = "JPEGs|*.jpg|PNG|*.png|GIFs|*.gif|Bitmaps|*.bmp|All Files|*.*"

            Untils.ShowDialogSelectFiles(listFileSelected, filterFile, False)

            If listFileSelected.Count <= 0 Then Return
            Dim fileName As String = listFileSelected(0)

            Me.pctImage.Image = Image.FromFile(fileName)
            pctImage.Tag = fileName


        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnClearPicture_Click(sender As Object, e As EventArgs) Handles btnClearPicture.Click
        Try

            Me.pctImage.Image = Nothing
            pctImage.Tag = ""

        Catch ex As Exception

        End Try
    End Sub


#Region "Save data"

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If CheckDataIsValid() = False Then Return
            Untils.ShowWaitDialog(Me, "Saving...")

            Dim info As New ItemInfo
            info.Code = Untils.Null2Empty(txtCode.Text)
            info.Code2 = Untils.Null2Empty(txtCode2.Text)
            info.ExtCode = Untils.Null2Empty(txtExtCode.Text)
            info.Name = Untils.Null2Empty(txtName.Text)
            info.Name2 = Untils.Null2Empty(txtName2.Text)
            info.UOM = Untils.Null2Empty(cmbUnit.EditValue)
            info.ItemCategoryCode = Untils.Null2Empty(cmbCategory.EditValue)
            info.ItemGroup1 = Untils.Null2Empty(cmbItemGroup1.EditValue)
            info.ItemGroup2 = ""
            info.ItemGroup3 = ""
            info.ItemGroup4 = txtPlacement.Text
            info.Specification = Untils.Null2Empty(txtSpec.Text)
            info.UnitPrice = Untils.Null2ZeroInt(txtMaxStock.EditValue)
            info.UnitCost = 0
            info.SafetyStock = Untils.Null2Zero(txtSafetyStock.EditValue)

            info.VAT = 10
            info.Duration = Untils.Null2ZeroInt(txtDuration.EditValue)
            info.DocNumber = Me.DocNumber
            info.DocYear = Me.DocYear
            info.CostCenter = Untils.Null2Empty(cmbCostCenter.EditValue)

            info.TransactionCode = ""
            info.ItemField1 = ""
            info.ItemField2 = ""
            info.ItemField3 = ""
            info.Manufacture = Untils.Null2Empty(txtManufacturedBy.Text)
            info.OrigrinCode = ""
            info.Description = Untils.Null2Empty(txtDescription.Text)
            info.Active = CInt(IIf(Me.chkActive.Checked = True, 1, 0))
            info.AddWho = GlobalData.configSystem.UserName
            info.AddDate = Now
            info.EditWho = GlobalData.configSystem.UserName
            info.EditDate = Now


            Dim targetPicture As String = ""
            Dim sourceFile As String = Untils.Null2Empty(Me.pctImage.Tag)

            If sourceFile <> "" Then
                Try

                    If GlobalData.PATH_PICTURE_ITEM <> "" Then
                        If System.IO.Directory.Exists(GlobalData.PATH_PICTURE_ITEM) = False Then
                            System.IO.Directory.CreateDirectory(GlobalData.PATH_PICTURE_ITEM)
                        End If

                        Dim fileExt As String = System.IO.Path.GetExtension(sourceFile)
                        Dim fileName As String = String.Format("{0}{1}", info.Code, fileExt)

                        targetPicture = System.IO.Path.Combine(GlobalData.PATH_PICTURE_ITEM, fileName)
                        System.IO.File.Copy(sourceFile, targetPicture, True)

                    End If
                Catch ex As Exception

                End Try
            End If
            info.Picture = targetPicture


            GlobalData.STRERROR = ""
            ItemCtrl.Insert(info, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
            End If

            If Me.chkPrintQRCode.Checked = True Then
                Dim rpt As New rptLabelBarCode_Item
                rpt.ShowReport(info.Code, info.Name, info.Code2)
            End If


            OUTPUT_RESULT = True
            Me.Close()
        Catch ex As Exception
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub


    Private Function CheckDataIsValid() As Boolean
        Dim result As Boolean = False

        Try
            Dim code As String = Untils.Null2Empty(Me.txtCode.Text)

            GlobalData.STRERROR = ""
            Dim flag As Boolean = ItemCtrl.CheckCodeIsExist(code, GlobalData.STRERROR)

            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return result
            End If


            If flag = True Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox(String.Format("Mã hàng đã tồn tại {0}Vui lòng thử lại", Environment.NewLine))
                Else
                    Untils.ShowMessageBox(String.Format("Product code already exists {0}Please try again", Environment.NewLine))
                End If
                GetNewItemCode()
                Return result
            End If


            If code = "" Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox("Mã vật tư không được để trống")
                Else
                    Untils.ShowMessageBox("Material code cannot be left empty")
                End If
                Me.txtCode.Focus()
                Return result
            End If

            If Me.txtName.Text.Trim() = "" Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox("Tên vật tư không được để trống")
                Else
                    Untils.ShowMessageBox("Material name cannot be left empty")
                End If
                Me.txtName.Focus()
                Return result
            End If


            If Me.cmbUnit.ItemIndex < 0 Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox("Đơn vị không được để trống")
                Else
                    Untils.ShowMessageBox("Unit cannot be left empty")
                End If
                Me.cmbUnit.Focus()
                Return result
            End If


            If Me.cmbCategory.ItemIndex < 0 Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox("Loại vật tư không được để trống")
                Else
                    Untils.ShowMessageBox("Material type cannot be left empty")
                End If
                Me.cmbCategory.Focus()
                Return result
            End If


            'If Me.cmbItemGroup1.ItemIndex < 0 Then
            '    If GlobalData.LANGUAGE = "VN" Then
            '        Untils.ShowMessageBox("Loại vật tư không được để trống")
            '    Else
            '        Untils.ShowMessageBox("Material type cannot be left empty")
            '    End If
            '    Me.cmbItemGroup1.Focus()
            '    Return result
            'End If


            If Untils.Null2Zero(Me.txtSafetyStock.EditValue) <= 0 Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox("Tồn kho tối thiểu phải lớn hơn 0")
                Else
                    Untils.ShowMessageBox("Minimum stock must be greater than 0")
                End If
                Me.txtSafetyStock.Focus()
                Return result
            End If

            If Untils.Null2Zero(Me.txtMaxStock.EditValue) <= 0 Then
                If GlobalData.LANGUAGE = "VN" Then
                    Untils.ShowMessageBox("Tồn kho tối thiểu phải lớn hơn 0")
                Else
                    Untils.ShowMessageBox("Minimum stock must be greater than 0")
                End If
                Me.txtSafetyStock.Focus()
                Return result
            End If
            result = True
        Catch ex As Exception

        End Try

        Return result
    End Function
#End Region

End Class