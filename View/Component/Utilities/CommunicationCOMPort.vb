Imports System.Linq
Public Class CommunicationCOMPort
    Private mySerialPort As System.IO.Ports.SerialPort = Nothing
    Private timerScale As New Timer
    Private typeScale As String
    Public valueOfScale As Decimal 'trọng lượng trên cân hiện tại 
    Public stateOfScale As Integer
    Public intervalTimer As Integer
    Private decimalPoint As Integer
    Private prevValueOfScale As Decimal = 0 'trọng lượng trên cân trước đó
    Public isEquilibrium As Boolean ' trạng thái trọng lượng trên cân ổn định (true: ổn định, false: không ổn định)
    Public valueOfToleranceScale As Decimal = 0 'dung sai cân

    Public Sub New(configFileName As String)
        Me.InitCom(configFileName)
    End Sub

   
    Public Sub InitCom(configFileName As String)
        prevValueOfScale = 0
        valueOfToleranceScale = 0
        mySerialPort = New System.IO.Ports.SerialPort
        Dim pathCOMScaleXml As String = String.Format("{0}\{1}", Application.StartupPath, configFileName)
        Dim temp As String = ""
        Dim items = (From nodes In System.Xml.Linq.XDocument.Load(pathCOMScaleXml).Descendants("configuration") Select nodes)
        Dim nItems As Integer = CInt(items.Count())
        If nItems <= 0 Then
            Untils.ShowMessageBox("File Cấu Hình COM Cân Bị Lỗi")
            Return
        End If
        For Each i In items
            Me.typeScale = Untils.Null2Empty(i.Element("TypeScale").Value.Trim())
            mySerialPort.PortName = Untils.Null2Empty(i.Element("PortName").Value.Trim())
            mySerialPort.BaudRate = Untils.Null2ZeroInt(i.Element("BaudRate").Value.Trim())
            mySerialPort.Parity = Untils.Null2ZeroInt(i.Element("Parity").Value.Trim())
            mySerialPort.StopBits = Untils.Null2ZeroInt(i.Element("StopBits").Value.Trim())
            mySerialPort.DataBits = Untils.Null2ZeroInt(i.Element("DataBits").Value.Trim())
            mySerialPort.Handshake = Untils.Null2ZeroInt(i.Element("Handshake").Value.Trim())
            intervalTimer = Untils.Null2ZeroInt(i.Element("Interval").Value.Trim())
            decimalPoint = Untils.Null2ZeroInt(i.Element("Decipoint").Value.Trim())
            Exit For
        Next

    End Sub

    Public Sub Connect()
        Try
            Try
                If mySerialPort.IsOpen = False Then mySerialPort.Open()
                RemoveHandler timerScale.Tick, AddressOf TimerReadScale_Tick
                AddHandler timerScale.Tick, AddressOf TimerReadScale_Tick
                timerScale.Enabled = True
                timerScale.Interval = Me.intervalTimer
            Catch ex As Exception
                Untils.ShowMessageBox(String.Format("Không Tồn Tại Cổng {0}", mySerialPort.PortName))
            End Try
        Catch ev As Exception
            Untils.ShowMessageBox(ev.Message)
        End Try
    End Sub


    Public Sub Disconect()
        timerScale.Stop()
        timerScale.Enabled = False
        If Me.mySerialPort.IsOpen = True Then
            mySerialPort.Dispose()
            mySerialPort.Close()
        End If

    End Sub

    Private Sub TimerReadScale_Tick(sender As Object, e As EventArgs)
        Me.valueOfScale = 0
        Try
            If Me.mySerialPort.BytesToRead <> 0 Then
                Dim strread As String = ""
                strread &= mySerialPort.ReadExisting.Trim()
                If strread.Length < 20 Then Exit Sub

                Dim indexCharEnter = InStr(1, strread, Chr(13) & Chr(10)) ' vị trí đầu tiên của ký tự Enter trong chuỗi
                If indexCharEnter >= 0 Then 'nếu tồn tại ký tự Enter
                    Dim tmp As String = ""
                    For i As Integer = indexCharEnter To strread.Length - 1
                        Dim currentChar As String = Mid(strread, i, 1).Trim() 'ký tự hiện hành
                        If CheckCharator(currentChar) = True Or currentChar = "" Then
                            If currentChar <> "" Then
                                tmp &= currentChar
                            End If
                        Else
                            If tmp <> "" Then Exit For
                        End If
                    Next
                    If IsNumeric(tmp) = True Then
                        Me.valueOfScale = Val(tmp)
                        strread = ""
                        tmp = ""
                    End If
                End If
                mySerialPort.DiscardOutBuffer()
                mySerialPort.DiscardInBuffer()
            End If


            If (Me.valueOfScale - Me.valueOfToleranceScale <= Me.prevValueOfScale) And (Me.prevValueOfScale <= Me.valueOfScale + Me.valueOfToleranceScale) Then
                Me.isEquilibrium = True 'cân bằng

            Else
                Me.isEquilibrium = False 'chưa cân bằng
            End If
            Me.prevValueOfScale = Me.valueOfScale

        Catch ex As Exception

        End Try
    End Sub


    'Public Function GetValueScale() As Decimal
    '    Dim valueScale As Decimal = 0
    '    Try
    '        If mySerialPort.BytesToRead <> 0 Then
    '            Dim strread As String = ""
    '            strread &= mySerialPort.ReadExisting.Trim()
    '            If strread.Length < 20 Then Exit Function

    '            Dim indexCharEnter = InStr(1, strread, Chr(13) & Chr(10)) ' vị trí đầu tiên của ký tự Enter trong chuỗi
    '            If indexCharEnter >= 0 Then 'nếu tồn tại ký tự Enter
    '                Dim tmp As String = ""
    '                For i As Integer = indexCharEnter To strread.Length - 1
    '                    Dim currentChar As String = Mid(strread, i, 1).Trim() 'ký tự hiện hành
    '                    If CheckCharator(currentChar) = True Or currentChar = "" Then
    '                        If currentChar <> "" Then
    '                            tmp &= currentChar
    '                        End If
    '                    Else
    '                        If tmp <> "" Then Exit For
    '                    End If
    '                Next
    '                If IsNumeric(tmp) = True Then
    '                    valueScale = Val(tmp)
    '                    strread = ""
    '                    tmp = ""
    '                End If
    '            End If
    '            mySerialPort.DiscardOutBuffer()
    '            mySerialPort.DiscardInBuffer()
    '        End If
    '    Catch ex As Exception

    '    End Try

    '    Return valueScale
    'End Function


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

End Class
