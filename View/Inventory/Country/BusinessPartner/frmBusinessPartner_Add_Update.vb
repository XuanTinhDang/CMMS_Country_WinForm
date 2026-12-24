Imports Controller
Imports Model

Public Class frmBusinessPartner_Add_Update
    Public Shared INPUT_DATA_ROW As DataRow
    Public Shared INPUT_TYPE As String
    Public Shared OUTPUT_RESULT As Boolean

    Sub New()
        InitializeComponent()
        InitForm()
        Untils.ChangeLanguage(Me)
    End Sub


    Private Sub InitForm()
        Try

            Untils.ShowWaitDialog(Me, "Loading...")

            If INPUT_TYPE = "U" Then
                Me.Text = "Edit Equipment Category"

                Me.txtCode.Text = Untils.Null2Empty(INPUT_DATA_ROW("Code"))
                Me.txtAddress.Text = Untils.Null2Empty(INPUT_DATA_ROW("Address"))
                Me.txtName.Text = Untils.Null2Empty(INPUT_DATA_ROW("Name"))
                Me.txtPhone.Text = Untils.Null2Empty(INPUT_DATA_ROW("ContactPhone"))
                Me.txtEmail.Text = Untils.Null2Empty(INPUT_DATA_ROW("ContactEmail"))
                Me.txtTaxCode.Text = Untils.Null2Empty(INPUT_DATA_ROW("TaxCode"))
                Me.txtDescription.Text = Untils.Null2Empty(INPUT_DATA_ROW("Description"))

                Me.txtCode.Properties.ReadOnly = True
                btnSave.Focus()

            Else
                Me.Text = "Add business partner"
            End If

            OUTPUT_RESULT = False
            Untils.ChangeLanguage(Me)
            If GlobalData.LANGUAGE = "VN" Then
                If INPUT_TYPE = "U" Then
                    Me.Text = "Cập Nhật Đối Tác Kinh Doanh"
                Else
                    Me.Text = "Tạo Mới Đối Tác Kinh Doanh"
                End If
            Else
                If INPUT_TYPE = "U" Then
                    Me.Text = "Edit Business Partner"
                Else
                    Me.Text = "Add Business Partner"
                End If
            End If
            Untils.PermissionForm(Me, GlobalData.PAGENAME, GlobalData.configSystem.PostingGroup)
        Finally
            Untils.CloseWaitDialog()
        End Try


    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try

            If CheckDataIsValid() = False Then Return
            If Untils.ShowQuestionMessageBox("Save") = False Then Exit Sub

            Untils.ShowWaitDialog(Me, "Saving...")
            GlobalData.STRERROR = ""

            Dim info As New BusinessPartnerInfo

            If INPUT_TYPE = "I" Then 'insert
                info.IdRow = -1
                info.Code = Me.txtCode.Text.Trim
                info.Address = Me.txtAddress.Text.Trim
                info.Name = Me.txtName.Text.Trim
                info.ContactPhone = Me.txtPhone.Text.Trim
                info.ContactEmail = Me.txtEmail.Text.Trim
                info.TaxCode = Me.txtTaxCode.Text.Trim
                info.Description = Me.txtDescription.Text.Trim
                info.AddWho = GlobalData.configSystem.UserName
                info.AddDate = Now
                info.EditWho = GlobalData.configSystem.UserName
                info.EditDate = Now
                info.Code2 = ""
                info.SearchName = ""
                info.GroupCode = ""
                info.City = ""
                info.Country = ""
                info.Phone = ""
                info.Fax = ""
                info.CreditLimit = 0
                info.Website = ""
                info.Contact = ""
                info.Email = ""

            Else 'update
                info.IdRow = Untils.Null2ZeroInt(INPUT_DATA_ROW("IdRow"))
                info.Address = Me.txtAddress.Text.Trim
                info.Name = Me.txtName.Text.Trim
                info.ContactPhone = Me.txtPhone.Text.Trim
                info.ContactEmail = Me.txtEmail.Text.Trim
                info.TaxCode = Me.txtTaxCode.Text.Trim
                info.Description = Me.txtDescription.Text.Trim
                info.EditWho = GlobalData.configSystem.UserName
                info.EditDate = Now
            End If

            CWBusinessPartnerCtrl.PostData(info, GlobalData.STRERROR)
            If GlobalData.STRERROR <> "" Then
                Untils.ShowMessageBox(GlobalData.STRERROR)
                Return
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
            If Me.txtCode.Text.Trim() = "" Then
                Untils.ShowMessageBox("Code Is Required")
                Me.txtCode.Focus()
                Return result
            End If
            Dim code As String = txtCode.Text.Trim
            If INPUT_TYPE = "I" Then
                GlobalData.STRERROR = ""
                If CWBusinessPartnerCtrl.CheckCodeIsExist(code, GlobalData.STRERROR) = True Then
                    Untils.ShowMessageBox("Partner code already exists")
                    Me.txtCode.Focus()
                    Me.txtCode.SelectAll()
                    Return result
                End If
            End If
            If Me.txtAddress.Text.Trim() = "" Then
                Untils.ShowMessageBox("Address Is Required")
                Me.txtAddress.Focus()
                Return result
            End If
            If Me.txtName.Text.Trim() = "" Then
                Untils.ShowMessageBox("Name Is Required")
                Me.txtName.Focus()
                Return result
            End If
            result = True
        Catch ex As Exception

        End Try
        Return result
    End Function

End Class