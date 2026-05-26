''' <summary>
''' Represents a Fuel Price record in the FuelWatch system
''' Encapsulates fuel price data with validation
''' </summary>
Public Class FuelPrice
    Private _id As Integer
    Private _userId As Integer
    Private _fuelType As String
    Private _pricePerLiter As Decimal
    Private _gasStation As String
    Private _dateRecorded As Date
    Private _timestamp As DateTime
    Private _changeType As String

    ''' <summary>
    ''' Gets or sets the price record ID
    ''' </summary>
    Public Property ID As Integer
        Get
            Return _id
        End Get
        Set(value As Integer)
            _id = value
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the user ID (who recorded the price)
    ''' </summary>
    Public Property UserID As Integer
        Get
            Return _userId
        End Get
        Set(value As Integer)
            _userId = value
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the fuel type (91, 95, 98, Diesel)
    ''' </summary>
    Public Property FuelType As String
        Get
            Return _fuelType
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Fuel type cannot be empty.")
            End If
            Dim validTypes As String() = {"91", "95", "98", "Diesel"}
            If Not validTypes.Contains(value.Trim()) Then
                Throw New ArgumentException("Fuel type must be 91, 95, 98, or Diesel.")
            End If
            _fuelType = value.Trim()
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the price per liter (PHP)
    ''' </summary>
    Public Property PricePerLiter As Decimal
        Get
            Return _pricePerLiter
        End Get
        Set(value As Decimal)
            If value < 0 Then
                Throw New ArgumentException("Price cannot be negative.")
            End If
            If value > 200 Then
                Throw New ArgumentException("Price seems unreasonably high (max 200 PHP).")
            End If
            _pricePerLiter = Math.Round(value, 2)
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the gas station name
    ''' </summary>
    Public Property GasStation As String
        Get
            Return _gasStation
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Gas station cannot be empty.")
            End If
            _gasStation = value.Trim()
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the date when price was recorded
    ''' </summary>
    Public Property DateRecorded As Date
        Get
            Return _dateRecorded
        End Get
        Set(value As Date)
            _dateRecorded = value
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the exact timestamp of recording
    ''' </summary>
    Public Property Timestamp As DateTime
        Get
            Return _timestamp
        End Get
        Set(value As DateTime)
            _timestamp = value
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the change type (increase, decrease, stable)
    ''' </summary>
    Public Property ChangeType As String
        Get
            Return _changeType
        End Get
        Set(value As String)
            _changeType = If(String.IsNullOrWhiteSpace(value), "stable", value.ToLower().Trim())
        End Set
    End Property

    ''' <summary>
    ''' Initializes a new instance of the FuelPrice class
    ''' </summary>
    Public Sub New()
        _id = 0
        _userId = 0
        _fuelType = "Diesel"
        _pricePerLiter = 0
        _gasStation = ""
        _dateRecorded = Today
        _timestamp = DateTime.Now
        _changeType = "stable"
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the FuelPrice class with data
    ''' </summary>
    Public Sub New(userId As Integer, fuelType As String, pricePerLiter As Decimal, gasStation As String)
        Me.UserID = userId
        Me.FuelType = fuelType
        Me.PricePerLiter = pricePerLiter
        Me.GasStation = gasStation
        Me.DateRecorded = Today
        Me.Timestamp = DateTime.Now
        Me.ChangeType = "stable"
    End Sub

    ''' <summary>
    ''' Returns a string representation of the fuel price
    ''' </summary>
    Public Overrides Function ToString() As String
        Return String.Format("{0} @ {1}: ₱{2:F2} ({3})", FuelType, GasStation, PricePerLiter, ChangeType)
    End Function
End Class
