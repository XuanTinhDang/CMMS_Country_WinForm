Imports System.Linq

Public Class ClsCommunication
    Public ScaleComm As New System.IO.Ports.SerialPort
    Public timerScale As New Timer
    Public TypeScale As String
    Public ValueOfScale As Single
    Public StateOfScale As Integer
    Public IntervalTimer As Integer
    Public DecimalPoint As Integer

    Private Sub InitComm()
        Dim pathXml As String = Application.StartupPath + "\configCOMScale.xml"
        Dim temp As String = ""
        Dim items = (From nodes In System.Xml.Linq.XDocument.Load(pathXml).Descendants("configuration") Select nodes)
        Dim nItems As Integer = CInt(items.Count())
        If nItems <= 0 Then
            Untils.ShowMessageBox("File Cấu Hình COM Bị Lỗi")
            Return
        End If
        For Each i In items
            Me.TypeScale = Untils.Null2Empty(i.Element("TypeScale").Value.Trim())
            ScaleComm.PortName = Untils.Null2Empty(i.Element("PortName").Value.Trim())
            ScaleComm.BaudRate = Untils.Null2ZeroInt(i.Element("BaudRate").Value.Trim())
            ScaleComm.Parity = Untils.Null2ZeroInt(i.Element("Parity").Value.Trim())
            ScaleComm.StopBits = Untils.Null2ZeroInt(i.Element("StopBits").Value.Trim())
            ScaleComm.DataBits = Untils.Null2ZeroInt(i.Element("DataBits").Value.Trim())
            ScaleComm.Handshake = Untils.Null2ZeroInt(i.Element("Handshake").Value.Trim())
            IntervalTimer = Untils.Null2ZeroInt(i.Element("Interval").Value.Trim())
            DecimalPoint = Untils.Null2ZeroInt(i.Element("Decipoint").Value.Trim())
            Exit For
        Next
        Try
            If ScaleComm.IsOpen = False Then ScaleComm.Open()
            AddHandler timerScale.Tick, AddressOf TimerReadScale_Tick
            timerScale.Enabled = True
            timerScale.Interval = IntervalTimer
        Catch ev As Exception
            ' ''FrmMain.LabTestBarCode.Text = ev.Message
        End Try
    End Sub

    Private Sub TimerReadScale_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)
        Dim strread As String = ""
        Dim position, pos1 As Long
        Static Dim Count As Integer = 0
        If StateOfScale = 1 Then Count += 1 Else Count = 0
        If Count > 10 Then
            StateOfScale = 0
            Count = 0
        End If
        If TypeScale = 0 Then Exit Sub
        Select Case TypeScale
            'Toledo Scale
            Case Is = "1"
                Try
                    If ScaleComm.BytesToRead <> 0 Then

                        strread = ScaleComm.ReadExisting

                        position = InStr(1, strread, Chr(13))
                        If position <> 0 Then
                            strread = Mid(strread, position - 12, 6)
                            ValueOfScale = Math.Round(Val(strread) / (10 ^ DecimalPoint), 1)
                            '' ''FrmMain.LabScale.Text = ValueOfScale
                            StateOfScale = 1
                        End If
                    End If
                    ScaleComm.DiscardOutBuffer()
                    ScaleComm.DiscardInBuffer()
                Catch ev As Exception

                End Try
                'G3000 Ohous Scale
            Case Is = "2"
                Try
                    If ScaleComm.BytesToRead <> 0 Then
                        strread = ScaleComm.ReadExisting
                        position = InStr(1, strread, vbCrLf & vbCrLf)
                        pos1 = InStr(position + 4, strread, Chr(13))
                        If position <> 0 And pos1 <> 0 Then
                            strread = Mid(strread, position + 4, pos1 - position - 4)
                            ValueOfScale = Val(strread)
                            ' ''FrmMain.LabScale.Text = ValueOfScale
                            StateOfScale = 1
                        End If
                    End If
                    ScaleComm.DiscardOutBuffer()
                    ScaleComm.DiscardInBuffer()
                Catch ex As Exception
                    'MessageBox.Show(ex.Message)
                End Try

                'G2000 Ohous Scale
            Case Is = "3"
                Try
                    If ScaleComm.BytesToRead <> 0 Then
                        strread = ScaleComm.ReadExisting
                        ' ''FrmMain.LabStrScale.Text = strread
                        position = InStr(1, strread, Chr(13) & Chr(10) & Chr(13) & Chr(10))
                        If position <> 0 Then
                            strread = Mid(strread, position + 4, 5)
                            If InStr(strread, ".") <> 0 Then
                                ValueOfScale = Val(strread)
                                ' ''FrmMain.LabScale.Text = ValueOfScale
                                StateOfScale = 1
                            End If
                        End If

                    End If
                    ScaleComm.DiscardOutBuffer()
                    ScaleComm.DiscardInBuffer()
                Catch ex As Exception
                    'MessageBox.Show(ex.Message)
                End Try

                'Omron Scale
            Case Is = "4"
                Try
                    If ScaleComm.BytesToRead <> 0 Then
                        strread = ScaleComm.ReadExisting
                        ' ''FrmMain.LabStrScale.Text = strread
                        position = InStr(1, strread, Chr(3))
                        If position <> 0 Then
                            strread = Mid(strread, position - 8, 8)
                            Dim hexvalue As String = Right(strread, 4)
                            If Left(strread, 1) = "F" Then
                                ValueOfScale = HexToDecimal(hexvalue)
                                ValueOfScale = ValueOfScale - HexToDecimal("FFFF")
                            Else
                                ValueOfScale = HexToDecimal(hexvalue)
                            End If
                            ValueOfScale = ValueOfScale / 10 ^ DecimalPoint
                            ' ''FrmMain.LabScale.Text = ValueOfScale
                            StateOfScale = 1
                        End If

                    End If

                    ScaleComm.DiscardOutBuffer()
                    ScaleComm.DiscardInBuffer()

                    ' chu y dat unit trong indicator = 0
                    Dim strtest As String = "00000" & "01" & "01" & "C0" & "0000" & "00" & "0003" & Chr(3)
                    Dim test As Long
                    For j As Integer = 1 To Len(strtest)
                        test = test Xor Asc(Mid(strtest, j, 1))
                    Next j
                    'test = Chr(test)
                    ScaleComm.Write(Chr("2") & strtest & Chr(test))


                Catch ex As Exception
                    ' ''FrmMain.LabScale.Text = ex.Message
                End Try
            Case Is = "5"
                Try
                    If ScaleComm.BytesToRead <> 0 Then
                        strread &= ScaleComm.ReadExisting

                        If strread.Length < 20 Then Exit Sub

                        ' ''frmMain.LabStrScale.Text = strread
                        position = InStr(1, strread, Chr(13) & Chr(10))
                        If position <> 0 Then
                            Dim tmp As String = ""
                            For i As Integer = position To strread.Length - 1
                                If CheckCharator(Mid(strread, i, 1)) = True Or Mid(strread, i, 1) = " " Then
                                    If Mid(strread, i, 1) <> " " Then
                                        tmp &= Mid(strread, i, 1)
                                    End If
                                Else
                                    If tmp <> "" Then Exit For
                                End If
                            Next
                            'strread = Val(Mid(strread, position + 2, 6))
                            If InStr(strread, ".") <> 0 Then
                                ValueOfScale = Val(tmp)
                                StateOfScale = 1
                                ' ''FrmMain.LabScale.Text = ValueOfScale
                                strread = ""
                                tmp = ""
                            End If

                        End If
                        ScaleComm.DiscardOutBuffer()
                        ScaleComm.DiscardInBuffer()

                    End If
                Catch ex As Exception

                End Try
        End Select

    End Sub

    Private Function CheckCharator(ByVal chrStr As String) As Boolean
        Select Case chrStr
            Case Is = "-", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "."
                Return True
            Case Else
                Return False
        End Select

    End Function


    Private Function HexToDecimal(ByVal value) As Long

        Try
            Dim count As Long
            Dim total As Long
            count = Len(value)
            For i As Integer = 1 To count
                total = total + 16 ^ (count - i) * Gethex(Mid(value, i, 1))
            Next
            HexToDecimal = total

        Catch ex As Exception

        End Try

    End Function

    Private Function Gethex(ByVal value) As Long
        Try
            Dim RetValue As Long
            Select Case value
                Case Is = "A"
                    RetValue = 10

                Case Is = "B"
                    RetValue = 11

                Case Is = "C"
                    RetValue = 12

                Case Is = "D"
                    RetValue = 13

                Case Is = "E"
                    RetValue = 14

                Case Is = "F"
                    RetValue = 15

                Case Else
                    RetValue = Val(value)
            End Select
            Gethex = RetValue
        Catch ex As Exception

        End Try


    End Function
    Public Sub New()
        InitComm()
    End Sub
End Class
