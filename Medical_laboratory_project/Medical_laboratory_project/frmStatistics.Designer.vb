<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmStatistics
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
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.grpFilter = New System.Windows.Forms.GroupBox()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.dtpToDate = New System.Windows.Forms.DateTimePicker()
        Me.lblToDate = New System.Windows.Forms.Label()
        Me.dtpFromDate = New System.Windows.Forms.DateTimePicker()
        Me.lblFromDate = New System.Windows.Forms.Label()
        Me.pnlKpi4 = New System.Windows.Forms.Panel()
        Me.lblKpi4Value = New System.Windows.Forms.Label()
        Me.lblKpi4Title = New System.Windows.Forms.Label()
        Me.pnlKpi3 = New System.Windows.Forms.Panel()
        Me.lblKpi3Value = New System.Windows.Forms.Label()
        Me.lblKpi3Title = New System.Windows.Forms.Label()
        Me.pnlKpi2 = New System.Windows.Forms.Panel()
        Me.lblKpi2Value = New System.Windows.Forms.Label()
        Me.lblKpi2Title = New System.Windows.Forms.Label()
        Me.pnlKpi1 = New System.Windows.Forms.Panel()
        Me.lblKpi1Value = New System.Windows.Forms.Label()
        Me.lblKpi1Title = New System.Windows.Forms.Label()
        Me.grpDetails = New System.Windows.Forms.GroupBox()
        Me.dgvStats = New System.Windows.Forms.DataGridView()
        Me.grpChart = New System.Windows.Forms.GroupBox()
        Me.pnlChartContainer = New System.Windows.Forms.Panel()
        Me.lblChartHint = New System.Windows.Forms.Label()
        Me.pnlHeader.SuspendLayout()
        Me.grpFilter.SuspendLayout()
        Me.pnlKpi4.SuspendLayout()
        Me.pnlKpi3.SuspendLayout()
        Me.pnlKpi2.SuspendLayout()
        Me.pnlKpi1.SuspendLayout()
        Me.grpDetails.SuspendLayout()
        CType(Me.dgvStats, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.grpChart.SuspendLayout()
        Me.pnlChartContainer.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.pnlHeader.Controls.Add(Me.lblSubtitle)
        Me.pnlHeader.Controls.Add(Me.lblTitle)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(909, 53)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(21, 29)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(239, 14)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "مؤشرات الأداء، عدد العينات، وأكثر التحاليل طلباً"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Tahoma", 12.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(19, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(149, 21)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "التقارير الإحصائية"
        '
        'grpFilter
        '
        Me.grpFilter.BackColor = System.Drawing.Color.White
        Me.grpFilter.Controls.Add(Me.dtpToDate)
        Me.grpFilter.Controls.Add(Me.lblToDate)
        Me.grpFilter.Controls.Add(Me.dtpFromDate)
        Me.grpFilter.Controls.Add(Me.lblFromDate)
        Me.grpFilter.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpFilter.Location = New System.Drawing.Point(17, 65)
        Me.grpFilter.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpFilter.Name = "grpFilter"
        Me.grpFilter.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpFilter.Size = New System.Drawing.Size(874, 60)
        Me.grpFilter.TabIndex = 1
        Me.grpFilter.TabStop = False
        Me.grpFilter.Text = "الفترة الزمنية"
        '
        'btnRefresh
        '
        Me.btnRefresh.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefresh.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnRefresh.ForeColor = System.Drawing.Color.Black
        Me.btnRefresh.Location = New System.Drawing.Point(743, 465)
        Me.btnRefresh.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(133, 26)
        Me.btnRefresh.TabIndex = 2
        Me.btnRefresh.Text = "عودة"
        Me.btnRefresh.UseVisualStyleBackColor = False
        '
        'dtpToDate
        '
        Me.dtpToDate.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpToDate.Location = New System.Drawing.Point(240, 25)
        Me.dtpToDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpToDate.Name = "dtpToDate"
        Me.dtpToDate.Size = New System.Drawing.Size(151, 22)
        Me.dtpToDate.TabIndex = 1
        '
        'lblToDate
        '
        Me.lblToDate.AutoSize = True
        Me.lblToDate.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblToDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblToDate.Location = New System.Drawing.Point(399, 28)
        Me.lblToDate.Name = "lblToDate"
        Me.lblToDate.Size = New System.Drawing.Size(63, 14)
        Me.lblToDate.TabIndex = 3
        Me.lblToDate.Text = "إلى تاريخ:"
        '
        'dtpFromDate
        '
        Me.dtpFromDate.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFromDate.Location = New System.Drawing.Point(536, 25)
        Me.dtpFromDate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpFromDate.Name = "dtpFromDate"
        Me.dtpFromDate.Size = New System.Drawing.Size(151, 22)
        Me.dtpFromDate.TabIndex = 0
        '
        'lblFromDate
        '
        Me.lblFromDate.AutoSize = True
        Me.lblFromDate.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblFromDate.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblFromDate.Location = New System.Drawing.Point(694, 28)
        Me.lblFromDate.Name = "lblFromDate"
        Me.lblFromDate.Size = New System.Drawing.Size(59, 14)
        Me.lblFromDate.TabIndex = 2
        Me.lblFromDate.Text = "من تاريخ:"
        '
        'pnlKpi4
        '
        Me.pnlKpi4.BackColor = System.Drawing.Color.White
        Me.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpi4.Controls.Add(Me.lblKpi4Value)
        Me.pnlKpi4.Controls.Add(Me.lblKpi4Title)
        Me.pnlKpi4.Location = New System.Drawing.Point(677, 136)
        Me.pnlKpi4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlKpi4.Name = "pnlKpi4"
        Me.pnlKpi4.Size = New System.Drawing.Size(215, 75)
        Me.pnlKpi4.TabIndex = 5
        '
        'lblKpi4Value
        '
        Me.lblKpi4Value.AutoSize = True
        Me.lblKpi4Value.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi4Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblKpi4Value.Location = New System.Drawing.Point(15, 39)
        Me.lblKpi4Value.Name = "lblKpi4Value"
        Me.lblKpi4Value.Size = New System.Drawing.Size(22, 23)
        Me.lblKpi4Value.TabIndex = 1
        Me.lblKpi4Value.Text = "0"
        '
        'lblKpi4Title
        '
        Me.lblKpi4Title.AutoSize = True
        Me.lblKpi4Title.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi4Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblKpi4Title.Location = New System.Drawing.Point(15, 13)
        Me.lblKpi4Title.Name = "lblKpi4Title"
        Me.lblKpi4Title.Size = New System.Drawing.Size(100, 14)
        Me.lblKpi4Title.TabIndex = 0
        Me.lblKpi4Title.Text = "نتائج غير طبيعية"
        '
        'pnlKpi3
        '
        Me.pnlKpi3.BackColor = System.Drawing.Color.White
        Me.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Value)
        Me.pnlKpi3.Controls.Add(Me.lblKpi3Title)
        Me.pnlKpi3.Location = New System.Drawing.Point(457, 136)
        Me.pnlKpi3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlKpi3.Name = "pnlKpi3"
        Me.pnlKpi3.Size = New System.Drawing.Size(208, 75)
        Me.pnlKpi3.TabIndex = 4
        '
        'lblKpi3Value
        '
        Me.lblKpi3Value.AutoSize = True
        Me.lblKpi3Value.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi3Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblKpi3Value.Location = New System.Drawing.Point(15, 39)
        Me.lblKpi3Value.Name = "lblKpi3Value"
        Me.lblKpi3Value.Size = New System.Drawing.Size(22, 23)
        Me.lblKpi3Value.TabIndex = 1
        Me.lblKpi3Value.Text = "0"
        '
        'lblKpi3Title
        '
        Me.lblKpi3Title.AutoSize = True
        Me.lblKpi3Title.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblKpi3Title.Location = New System.Drawing.Point(15, 13)
        Me.lblKpi3Title.Name = "lblKpi3Title"
        Me.lblKpi3Title.Size = New System.Drawing.Size(101, 14)
        Me.lblKpi3Title.TabIndex = 0
        Me.lblKpi3Title.Text = "العينات المعتمدة"
        '
        'pnlKpi2
        '
        Me.pnlKpi2.BackColor = System.Drawing.Color.White
        Me.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Value)
        Me.pnlKpi2.Controls.Add(Me.lblKpi2Title)
        Me.pnlKpi2.Location = New System.Drawing.Point(237, 136)
        Me.pnlKpi2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlKpi2.Name = "pnlKpi2"
        Me.pnlKpi2.Size = New System.Drawing.Size(208, 75)
        Me.pnlKpi2.TabIndex = 3
        '
        'lblKpi2Value
        '
        Me.lblKpi2Value.AutoSize = True
        Me.lblKpi2Value.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi2Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblKpi2Value.Location = New System.Drawing.Point(15, 39)
        Me.lblKpi2Value.Name = "lblKpi2Value"
        Me.lblKpi2Value.Size = New System.Drawing.Size(22, 23)
        Me.lblKpi2Value.TabIndex = 1
        Me.lblKpi2Value.Text = "0"
        '
        'lblKpi2Title
        '
        Me.lblKpi2Title.AutoSize = True
        Me.lblKpi2Title.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblKpi2Title.Location = New System.Drawing.Point(15, 13)
        Me.lblKpi2Title.Name = "lblKpi2Title"
        Me.lblKpi2Title.Size = New System.Drawing.Size(94, 14)
        Me.lblKpi2Title.TabIndex = 0
        Me.lblKpi2Title.Text = "إجمالي العينات"
        '
        'pnlKpi1
        '
        Me.pnlKpi1.BackColor = System.Drawing.Color.White
        Me.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Value)
        Me.pnlKpi1.Controls.Add(Me.lblKpi1Title)
        Me.pnlKpi1.Location = New System.Drawing.Point(17, 136)
        Me.pnlKpi1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlKpi1.Name = "pnlKpi1"
        Me.pnlKpi1.Size = New System.Drawing.Size(208, 75)
        Me.pnlKpi1.TabIndex = 2
        '
        'lblKpi1Value
        '
        Me.lblKpi1Value.AutoSize = True
        Me.lblKpi1Value.Font = New System.Drawing.Font("Tahoma", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi1Value.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblKpi1Value.Location = New System.Drawing.Point(15, 39)
        Me.lblKpi1Value.Name = "lblKpi1Value"
        Me.lblKpi1Value.Size = New System.Drawing.Size(22, 23)
        Me.lblKpi1Value.TabIndex = 1
        Me.lblKpi1Value.Text = "0"
        '
        'lblKpi1Title
        '
        Me.lblKpi1Title.AutoSize = True
        Me.lblKpi1Title.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(CType(CType(80, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(100, Byte), Integer))
        Me.lblKpi1Title.Location = New System.Drawing.Point(15, 13)
        Me.lblKpi1Title.Name = "lblKpi1Title"
        Me.lblKpi1Title.Size = New System.Drawing.Size(100, 14)
        Me.lblKpi1Title.TabIndex = 0
        Me.lblKpi1Title.Text = "إجمالي المرضى"
        '
        'grpDetails
        '
        Me.grpDetails.BackColor = System.Drawing.Color.White
        Me.grpDetails.Controls.Add(Me.dgvStats)
        Me.grpDetails.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpDetails.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpDetails.Location = New System.Drawing.Point(17, 223)
        Me.grpDetails.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpDetails.Name = "grpDetails"
        Me.grpDetails.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpDetails.Size = New System.Drawing.Size(428, 224)
        Me.grpDetails.TabIndex = 6
        Me.grpDetails.TabStop = False
        Me.grpDetails.Text = "أكثر التحاليل طلباً"
        '
        'dgvStats
        '
        Me.dgvStats.AllowUserToAddRows = False
        Me.dgvStats.AllowUserToDeleteRows = False
        Me.dgvStats.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStats.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.dgvStats.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvStats.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvStats.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.dgvStats.Location = New System.Drawing.Point(3, 18)
        Me.dgvStats.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvStats.MultiSelect = False
        Me.dgvStats.Name = "dgvStats"
        Me.dgvStats.ReadOnly = True
        Me.dgvStats.RowHeadersWidth = 35
        Me.dgvStats.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStats.Size = New System.Drawing.Size(422, 204)
        Me.dgvStats.TabIndex = 0
        '
        'grpChart
        '
        Me.grpChart.BackColor = System.Drawing.Color.White
        Me.grpChart.Controls.Add(Me.pnlChartContainer)
        Me.grpChart.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpChart.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpChart.Location = New System.Drawing.Point(459, 223)
        Me.grpChart.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpChart.Name = "grpChart"
        Me.grpChart.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpChart.Size = New System.Drawing.Size(429, 224)
        Me.grpChart.TabIndex = 7
        Me.grpChart.TabStop = False
        Me.grpChart.Text = "المخطط البياني"
        '
        'pnlChartContainer
        '
        Me.pnlChartContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlChartContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlChartContainer.Controls.Add(Me.lblChartHint)
        Me.pnlChartContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlChartContainer.Location = New System.Drawing.Point(3, 18)
        Me.pnlChartContainer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlChartContainer.Name = "pnlChartContainer"
        Me.pnlChartContainer.Size = New System.Drawing.Size(423, 204)
        Me.pnlChartContainer.TabIndex = 0
        '
        'lblChartHint
        '
        Me.lblChartHint.AutoSize = True
        Me.lblChartHint.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblChartHint.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblChartHint.Location = New System.Drawing.Point(107, 112)
        Me.lblChartHint.Name = "lblChartHint"
        Me.lblChartHint.Size = New System.Drawing.Size(182, 16)
        Me.lblChartHint.TabIndex = 0
        Me.lblChartHint.Text = "مساحة المخطط البياني (Chart)"
        '
        'frmStatistics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(909, 502)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.grpChart)
        Me.Controls.Add(Me.grpDetails)
        Me.Controls.Add(Me.pnlKpi4)
        Me.Controls.Add(Me.pnlKpi3)
        Me.Controls.Add(Me.pnlKpi2)
        Me.Controls.Add(Me.pnlKpi1)
        Me.Controls.Add(Me.grpFilter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmStatistics"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "التقارير الإحصائية - منظومة مختبر التحليل الطبي"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpFilter.ResumeLayout(False)
        Me.grpFilter.PerformLayout()
        Me.pnlKpi4.ResumeLayout(False)
        Me.pnlKpi4.PerformLayout()
        Me.pnlKpi3.ResumeLayout(False)
        Me.pnlKpi3.PerformLayout()
        Me.pnlKpi2.ResumeLayout(False)
        Me.pnlKpi2.PerformLayout()
        Me.pnlKpi1.ResumeLayout(False)
        Me.pnlKpi1.PerformLayout()
        Me.grpDetails.ResumeLayout(False)
        CType(Me.dgvStats, System.ComponentModel.ISupportInitialize).EndInit()
        Me.grpChart.ResumeLayout(False)
        Me.pnlChartContainer.ResumeLayout(False)
        Me.pnlChartContainer.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents grpFilter As GroupBox
    Friend WithEvents btnRefresh As Button
    Friend WithEvents dtpToDate As DateTimePicker
    Friend WithEvents lblToDate As Label
    Friend WithEvents dtpFromDate As DateTimePicker
    Friend WithEvents lblFromDate As Label
    Friend WithEvents pnlKpi4 As Panel
    Friend WithEvents lblKpi4Value As Label
    Friend WithEvents lblKpi4Title As Label
    Friend WithEvents pnlKpi3 As Panel
    Friend WithEvents lblKpi3Value As Label
    Friend WithEvents lblKpi3Title As Label
    Friend WithEvents pnlKpi2 As Panel
    Friend WithEvents lblKpi2Value As Label
    Friend WithEvents lblKpi2Title As Label
    Friend WithEvents pnlKpi1 As Panel
    Friend WithEvents lblKpi1Value As Label
    Friend WithEvents lblKpi1Title As Label
    Friend WithEvents grpDetails As GroupBox
    Friend WithEvents dgvStats As DataGridView
    Friend WithEvents grpChart As GroupBox
    Friend WithEvents pnlChartContainer As Panel
    Friend WithEvents lblChartHint As Label
End Class