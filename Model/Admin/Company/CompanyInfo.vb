Public Class CompanyInfo
    Private _code As System.String = String.Empty
    Private _name As System.String = String.Empty
    Private _address As System.String = String.Empty
    Private _address2 As System.String = String.Empty
    Private _phoneNo As System.String = String.Empty

    Private _faxNo As System.String = String.Empty
    Private _eMail As System.String = String.Empty
    Private _homePage As System.String = String.Empty



    Public Property Code() As System.String
        Get
            Return _code
        End Get
        Set(ByVal value As System.String)
            _code = value
        End Set
    End Property

    Public Property Name() As System.String
        Get
            Return _name
        End Get
        Set(ByVal value As System.String)
            _name = value
        End Set
    End Property

    Public Property Address() As System.String
        Get
            Return _address
        End Get
        Set(ByVal value As System.String)
            _address = value
        End Set
    End Property

    Public Property PhoneNo() As System.String
        Get
            Return _phoneNo
        End Get
        Set(ByVal value As System.String)
            _phoneNo = value
        End Set
    End Property

    Public Property FaxNo() As System.String
        Get
            Return _faxNo
        End Get
        Set(ByVal value As System.String)
            _faxNo = value
        End Set
    End Property

    Public Property Email() As System.String
        Get
            Return _eMail
        End Get
        Set(ByVal value As System.String)
            _eMail = value
        End Set
    End Property

    Public Property HomePage() As System.String
        Get
            Return _homePage
        End Get
        Set(ByVal value As System.String)
            _homePage = value
        End Set
    End Property


    Public Property Address2() As System.String
        Get
            Return _address2
        End Get
        Set(ByVal value As System.String)
            _address2 = value
        End Set
    End Property

    Public Sub New()
        Name = String.Empty
        Code = String.Empty
        Address = String.Empty
        Address2 = String.Empty
        PhoneNo = String.Empty
        FaxNo = String.Empty
        Email = String.Empty
        HomePage = String.Empty
    End Sub

End Class
