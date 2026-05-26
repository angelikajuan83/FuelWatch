''' <summary>
''' Represents a User in the FuelWatch system
''' Encapsulates user data with validation
''' </summary>
Public Class User
    Private _userId As Integer
    Private _username As String
    Private _password As String
    Private _fullName As String
    Private _role As String
    Private _gasStation As String
    Private _createdAt As DateTime

    ''' <summary>
    ''' Gets or sets the user ID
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
    ''' Gets or sets the username (unique identifier)
    ''' </summary>
    Public Property Username As String
        Get
            Return _username
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Username cannot be empty.")
            End If
            _username = value.Trim()
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the password
    ''' </summary>
    Public Property Password As String
        Get
            Return _password
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Password cannot be empty.")
            End If
            _password = value
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the full name of the user
    ''' </summary>
    Public Property FullName As String
        Get
            Return _fullName
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Full name cannot be empty.")
            End If
            _fullName = value.Trim()
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the user role (admin or user)
    ''' </summary>
    Public Property Role As String
        Get
            Return _role
        End Get
        Set(value As String)
            If String.IsNullOrWhiteSpace(value) Then
                Throw New ArgumentException("Role cannot be empty.")
            End If
            Dim validRoles As String() = {"admin", "user"}
            If Not validRoles.Contains(value.ToLower()) Then
                Throw New ArgumentException("Role must be 'admin' or 'user'.")
            End If
            _role = value.ToLower()
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the assigned gas station
    ''' </summary>
    Public Property GasStation As String
        Get
            Return _gasStation
        End Get
        Set(value As String)
            _gasStation = If(String.IsNullOrWhiteSpace(value), "", value.Trim())
        End Set
    End Property

    ''' <summary>
    ''' Gets or sets the account creation date
    ''' </summary>
    Public Property CreatedAt As DateTime
        Get
            Return _createdAt
        End Get
        Set(value As DateTime)
            _createdAt = value
        End Set
    End Property

    ''' <summary>
    ''' Determines if user is an administrator
    ''' </summary>
    Public ReadOnly Property IsAdmin As Boolean
        Get
            Return Role = "admin"
        End Get
    End Property

    ''' <summary>
    ''' Initializes a new instance of the User class
    ''' </summary>
    Public Sub New()
        _userId = 0
        _username = ""
        _password = ""
        _fullName = ""
        _role = "user"
        _gasStation = ""
        _createdAt = DateTime.Now
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the User class with data
    ''' </summary>
    Public Sub New(userId As Integer, username As String, password As String, fullName As String, role As String, gasStation As String)
        Me.UserID = userId
        Me.Username = username
        Me.Password = password
        Me.FullName = fullName
        Me.Role = role
        Me.GasStation = gasStation
        Me.CreatedAt = DateTime.Now
    End Sub

    ''' <summary>
    ''' Returns a string representation of the user
    ''' </summary>
    Public Overrides Function ToString() As String
        Return String.Format("{0} ({1}) - {2}", FullName, Username, Role)
    End Function
End Class
