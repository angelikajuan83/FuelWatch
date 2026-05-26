Imports MySql.Data.MySqlClient

''' <summary>
''' Handles all authentication-related operations
''' Separates authentication logic from UI layer
''' </summary>
Public Class AuthenticationService
    ''' <summary>
    ''' Authenticates a user with given credentials
    ''' </summary>
    ''' <param name="credentials">Login credentials (username and password)</param>
    ''' <returns>User object if authentication successful, Nothing if failed</returns>
    Public Shared Function AuthenticateUser(credentials As LoginCredentials) As User
        If Not credentials.IsValid Then
            Return Nothing
        End If

        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT user_id, full_name, role, gas_station FROM users " &
                    "WHERE username = @user AND password = @pass", conn)

                cmd.Parameters.AddWithValue("@user", credentials.Username)
                cmd.Parameters.AddWithValue("@pass", credentials.Password)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    ' Create and populate user object
                    Dim user As New User()
                    user.UserID = CInt(reader("user_id"))
                    user.Username = credentials.Username
                    user.Password = credentials.Password
                    user.FullName = reader("full_name").ToString()
                    user.Role = reader("role").ToString()

                    Dim gasStationValue = reader("gas_station")
                    If Not IsDBNull(gasStationValue) Then
                        user.GasStation = gasStationValue.ToString().Trim()
                    Else
                        user.GasStation = ""
                    End If

                    Return user
                End If

                Return Nothing
            End Using
        Catch ex As Exception
            Throw New Exception("Authentication error: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Validates if a user is an administrator
    ''' </summary>
    ''' <param name="user">User object to check</param>
    ''' <returns>True if user is admin, False otherwise</returns>
    Public Shared Function IsUserAdmin(user As User) As Boolean
        If user Is Nothing Then
            Return False
        End If
        Return user.IsAdmin
    End Function

    ''' <summary>
    ''' Validates if user has a gas station assigned
    ''' </summary>
    ''' <param name="user">User object to check</param>
    ''' <returns>True if user has a station, False otherwise</returns>
    Public Shared Function UserHasStation(user As User) As Boolean
        If user Is Nothing Then
            Return False
        End If
        Return Not String.IsNullOrWhiteSpace(user.GasStation)
    End Function
End Class
