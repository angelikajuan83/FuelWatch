<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlNavBar = New System.Windows.Forms.Panel()
        Me.btnAdminReports = New System.Windows.Forms.Button()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnChangeStation = New System.Windows.Forms.Button()
        Me.lblAppName = New System.Windows.Forms.Label()
        Me.tabMain = New System.Windows.Forms.TabControl()
        Me.Dashboard = New System.Windows.Forms.TabPage()
        Me.pnlDashboard = New System.Windows.Forms.Panel()
        Me.grpStatistics = New System.Windows.Forms.GroupBox()
        Me.lblLastUpdate = New System.Windows.Forms.Label()
        Me.lblTotalRecords = New System.Windows.Forms.Label()
        Me.grpDiesel = New System.Windows.Forms.GroupBox()
        Me.lblDieselChange = New System.Windows.Forms.Label()
        Me.lblDieselPrice = New System.Windows.Forms.Label()
        Me.lblDieselLabel = New System.Windows.Forms.Label()
        Me.grpGasoline = New System.Windows.Forms.GroupBox()
        Me.lblGasChange = New System.Windows.Forms.Label()
        Me.lblGasPrice = New System.Windows.Forms.Label()
        Me.lblGasolineLabel = New System.Windows.Forms.Label()
        Me.PriceInput = New System.Windows.Forms.TabPage()
        Me.grpPriceInput = New System.Windows.Forms.GroupBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.lblPriceLabel = New System.Windows.Forms.Label()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.lblFuelTypeLabel = New System.Windows.Forms.Label()
        Me.cmbFuelType = New System.Windows.Forms.ComboBox()
        Me.lblDateLabel = New System.Windows.Forms.Label()
        Me.dtpDate = New System.Windows.Forms.DateTimePicker()
        Me.PriceHistory = New System.Windows.Forms.TabPage()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.grpFilter = New System.Windows.Forms.GroupBox()
        Me.lblFilterType = New System.Windows.Forms.Label()
        Me.cmbFilterType = New System.Windows.Forms.ComboBox()
        Me.lblSearchLabel = New System.Windows.Forms.Label()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.btnSearch = New System.Windows.Forms.Button()
        Me.btnClearFilter = New System.Windows.Forms.Button()
        Me.Trends = New System.Windows.Forms.TabPage()
        Me.chartTrends = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlNavBar.SuspendLayout()
        Me.tabMain.SuspendLayout()
        Me.Dashboard.SuspendLayout()
        Me.pnlDashboard.SuspendLayout()
        Me.grpStatistics.SuspendLayout()
        Me.grpDiesel.SuspendLayout()
        Me.grpGasoline.SuspendLayout()
        Me.PriceInput.SuspendLayout()
        Me.grpPriceInput.SuspendLayout()
        Me.PriceHistory.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpFilter.SuspendLayout()
        Me.Trends.SuspendLayout()
        CType(Me.chartTrends, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlNavBar
        '
        Me.pnlNavBar.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.pnlNavBar.Controls.Add(Me.btnAdminReports)
        Me.pnlNavBar.Controls.Add(Me.btnLogout)
        Me.pnlNavBar.Controls.Add(Me.btnChangeStation)
        Me.pnlNavBar.Controls.Add(Me.lblAppName)
        Me.pnlNavBar.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlNavBar.Location = New System.Drawing.Point(0, 0)
        Me.pnlNavBar.Name = "pnlNavBar"
        Me.pnlNavBar.Padding = New System.Windows.Forms.Padding(20, 10, 20, 10)
        Me.pnlNavBar.Size = New System.Drawing.Size(1800, 102)
        Me.pnlNavBar.TabIndex = 0
        '
        'btnAdminReports
        '
        Me.btnAdminReports.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnAdminReports.BackColor = System.Drawing.Color.DimGray
        Me.btnAdminReports.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnAdminReports.FlatAppearance.BorderSize = 0
        Me.btnAdminReports.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(123, Byte), Integer), CType(CType(31, Byte), Integer), CType(CType(162, Byte), Integer))
        Me.btnAdminReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdminReports.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnAdminReports.ForeColor = System.Drawing.Color.White
        Me.btnAdminReports.Location = New System.Drawing.Point(1370, 25)
        Me.btnAdminReports.Name = "btnAdminReports"
        Me.btnAdminReports.Size = New System.Drawing.Size(210, 45)
        Me.btnAdminReports.TabIndex = 3
        Me.btnAdminReports.Text = "📊 Admin Reports"
        Me.btnAdminReports.UseVisualStyleBackColor = False
        Me.btnAdminReports.Visible = False
        '
        'btnLogout
        '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(57, Byte), Integer), CType(CType(43, Byte), Integer))
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(1589, 25)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(191, 45)
        Me.btnLogout.TabIndex = 1
        Me.btnLogout.Text = "🚪 Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'btnChangeStation
        '
        Me.btnChangeStation.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnChangeStation.BackColor = System.Drawing.Color.Gold
        Me.btnChangeStation.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnChangeStation.FlatAppearance.BorderSize = 0
        Me.btnChangeStation.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(170, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnChangeStation.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnChangeStation.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnChangeStation.ForeColor = System.Drawing.Color.Black
        Me.btnChangeStation.Location = New System.Drawing.Point(1370, 25)
        Me.btnChangeStation.Name = "btnChangeStation"
        Me.btnChangeStation.Size = New System.Drawing.Size(210, 45)
        Me.btnChangeStation.TabIndex = 2
        Me.btnChangeStation.Text = "🏪 Change Station"
        Me.btnChangeStation.UseVisualStyleBackColor = False
        Me.btnChangeStation.Visible = False
        '
        'lblAppName
        '
        Me.lblAppName.AutoSize = True
        Me.lblAppName.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblAppName.ForeColor = System.Drawing.Color.White
        Me.lblAppName.Location = New System.Drawing.Point(20, 10)
        Me.lblAppName.Name = "lblAppName"
        Me.lblAppName.Size = New System.Drawing.Size(265, 65)
        Me.lblAppName.TabIndex = 0
        Me.lblAppName.Text = "FuelWatch"
        '
        'tabMain
        '
        Me.tabMain.Controls.Add(Me.Dashboard)
        Me.tabMain.Controls.Add(Me.PriceInput)
        Me.tabMain.Controls.Add(Me.PriceHistory)
        Me.tabMain.Controls.Add(Me.Trends)
        Me.tabMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabMain.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.tabMain.Location = New System.Drawing.Point(0, 102)
        Me.tabMain.Margin = New System.Windows.Forms.Padding(6)
        Me.tabMain.Name = "tabMain"
        Me.tabMain.SelectedIndex = 0
        Me.tabMain.Size = New System.Drawing.Size(1800, 1052)
        Me.tabMain.TabIndex = 1
        '
        'Dashboard
        '
        Me.Dashboard.Controls.Add(Me.pnlDashboard)
        Me.Dashboard.Location = New System.Drawing.Point(8, 51)
        Me.Dashboard.Margin = New System.Windows.Forms.Padding(6)
        Me.Dashboard.Name = "Dashboard"
        Me.Dashboard.Padding = New System.Windows.Forms.Padding(6)
        Me.Dashboard.Size = New System.Drawing.Size(1784, 993)
        Me.Dashboard.TabIndex = 0
        Me.Dashboard.Text = "Dashboard"
        Me.Dashboard.UseVisualStyleBackColor = True
        '
        'pnlDashboard
        '
        Me.pnlDashboard.Controls.Add(Me.grpStatistics)
        Me.pnlDashboard.Controls.Add(Me.grpDiesel)
        Me.pnlDashboard.Controls.Add(Me.grpGasoline)
        Me.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDashboard.Location = New System.Drawing.Point(6, 6)
        Me.pnlDashboard.Name = "pnlDashboard"
        Me.pnlDashboard.Padding = New System.Windows.Forms.Padding(30)
        Me.pnlDashboard.Size = New System.Drawing.Size(1772, 981)
        Me.pnlDashboard.TabIndex = 0
        '
        'grpStatistics
        '
        Me.grpStatistics.Controls.Add(Me.lblLastUpdate)
        Me.grpStatistics.Controls.Add(Me.lblTotalRecords)
        Me.grpStatistics.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.grpStatistics.Location = New System.Drawing.Point(30, 320)
        Me.grpStatistics.Name = "grpStatistics"
        Me.grpStatistics.Padding = New System.Windows.Forms.Padding(20)
        Me.grpStatistics.Size = New System.Drawing.Size(870, 150)
        Me.grpStatistics.TabIndex = 2
        Me.grpStatistics.TabStop = False
        Me.grpStatistics.Text = "Statistics"
        '
        'lblLastUpdate
        '
        Me.lblLastUpdate.AutoSize = True
        Me.lblLastUpdate.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblLastUpdate.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblLastUpdate.Location = New System.Drawing.Point(20, 80)
        Me.lblLastUpdate.Name = "lblLastUpdate"
        Me.lblLastUpdate.Size = New System.Drawing.Size(194, 37)
        Me.lblLastUpdate.TabIndex = 1
        Me.lblLastUpdate.Text = "Last Update: --"
        '
        'lblTotalRecords
        '
        Me.lblTotalRecords.AutoSize = True
        Me.lblTotalRecords.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTotalRecords.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblTotalRecords.Location = New System.Drawing.Point(20, 40)
        Me.lblTotalRecords.Name = "lblTotalRecords"
        Me.lblTotalRecords.Size = New System.Drawing.Size(202, 37)
        Me.lblTotalRecords.TabIndex = 0
        Me.lblTotalRecords.Text = "Total Records: 0"
        '
        'grpDiesel
        '
        Me.grpDiesel.Controls.Add(Me.lblDieselChange)
        Me.grpDiesel.Controls.Add(Me.lblDieselPrice)
        Me.grpDiesel.Controls.Add(Me.lblDieselLabel)
        Me.grpDiesel.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.grpDiesel.Location = New System.Drawing.Point(500, 30)
        Me.grpDiesel.Name = "grpDiesel"
        Me.grpDiesel.Padding = New System.Windows.Forms.Padding(20)
        Me.grpDiesel.Size = New System.Drawing.Size(400, 250)
        Me.grpDiesel.TabIndex = 1
        Me.grpDiesel.TabStop = False
        Me.grpDiesel.Text = "Diesel"
        '
        'lblDieselChange
        '
        Me.lblDieselChange.AutoSize = True
        Me.lblDieselChange.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblDieselChange.ForeColor = System.Drawing.Color.DarkGray
        Me.lblDieselChange.Location = New System.Drawing.Point(20, 190)
        Me.lblDieselChange.Name = "lblDieselChange"
        Me.lblDieselChange.Size = New System.Drawing.Size(168, 41)
        Me.lblDieselChange.TabIndex = 2
        Me.lblDieselChange.Text = "No Change"
        '
        'lblDieselPrice
        '
        Me.lblDieselPrice.AutoSize = True
        Me.lblDieselPrice.Font = New System.Drawing.Font("Segoe UI", 32.0!, System.Drawing.FontStyle.Bold)
        Me.lblDieselPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.lblDieselPrice.Location = New System.Drawing.Point(20, 80)
        Me.lblDieselPrice.Name = "lblDieselPrice"
        Me.lblDieselPrice.Size = New System.Drawing.Size(273, 114)
        Me.lblDieselPrice.TabIndex = 1
        Me.lblDieselPrice.Text = "₱0.00"
        '
        'lblDieselLabel
        '
        Me.lblDieselLabel.AutoSize = True
        Me.lblDieselLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDieselLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblDieselLabel.Location = New System.Drawing.Point(20, 35)
        Me.lblDieselLabel.Name = "lblDieselLabel"
        Me.lblDieselLabel.Size = New System.Drawing.Size(152, 32)
        Me.lblDieselLabel.TabIndex = 0
        Me.lblDieselLabel.Text = "Current Price"
        '
        'grpGasoline
        '
        Me.grpGasoline.Controls.Add(Me.lblGasChange)
        Me.grpGasoline.Controls.Add(Me.lblGasPrice)
        Me.grpGasoline.Controls.Add(Me.lblGasolineLabel)
        Me.grpGasoline.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.grpGasoline.Location = New System.Drawing.Point(30, 30)
        Me.grpGasoline.Name = "grpGasoline"
        Me.grpGasoline.Padding = New System.Windows.Forms.Padding(20)
        Me.grpGasoline.Size = New System.Drawing.Size(400, 250)
        Me.grpGasoline.TabIndex = 0
        Me.grpGasoline.TabStop = False
        Me.grpGasoline.Text = "Gasoline"
        '
        'lblGasChange
        '
        Me.lblGasChange.AutoSize = True
        Me.lblGasChange.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.lblGasChange.ForeColor = System.Drawing.Color.DarkGray
        Me.lblGasChange.Location = New System.Drawing.Point(20, 190)
        Me.lblGasChange.Name = "lblGasChange"
        Me.lblGasChange.Size = New System.Drawing.Size(168, 41)
        Me.lblGasChange.TabIndex = 2
        Me.lblGasChange.Text = "No Change"
        '
        'lblGasPrice
        '
        Me.lblGasPrice.AutoSize = True
        Me.lblGasPrice.Font = New System.Drawing.Font("Segoe UI", 32.0!, System.Drawing.FontStyle.Bold)
        Me.lblGasPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.lblGasPrice.Location = New System.Drawing.Point(20, 80)
        Me.lblGasPrice.Name = "lblGasPrice"
        Me.lblGasPrice.Size = New System.Drawing.Size(273, 114)
        Me.lblGasPrice.TabIndex = 1
        Me.lblGasPrice.Text = "₱0.00"
        '
        'lblGasolineLabel
        '
        Me.lblGasolineLabel.AutoSize = True
        Me.lblGasolineLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblGasolineLabel.ForeColor = System.Drawing.Color.Gray
        Me.lblGasolineLabel.Location = New System.Drawing.Point(20, 35)
        Me.lblGasolineLabel.Name = "lblGasolineLabel"
        Me.lblGasolineLabel.Size = New System.Drawing.Size(152, 32)
        Me.lblGasolineLabel.TabIndex = 0
        Me.lblGasolineLabel.Text = "Current Price"
        '
        'PriceInput
        '
        Me.PriceInput.Controls.Add(Me.grpPriceInput)
        Me.PriceInput.Location = New System.Drawing.Point(8, 51)
        Me.PriceInput.Margin = New System.Windows.Forms.Padding(6)
        Me.PriceInput.Name = "PriceInput"
        Me.PriceInput.Padding = New System.Windows.Forms.Padding(6)
        Me.PriceInput.Size = New System.Drawing.Size(1784, 993)
        Me.PriceInput.TabIndex = 1
        Me.PriceInput.Text = "Price Input"
        Me.PriceInput.UseVisualStyleBackColor = True
        '
        'grpPriceInput
        '
        Me.grpPriceInput.BackColor = System.Drawing.Color.WhiteSmoke
        Me.grpPriceInput.Controls.Add(Me.btnClear)
        Me.grpPriceInput.Controls.Add(Me.btnSave)
        Me.grpPriceInput.Controls.Add(Me.lblPriceLabel)
        Me.grpPriceInput.Controls.Add(Me.txtPrice)
        Me.grpPriceInput.Controls.Add(Me.lblFuelTypeLabel)
        Me.grpPriceInput.Controls.Add(Me.cmbFuelType)
        Me.grpPriceInput.Controls.Add(Me.lblDateLabel)
        Me.grpPriceInput.Controls.Add(Me.dtpDate)
        Me.grpPriceInput.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.grpPriceInput.ForeColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(33, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.grpPriceInput.Location = New System.Drawing.Point(40, 40)
        Me.grpPriceInput.Name = "grpPriceInput"
        Me.grpPriceInput.Padding = New System.Windows.Forms.Padding(30)
        Me.grpPriceInput.Size = New System.Drawing.Size(720, 648)
        Me.grpPriceInput.TabIndex = 0
        Me.grpPriceInput.TabStop = False
        Me.grpPriceInput.Text = "📊 Enter New Price Record"
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClear.FlatAppearance.BorderSize = 0
        Me.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(120, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(120, Byte), Integer))
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Location = New System.Drawing.Point(360, 440)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(6)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(280, 68)
        Me.btnClear.TabIndex = 3
        Me.btnClear.Text = "🔄 Clear Form"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.FromArgb(CType(CType(76, Byte), Integer), CType(CType(175, Byte), Integer), CType(CType(80, Byte), Integer))
        Me.btnSave.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSave.FlatAppearance.BorderSize = 0
        Me.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(56, Byte), Integer), CType(CType(142, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSave.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnSave.ForeColor = System.Drawing.Color.White
        Me.btnSave.Location = New System.Drawing.Point(60, 440)
        Me.btnSave.Margin = New System.Windows.Forms.Padding(6)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(280, 68)
        Me.btnSave.TabIndex = 2
        Me.btnSave.Text = "💾 Save Price"
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'lblPriceLabel
        '
        Me.lblPriceLabel.AutoSize = True
        Me.lblPriceLabel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblPriceLabel.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblPriceLabel.Location = New System.Drawing.Point(53, 306)
        Me.lblPriceLabel.Name = "lblPriceLabel"
        Me.lblPriceLabel.Size = New System.Drawing.Size(256, 37)
        Me.lblPriceLabel.TabIndex = 2
        Me.lblPriceLabel.Text = "💵 Price Amount *"
        '
        'txtPrice
        '
        Me.txtPrice.BackColor = System.Drawing.Color.White
        Me.txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtPrice.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.txtPrice.Location = New System.Drawing.Point(60, 349)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(6)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(580, 47)
        Me.txtPrice.TabIndex = 2
        '
        'lblFuelTypeLabel
        '
        Me.lblFuelTypeLabel.AutoSize = True
        Me.lblFuelTypeLabel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblFuelTypeLabel.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblFuelTypeLabel.Location = New System.Drawing.Point(53, 196)
        Me.lblFuelTypeLabel.Name = "lblFuelTypeLabel"
        Me.lblFuelTypeLabel.Size = New System.Drawing.Size(203, 37)
        Me.lblFuelTypeLabel.TabIndex = 1
        Me.lblFuelTypeLabel.Text = "⛽ Fuel Type *"
        '
        'cmbFuelType
        '
        Me.cmbFuelType.BackColor = System.Drawing.Color.White
        Me.cmbFuelType.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.cmbFuelType.FormattingEnabled = True
        Me.cmbFuelType.Items.AddRange(New Object() {"Gasoline", "Diesel"})
        Me.cmbFuelType.Location = New System.Drawing.Point(60, 239)
        Me.cmbFuelType.Margin = New System.Windows.Forms.Padding(6)
        Me.cmbFuelType.Name = "cmbFuelType"
        Me.cmbFuelType.Size = New System.Drawing.Size(580, 48)
        Me.cmbFuelType.TabIndex = 1
        '
        'lblDateLabel
        '
        Me.lblDateLabel.AutoSize = True
        Me.lblDateLabel.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblDateLabel.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblDateLabel.Location = New System.Drawing.Point(53, 88)
        Me.lblDateLabel.Name = "lblDateLabel"
        Me.lblDateLabel.Size = New System.Drawing.Size(142, 37)
        Me.lblDateLabel.TabIndex = 0
        Me.lblDateLabel.Text = "📅 Date *"
        '
        'dtpDate
        '
        Me.dtpDate.BackColor = System.Drawing.Color.White
        Me.dtpDate.CalendarMonthBackground = System.Drawing.Color.White
        Me.dtpDate.Font = New System.Drawing.Font("Segoe UI", 11.0!)
        Me.dtpDate.Location = New System.Drawing.Point(60, 131)
        Me.dtpDate.Margin = New System.Windows.Forms.Padding(6)
        Me.dtpDate.Name = "dtpDate"
        Me.dtpDate.Size = New System.Drawing.Size(580, 47)
        Me.dtpDate.TabIndex = 0
        '
        'PriceHistory
        '
        Me.PriceHistory.Controls.Add(Me.DataGridView1)
        Me.PriceHistory.Controls.Add(Me.grpFilter)
        Me.PriceHistory.Location = New System.Drawing.Point(8, 51)
        Me.PriceHistory.Margin = New System.Windows.Forms.Padding(6)
        Me.PriceHistory.Name = "PriceHistory"
        Me.PriceHistory.Padding = New System.Windows.Forms.Padding(6)
        Me.PriceHistory.Size = New System.Drawing.Size(1784, 993)
        Me.PriceHistory.TabIndex = 2
        Me.PriceHistory.Text = "Price History"
        Me.PriceHistory.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.DataGridView1.BackgroundColor = System.Drawing.Color.White
        Me.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(20, 140)
        Me.DataGridView1.Margin = New System.Windows.Forms.Padding(6)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.ReadOnly = True
        Me.DataGridView1.RowHeadersWidth = 82
        Me.DataGridView1.Size = New System.Drawing.Size(1744, 845)
        Me.DataGridView1.TabIndex = 0
        '
        'grpFilter
        '
        Me.grpFilter.Controls.Add(Me.lblFilterType)
        Me.grpFilter.Controls.Add(Me.cmbFilterType)
        Me.grpFilter.Controls.Add(Me.lblSearchLabel)
        Me.grpFilter.Controls.Add(Me.txtSearch)
        Me.grpFilter.Controls.Add(Me.btnSearch)
        Me.grpFilter.Controls.Add(Me.btnClearFilter)
        Me.grpFilter.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.grpFilter.Location = New System.Drawing.Point(20, 20)
        Me.grpFilter.Name = "grpFilter"
        Me.grpFilter.Padding = New System.Windows.Forms.Padding(20)
        Me.grpFilter.Size = New System.Drawing.Size(1744, 100)
        Me.grpFilter.TabIndex = 0
        Me.grpFilter.TabStop = False
        Me.grpFilter.Text = "Search & Filter"
        '
        'lblFilterType
        '
        Me.lblFilterType.AutoSize = True
        Me.lblFilterType.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblFilterType.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblFilterType.Location = New System.Drawing.Point(320, 35)
        Me.lblFilterType.Name = "lblFilterType"
        Me.lblFilterType.Size = New System.Drawing.Size(117, 32)
        Me.lblFilterType.TabIndex = 2
        Me.lblFilterType.Text = "Fuel Type"
        '
        'cmbFilterType
        '
        Me.cmbFilterType.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbFilterType.FormattingEnabled = True
        Me.cmbFilterType.Items.AddRange(New Object() {"All Types", "Gasoline", "Diesel"})
        Me.cmbFilterType.Location = New System.Drawing.Point(320, 60)
        Me.cmbFilterType.Margin = New System.Windows.Forms.Padding(6)
        Me.cmbFilterType.Name = "cmbFilterType"
        Me.cmbFilterType.Size = New System.Drawing.Size(220, 45)
        Me.cmbFilterType.TabIndex = 2
        Me.cmbFilterType.Text = "All Types"
        '
        'lblSearchLabel
        '
        Me.lblSearchLabel.AutoSize = True
        Me.lblSearchLabel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSearchLabel.ForeColor = System.Drawing.Color.DarkSlateGray
        Me.lblSearchLabel.Location = New System.Drawing.Point(20, 35)
        Me.lblSearchLabel.Name = "lblSearchLabel"
        Me.lblSearchLabel.Size = New System.Drawing.Size(85, 32)
        Me.lblSearchLabel.TabIndex = 0
        Me.lblSearchLabel.Text = "Search"
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.Location = New System.Drawing.Point(20, 60)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(6)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(280, 43)
        Me.txtSearch.TabIndex = 1
        '
        'btnSearch
        '
        Me.btnSearch.BackColor = System.Drawing.Color.FromArgb(CType(CType(33, Byte), Integer), CType(CType(150, Byte), Integer), CType(CType(243, Byte), Integer))
        Me.btnSearch.FlatAppearance.BorderSize = 0
        Me.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSearch.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSearch.ForeColor = System.Drawing.Color.White
        Me.btnSearch.Location = New System.Drawing.Point(580, 50)
        Me.btnSearch.Margin = New System.Windows.Forms.Padding(6)
        Me.btnSearch.Name = "btnSearch"
        Me.btnSearch.Size = New System.Drawing.Size(140, 48)
        Me.btnSearch.TabIndex = 3
        Me.btnSearch.Text = "Search"
        Me.btnSearch.UseVisualStyleBackColor = False
        '
        'btnClearFilter
        '
        Me.btnClearFilter.BackColor = System.Drawing.Color.FromArgb(CType(CType(158, Byte), Integer), CType(CType(158, Byte), Integer), CType(CType(158, Byte), Integer))
        Me.btnClearFilter.FlatAppearance.BorderSize = 0
        Me.btnClearFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnClearFilter.ForeColor = System.Drawing.Color.White
        Me.btnClearFilter.Location = New System.Drawing.Point(740, 50)
        Me.btnClearFilter.Margin = New System.Windows.Forms.Padding(6)
        Me.btnClearFilter.Name = "btnClearFilter"
        Me.btnClearFilter.Size = New System.Drawing.Size(140, 48)
        Me.btnClearFilter.TabIndex = 4
        Me.btnClearFilter.Text = "Clear"
        Me.btnClearFilter.UseVisualStyleBackColor = False
        '
        'Trends
        '
        Me.Trends.Controls.Add(Me.chartTrends)
        Me.Trends.Location = New System.Drawing.Point(8, 51)
        Me.Trends.Margin = New System.Windows.Forms.Padding(6)
        Me.Trends.Name = "Trends"
        Me.Trends.Padding = New System.Windows.Forms.Padding(6)
        Me.Trends.Size = New System.Drawing.Size(1784, 993)
        Me.Trends.TabIndex = 3
        Me.Trends.Text = "Trends"
        Me.Trends.UseVisualStyleBackColor = True
        '
        'chartTrends
        '
        Me.chartTrends.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chartTrends.Location = New System.Drawing.Point(6, 6)
        Me.chartTrends.Margin = New System.Windows.Forms.Padding(6)
        Me.chartTrends.Name = "chartTrends"
        Me.chartTrends.Size = New System.Drawing.Size(1772, 981)
        Me.chartTrends.TabIndex = 0
        Me.chartTrends.Text = "Chart1"
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(15.0!, 37.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(245, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1800, 1154)
        Me.Controls.Add(Me.tabMain)
        Me.Controls.Add(Me.pnlNavBar)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Margin = New System.Windows.Forms.Padding(6)
        Me.Name = "MainForm"
        Me.Text = "FuelWatch - Fuel Price Monitor"
        Me.pnlNavBar.ResumeLayout(False)
        Me.pnlNavBar.PerformLayout()
        Me.tabMain.ResumeLayout(False)
        Me.Dashboard.ResumeLayout(False)
        Me.pnlDashboard.ResumeLayout(False)
        Me.grpStatistics.ResumeLayout(False)
        Me.grpStatistics.PerformLayout()
        Me.grpDiesel.ResumeLayout(False)
        Me.grpDiesel.PerformLayout()
        Me.grpGasoline.ResumeLayout(False)
        Me.grpGasoline.PerformLayout()
        Me.PriceInput.ResumeLayout(False)
        Me.grpPriceInput.ResumeLayout(False)
        Me.grpPriceInput.PerformLayout()
        Me.PriceHistory.ResumeLayout(False)
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpFilter.ResumeLayout(False)
        Me.grpFilter.PerformLayout()
        Me.Trends.ResumeLayout(False)
        CType(Me.chartTrends, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlNavBar As System.Windows.Forms.Panel
    Friend WithEvents btnAdminReports As System.Windows.Forms.Button
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents btnChangeStation As System.Windows.Forms.Button
    Friend WithEvents lblAppName As System.Windows.Forms.Label
    Friend WithEvents tabMain As System.Windows.Forms.TabControl
    Friend WithEvents Dashboard As System.Windows.Forms.TabPage
    Friend WithEvents PriceInput As System.Windows.Forms.TabPage
    Friend WithEvents PriceHistory As System.Windows.Forms.TabPage
    Friend WithEvents Trends As System.Windows.Forms.TabPage
    Friend WithEvents pnlDashboard As System.Windows.Forms.Panel
    Friend WithEvents grpGasoline As System.Windows.Forms.GroupBox
    Friend WithEvents lblGasolineLabel As System.Windows.Forms.Label
    Friend WithEvents lblGasPrice As System.Windows.Forms.Label
    Friend WithEvents lblGasChange As System.Windows.Forms.Label
    Friend WithEvents grpDiesel As System.Windows.Forms.GroupBox
    Friend WithEvents lblDieselLabel As System.Windows.Forms.Label
    Friend WithEvents lblDieselPrice As System.Windows.Forms.Label
    Friend WithEvents lblDieselChange As System.Windows.Forms.Label
    Friend WithEvents grpStatistics As System.Windows.Forms.GroupBox
    Friend WithEvents lblTotalRecords As System.Windows.Forms.Label
    Friend WithEvents lblLastUpdate As System.Windows.Forms.Label
    Friend WithEvents grpPriceInput As System.Windows.Forms.GroupBox
    Friend WithEvents lblDateLabel As System.Windows.Forms.Label
    Friend WithEvents dtpDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblFuelTypeLabel As System.Windows.Forms.Label
    Friend WithEvents cmbFuelType As System.Windows.Forms.ComboBox
    Friend WithEvents lblPriceLabel As System.Windows.Forms.Label
    Friend WithEvents txtPrice As System.Windows.Forms.TextBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents grpFilter As System.Windows.Forms.GroupBox
    Friend WithEvents lblSearchLabel As System.Windows.Forms.Label
    Friend WithEvents txtSearch As System.Windows.Forms.TextBox
    Friend WithEvents lblFilterType As System.Windows.Forms.Label
    Friend WithEvents cmbFilterType As System.Windows.Forms.ComboBox
    Friend WithEvents btnSearch As System.Windows.Forms.Button
    Friend WithEvents btnClearFilter As System.Windows.Forms.Button
    Friend WithEvents DataGridView1 As System.Windows.Forms.DataGridView
    Friend WithEvents chartTrends As System.Windows.Forms.DataVisualization.Charting.Chart

End Class
