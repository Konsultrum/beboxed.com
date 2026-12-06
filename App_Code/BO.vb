Public Class Account

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _Email As String = String.Empty
    Dim _Password As String = String.Empty
    Dim _Phone As String = String.Empty
    Dim _CreatedOnDate As DateTime = NullValues.NullDate
    Dim _LastLoginDate As DateTime = NullValues.NullDate
    Dim _CreditHistory As String = String.Empty
    Dim _Credit As Integer = NullValues.NullInteger
    Dim _CreditUsed As Integer = NullValues.NullInteger
    Dim _Level As Short = Short.MinValue
    Dim _Subscribed As Boolean = False
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property Password() As String
        Get
            Return _Password
        End Get
        Set(ByVal value As String)
            _Password = value
        End Set
    End Property

    Public Property Phone() As String
        Get
            Return _Phone
        End Get
        Set(ByVal value As String)
            _Phone = value
        End Set
    End Property

    Public Property CreatedOnDate() As DateTime
        Get
            Return _CreatedOnDate
        End Get
        Set(ByVal value As DateTime)
            _CreatedOnDate = value
        End Set
    End Property

    Public Property LastLoginDate() As DateTime
        Get
            Return _LastLoginDate
        End Get
        Set(ByVal value As DateTime)
            _LastLoginDate = value
        End Set
    End Property

    Public Property CreditHistory() As String
        Get
            Return _CreditHistory
        End Get
        Set(ByVal value As String)
            _CreditHistory = value
        End Set
    End Property

    Public Property Credit() As Integer
        Get
            Return _Credit
        End Get
        Set(ByVal value As Integer)
            _Credit = value
        End Set
    End Property

    Public Property CreditUsed() As Integer
        Get
            Return _CreditUsed
        End Get
        Set(ByVal value As Integer)
            _CreditUsed = value
        End Set
    End Property

    Public Property Level() As Short
        Get
            Return _Level
        End Get
        Set(ByVal value As Short)
            _Level = value
        End Set
    End Property

    Public Property Subscribed() As Boolean
        Get
            Return _Subscribed
        End Get
        Set(ByVal value As Boolean)
            _Subscribed = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class AccountList
    Inherits List(Of Account)
End Class

Public Class Ad

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _AdText As String = String.Empty
    Dim _Tags As String = String.Empty
    Dim _Phone1 As String = String.Empty
    Dim _Phone2 As String = String.Empty
    Dim _Email1 As String = String.Empty
    Dim _Email2 As String = String.Empty
    Dim _Link As String = String.Empty
    Dim _Fax As String = String.Empty
    Dim _CreatedOnDate As DateTime = NullValues.NullDate
    Dim _CreatedByAccountID As Integer = NullValues.NullInteger
    Dim _UpdatedOnDate As DateTime = NullValues.NullDate
    Dim _UpdatedByAccountID As Integer = NullValues.NullInteger
    Dim _IP As String = String.Empty
    Dim _CategoryID As Integer = NullValues.NullInteger
    Dim _SubCategoryID As Integer = NullValues.NullInteger
    Dim _CityID As Integer = NullValues.NullInteger
    Dim _CountryID As Integer = NullValues.NullInteger
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property AdText() As String
        Get
            Return _AdText
        End Get
        Set(ByVal value As String)
            _AdText = value
        End Set
    End Property

    Public Property Tags() As String
        Get
            Return _Tags
        End Get
        Set(ByVal value As String)
            _Tags = value
        End Set
    End Property

    Public Property Phone1() As String
        Get
            Return _Phone1
        End Get
        Set(ByVal value As String)
            _Phone1 = value
        End Set
    End Property

    Public Property Phone2() As String
        Get
            Return _Phone2
        End Get
        Set(ByVal value As String)
            _Phone2 = value
        End Set
    End Property

    Public Property Email1() As String
        Get
            Return _Email1
        End Get
        Set(ByVal value As String)
            _Email1 = value
        End Set
    End Property

    Public Property Email2() As String
        Get
            Return _Email2
        End Get
        Set(ByVal value As String)
            _Email2 = value
        End Set
    End Property

    Public Property Link() As String
        Get
            Return _Link
        End Get
        Set(ByVal value As String)
            _Link = value
        End Set
    End Property

    Public Property Fax() As String
        Get
            Return _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
        End Set
    End Property

    Public Property CreatedOnDate() As DateTime
        Get
            Return _CreatedOnDate
        End Get
        Set(ByVal value As DateTime)
            _CreatedOnDate = value
        End Set
    End Property

    Public Property CreatedByAccountID() As Integer
        Get
            Return _CreatedByAccountID
        End Get
        Set(ByVal value As Integer)
            _CreatedByAccountID = value
        End Set
    End Property

    Public Property UpdatedOnDate() As DateTime
        Get
            Return _UpdatedOnDate
        End Get
        Set(ByVal value As DateTime)
            _UpdatedOnDate = value
        End Set
    End Property

    Public Property UpdatedByAccountID() As Integer
        Get
            Return _UpdatedByAccountID
        End Get
        Set(ByVal value As Integer)
            _UpdatedByAccountID = value
        End Set
    End Property

    Public Property IP() As String
        Get
            Return _IP
        End Get
        Set(ByVal value As String)
            _IP = value
        End Set
    End Property

    Public Property CategoryID() As Integer
        Get
            Return _CategoryID
        End Get
        Set(ByVal value As Integer)
            _CategoryID = value
        End Set
    End Property

    Public Property SubCategoryID() As Integer
        Get
            Return _SubCategoryID
        End Get
        Set(ByVal value As Integer)
            _SubCategoryID = value
        End Set
    End Property

    Public Property CityID() As Integer
        Get
            Return _CityID
        End Get
        Set(ByVal value As Integer)
            _CityID = value
        End Set
    End Property

    Public Property CountryID() As Integer
        Get
            Return _CountryID
        End Get
        Set(ByVal value As Integer)
            _CountryID = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class AdList
    Inherits List(Of Ad)
End Class

Public Class Category

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class CategoryList
    Inherits List(Of Category)
End Class

Public Class City

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _CountryID As Integer = NullValues.NullInteger
    Dim _DialingCode As String = String.Empty
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property CountryID() As Integer
        Get
            Return _CountryID
        End Get
        Set(ByVal value As Integer)
            _CountryID = value
        End Set
    End Property

    Public Property DialingCode() As String
        Get
            Return _DialingCode
        End Get
        Set(ByVal value As String)
            _DialingCode = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class CityList
    Inherits List(Of City)
End Class

Public Class Country

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _Code As String = String.Empty
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Code() As String
        Get
            Return _Code
        End Get
        Set(ByVal value As String)
            _Code = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class CountryList
    Inherits List(Of Country)
End Class

Public Class SubCategory

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _CategoryID As Integer = NullValues.NullInteger
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property CategoryID() As Integer
        Get
            Return _CategoryID
        End Get
        Set(ByVal value As Integer)
            _CategoryID = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class SubCategoryList
    Inherits List(Of SubCategory)
End Class