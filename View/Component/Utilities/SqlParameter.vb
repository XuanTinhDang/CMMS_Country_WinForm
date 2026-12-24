

Public Class SqlParameterInfo

    Private _fieldName As String

    Private _operatorName As String

    Private _fieldType As String

    Private _value1 As Object

    Private _value2 As Object

    Private _conditional As String = [String].Empty

    Public Property Value1() As Object
        Get
            Return _value1
        End Get
        Set(value As Object)
            If (_value1 = value) Then
                Return
            End If
            _value1 = value
        End Set
    End Property

    Public Property Value2() As Object
        Get
            Return _value2
        End Get
        Set(value As Object)
            If (_value2 = value) Then
                Return
            End If
            _value2 = value
        End Set
    End Property

    Public Property FieldName() As String
        Get
            Return _fieldName
        End Get
        Set(value As String)
            If (_fieldName = value) Then
                Return
            End If
            _fieldName = value
        End Set
    End Property

    Public Property OperatorName() As String
        Get
            Return _operatorName
        End Get
        Set(value As String)
            If (_operatorName = value) Then
                Return
            End If
            _operatorName = value
        End Set
    End Property

    Public Property FieldType() As String
        Get
            Return _fieldType
        End Get
        Set(value As String)
            If (_fieldType = value) Then
                Return
            End If
            _fieldType = value
        End Set
    End Property

    Public Property Conditional() As String
        Get
            Return _conditional
        End Get
        Set(value As String)
            If (_conditional = value) Then
                Return
            End If
            _conditional = value
        End Set
    End Property
End Class
Public Class SqlParameterType

    Private Shared _int As String = "INTEGER"

    Private Shared _dec As String = "DECIMAL"

    Private Shared _dteTime As String = "DATETIME"
    Private Shared _dte As String = "DATEONLY"

    Private Shared _str As String = "NVARCHAR"

    Public Shared Property Int() As String
        Get
            Return _int
        End Get
        Set(value As String)
            If (_int = value) Then
                Return
            End If
            _int = value
        End Set
    End Property

    Public Shared Property Dec() As String
        Get
            Return _dec
        End Get
        Set(value As String)
            If (_dec = value) Then
                Return
            End If
            _dec = value
        End Set
    End Property

    Public Shared Property DateTime() As String
        Get
            Return _dteTime
        End Get
        Set(value As String)
            If (_dteTime = value) Then
                Return
            End If
            _dteTime = value
        End Set
    End Property

    Public Shared Property DateOnly() As String
        Get
            Return _dte
        End Get
        Set(value As String)
            If (_dte = value) Then
                Return
            End If
            _dte = value
        End Set
    End Property

    Public Shared Property StrChar() As String
        Get
            Return _str
        End Get
        Set(value As String)
            If (_str = value) Then
                Return
            End If
            _str = value
        End Set
    End Property
End Class
