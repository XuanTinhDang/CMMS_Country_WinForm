Public Class ItemCategoryInfo
	Private _IdRow As Integer
	Private _Code As System.String
	Private _Name As System.String
	Private _Description As System.String
	Private _AddWho As System.String
	Private _AddDate As Nullable(Of DateTime)
	Private _EditWho As System.String
	Private _EditDate As Nullable(Of DateTime)

	Public Property IdRow() As Integer
		Get
			Return _IdRow
		End Get
		Set(ByVal value As Integer)
			_IdRow = value
		End Set
	End Property

	Public Property Code() As System.String
		Get
			Return _Code
		End Get
		Set(ByVal value As System.String)
			_Code = value
		End Set
	End Property

	Public Property Name() As System.String
		Get
			Return _Name
		End Get
		Set(ByVal value As System.String)
			_Name = value
		End Set
	End Property

	Public Property Description() As System.String
		Get
			Return _Description
		End Get
		Set(ByVal value As System.String)
			_Description = value
		End Set
	End Property

	Public Property AddWho() As System.String
		Get
			Return _AddWho
		End Get
		Set(ByVal value As System.String)
			_AddWho = value
		End Set
	End Property

	Public Property AddDate() As Nullable(Of DateTime)
		Get
			Return _AddDate
		End Get
		Set(ByVal value As Nullable(Of DateTime))
			_AddDate = value
		End Set
	End Property

	Public Property EditWho() As System.String
		Get
			Return _EditWho
		End Get
		Set(ByVal value As System.String)
			_EditWho = value
		End Set
	End Property

	Public Property EditDate() As Nullable(Of DateTime)
		Get
			Return _EditDate
		End Get
		Set(ByVal value As Nullable(Of DateTime))
			_EditDate = value
		End Set
	End Property
End Class