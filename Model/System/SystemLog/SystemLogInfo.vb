Public Class SystemLogInfo
    Private _mIdRow As Integer
    Private _mUserName As System.String
    Private _mFullName As System.String
    Private _mGroupUser As System.String
    Private _mPostingDate As System.DateTime
    Private _mIPAddress As System.String
    Private _mHostName As System.String
    Private _mAction As System.String
    Public Property IdRow() As Integer
        Get
            Return _mIdRow
        End Get
        Set(ByVal value As Integer)
            _mIdRow = value
        End Set
    End Property

    Public Property UserName() As System.String
        Get
            Return _mUserName
        End Get
        Set(ByVal value As System.String)
            _mUserName = value
        End Set
    End Property

    Public Property FullName() As System.String
        Get
            Return _mFullName
        End Get
        Set(ByVal value As System.String)
            _mFullName = value
        End Set
    End Property

    Public Property GroupUser() As System.String
        Get
            Return _mGroupUser
        End Get
        Set(ByVal value As System.String)
            _mGroupUser = value
        End Set
    End Property

    Public Property PostingDate() As System.DateTime
        Get
            Return _mPostingDate
        End Get
        Set(ByVal value As System.DateTime)
            _mPostingDate = value
        End Set
    End Property

    Public Property IPAddress() As System.String
        Get
            Return _mIPAddress
        End Get
        Set(ByVal value As System.String)
            _mIPAddress = value
        End Set
    End Property

    Public Property HostName() As System.String
        Get
            Return _mHostName
        End Get
        Set(ByVal value As System.String)
            _mHostName = value
        End Set
    End Property

    Public Property Action() As System.String
        Get
            Return _mAction
        End Get
        Set(ByVal value As System.String)
            _mAction = value
        End Set
    End Property
End Class
