Public Class ConfigInfo

    Public Property BackupData() As String
        Get
            Return _mBackupData
        End Get
        Set(value As String)
            _mBackupData = Value
        End Set
    End Property
    Private _mBackupData As String
    Public Property BranchID() As String
        Get
            Return _mBranchID
        End Get
        Set(value As String)
            _mBranchID = Value
        End Set
    End Property
    Private _mBranchID As String
    Public Property DataBase() As String
        Get
            Return _mDataBase
        End Get
        Set(value As String)
            _mDataBase = Value
        End Set
    End Property
    Private _mDataBase As String
    Public Property UserName() As String
        Get
            Return _mUserName
        End Get
        Set(value As String)
            _mUserName = Value
        End Set
    End Property
    Private _mUserName As String
    Public Property User() As String
        Get
            Return _mUser
        End Get
        Set(value As String)
            _mUser = Value
        End Set
    End Property
    Private _mUser As String
    Public Property TimeOut() As Integer
        Get
            Return _mTimeOut
        End Get
        Set(value As Integer)
            _mTimeOut = Value
        End Set
    End Property
    Private _mTimeOut As Integer
    Public Property Skins() As String
        Get
            Return _mSkins
        End Get
        Set(value As String)
            _mSkins = Value
        End Set
    End Property
    Private _mSkins As String
    Public Property ServerName() As String
        Get
            Return _mServerName
        End Get
        Set(value As String)
            _mServerName = Value
        End Set
    End Property
    Private _mServerName As String
    Public Property PassWord() As String
        Get
            Return _mPassWord
        End Get
        Set(value As String)
            _mPassWord = Value
        End Set
    End Property
    Private _mPassWord As String
    Public Property PageRecords() As Integer
        Get
            Return _mPageRecords
        End Get
        Set(value As Integer)
            _mPageRecords = Value
        End Set
    End Property
    Private _mPageRecords As Integer
    Public Property LicenseNo() As String
        Get
            Return _mLicenseNo
        End Get
        Set(value As String)
            _mLicenseNo = Value
        End Set
    End Property
    Private _mLicenseNo As String
    Public Property ExpiryDate() As DateTime
        Get
            Return _mExpiryDate
        End Get
        Set(value As DateTime)
            _mExpiryDate = Value
        End Set
    End Property
    Private _mExpiryDate As DateTime
    Public Property UserSkin() As String
        Get
            Return _mUserSkin
        End Get
        Set(value As String)
            _mUserSkin = Value
        End Set
    End Property
    Private _mUserSkin As String
    Public Property Version() As String
        Get
            Return _mVersion
        End Get
        Set(value As String)
            _mVersion = Value
        End Set
    End Property
    Private _mVersion As String
    Public Property VPN() As String
        Get
            Return _mVPN
        End Get
        Set(value As String)
            _mVPN = Value
        End Set
    End Property
    Private _mVPN As String
    Public Property Website() As String
        Get
            Return _mWebsite
        End Get
        Set(value As String)
            _mWebsite = Value
        End Set
    End Property
    Private _mWebsite As String

    Public Property PathHandHeld() As String
        Get
            Return _mPathHandHeld
        End Get
        Set(value As String)
            _mPathHandHeld = Value
        End Set
    End Property
    Private _mPathHandHeld As String
    Public Property AutoUpdate() As Integer
        Get
            Return _mAutoUpdate
        End Get
        Set(value As Integer)
            _mAutoUpdate = Value
        End Set
    End Property
    Private _mAutoUpdate As Integer
    Public Property FTPAddress() As String
        Get
            Return _mFTPAddress
        End Get
        Set(value As String)
            _mFTPAddress = Value
        End Set
    End Property
    Private _mFTPAddress As String
    Public Property FtpUser() As String
        Get
            Return _mFtpUser
        End Get
        Set(value As String)
            _mFtpUser = Value
        End Set
    End Property
    Private _mFtpUser As String
    Public Property FtpPwd() As String
        Get
            Return _mFtpPwd
        End Get
        Set(value As String)
            _mFtpPwd = Value
        End Set
    End Property
    Private _mFtpPwd As String
    Public Property EmployeeNo() As String
        Get
            Return _mEmployeeNo
        End Get
        Set(value As String)
            _mEmployeeNo = Value
        End Set
    End Property
    Private _mEmployeeNo As String
    Public Property PostingGroup() As String
        Get
            Return _mPostingGroup
        End Get
        Set(value As String)
            _mPostingGroup = Value
        End Set
    End Property
    Private _mPostingGroup As String
    Public Property DataBaseVersion() As String
        Get
            Return _mDataBaseVersion
        End Get
        Set(value As String)
            _mDataBaseVersion = Value
        End Set
    End Property
    Private _mDataBaseVersion As String


    Public Property Warehouse() As String
        Get
            Return _mWarehouse
        End Get
        Set(value As String)
            _mWarehouse = value
        End Set
    End Property
    Private _mWarehouse As String

    Public Sub New()
        BackupData = String.Empty
        BranchID = String.Empty
        DataBase = String.Empty
        UserName = String.Empty
        Skins = String.Empty
        ServerName = String.Empty
        PassWord = String.Empty
        LicenseNo = String.Empty
        UserSkin = String.Empty
        Version = String.Empty
        VPN = String.Empty
        Website = String.Empty
        FTPAddress = String.Empty
        FtpUser = String.Empty
        FtpPwd = String.Empty
        EmployeeNo = String.Empty
        PostingGroup = String.Empty
        DataBaseVersion = String.Empty
    End Sub


End Class


#Region "Page Info"
Public Class PageInfo
    Private _pages As Integer = 1
    Private _recordsOfPage As Integer = GlobalData.configSystem.PageRecords
    Private _indexPage As Integer = 1
    Public Property Pages() As Integer
        Get
            Return Me._pages
        End Get
        Set(value As Integer)
            Me._pages = value
        End Set
    End Property
    Public Property RecordsOfPage() As Integer
        Get
            Return Me._recordsOfPage
        End Get
        Set(value As Integer)
            Me._recordsOfPage = value
        End Set
    End Property
    Public Property IndexPage() As Integer
        Get
            Return Me._indexPage
        End Get
        Set(value As Integer)
            Me._indexPage = value
        End Set
    End Property



End Class
#End Region
