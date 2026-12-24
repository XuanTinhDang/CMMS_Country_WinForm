Public Class SystemUserInfo
    Private _idRow As Integer
    Private _userName As System.String = String.Empty
    Private _pass As System.String = String.Empty
    Private _employeeNo As System.String = String.Empty
    Private _groupUser As System.String = String.Empty
    Private _branchID As System.String = String.Empty
    Private _isUsed As Integer
    Private _isActived As Integer
    Private _addWho As System.String = String.Empty
    Private _addDate As System.DateTime
    Private _editWho As System.String = String.Empty
    Private _editDate As System.DateTime

    Private _allowChangeLanguage As Integer
    Private _defaultLanguage As System.String = String.Empty
    Private _Exported As Integer
    Private _PasswordMobile As String
    Public Property IdRow() As Integer
        Get
            Return _idRow
        End Get
        Set(ByVal value As Integer)
            _idRow = value
        End Set
    End Property

    Public Property UserName() As System.String
        Get
            Return _userName
        End Get
        Set(ByVal value As System.String)
            _userName = value
        End Set
    End Property

    Public Property Pass() As System.String
        Get
            Return _pass
        End Get
        Set(ByVal value As System.String)
            _pass = value
        End Set
    End Property

    Public Property EmployeeNo() As System.String
        Get
            Return _employeeNo
        End Get
        Set(ByVal value As System.String)
            _employeeNo = value
        End Set
    End Property

    Public Property GroupUser() As System.String
        Get
            Return _groupUser
        End Get
        Set(ByVal value As System.String)
            _groupUser = value
        End Set
    End Property

    Public Property BranchID() As System.String
        Get
            Return _branchID
        End Get
        Set(ByVal value As System.String)
            _branchID = value
        End Set
    End Property

    Public Property IsUsed() As Integer
        Get
            Return _isUsed
        End Get
        Set(ByVal value As Integer)
            _isUsed = value
        End Set
    End Property

    Public Property IsActived() As Integer
        Get
            Return _isActived
        End Get
        Set(ByVal value As Integer)
            _isActived = value
        End Set
    End Property

    Public Property AddWho() As System.String
        Get
            Return _addWho
        End Get
        Set(ByVal value As System.String)
            _addWho = value
        End Set
    End Property

    Public Property AddDate() As System.DateTime
        Get
            Return _addDate
        End Get
        Set(ByVal value As System.DateTime)
            _addDate = value
        End Set
    End Property

    Public Property EditWho() As System.String
        Get
            Return _editWho
        End Get
        Set(ByVal value As System.String)
            _editWho = value
        End Set
    End Property

    Public Property EditDate() As System.DateTime
        Get
            Return _editDate
        End Get
        Set(ByVal value As System.DateTime)
            _editDate = value
        End Set
    End Property

    Public Property AllowChangeLanguage() As Integer
        Get
            Return _allowChangeLanguage
        End Get
        Set(ByVal value As Integer)
            _allowChangeLanguage = value
        End Set
    End Property

    Public Property DefaultLanguage() As System.String
        Get
            Return _defaultLanguage
        End Get
        Set(ByVal value As System.String)
            _defaultLanguage = value
        End Set
    End Property
    Public Property Exported() As Integer
        Get
            Return _Exported
        End Get
        Set(ByVal value As Integer)
            _Exported = value
        End Set
    End Property
    Public Property PasswordMobile() As System.String
        Get
            Return _PasswordMobile
        End Get
        Set(ByVal value As System.String)
            _PasswordMobile = value
        End Set
    End Property
End Class
