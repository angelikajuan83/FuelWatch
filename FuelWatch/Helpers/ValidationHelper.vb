''' <summary>
''' Provides validation utilities for user input
''' </summary>
Public Class ValidationHelper
    ''' <summary>
    ''' Validates a username
    ''' </summary>
    ''' <param name="username">Username to validate</param>
    ''' <param name="errorMessage">Output error message if validation fails</param>
    ''' <returns>True if valid, False otherwise</returns>
    Public Shared Function IsValidUsername(username As String, ByRef errorMessage As String) As Boolean
        errorMessage = ""

        If String.IsNullOrWhiteSpace(username) Then
            errorMessage = "⚠️ Please enter username"
            Return False
        End If

        If username.Length < 3 Then
            errorMessage = "⚠️ Username must be at least 3 characters"
            Return False
        End If

        If username.Length > 50 Then
            errorMessage = "⚠️ Username cannot exceed 50 characters"
            Return False
        End If

        Return True
    End Function

    ''' <summary>
    ''' Validates a password
    ''' </summary>
    ''' <param name="password">Password to validate</param>
    ''' <param name="errorMessage">Output error message if validation fails</param>
    ''' <returns>True if valid, False otherwise</returns>
    Public Shared Function IsValidPassword(password As String, ByRef errorMessage As String) As Boolean
        errorMessage = ""

        If String.IsNullOrWhiteSpace(password) Then
            errorMessage = "⚠️ Please enter password"
            Return False
        End If

        If password.Length < 3 Then
            errorMessage = "⚠️ Password must be at least 3 characters"
            Return False
        End If

        Return True
    End Function

    ''' <summary>
    ''' Validates a fuel price
    ''' </summary>
    ''' <param name="price">Price to validate</param>
    ''' <param name="errorMessage">Output error message if validation fails</param>
    ''' <returns>True if valid, False otherwise</returns>
    Public Shared Function IsValidPrice(price As Decimal, ByRef errorMessage As String) As Boolean
        errorMessage = ""

        If price < 0 Then
            errorMessage = "❌ Price cannot be negative"
            Return False
        End If

        If price = 0 Then
            errorMessage = "⚠️ Please enter a valid price"
            Return False
        End If

        If price > 200 Then
            errorMessage = "⚠️ Price seems unreasonably high (maximum 200 PHP)"
            Return False
        End If

        Return True
    End Function

    ''' <summary>
    ''' Validates a fuel type
    ''' </summary>
    ''' <param name="fuelType">Fuel type to validate</param>
    ''' <param name="errorMessage">Output error message if validation fails</param>
    ''' <returns>True if valid, False otherwise</returns>
    Public Shared Function IsValidFuelType(fuelType As String, ByRef errorMessage As String) As Boolean
        errorMessage = ""

        If String.IsNullOrWhiteSpace(fuelType) Then
            errorMessage = "⚠️ Please select a fuel type"
            Return False
        End If

        Dim validTypes As String() = {"91", "95", "98", "Diesel"}
        If Not validTypes.Contains(fuelType.Trim()) Then
            errorMessage = "⚠️ Invalid fuel type selected"
            Return False
        End If

        Return True
    End Function

    ''' <summary>
    ''' Validates a full name
    ''' </summary>
    ''' <param name="fullName">Full name to validate</param>
    ''' <param name="errorMessage">Output error message if validation fails</param>
    ''' <returns>True if valid, False otherwise</returns>
    Public Shared Function IsValidFullName(fullName As String, ByRef errorMessage As String) As Boolean
        errorMessage = ""

        If String.IsNullOrWhiteSpace(fullName) Then
            errorMessage = "⚠️ Please enter a full name"
            Return False
        End If

        If fullName.Length < 3 Then
            errorMessage = "⚠️ Full name must be at least 3 characters"
            Return False
        End If

        If fullName.Length > 100 Then
            errorMessage = "⚠️ Full name cannot exceed 100 characters"
            Return False
        End If

        Return True
    End Function

    ''' <summary>
    ''' Validates a gas station name
    ''' </summary>
    ''' <param name="station">Station name to validate</param>
    ''' <param name="errorMessage">Output error message if validation fails</param>
    ''' <returns>True if valid, False otherwise</returns>
    Public Shared Function IsValidStation(station As String, ByRef errorMessage As String) As Boolean
        errorMessage = ""

        If String.IsNullOrWhiteSpace(station) Then
            errorMessage = "⚠️ Please select a gas station"
            Return False
        End If

        If station.Length > 100 Then
            errorMessage = "⚠️ Station name cannot exceed 100 characters"
            Return False
        End If

        Return True
    End Function
End Class
