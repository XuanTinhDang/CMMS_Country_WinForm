Public Class ItemCostCenterInfo
	Private _IdRow As Integer
	Private _Code As System.String
	Private _Name As System.String
	Private _AccountNo As System.String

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

	Public Property AccountNo() As System.String
		Get
			Return _AccountNo
		End Get
		Set(ByVal value As System.String)
			_AccountNo = value
		End Set
	End Property
End Class