Imports MySql.Data.MySqlClient

Public Class GasStationSelector

    Public CurrentUserID As Integer
    Public SelectedStation As String = ""
    Public PreviousStation As String = ""

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub GasStationSelector_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadGasStations()
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
    End Sub

    Private Sub LoadGasStations()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()
                Dim cmd As New MySqlCommand("SELECT DISTINCT gas_station FROM users WHERE gas_station IS NOT NULL AND gas_station != '' ORDER BY gas_station", conn)
                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                cboStations.Items.Clear()
                Dim foundCurrentStation As Boolean = False
                Dim itemIndex As Integer = 0

                While reader.Read()
                    Dim station As String = reader("gas_station").ToString().Trim()
                    cboStations.Items.Add(station)

                    ' ✅ IMPORTANT: Preselect the user's CURRENT station
                    ' This allows users to select their current station without changes
                    If String.Equals(station, PreviousStation.Trim(), StringComparison.OrdinalIgnoreCase) Then
                        foundCurrentStation = True
                        cboStations.SelectedIndex = itemIndex
                    End If

                    itemIndex += 1
                End While

                ' If current station not found, select first station
                If Not foundCurrentStation AndAlso cboStations.Items.Count > 0 Then
                    cboStations.SelectedIndex = 0
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading gas stations: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        If cboStations.SelectedIndex = -1 Then
            MessageBox.Show("Please select a gas station", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboStations.Focus()
            Return
        End If

        ' ✅ FIX: Check if SelectedItem is not null before calling ToString()
        Dim selectedItem As Object = cboStations.SelectedItem
        If selectedItem Is Nothing Then
            MessageBox.Show("Invalid selection. Please select a gas station.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cboStations.Focus()
            Return
        End If

        Dim selectedStation As String = selectedItem.ToString().Trim()

        ' If same station (case-insensitive, trimmed), proceed silently without confirmation
        ' ✅ This prevents cleanup when selecting the SAME station
        If String.Equals(selectedStation, PreviousStation.Trim(), StringComparison.OrdinalIgnoreCase) Then
            Me.SelectedStation = selectedStation
            Me.DialogResult = DialogResult.OK
            Me.Close()
            Return
        End If

        ' Different station - show confirmation dialog
        If ShowConfirmationDialog(selectedStation) Then
            Me.SelectedStation = selectedStation
            Me.DialogResult = DialogResult.OK
            Me.Close()
        Else
            ' ✅ FIX: User clicked NO - stay in dialog, don't close
            ' Don't set SelectedStation, don't close, user can select again
            Return
        End If
    End Sub

    Private Function ShowConfirmationDialog(newStation As String) As Boolean
        Dim confirmMessage As String = "Are you sure you want to change your station to:" & vbCrLf & vbCrLf &
                                      "🏪 " & newStation & vbCrLf & vbCrLf &
                                      "⚠️  Your old station data will be automatically cleaned up if present." & vbCrLf & vbCrLf &
                                      "Click 'YES' to confirm or 'NO' to cancel."

        Dim result As DialogResult = MessageBox.Show(
            confirmMessage,
            "Confirm Station Change",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        Return result = DialogResult.Yes
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

End Class
