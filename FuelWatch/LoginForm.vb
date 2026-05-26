Public Class Login
    Private Const SETTINGS_FILE As String = "fuelwatch_settings.ini"

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            Dim errorMsg As String = ""
            If Not ValidationHelper.IsValidUsername(txtUsername.Text, errorMsg) Then
                HighlightInputError(txtUsername, errorMsg)
                Return
            End If
            If Not ValidationHelper.IsValidPassword(txtPassword.Text, errorMsg) Then
                HighlightInputError(txtPassword, errorMsg)
                Return
            End If
            SetLoginState(True)
            lblMessage.Text = "⏳ Authenticating..."
            lblMessage.ForeColor = Color.Blue
            Application.DoEvents()
            Dim credentials As New LoginCredentials(txtUsername.Text.Trim(), txtPassword.Text)
            Dim user As User = AuthenticationService.AuthenticateUser(credentials)
            If user IsNot Nothing Then
                ShowSuccess("✓ Welcome, " & user.FullName & "!")
                OpenMainForm(user)
            Else
                SetLoginState(False)
                HighlightInputError(txtPassword, "❌ Incorrect username or password!")
            End If
        Catch ex As Exception
            SetLoginState(False)
            ShowError("❌ Error: " & ex.Message, Nothing)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Application.Exit()
    End Sub

    Private Sub HighlightInputError(field As Control, message As String)
        lblMessage.Text = message
        lblMessage.ForeColor = Color.Red
        field.BackColor = Color.FromArgb(255, 200, 200)
        field.Focus()
        System.Windows.Forms.Application.DoEvents()
        System.Threading.Thread.Sleep(200)
        field.BackColor = Color.FromArgb(245, 245, 245)
    End Sub

    Private Sub ShowError(message As String, controlToFocus As Control)
        lblMessage.Text = message
        lblMessage.ForeColor = Color.Red
        If controlToFocus IsNot Nothing Then controlToFocus.Focus()
    End Sub

    Private Sub ShowSuccess(message As String)
        lblMessage.Text = message
        lblMessage.ForeColor = Color.Green
        Me.Enabled = False
        Application.DoEvents()
        System.Threading.Thread.Sleep(800)
        Me.Hide()
    End Sub

    Private Sub SetLoginState(isLoading As Boolean)
        btnLogin.Enabled = Not isLoading
        btnCancel.Enabled = Not isLoading
        txtUsername.Enabled = Not isLoading
        txtPassword.Enabled = Not isLoading
        btnLogin.Text = If(isLoading, "🔄 Logging In...", "🔐 Login")
    End Sub

    Private Sub OpenMainForm(user As User)
        Dim main As New MainForm()
        main.CurrentUserID = user.UserID
        main.IsAdmin = user.IsAdmin
        main.CurrentUserGasStation = user.GasStation
        main.CurrentUserFullName = user.FullName
        main.Owner = Me
        If Not user.IsAdmin Then
            Dim stationSelector As New GasStationSelector()
            stationSelector.CurrentUserID = user.UserID
            stationSelector.PreviousStation = user.GasStation
            If stationSelector.ShowDialog() = DialogResult.OK Then
                If Not String.IsNullOrWhiteSpace(stationSelector.SelectedStation) Then
                    Dim newStation = stationSelector.SelectedStation.Trim()
                    If Not String.Equals(newStation, user.GasStation, StringComparison.OrdinalIgnoreCase) Then
                        main.DetectAndCleanupStationChange(user.GasStation, newStation)
                    End If
                    main.CurrentUserGasStation = newStation
                End If
            End If
        End If
        main.ShowDialog()
        System.Threading.Thread.Sleep(300)
        ResetAndShow()
    End Sub

    Public Sub ResetAndShow()
        Try
            Me.Enabled = True
            SetLoginState(False)
            lblMessage.Text = ""
            lblMessage.ForeColor = Color.Red
            txtUsername.BackColor = Color.FromArgb(245, 245, 245)
            txtPassword.BackColor = Color.FromArgb(245, 245, 245)
            txtUsername.Clear()
            txtPassword.Clear()
            txtUsername.Focus()
            Me.Visible = True
            Me.Show()
            Me.BringToFront()
            Me.Activate()
        Catch ex As Exception
            MessageBox.Show("Error resetting login: " & ex.Message)
        End Try
    End Sub

    Private Sub txtPassword_KeyDown(sender As Object, e As KeyEventArgs) Handles txtPassword.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            btnLogin.PerformClick()
        End If
    End Sub

    Private Sub txtUsername_KeyDown(sender As Object, e As KeyEventArgs) Handles txtUsername.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            txtPassword.Focus()
        End If
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        txtPassword.BackColor = Color.FromArgb(245, 245, 245)
        lblMessage.Text = ""
    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged
        txtUsername.BackColor = Color.FromArgb(245, 245, 245)
        lblMessage.Text = ""
    End Sub

    Private Sub Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblMessage.Text = ""
        lblMessage.ForeColor = Color.Red
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub
End Class