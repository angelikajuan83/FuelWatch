Imports MySql.Data.MySqlClient

Public Class AdminReports
    Inherits Form

    Private components As System.ComponentModel.IContainer
    Private pnlTop As Panel
    Private lblTitle As Label
    Private btnClose As Button
    
    ' Filter Controls
    Private pnlFilters As Panel
    Private lblUserFilter As Label
    Private cmbSelectUser As ComboBox
    Private btnShowAll As Button
    Private btnApplyFilter As Button
    
    ' Data Display
    Private dgvReports As DataGridView
    
    ' Summary Controls
    Private pnlSummary As Panel
    Private lblTotalRecords As Label
    Private lblAverageGasoline As Label
    Private lblAverageDiesel As Label
    Private lblLastUpdate As Label

    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.SuspendLayout()

        ' ====================== MAIN FORM ======================
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 30.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(245, 245, 245)
        Me.ClientSize = New System.Drawing.Size(1600, 900)
        Me.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.Name = "AdminReports"
        Me.Text = "📊 Admin Reports - User Activity & Price Tracking"
        Me.StartPosition = FormStartPosition.CenterParent
        Me.WindowState = FormWindowState.Maximized

        ' ====================== TOP PANEL ======================
        Me.pnlTop = New Panel()
        Me.pnlTop.BackColor = System.Drawing.Color.FromArgb(33, 150, 243)
        Me.pnlTop.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTop.Height = 80
        Me.pnlTop.Padding = New Padding(20)

        Me.lblTitle = New Label()
        Me.lblTitle.AutoSize = False
        Me.lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        Me.lblTitle.ForeColor = Color.White
        Me.lblTitle.Text = "📊 Admin Reports & User Activity"
        Me.lblTitle.Dock = DockStyle.Left
        Me.lblTitle.Width = 600

        Me.btnClose = New Button()
        Me.btnClose.BackColor = Color.FromArgb(231, 76, 60)
        Me.btnClose.ForeColor = Color.White
        Me.btnClose.FlatStyle = FlatStyle.Flat
        Me.btnClose.FlatAppearance.BorderSize = 0
        Me.btnClose.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.btnClose.Text = "✕ Close"
        Me.btnClose.Width = 120
        Me.btnClose.Height = 40
        Me.btnClose.Dock = DockStyle.Right
        AddHandler Me.btnClose.Click, AddressOf btnClose_Click

        Me.pnlTop.Controls.Add(Me.lblTitle)
        Me.pnlTop.Controls.Add(Me.btnClose)

        ' ====================== FILTER PANEL ======================
        Me.pnlFilters = New Panel()
        Me.pnlFilters.BackColor = Color.White
        Me.pnlFilters.Dock = DockStyle.Top
        Me.pnlFilters.Height = 100
        Me.pnlFilters.Padding = New Padding(20)
        Me.pnlFilters.BorderStyle = BorderStyle.FixedSingle

        Me.lblUserFilter = New Label()
        Me.lblUserFilter.Text = "👤 Select User:"
        Me.lblUserFilter.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblUserFilter.Location = New Point(20, 20)
        Me.lblUserFilter.AutoSize = True

        Me.cmbSelectUser = New ComboBox()
        Me.cmbSelectUser.Location = New Point(150, 15)
        Me.cmbSelectUser.Size = New Size(300, 35)
        Me.cmbSelectUser.Font = New Font("Segoe UI", 10)
        Me.cmbSelectUser.DropDownStyle = ComboBoxStyle.DropDownList

        Me.btnShowAll = New Button()
        Me.btnShowAll.Text = "📋 Show All Users"
        Me.btnShowAll.BackColor = Color.FromArgb(76, 175, 80)
        Me.btnShowAll.ForeColor = Color.White
        Me.btnShowAll.FlatStyle = FlatStyle.Flat
        Me.btnShowAll.FlatAppearance.BorderSize = 0
        Me.btnShowAll.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.btnShowAll.Location = New Point(500, 15)
        Me.btnShowAll.Size = New Size(180, 40)
        AddHandler Me.btnShowAll.Click, AddressOf btnShowAll_Click

        Me.btnApplyFilter = New Button()
        Me.btnApplyFilter.Text = "🔍 Apply Filter"
        Me.btnApplyFilter.BackColor = Color.FromArgb(33, 150, 243)
        Me.btnApplyFilter.ForeColor = Color.White
        Me.btnApplyFilter.FlatStyle = FlatStyle.Flat
        Me.btnApplyFilter.FlatAppearance.BorderSize = 0
        Me.btnApplyFilter.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.btnApplyFilter.Location = New Point(720, 15)
        Me.btnApplyFilter.Size = New Size(150, 40)
        AddHandler Me.btnApplyFilter.Click, AddressOf btnApplyFilter_Click

        Me.pnlFilters.Controls.Add(Me.lblUserFilter)
        Me.pnlFilters.Controls.Add(Me.cmbSelectUser)
        Me.pnlFilters.Controls.Add(Me.btnShowAll)
        Me.pnlFilters.Controls.Add(Me.btnApplyFilter)

        ' ====================== DATA GRID VIEW ======================
        Me.dgvReports = New DataGridView()
        Me.dgvReports.Dock = DockStyle.Fill
        Me.dgvReports.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvReports.AllowUserToAddRows = False
        Me.dgvReports.AllowUserToDeleteRows = False
        Me.dgvReports.ReadOnly = True
        Me.dgvReports.BackgroundColor = Color.White
        Me.dgvReports.BorderStyle = BorderStyle.None
        Me.dgvReports.GridColor = Color.FromArgb(200, 200, 200)
        Me.dgvReports.Font = New Font("Segoe UI", 10)
        Me.dgvReports.RowHeadersVisible = False

        ' Format data grid
        Me.dgvReports.DefaultCellStyle.BackColor = Color.White
        Me.dgvReports.DefaultCellStyle.ForeColor = Color.Black
        Me.dgvReports.DefaultCellStyle.Padding = New Padding(5)
        Me.dgvReports.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243)
        Me.dgvReports.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        Me.dgvReports.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        Me.dgvReports.RowTemplate.Height = 35

        ' ====================== SUMMARY PANEL ======================
        Me.pnlSummary = New Panel()
        Me.pnlSummary.BackColor = Color.FromArgb(245, 245, 245)
        Me.pnlSummary.Dock = DockStyle.Bottom
        Me.pnlSummary.Height = 120
        Me.pnlSummary.Padding = New Padding(20)
        Me.pnlSummary.BorderStyle = BorderStyle.FixedSingle

        Me.lblTotalRecords = New Label()
        Me.lblTotalRecords.Text = "📊 Total Records: 0"
        Me.lblTotalRecords.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblTotalRecords.Location = New Point(20, 10)
        Me.lblTotalRecords.AutoSize = True

        Me.lblAverageGasoline = New Label()
        Me.lblAverageGasoline.Text = "⛽ Avg Gasoline: ₱0.00"
        Me.lblAverageGasoline.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblAverageGasoline.Location = New Point(20, 40)
        Me.lblAverageGasoline.AutoSize = True

        Me.lblAverageDiesel = New Label()
        Me.lblAverageDiesel.Text = "⛽ Avg Diesel: ₱0.00"
        Me.lblAverageDiesel.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblAverageDiesel.Location = New Point(350, 40)
        Me.lblAverageDiesel.AutoSize = True

        Me.lblLastUpdate = New Label()
        Me.lblLastUpdate.Text = "🕐 Last Update: --"
        Me.lblLastUpdate.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        Me.lblLastUpdate.Location = New Point(680, 40)
        Me.lblLastUpdate.AutoSize = True

        Me.pnlSummary.Controls.Add(Me.lblTotalRecords)
        Me.pnlSummary.Controls.Add(Me.lblAverageGasoline)
        Me.pnlSummary.Controls.Add(Me.lblAverageDiesel)
        Me.pnlSummary.Controls.Add(Me.lblLastUpdate)

        ' ====================== ADD CONTROLS TO FORM ======================
        Me.Controls.Add(Me.dgvReports)
        Me.Controls.Add(Me.pnlSummary)
        Me.Controls.Add(Me.pnlFilters)
        Me.Controls.Add(Me.pnlTop)

        Me.ResumeLayout(False)
    End Sub

    Private Sub AdminReports_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LoadUsers()
            LoadAllReports()
        Catch ex As Exception
            MessageBox.Show("Error loading reports: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== LOAD USERS INTO COMBOBOX ======================
    Private Sub LoadUsers()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn Is Nothing Then
                    MessageBox.Show("Cannot connect to database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT user_id, full_name, gas_station FROM users WHERE role = 'user' ORDER BY full_name", conn)

                Dim reader As MySqlDataReader = cmd.ExecuteReader()

                Me.cmbSelectUser.Items.Clear()
                Me.cmbSelectUser.Items.Add("-- Select a User --")

                While reader.Read()
                    Dim userID As Integer = reader.GetInt32("user_id")
                    Dim fullName As String = reader.GetString("full_name")
                    Dim station As String = reader.GetString("gas_station")
                    Me.cmbSelectUser.Items.Add(New UserItem(userID, fullName, station))
                End While

                reader.Close()
                Me.cmbSelectUser.SelectedIndex = 0
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading users: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== LOAD ALL REPORTS ======================
    Private Sub LoadAllReports()
        Try
            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn Is Nothing Then
                    MessageBox.Show("Cannot connect to database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT " &
                    "fp.record_id, " &
                    "u.full_name, " &
                    "u.gas_station, " &
                    "fp.fuel_type, " &
                    "fp.price_per_liter, " &
                    "fp.change_type, " &
                    "DATE_FORMAT(fp.date_updated, '%Y-%m-%d %H:%i') as date_updated " &
                    "FROM fuel_prices fp " &
                    "JOIN users u ON fp.user_id = u.user_id " &
                    "ORDER BY fp.date_updated DESC", conn)

                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DisplayReports(dt, "All Users")
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading reports: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== APPLY FILTER FOR SELECTED USER ======================
    Private Sub btnApplyFilter_Click(sender As Object, e As EventArgs)
        Try
            If Me.cmbSelectUser.SelectedIndex = 0 Then
                MessageBox.Show("Please select a user from the dropdown.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim selectedUser As UserItem = DirectCast(Me.cmbSelectUser.SelectedItem, UserItem)

            Using conn As MySqlConnection = DatabaseConnection.GetConnection()
                If conn Is Nothing Then
                    MessageBox.Show("Cannot connect to database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Return
                End If

                conn.Open()

                Dim cmd As New MySqlCommand(
                    "SELECT " &
                    "fp.record_id, " &
                    "u.full_name, " &
                    "u.gas_station, " &
                    "fp.fuel_type, " &
                    "fp.price_per_liter, " &
                    "fp.change_type, " &
                    "DATE_FORMAT(fp.date_updated, '%Y-%m-%d %H:%i') as date_updated " &
                    "FROM fuel_prices fp " &
                    "JOIN users u ON fp.user_id = u.user_id " &
                    "WHERE fp.user_id = @user_id " &
                    "ORDER BY fp.date_updated DESC", conn)

                cmd.Parameters.AddWithValue("@user_id", selectedUser.UserID)

                Dim da As New MySqlDataAdapter(cmd)
                Dim dt As New DataTable()
                da.Fill(dt)

                DisplayReports(dt, "User: " & selectedUser.FullName)
            End Using
        Catch ex As Exception
            MessageBox.Show("Error applying filter: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== SHOW ALL USERS REPORTS ======================
    Private Sub btnShowAll_Click(sender As Object, e As EventArgs)
        Try
            Me.cmbSelectUser.SelectedIndex = 0
            LoadAllReports()
        Catch ex As Exception
            MessageBox.Show("Error loading all reports: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== DISPLAY REPORTS IN DATAGRIDVIEW ======================
    Private Sub DisplayReports(dt As DataTable, title As String)
        Try
            Me.dgvReports.DataSource = dt

            ' Format columns
            If Me.dgvReports.Columns.Count > 0 Then
                Dim idx As Integer

                idx = GetColumnIndex("record_id")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "ID"
                    Me.dgvReports.Columns(idx).Width = 50
                End If

                idx = GetColumnIndex("full_name")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "👤 User Name"
                    Me.dgvReports.Columns(idx).Width = 200
                End If

                idx = GetColumnIndex("gas_station")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "🏪 Gas Station"
                    Me.dgvReports.Columns(idx).Width = 250
                End If

                idx = GetColumnIndex("fuel_type")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "⛽ Fuel Type"
                    Me.dgvReports.Columns(idx).Width = 120
                End If

                idx = GetColumnIndex("price_per_liter")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "💰 Price (₱/L)"
                    Me.dgvReports.Columns(idx).Width = 130
                End If

                idx = GetColumnIndex("change_type")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "📈 Change"
                    Me.dgvReports.Columns(idx).Width = 100
                End If

                idx = GetColumnIndex("date_updated")
                If idx >= 0 Then
                    Me.dgvReports.Columns(idx).HeaderText = "🕐 Date Updated"
                    Me.dgvReports.Columns(idx).Width = 180
                End If
            End If

            ' Update summary
            UpdateSummary(dt, title)
        Catch ex As Exception
            MessageBox.Show("Error displaying reports: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ====================== UPDATE SUMMARY STATISTICS ======================
    Private Sub UpdateSummary(dt As DataTable, title As String)
        Try
            Dim totalRecords As Integer = dt.Rows.Count

            Dim avgGasoline As Decimal = 0
            Dim avgDiesel As Decimal = 0
            Dim lastUpdate As String = "--"

            If totalRecords > 0 Then
                Dim gasSum As Decimal = 0
                Dim gasCount As Integer = 0
                Dim dieselSum As Decimal = 0
                Dim dieselCount As Integer = 0

                For Each row As DataRow In dt.Rows
                    Try
                        Dim ftype As String = row.Item("fuel_type").ToString()
                        Dim priceObj = row.Item("price_per_liter")
                        Dim price As Decimal = 0
                        If priceObj IsNot DBNull.Value Then
                            Decimal.TryParse(priceObj.ToString(), price)
                        End If

                        If ftype = "Gasoline" Then
                            gasSum += price
                            gasCount += 1
                        ElseIf ftype = "Diesel" Then
                            dieselSum += price
                            dieselCount += 1
                        End If
                    Catch
                        ' ignore row parse issues
                    End Try
                Next

                If gasCount > 0 Then avgGasoline = Math.Round(gasSum / gasCount, 2)
                If dieselCount > 0 Then avgDiesel = Math.Round(dieselSum / dieselCount, 2)

                ' Get last update if available
                If dt.Columns.Contains("date_updated") AndAlso dt.Rows(0)("date_updated") IsNot DBNull.Value Then
                    lastUpdate = dt.Rows(0)("date_updated").ToString()
                End If
            End If

            ' Update labels
            Me.lblTotalRecords.Text = "📊 Total Records: " & totalRecords
            Me.lblAverageGasoline.Text = "⛽ Avg Gasoline: ₱" & avgGasoline.ToString("0.00")
            Me.lblAverageDiesel.Text = "⛽ Avg Diesel: ₱" & avgDiesel.ToString("0.00")
            Me.lblLastUpdate.Text = "🕐 Last Update: " & lastUpdate

            ' Update title
            Me.Text = "📊 Admin Reports - " & title & " (" & totalRecords & " records)"
        Catch ex As Exception
            MessageBox.Show("Error updating summary: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function GetColumnIndex(colName As String) As Integer
        For i As Integer = 0 To Me.dgvReports.Columns.Count - 1
            If String.Equals(Me.dgvReports.Columns(i).Name, colName, StringComparison.OrdinalIgnoreCase) Then
                Return i
            End If
        Next
        Return -1
    End Function

    ' ====================== CLOSE FORM ======================
    Private Sub btnClose_Click(sender As Object, e As EventArgs)
        Me.Close()
    End Sub

End Class

' ====================== USER ITEM CLASS ======================
Public Class UserItem
    Public Property UserID As Integer
    Public Property FullName As String
    Public Property GasStation As String

    Public Sub New(userID As Integer, fullName As String, gasStation As String)
        Me.UserID = userID
        Me.FullName = fullName
        Me.GasStation = gasStation
    End Sub

    Public Overrides Function ToString() As String
        Return FullName & " (" & GasStation & ")"
    End Function
End Class
