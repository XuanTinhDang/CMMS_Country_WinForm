Imports Controller
Imports DevExpress.XtraEditors.Controls
Imports Model

Public Class Language
    Shared result As String = ""

    Private Shared tblLanguage As New DataTable

    Public Shared Sub Translate(frmOwner As DevExpress.XtraEditors.XtraForm, obj As Object)
        tblLanguage = New DataTable()
        GlobalData.STRERROR = ""
        tblLanguage = LanguageCtrl.GetDataByOwnerName(frmOwner.Name, GlobalData.STRERROR)


        ChangeLanguage(frmOwner, obj)
    End Sub

    Private Shared Sub ChangeLanguage(frmOwner As DevExpress.XtraEditors.XtraForm, obj As Object)
        Try
            Dim objType As String = TypeName(obj)

            If frmOwner.Name = obj.Name Then
                If obj.Name.ToString.ToLower Like "frm*" Then
                    result = TranslateText(obj.Name, "Text", "Form", obj.Text)
                    If result <> "" Then
                        obj.Text = result
                    End If
                End If
            End If


            For Each c As Object In obj.Controls

                objType = UCase(TypeName(c))

                ' ''Dim objName As String = c.Name
                ' '' ''Dim objText As String = c.Text

                ' ''If objName = "xtpLog" Then
                ' ''    Dim hh As String = ""
                ' ''End If

                Select Case objType
                    Case "RIBBONCONTROL"
                        Dim ribbon As DevExpress.XtraBars.Ribbon.RibbonControl = c

                        For Each page As DevExpress.XtraBars.Ribbon.RibbonPage In ribbon.Pages
                            Dim pageName As String = page.Name

                            result = TranslateText(frmOwner.Name, pageName, "Menu", page.Text)
                            If result <> "" Then
                                page.Text = result
                            End If
                            TranslateRibbonPageGroup(frmOwner.Name, page)
                        Next

                    Case "RIBBONSTATUSBAR"
                        Dim ribbonStatus As DevExpress.XtraBars.Ribbon.RibbonStatusBar = c

                        For Each i As Object In ribbonStatus.ItemLinks

                            If i.item.Tag Is Nothing Then
                                result = TranslateText(frmOwner.Name, i.Item.Name, "StatusMenu", i.Caption)
                                If result <> "" Then
                                    i.Caption = result
                                End If
                            End If

                        Next



                    Case "GROUPCONTROL"
                        Dim group As DevExpress.XtraEditors.GroupControl = c
                        If group.Text.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, group.Name, "Form", group.Text)
                            If result <> "" Then
                                c.Text = result
                            End If
                        End If
                        ChangeLanguage(frmOwner, c)

                    Case "SPLITCONTAINERCONTROL", "SPLITGROUPPANEL", "PANELCONTROL", "STACKPANEL", "FLYOUTPANELCONTROL"
                        ChangeLanguage(frmOwner, c)

                    Case "LAYOUTCONTROL"

                        Dim layout As DevExpress.XtraLayout.LayoutControl = c
                        For i As Integer = 0 To layout.Items.Count - 1
                            objType = UCase(TypeName(layout.Items(i)))

                            If objType = "LAYOUTCONTROLITEM" Then
                                result = TranslateText(frmOwner.Name, layout.Items(i).Name, "Form", layout.Items(i).Text)
                                If result <> "" Then
                                    layout.Items(i).Text = result
                                End If
                            End If
                        Next

                        ChangeLanguage(frmOwner, layout)
                    Case "CHECKEDIT"
                        Dim chk As DevExpress.XtraEditors.CheckEdit = c
                        If chk.Text.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, chk.Name, "CheckEdit", chk.Text.Trim())
                            If result <> "" Then
                                chk.Text = result
                            End If
                        End If
                    Case "RADIOGROUP"
                        Dim rdi As DevExpress.XtraEditors.RadioGroup = c
                        For Each item As RadioGroupItem In rdi.Properties.Items
                            If item.Description.Trim() <> "" Then
                                result = TranslateText(frmOwner.Name, String.Format("{0}_{1}_{2}", rdi.Name, item.Value, item.AccessibleName), "Radio", item.Description.Trim())
                                If result <> "" Then
                                    item.Description = result
                                End If
                            End If
                        Next


                    Case "GRIDCONTROL"
                        Dim grid As DevExpress.XtraGrid.GridControl = c
                        Dim view As DevExpress.XtraGrid.Views.Grid.GridView = grid.MainView

                        TranslateGridViewHeader(frmOwner.Name, view)

                        '' ''Dim strColumnName As String = GetListColumnGirdView(view)
                        '' ''Dim strColumnTranslate As String = ""
                        '' ''strColumnTranslate = TranslateText(frmOwner.Name, view.Name, "GridView", strColumnName)

                        '' ''TranslateGridViewColumn(view, strColumnTranslate)

                        'transalte view caption of grid
                        If view.ViewCaption.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, String.Format("{0}_{1}", view.Name, "Caption"), "GridView_Caption", view.ViewCaption.Trim())
                            If result <> "" Then
                                c.Text = result
                            End If
                        End If

                        'transalte group panel of grid
                        If view.OptionsView.ShowGroupPanel = True Then
                            result = TranslateText(frmOwner.Name, String.Format("{0}_{1}", view.Name, "GroupPanel"), "GridView_GroupPanel", "Kéo tiêu đề cột vào đây để nhóm dữ liệu")
                            If result <> "" Then
                                view.GroupPanelText = result
                            End If
                        End If

                        view.BestFitColumns()

                    Case "SIMPLEBUTTON", "LABELCONTROL"
                        result = TranslateText(frmOwner.Name, c.Name, "Form", c.Text)
                        If result <> "" Then
                            c.Text = result
                        End If
                    Case "XTRATABCONTROL"
                        Dim tabControl As DevExpress.XtraTab.XtraTabControl = c

                        ChangeLanguage(frmOwner, tabControl)

                        '' ''For Each tabPage As DevExpress.XtraTab.XtraTabPage In tabControl.TabPages
                        '' ''    If tabPage.Text.Trim() <> "" Then
                        '' ''        result = TranslateText(frmOwner.Name, tabPage.Name, "XtraTabControl", tabPage.Text)
                        '' ''        If result <> "" Then

                        '' ''            If tabPage.Tag IsNot Nothing AndAlso tabPage.Tag.ToString().Trim() <> "" Then
                        '' ''                result &= String.Format(" {0}", tabPage.Tag.ToString().Trim())
                        '' ''            End If

                        '' ''            tabPage.Text = result
                        '' ''        End If
                        '' ''    End If

                        '' ''    ChangeLanguage(frmOwner, tabPage)
                        '' ''Next

                    Case "XTRATABPAGE"
                        Dim tabpage As DevExpress.XtraTab.XtraTabPage = c

                        If tabpage.Text.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, tabpage.Name, "XtraTabControl", tabpage.Text)
                            If result <> "" Then
                                If tabpage.Tag IsNot Nothing AndAlso tabpage.Tag.ToString().Trim() <> "" Then
                                    result &= String.Format(" {0}", tabpage.Tag.ToString().Trim())
                                End If

                                tabpage.Text = result
                            End If
                        End If

                        ChangeLanguage(frmOwner, tabpage)

                End Select

            Next
        Catch ex As Exception
            Dim hh As String = ""
        End Try
    End Sub

    Private Shared Sub ChangeLanguage1(frmOwner As DevExpress.XtraEditors.XtraForm, obj As Object)
        Try
            Dim objType As String = TypeName(obj)

            If frmOwner.Name = obj.Name Then
                If obj.Name Like "frm*" Then
                    result = TranslateText(obj.Name, "Text", "Form", obj.Text)
                    If result <> "" Then
                        obj.Text = result
                    End If
                End If
            End If


            For Each c As Object In obj.Controls

                objType = UCase(TypeName(c))

                ' ''Dim objName As String = c.Name
                ' '' ''Dim objText As String = c.Text

                ' ''If objName = "xtpLog" Then
                ' ''    Dim hh As String = ""
                ' ''End If

                Select Case objType
                    Case "RIBBONCONTROL"
                        Dim ribbon As DevExpress.XtraBars.Ribbon.RibbonControl = c

                        For Each page As DevExpress.XtraBars.Ribbon.RibbonPage In ribbon.Pages
                            Dim pageName As String = page.Name

                            result = TranslateText(frmOwner.Name, pageName, "Menu", page.Text)
                            If result <> "" Then
                                page.Text = result
                            End If
                            TranslateRibbonPageGroup(frmOwner.Name, page)
                        Next

                    Case "RIBBONSTATUSBAR"
                        Dim ribbonStatus As DevExpress.XtraBars.Ribbon.RibbonStatusBar = c

                        For Each i As Object In ribbonStatus.ItemLinks

                            If i.item.Tag Is Nothing Then
                                result = TranslateText(frmOwner.Name, i.Item.Name, "StatusMenu", i.Caption)
                                If result <> "" Then
                                    i.Caption = result
                                End If
                            End If

                        Next



                    Case "GROUPCONTROL"
                        Dim group As DevExpress.XtraEditors.GroupControl = c
                        If group.Text.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, group.Name, "Form", group.Text)
                            If result <> "" Then
                                c.Text = result
                            End If
                        End If
                        ChangeLanguage(frmOwner, c)

                    Case "SPLITCONTAINERCONTROL", "SPLITGROUPPANEL", "PANELCONTROL"
                        ChangeLanguage(frmOwner, c)

                    Case "LAYOUTCONTROL"

                        Dim layout As DevExpress.XtraLayout.LayoutControl = c
                        For i As Integer = 0 To layout.Items.Count - 1
                            objType = UCase(TypeName(layout.Items(i)))

                            If objType = "LAYOUTCONTROLITEM" Then
                                result = TranslateText(frmOwner.Name, layout.Items(i).Name, "Form", layout.Items(i).Text)
                                If result <> "" Then
                                    layout.Items(i).Text = result
                                End If
                            End If
                        Next

                        ChangeLanguage(frmOwner, layout)
                    Case "CHECKEDIT"
                        Dim chk As DevExpress.XtraEditors.CheckEdit = c
                        If chk.Text.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, chk.Name, "CheckEdit", chk.Text.Trim())
                            If result <> "" Then
                                chk.Text = result
                            End If
                        End If
                    Case "RADIOGROUP"
                        Dim rdi As DevExpress.XtraEditors.RadioGroup = c
                        For Each item As RadioGroupItem In rdi.Properties.Items
                            If item.Description.Trim() <> "" Then
                                result = TranslateText(frmOwner.Name, String.Format("{0}_{1}_{2}", rdi.Name, item.Value, item.AccessibleName), "Radio", item.Description.Trim())
                                If result <> "" Then
                                    item.Description = result
                                End If
                            End If
                        Next


                    Case "GRIDCONTROL"
                        Dim grid As DevExpress.XtraGrid.GridControl = c
                        Dim view As DevExpress.XtraGrid.Views.Grid.GridView = grid.MainView

                        TranslateGridViewHeader(frmOwner.Name, view)

                        '' ''Dim strColumnName As String = GetListColumnGirdView(view)
                        '' ''Dim strColumnTranslate As String = ""
                        '' ''strColumnTranslate = TranslateText(frmOwner.Name, view.Name, "GridView", strColumnName)

                        '' ''TranslateGridViewColumn(view, strColumnTranslate)

                        'transalte view caption of grid
                        If view.ViewCaption.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, String.Format("{0}_{1}", view.Name, "Caption"), "GridView_Caption", view.ViewCaption.Trim())
                            If result <> "" Then
                                c.Text = result
                            End If
                        End If

                        'transalte group panel of grid
                        If view.OptionsView.ShowGroupPanel = True Then
                            result = TranslateText(frmOwner.Name, String.Format("{0}_{1}", view.Name, "GroupPanel"), "GridView_GroupPanel", "Kéo tiêu đề cột vào đây để nhóm dữ liệu")
                            If result <> "" Then
                                view.GroupPanelText = result
                            End If
                        End If

                        view.BestFitColumns()

                    Case "SIMPLEBUTTON", "LABELCONTROL"
                        result = TranslateText(frmOwner.Name, c.Name, "Form", c.Text)
                        If result <> "" Then
                            c.Text = result
                        End If
                    Case "XTRATABCONTROL"
                        Dim tabControl As DevExpress.XtraTab.XtraTabControl = c

                        ChangeLanguage(frmOwner, tabControl)

                        '' ''For Each tabPage As DevExpress.XtraTab.XtraTabPage In tabControl.TabPages
                        '' ''    If tabPage.Text.Trim() <> "" Then
                        '' ''        result = TranslateText(frmOwner.Name, tabPage.Name, "XtraTabControl", tabPage.Text)
                        '' ''        If result <> "" Then

                        '' ''            If tabPage.Tag IsNot Nothing AndAlso tabPage.Tag.ToString().Trim() <> "" Then
                        '' ''                result &= String.Format(" {0}", tabPage.Tag.ToString().Trim())
                        '' ''            End If

                        '' ''            tabPage.Text = result
                        '' ''        End If
                        '' ''    End If

                        '' ''    ChangeLanguage(frmOwner, tabPage)
                        '' ''Next

                    Case "XTRATABPAGE"
                        Dim tabpage As DevExpress.XtraTab.XtraTabPage = c

                        If tabpage.Text.Trim() <> "" Then
                            result = TranslateText(frmOwner.Name, tabpage.Name, "XtraTabControl", tabpage.Text)
                            If result <> "" Then
                                If tabpage.Tag IsNot Nothing AndAlso tabpage.Tag.ToString().Trim() <> "" Then
                                    result &= String.Format(" {0}", tabpage.Tag.ToString().Trim())
                                End If

                                tabpage.Text = result
                            End If
                        End If

                        ChangeLanguage(frmOwner, tabpage)

                End Select

            Next
        Catch ex As Exception
            Dim hh As String = ""
        End Try
    End Sub

