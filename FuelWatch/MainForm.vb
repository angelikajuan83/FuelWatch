Imports MySql.Data.MySqlClient

Public Class MainForm

    ' Stores current user info
    Public CurrentUserID As Integer = 1
    Public IsAdmin As Boolean = False          ' ← New: Checks if user is admin
    Public CurrentUserGasStation As String = "Station A"  ' ← New: User's gas station
    Public CurrentUserFullName As String = "User"  ' ← New: User's full name

    Private isDemoMode As Boolean = False

    ' ====================== LOGOUT ======================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Try
            ' Direct logout without additional confirmation (confirmation reserved for station change only)
            DialogResult = DialogResult.Cancel
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error during logout: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== ADMIN REPORTS ======================
    Private Sub btnAdminReports_Click(sender As Object, e As EventArgs) Handles btnAdminReports.Click
        Try
            Dim adminReports As New AdminReports()
            adminReports.ShowDialog()
        Catch ex As Exception
            MessageBox.Show("Error opening Admin Reports: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== FORM LOAD ======================
    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If lblGasPrice IsNot Nothing Then lblGasPrice.Text = "₱0.00"
            If lblDieselPrice IsNot Nothing Then lblDieselPrice.Text = "₱0.00"
            If lblTotalRecords IsNot Nothing Then lblTotalRecords.Text = "Total Records: 0"
            If lblLastUpdate IsNot Nothing Then lblLastUpdate.Text = "Last Update: --"
            If lblGasChange IsNot Nothing Then lblGasChange.Text = "---"
            If lblDieselChange IsNot Nothing Then lblDieselChange.Text = "---"

            ' Update button icons
            If btnChangeStation IsNot Nothing Then btnChangeStation.Text = "🏪 Change Station"
            If btnAdminReports IsNot Nothing Then btnAdminReports.Text = "📊 Admin Reports"
            If btnLogout IsNot Nothing Then btnLogout.Text = "🚪 Logout"

            ' Display current station for non-admin users
            If Not IsAdmin Then
                Me.Text = "FuelWatch - " & CurrentUserFullName & " (" & CurrentUserGasStation & ")"
                btnChangeStation.Visible = True
                btnAdminReports.Visible = False
            Else
                btnChangeStation.Visible = False
                btnAdminReports.Visible = True
            End If

            LoadDashboardPrices()
        Catch ex As Exception
            MessageBox.Show("Error loading MainForm: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ====================== CHANGE GAS STATION ======================
    Private Sub btnChangeStation_Click(sender As Object, e As EventArgs) Handles btnChangeStation.Click
        If IsAdmin Then
            MessageBox.Show("Admins cannot change stations.", "❌ Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim stationSelector As New GasStationSelector()
            stationSelector.CurrentUserID = CurrentUserID
            stationSelector.PreviousStation = CurrentUserGasStation

            ' The GasStationSelector already shows a confirmation dialog.
            ' If it returned OK we proceed directly to switch and remove old station data.
            If stationSelector.ShowDialog() = DialogResult.OK Then
                Dim oldStation As String = CurrentUserGasStation
                Dim newStation As String = stationSelector.SelectedStation

                ' Detect and cleanup any station changes
                DetectAndCleanupStationChange(oldStation, newStation)

                CurrentUserGasStation = newStation
                Me.Text = "FuelWatch - " & CurrentUserFullName & " (" & CurrentUserGasStation & ")"

                LoadDashboardPrices()
                LoadPriceHistory()
                LoadTrendsChart()
            End If
        Catch ex As Exception
            MessageBox.Show("Error changing station: " & ex.Message, "❌ Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== DETECT AND CLEANUP STATION CHANGE ======================
    Public Sub DetectAndCleanupStationChange(oldStation As String, newStation As String)
        Try
            ' If stations are the same, nothing to do
            If oldStation = newStation Then
                Return
            End If

            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                ' Check if user has records from the old station
                Dim checkCmd As New MySqlCommand(
                    "SELECT COUNT(*) FROM fuel_prices WHERE user_id = @user_id AND gas_station = @station", conn)
                checkCmd.Parameters.AddWithValue("@user_id", CurrentUserID)
                checkCmd.Parameters.AddWithValue("@station", oldStation)

                Dim recordCount As Integer = CInt(checkCmd.ExecuteScalar())

                If recordCount > 0 Then
                    ' Delete old station data
                    Dim deleteCmd As New MySqlCommand(
                        "DELETE FROM fuel_prices WHERE user_id = @user_id AND gas_station = @station", conn)
                    deleteCmd.Parameters.AddWithValue("@user_id", CurrentUserID)
                    deleteCmd.Parameters.AddWithValue("@station", oldStation)
                    deleteCmd.ExecuteNonQuery()

                    ' Show notification that station change was detected and cleaned up
                    MessageBox.Show(
                        "📍 Station Change Detected!" & vbCrLf & vbCrLf & _
                        "Old Station: 🏪 " & oldStation & vbCrLf & _
                        "New Station: 🏪 " & newStation & vbCrLf & vbCrLf & _
                        "✓ Old data has been cleaned up automatically." & vbCrLf & _
                        "You can now enter data for your new station.",
                        "Station Changed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    )
                End If
            End Using
        Catch ex As Exception
            ' Do not interrupt user workflow on cleanup failure
            MessageBox.Show("Warning: Could not process station change cleanup: " & ex.Message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ====================== SAVE RECORD ======================
    Private Function SaveToDatabase(record As FuelPriceRecord) As Boolean
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                ' First, get the previous price of the same fuel type for comparison
                Dim previousPrice As Decimal = 0
                Dim changeAmount As Decimal = 0
                Dim hasPreviousPrice As Boolean = False

                Dim cmdPrevious As New MySqlCommand(
                    "SELECT price_per_liter FROM fuel_prices " &
                    "WHERE fuel_type = @fuel AND user_id = @user_id AND gas_station = @station " &
                    "ORDER BY date_updated DESC LIMIT 1", conn)

                cmdPrevious.Parameters.AddWithValue("@fuel", record.Fuel.FuelType)
                cmdPrevious.Parameters.AddWithValue("@user_id", CurrentUserID)
                cmdPrevious.Parameters.AddWithValue("@station", CurrentUserGasStation)

                Dim readerPrev As MySqlDataReader = cmdPrevious.ExecuteReader()
                If readerPrev.Read() Then
                    previousPrice = CDec(readerPrev("price_per_liter"))
                    hasPreviousPrice = True

                    ' Calculate exact change amount
                    changeAmount = record.PricePerLiter - previousPrice
                End If
                readerPrev.Close()

                ' If no previous price, change amount is 0
                If Not hasPreviousPrice Then
                    changeAmount = 0
                End If

                ' Now insert the new price with the calculated change amount
                Dim cmd As New MySqlCommand(
                    "INSERT INTO fuel_prices (fuel_type, price_per_liter, date_updated, change_type, user_id, gas_station) " &
                    "VALUES (@fuel, @price, @date, @change, @user_id, @station)", conn)

                cmd.Parameters.AddWithValue("@fuel", record.Fuel.FuelType)
                cmd.Parameters.AddWithValue("@price", record.PricePerLiter)
                cmd.Parameters.AddWithValue("@date", record.DateUpdated)
                cmd.Parameters.AddWithValue("@change", changeAmount.ToString("F2"))
                cmd.Parameters.AddWithValue("@user_id", CurrentUserID)
                cmd.Parameters.AddWithValue("@station", CurrentUserGasStation)

                cmd.ExecuteNonQuery()
                Return True
            End Using
        Catch ex As Exception
            MessageBox.Show("Save failed: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ' ====================== DASHBOARD ======================
    Private Sub LoadDashboardPrices()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim userFilter As String = If(IsAdmin, "", "AND user_id = @user_id")

                ' Gasoline
                Dim cmdGas As New MySqlCommand(
                    "SELECT price_per_liter FROM fuel_prices " &
                    "WHERE fuel_type = 'Gasoline' " & userFilter &
                    " ORDER BY date_updated DESC LIMIT 2", conn)
                If Not IsAdmin Then cmdGas.Parameters.AddWithValue("@user_id", CurrentUserID)

                Dim readerGas As MySqlDataReader = cmdGas.ExecuteReader()
                Dim pricesG As New List(Of Decimal)
                While readerGas.Read()
                    pricesG.Add(CDec(readerGas("price_per_liter")))
                End While
                readerGas.Close()

                If pricesG.Count > 0 Then
                    lblGasPrice.Text = "₱" & pricesG(0).ToString("F2")
                    If pricesG.Count >= 2 Then
                        Dim change As Decimal = pricesG(0) - pricesG(1)
                        ' Show exact numeric change amount (with explicit + for increases) instead of words
                        Dim gasChangeText As String = If(change > 0, "+" & change.ToString("F2"), change.ToString("F2"))
                        lblGasChange.Text = gasChangeText
                        If change > 0 Then
                            lblGasChange.ForeColor = Color.Red
                        ElseIf change < 0 Then
                            lblGasChange.ForeColor = Color.Green
                        Else
                            lblGasChange.ForeColor = Color.Black
                        End If
                    End If
                End If

                ' Diesel
                Dim cmdDiesel As New MySqlCommand(
                    "SELECT price_per_liter FROM fuel_prices " &
                    "WHERE fuel_type = 'Diesel' " & userFilter &
                    " ORDER BY date_updated DESC LIMIT 2", conn)
                If Not IsAdmin Then cmdDiesel.Parameters.AddWithValue("@user_id", CurrentUserID)

                Dim readerDiesel As MySqlDataReader = cmdDiesel.ExecuteReader()
                Dim pricesD As New List(Of Decimal)
                While readerDiesel.Read()
                    pricesD.Add(CDec(readerDiesel("price_per_liter")))
                End While
                readerDiesel.Close()

                If pricesD.Count > 0 Then
                    lblDieselPrice.Text = "₱" & pricesD(0).ToString("F2")
                    If pricesD.Count >= 2 Then
                        Dim change As Decimal = pricesD(0) - pricesD(1)
                        ' Show exact numeric change amount (with explicit + for increases) instead of words
                        Dim dieselChangeText As String = If(change > 0, "+" & change.ToString("F2"), change.ToString("F2"))
                        lblDieselChange.Text = dieselChangeText
                        If change > 0 Then
                            lblDieselChange.ForeColor = Color.Red
                        ElseIf change < 0 Then
                            lblDieselChange.ForeColor = Color.Green
                        Else
                            lblDieselChange.ForeColor = Color.Black
                        End If
                    End If
                End If

                ' Statistics
                Dim cmdStats As New MySqlCommand(
                    "SELECT COUNT(*) FROM fuel_prices " & If(IsAdmin, "", "WHERE user_id = @user_id"), conn)
                If Not IsAdmin Then cmdStats.Parameters.AddWithValue("@user_id", CurrentUserID)
                lblTotalRecords.Text = "Total Records: " & cmdStats.ExecuteScalar().ToString()

                Dim cmdLast As New MySqlCommand(
                    "SELECT MAX(date_updated) FROM fuel_prices " & If(IsAdmin, "", "WHERE user_id = @user_id"), conn)
                If Not IsAdmin Then cmdLast.Parameters.AddWithValue("@user_id", CurrentUserID)
                Dim lastDate = cmdLast.ExecuteScalar()
                If lastDate IsNot DBNull.Value Then
                    lblLastUpdate.Text = "Last Update: " & CDate(lastDate).ToString("M/d/yyyy")
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("Dashboard Load Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ' ====================== PRICE HISTORY ======================
    Private Sub LoadPriceHistory(Optional filter As String = "", Optional fuelFilter As String = "All Types")
        Try
            If DataGridView1 Is Nothing Then Return

            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                conn.Open()

                Dim userFilter As String = If(IsAdmin, "", "AND fp.user_id = @user_id")

                ' If admin, show user info; if regular user, just show their data
                Dim selectColumns As String = If(IsAdmin,
                    "SELECT fp.date_updated AS 'Date & Time', " &
                    "fp.fuel_type AS 'Fuel Type', " &
                    "fp.price_per_liter AS 'Price (PHP)', " &
                    "CONCAT(u.full_name, ' (', u.username, ')') AS 'Entered By', " &
                    "fp.gas_station AS 'Gas Station', " &
                    "fp.change_type AS 'Price Change' ",
                    "SELECT fp.date_updated AS 'Date & Time', " &
                    "fp.fuel_type AS 'Fuel Type', " &
                    "fp.price_per_liter AS 'Price (PHP)', " &
                    "fp.gas_station AS 'Gas Station', " &
                    "fp.change_type AS 'Price Change' ")

                Dim fromClause As String = If(IsAdmin,
                    "FROM fuel_prices fp LEFT JOIN users u ON fp.user_id = u.user_id ",
                    "FROM fuel_prices fp ")

                Dim query As String = selectColumns & fromClause & "WHERE 1=1 " & userFilter

                If fuelFilter <> "All Types" Then query &= " AND fp.fuel_type = @fuel"
                If Not String.IsNullOrWhiteSpace(filter) Then
                    query &= " AND (fp.fuel_type LIKE @search OR fp.price_per_liter LIKE @search)"
                End If

                query &= " ORDER BY fp.date_updated DESC"

                Dim cmd As New MySqlCommand(query, conn)
                If Not IsAdmin Then cmd.Parameters.AddWithValue("@user_id", CurrentUserID)
                If fuelFilter <> "All Types" Then cmd.Parameters.AddWithValue("@fuel", fuelFilter)
                If Not String.IsNullOrWhiteSpace(filter) Then cmd.Parameters.AddWithValue("@search", "%" & filter & "%")

                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DataGridView1.DataSource = dt
                DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                DataGridView1.ReadOnly = True
                DataGridView1.AllowUserToAddRows = False

                ' Color coding and format price change to show exact numeric amount
                For Each row As DataGridViewRow In DataGridView1.Rows
                    Try
                        If row.Cells("Price Change").Value IsNot Nothing Then
                            Dim ch As String = row.Cells("Price Change").Value.ToString()
                            ' Remove any arrow or plus/minus clutter and try parsing numeric value
                            Dim raw As String = ch.Replace("↑", "").Replace("↓", "").Replace("+", "").Trim()
                            Dim changeVal As Decimal
                            If Decimal.TryParse(raw, changeVal) Then
                                ' Display with explicit + for positive values
                                row.Cells("Price Change").Value = If(changeVal > 0, "+" & changeVal.ToString("F2"), changeVal.ToString("F2"))
                                row.Cells("Price Change").Style.ForeColor = If(changeVal > 0, Color.Red, If(changeVal < 0, Color.Green, Color.Black))
                            Else
                                ' Fallback: leave as-is but use neutral color
                                row.Cells("Price Change").Style.ForeColor = Color.Black
                            End If
                        End If
                    Catch
                    End Try
                Next
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading history: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== TRENDS CHART ======================
    Private Sub LoadTrendsChart()
        Try
            If chartTrends Is Nothing Then
                MessageBox.Show("Chart control not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn Is Nothing Then
                    MessageBox.Show("Cannot connect to database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                conn.Open()

                Dim userFilter As String = If(IsAdmin, "", "AND user_id = @user_id")

                Dim cmd As New MySqlCommand(
                    "SELECT DATE(date_updated) as PriceDate, fuel_type, AVG(price_per_liter) as AvgPrice " &
                    "FROM fuel_prices " &
                    "WHERE date_updated >= DATE_SUB(CURDATE(), INTERVAL 30 DAY) " & userFilter &
                    " GROUP BY DATE(date_updated), fuel_type " &
                    "ORDER BY PriceDate", conn)

                If Not IsAdmin Then cmd.Parameters.AddWithValue("@user_id", CurrentUserID)

                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                If dt.Rows.Count = 0 Then
                    MessageBox.Show("No data available for the last 30 days.", "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If

                chartTrends.Series.Clear()
                chartTrends.ChartAreas.Clear()
                chartTrends.Legends.Clear()
                chartTrends.Titles.Clear()

                Dim chartArea As New DataVisualization.Charting.ChartArea("MainArea")
                chartTrends.ChartAreas.Add(chartArea)

                Dim seriesGas As New DataVisualization.Charting.Series("Gasoline")
                seriesGas.ChartType = DataVisualization.Charting.SeriesChartType.Line
                seriesGas.ChartArea = "MainArea"
                seriesGas.Color = Color.Red
                seriesGas.MarkerStyle = DataVisualization.Charting.MarkerStyle.Circle
                seriesGas.MarkerSize = 8
                seriesGas.BorderWidth = 2

                Dim seriesDiesel As New DataVisualization.Charting.Series("Diesel")
                seriesDiesel.ChartType = DataVisualization.Charting.SeriesChartType.Line
                seriesDiesel.ChartArea = "MainArea"
                seriesDiesel.Color = Color.Blue
                seriesDiesel.MarkerStyle = DataVisualization.Charting.MarkerStyle.Circle
                seriesDiesel.MarkerSize = 8
                seriesDiesel.BorderWidth = 2

                For Each row As DataRow In dt.Rows
                    Dim dateVal As Date = CDate(row("PriceDate"))
                    Dim avg As Decimal = CDec(row("AvgPrice"))
                    If row("fuel_type").ToString() = "Gasoline" Then
                        seriesGas.Points.AddXY(dateVal.ToString("MMM dd"), avg)
                    Else
                        seriesDiesel.Points.AddXY(dateVal.ToString("MMM dd"), avg)
                    End If
                Next

                chartTrends.Series.Add(seriesGas)
                chartTrends.Series.Add(seriesDiesel)

                chartTrends.Titles.Add("Monthly Price Summary - Trends Analysis")
                chartArea.AxisX.Title = "Date"
                chartArea.AxisY.Title = "Price (PHP)"

                Dim legend As New DataVisualization.Charting.Legend("Legend")
                legend.Docking = DataVisualization.Charting.Docking.Bottom
                chartTrends.Legends.Add(legend)

                chartTrends.Invalidate()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading chart: " & ex.Message & vbCrLf & ex.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== TAB SWITCHING ======================
    Private Sub tabMain_SelectedIndexChanged(sender As Object, e As EventArgs) Handles tabMain.SelectedIndexChanged
        If tabMain.SelectedTab.Text = "Price History" Then
            LoadPriceHistory()
        ElseIf tabMain.SelectedTab.Text = "Trends" Then
            LoadTrendsChart()
        ElseIf tabMain.SelectedTab.Text = "Dashboard" Then
            LoadDashboardPrices()
        End If
    End Sub

    ' ====================== YOUR BUTTONS ======================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            If cmbFuelType Is Nothing OrElse cmbFuelType.SelectedIndex = -1 Then
                MessageBox.Show("Please select a fuel type.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If txtPrice Is Nothing OrElse String.IsNullOrWhiteSpace(txtPrice.Text) Then
                MessageBox.Show("Please enter a price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim price As Decimal
            If Not Decimal.TryParse(txtPrice.Text, price) OrElse price <= 0 Then
                MessageBox.Show("Please enter a valid price.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim selectedFuel As Fuel = If(cmbFuelType.Text = "Gasoline", New Gasoline(), New Diesel())
            selectedFuel.CurrentPrice = price

            Dim record As New FuelPriceRecord(selectedFuel, price, dtpDate.Value)

            If SaveToDatabase(record) Then
                MessageBox.Show("✅ Price record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ClearInputForm()
                LoadDashboardPrices()
            End If
        Catch ex As Exception
            MessageBox.Show("Error saving price: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearInputForm()
    End Sub

    Private Sub ClearInputForm()
        If cmbFuelType IsNot Nothing Then cmbFuelType.SelectedIndex = -1
        If txtPrice IsNot Nothing Then txtPrice.Clear()
        If dtpDate IsNot Nothing Then dtpDate.Value = Date.Today
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Dim searchText As String = If(txtSearch IsNot Nothing, txtSearch.Text.Trim(), "")
        Dim selectedFuel As String = If(cmbFilterType IsNot Nothing, cmbFilterType.Text, "All Types")
        LoadPriceHistory(searchText, selectedFuel)
    End Sub

    Private Sub btnClearFilter_Click(sender As Object, e As EventArgs) Handles btnClearFilter.Click
        If txtSearch IsNot Nothing Then txtSearch.Clear()
        If cmbFilterType IsNot Nothing Then cmbFilterType.SelectedIndex = 0
        LoadPriceHistory()
    End Sub

    Private Sub pnlDashboard_Paint(sender As Object, e As PaintEventArgs) Handles pnlDashboard.Paint

    End Sub
End Class