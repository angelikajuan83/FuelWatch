Imports MySql.Data.MySqlClient

''' <summary>
''' Handles all price-related operations
''' Separates price business logic from UI layer
''' </summary>
Public Class PriceService
    ''' <summary>
    ''' Retrieves all prices for a specific user and station
    ''' </summary>
    ''' <param name="userId">The user ID</param>
    ''' <param name="gasStation">The gas station name</param>
    ''' <returns>List of FuelPrice objects</returns>
    Public Shared Function GetUserPricesByStation(userId As Integer, gasStation As String) As List(Of FuelPrice)
        Dim prices As New List(Of FuelPrice)

        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT fuel_prices_id, fuel_type, price_per_liter, gas_station, " &
                    "date_updated, change_type FROM fuel_prices " &
                    "WHERE user_id = @user_id AND gas_station = @station " &
                    "ORDER BY date_updated DESC", conn)

                cmd.Parameters.AddWithValue("@user_id", userId)
                cmd.Parameters.AddWithValue("@station", gasStation)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                While reader.Read()
                    Dim price As New FuelPrice()
                    price.ID = CInt(reader("fuel_prices_id"))
                    price.UserID = userId
                    price.FuelType = reader("fuel_type").ToString()
                    price.PricePerLiter = CDec(reader("price_per_liter"))
                    price.GasStation = reader("gas_station").ToString()
                    price.DateRecorded = CDate(reader("date_updated"))
                    price.ChangeType = reader("change_type").ToString()

                    prices.Add(price)
                End While
            End Using
        Catch ex As Exception
            Throw New Exception("Error retrieving prices: " & ex.Message)
        End Try

        Return prices
    End Function

    ''' <summary>
    ''' Saves a new fuel price to the database
    ''' </summary>
    ''' <param name="price">FuelPrice object to save</param>
    ''' <returns>True if successful, False otherwise</returns>
    Public Shared Function SavePrice(price As FuelPrice) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim cmd As New MySqlCommand(
                    "INSERT INTO fuel_prices (user_id, fuel_type, price_per_liter, gas_station, " &
                    "date_updated, change_type) VALUES (@user_id, @fuel_type, @price, @station, @date, @change)", conn)

                cmd.Parameters.AddWithValue("@user_id", price.UserID)
                cmd.Parameters.AddWithValue("@fuel_type", price.FuelType)
                cmd.Parameters.AddWithValue("@price", price.PricePerLiter)
                cmd.Parameters.AddWithValue("@station", price.GasStation)
                cmd.Parameters.AddWithValue("@date", price.DateRecorded)
                cmd.Parameters.AddWithValue("@change", price.ChangeType)

                cmd.ExecuteNonQuery()
                Return True
            End Using
        Catch ex As Exception
            Throw New Exception("Error saving price: " & ex.Message)
        End Try
    End Function

    ''' <summary>
    ''' Gets the latest price for a specific fuel type and station
    ''' </summary>
    ''' <param name="fuelType">The fuel type (91, 95, 98, Diesel)</param>
    ''' <param name="gasStation">The gas station name</param>
    ''' <returns>FuelPrice object or Nothing if not found</returns>
    Public Shared Function GetLatestPrice(fuelType As String, gasStation As String) As FuelPrice
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT fuel_prices_id, user_id, price_per_liter, date_updated, change_type " &
                    "FROM fuel_prices WHERE fuel_type = @fuel_type AND gas_station = @station " &
                    "ORDER BY date_updated DESC LIMIT 1", conn)

                cmd.Parameters.AddWithValue("@fuel_type", fuelType)
                cmd.Parameters.AddWithValue("@station", gasStation)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                If reader.Read() Then
                    Dim price As New FuelPrice()
                    price.ID = CInt(reader("fuel_prices_id"))
                    price.UserID = CInt(reader("user_id"))
                    price.FuelType = fuelType
                    price.PricePerLiter = CDec(reader("price_per_liter"))
                    price.GasStation = gasStation
                    price.DateRecorded = CDate(reader("date_updated"))
                    price.ChangeType = reader("change_type").ToString()

                    Return price
                End If
            End Using
        Catch ex As Exception
            Throw New Exception("Error getting latest price: " & ex.Message)
        End Try

        Return Nothing
    End Function

    ''' <summary>
    ''' Calculates the price change between two values
    ''' </summary>
    ''' <param name="oldPrice">The previous price</param>
    ''' <param name="newPrice">The current price</param>
    ''' <returns>Change type (increase, decrease, stable)</returns>
    Public Shared Function CalculateChangeType(oldPrice As Decimal, newPrice As Decimal) As String
        If newPrice > oldPrice Then
            Return "increase"
        ElseIf newPrice < oldPrice Then
            Return "decrease"
        Else
            Return "stable"
        End If
    End Function

    ''' <summary>
    ''' Calculates the percentage change between two prices
    ''' </summary>
    ''' <param name="oldPrice">The previous price</param>
    ''' <param name="newPrice">The current price</param>
    ''' <returns>Percentage change as decimal</returns>
    Public Shared Function CalculatePercentageChange(oldPrice As Decimal, newPrice As Decimal) As Decimal
        If oldPrice = 0 Then
            Return 0
        End If
        Return Math.Round(((newPrice - oldPrice) / oldPrice) * 100, 2)
    End Function
End Class
