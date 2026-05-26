Imports MySql.Data.MySqlClient

''' <summary>
''' Handles all gas station-related operations
''' Separates station logic from UI layer
''' </summary>
Public Class StationService
    ''' <summary>
    ''' Retrieves all available gas stations
    ''' </summary>
    ''' <returns>List of station names</returns>
    Public Shared Function GetAllStations() As List(Of String)
        Dim stations As New List(Of String)

        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT DISTINCT gas_station FROM users " &
                    "WHERE gas_station IS NOT NULL AND gas_station != '' " &
                    "ORDER BY gas_station", conn)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    Dim station As String = reader("gas_station").ToString().Trim()
                    stations.Add(station)
                End While
            End Using
        Catch ex As Exception
            Throw New Exception("Error retrieving stations: " & ex.Message)
        End Try

        Return stations
    End Function

    ''' <summary>
    ''' Updates a user's assigned gas station
    ''' </summary>
    ''' <param name="userId">The user ID</param>
    ''' <param name="newStation">The new station name</param>
    ''' <returns>True if successful, False otherwise</returns>
    Public Shared Function UpdateUserStation(userId As Integer, newStation As String) As Boolean
        If String.IsNullOrWhiteSpace(newStation) Then
            Throw New ArgumentException("Station cannot be empty.")
        End If

        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim cmd As New MySqlCommand(
                    "UPDATE users SET gas_station = @station WHERE user_id = @user_id", conn)

                cmd.Parameters.AddWithValue("@station", newStation.Trim())
                cmd.Parameters.AddWithValue("@user_id", userId)

                Dim rowsAffected = cmd.ExecuteNonQuery()
                Return rowsAffected > 0
            End Using
        Catch ex As Exception
            Throw New Exception("Error updating station: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Validates if a station name exists
    ''' </summary>
    ''' <param name="stationName">The station name to validate</param>
    ''' <returns>True if station exists, False otherwise</returns>
    Public Shared Function StationExists(stationName As String) As Boolean
        If String.IsNullOrWhiteSpace(stationName) Then
            Return False
        End If

        Try
            Dim stations = GetAllStations()
            Return stations.Any(Function(s) s.Equals(stationName, StringComparison.OrdinalIgnoreCase))
        Catch
            Return False
        End Try
    End Function

    ''' <summary>
    ''' Compares two station names (case-insensitive)
    ''' </summary>
    ''' <param name="station1">First station name</param>
    ''' <param name="station2">Second station name</param>
    ''' <returns>True if stations are the same, False otherwise</returns>
    Public Shared Function StationsAreEqual(station1 As String, station2 As String) As Boolean
        If String.IsNullOrWhiteSpace(station1) AndAlso String.IsNullOrWhiteSpace(station2) Then
            Return True
        End If
        If String.IsNullOrWhiteSpace(station1) OrElse String.IsNullOrWhiteSpace(station2) Then
            Return False
        End If
        Return station1.Trim().Equals(station2.Trim(), StringComparison.OrdinalIgnoreCase)
    End Function
End Class
