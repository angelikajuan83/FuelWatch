Imports MySql.Data.MySqlClient

Public Class DatabaseConnection
    Private Shared ReadOnly ConnectionString As String =
        "Server=localhost;" &
        "Database=fuelwatch;" &
        "User ID=root;" &
        "Password=root;" &
        "Convert Zero Datetime=True"

    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function

    Public Shared Function TestConnection() As Boolean
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                MessageBox.Show("✅ Database connected successfully!", "Connection Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("❌ Connection failed: " & vbCrLf & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' Safe connection that doesn't throw errors
    Public Shared Function TryGetConnection() As MySqlConnection
        Try
            Dim conn As New MySqlConnection(ConnectionString)
            conn.Open()
            Return conn
        Catch ex As Exception
            ' Return null connection - let caller handle it
            Return Nothing
        End Try
    End Function
End Class
