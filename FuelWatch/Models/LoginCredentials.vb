''' <summary>
''' Represents login credentials
''' Used to pass username/password safely through the system
''' </summary>
Public Class LoginCredentials
    Private _username As String
    Private _password As String

    ''' <summary>
    ''' Gets or sets the username
    ''' </summary>
    Public Property Username As String
        Get
            Return _username
        End Get
        Set(value As String)
            _username = If(String.IsNullOrWhiteSpace(value), "", value.Trim())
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
            _password = If(String.IsNullOrWhiteSpace(value), "", value)
        End Set
    End Property

    ''' <summary>
    ''' Determines if credentials are valid (both not empty)
    ''' </summary>
    Public ReadOnly Property IsValid As Boolean
        Get
            Return Not String.IsNullOrWhiteSpace(Username) AndAlso Not String.IsNullOrWhiteSpace(Password)
        End Get
    End Property

    ''' <summary>
    ''' Initializes a new instance of the LoginCredentials class
    ''' </summary>
    Public Sub New()
        _username = ""
        _password = ""
    End Sub

    ''' <summary>
    ''' Initializes a new instance with username and password
    ''' </summary>
    Public Sub New(username As String, password As String)
        Me.Username = username
        Me.Password = password
    End Sub

    ''' <summary>
    ''' Clears the credentials
    ''' </summary>
    Public Sub Clear()
        _username = ""
        _password = ""
    End Sub
End Class