#Region "Ribbon menu"
    Private Shared Sub TranslateRibbonPageGroup(ownerName As String, page As DevExpress.XtraBars.Ribbon.RibbonPage)
        Try
            For Each pageGroup As DevExpress.XtraBars.Ribbon.RibbonPageGroup In page.Groups
                Dim strTranslate As String = TranslateText(ownerName, pageGroup.Name, "Menu", pageGroup.Text)
                If strTranslate <> "" Then
                    pageGroup.Text = strTranslate
                End If

                TranslateRibbonItem(ownerName, pageGroup)
            Next

        Catch ex As Exception

        End Try

    End Sub

    Private Shared Sub TranslateRibbonItem(ownerName As String, pageGroup As DevExpress.XtraBars.Ribbon.RibbonPageGroup)
        Try
            For Each items As DevExpress.XtraBars.BarButtonItemLink In pageGroup.ItemLinks
                Dim strTranslate As String = TranslateText(ownerName, items.Item.Name, "Menu", items.Caption)
                If strTranslate <> "" Then
                    items.Item.Caption = strTranslate
                End If
            Next
        Catch ex As Exception

        End Try


    End Sub
#End Region

    Private Shared Sub TranslateGridViewHeader(ownerName As String, view As DevExpress.XtraGrid.Views.Grid.GridView)
        Try
            For Each c As DevExpress.XtraGrid.Columns.GridColumn In view.Columns
                Dim strTranslate As String = TranslateText(ownerName, String.Format("{0}.{1}", view.Name, c.FieldName), "GridView", c.Caption, c.FieldName)

                If strTranslate <> String.Empty Then
                    c.Caption = strTranslate
                End If
            Next

            ' '' ''If strColumn = "" Then Return

            ' '' ''If strColumn.Contains("|") = False Then Return

            ' '' ''Dim strSlipt As String() = strColumn.Split("|")

            ' '' ''If strSlipt Is Nothing Or strSlipt.Length <= 0 Then Return



            ' '' ''For Each element As String In strSlipt
            ' '' ''    Dim col As String = element.Substring(1)
            ' '' ''    col = col.Remove(col.LastIndexOf(")"), 1)

            ' '' ''    If col.Contains("#") = False Then Continue For

            ' '' ''    Dim colSpipt As String() = col.Split("#")
            ' '' ''    If colSpipt.Length = 2 Then
            ' '' ''        view.Columns(colSpipt(0)).Caption = colSpipt(1)
            ' '' ''    End If

            ' '' ''Next
            view.BestFitColumns()

        Catch ex As Exception

        End Try

    End Sub


    Private Shared Function GetListColumnGirdView(view As DevExpress.XtraGrid.Views.Grid.GridView) As String
        Dim result As String = ""
        Try

            For i As Integer = 0 To view.Columns.Count - 1
                If i < view.Columns.Count - 1 Then
                    result &= String.Format("({0}#{1})|", view.Columns(i).FieldName, view.Columns(i).Caption)
                Else
                    result &= String.Format("({0}#{1})", view.Columns(i).FieldName, view.Columns(i).Caption)
                End If
            Next
        Catch ex As Exception

        End Try
        Return result
    End Function

    Private Shared Function TranslateText1(ownerName As String, objectName As String, objectType As String, caption As String) As String
        Dim strTranslate As String = ""
        If caption = "" Then Return ""
        Try
            Dim row As DataRow = Nothing
            row = LanguageCtrl.Translate(ownerName, objectName, objectType, caption, GlobalData.STRERROR)

            If row IsNot Nothing Then
                Select Case GlobalData.LANGUAGE
                    Case "VN"
                        strTranslate = Untils.Null2Empty(row("VN"))
                    Case "EN"
                        strTranslate = Untils.Null2Empty(row("EN"))
                End Select
            End If
        Catch ex As Exception

        End Try

        Return strTranslate
    End Function

    Private Shared Function TranslateText(ownerName As String, objectName As String, objectType As String, caption As String, Optional captionEN As String = "") As String
        Dim strTranslate As String = ""
        If caption = "" Then Return ""
        Try
            Dim rowSelect As DataRow() = tblLanguage.Select(String.Format("OwnerName='{0}' AND [ObjectName]='{1}'", ownerName, objectName))

            If rowSelect Is Nothing OrElse rowSelect.Length <= 0 Then
                GlobalData.STRERROR = ""
                Dim info As New LanguageInfo
                info.OwnerName = ownerName
                info.ObjectName = objectName
                info.ObjectType = objectType
                info.VN = caption
                info.EN = captionEN
                info.Language1 = ""
                info.Language2 = ""
                info.Language3 = ""
                LanguageCtrl.Insert(info, GlobalData.STRERROR)
            Else
                Select Case GlobalData.LANGUAGE
                    Case "VN"
                        strTranslate = Untils.Null2Empty(rowSelect(0)("VN"))
                    Case "EN"
                        strTranslate = Untils.Null2Empty(rowSelect(0)("EN"))
                End Select
            End If

        Catch ex As Exception

        End Try

        Return strTranslate
    End Function
End Class