<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmResults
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
        Me.grpSampleInfo = New System.Windows.Forms.GroupBox()
        Me.lblSampleStatus = New System.Windows.Forms.Label()
        Me.lblPatientDetails = New System.Windows.Forms.Label()
        Me.btnLoadSample = New System.Windows.Forms.Button()
        Me.cmbSample = New System.Windows.Forms.ComboBox()
        Me.lblSample = New System.Windows.Forms.Label()
        Me.cmbStatusFilter = New System.Windows.Forms.ComboBox()
        Me.lblStatusFilter = New System.Windows.Forms.Label()
        Me.grpResultsGrid = New System.Windows.Forms.GroupBox()
        Me.lblLegend = New System.Windows.Forms.Label()
        Me.dgvResults = New System.Windows.Forms.DataGridView()
        Me.btnPrintReport = New System.Windows.Forms.Button()
        Me.btnApproveResults = New System.Windows.Forms.Button()
        Me.btnSaveResults = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.grpSampleInfo.SuspendLayout()
        Me.grpResultsGrid.SuspendLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblSubtitle.Size = New System.Drawing.Size(316, 14)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "إدخال النتائج المخبرية، تمييز القيم غير الطبيعية، واعتماد الطبيب"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Tahoma", 12.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(19, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(175, 21)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "إدخال واعتماد النتائج"
        '
        'grpSampleInfo
        '
        Me.grpSampleInfo.BackColor = System.Drawing.Color.White
        Me.grpSampleInfo.Controls.Add(Me.lblSampleStatus)
        Me.grpSampleInfo.Controls.Add(Me.lblPatientDetails)
        Me.grpSampleInfo.Controls.Add(Me.btnLoadSample)
        Me.grpSampleInfo.Controls.Add(Me.cmbSample)
        Me.grpSampleInfo.Controls.Add(Me.lblSample)
        Me.grpSampleInfo.Controls.Add(Me.cmbStatusFilter)
        Me.grpSampleInfo.Controls.Add(Me.lblStatusFilter)
        Me.grpSampleInfo.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpSampleInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpSampleInfo.Location = New System.Drawing.Point(17, 67)
        Me.grpSampleInfo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpSampleInfo.Name = "grpSampleInfo"
        Me.grpSampleInfo.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpSampleInfo.Size = New System.Drawing.Size(874, 88)
        Me.grpSampleInfo.TabIndex = 1
        Me.grpSampleInfo.TabStop = False
        Me.grpSampleInfo.Text = "بيانات العينة والمريض"
        '
        'lblSampleStatus
        '
        Me.lblSampleStatus.AutoSize = True
        Me.lblSampleStatus.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSampleStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblSampleStatus.Location = New System.Drawing.Point(21, 58)
        Me.lblSampleStatus.Name = "lblSampleStatus"
        Me.lblSampleStatus.Size = New System.Drawing.Size(95, 16)
        Me.lblSampleStatus.TabIndex = 6
        Me.lblSampleStatus.Text = "حالة العينة: --"
        '
        'lblPatientDetails
        '
        Me.lblPatientDetails.AutoSize = True
        Me.lblPatientDetails.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblPatientDetails.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblPatientDetails.Location = New System.Drawing.Point(236, 58)
        Me.lblPatientDetails.Name = "lblPatientDetails"
        Me.lblPatientDetails.Size = New System.Drawing.Size(337, 14)
        Me.lblPatientDetails.TabIndex = 5
        Me.lblPatientDetails.Text = "المريض: --   |   الجنس: --   |   نوع العينة: --   |   تاريخ السحب: --"
        '
        'btnLoadSample
        '
        Me.btnLoadSample.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnLoadSample.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLoadSample.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnLoadSample.ForeColor = System.Drawing.Color.White
        Me.btnLoadSample.Location = New System.Drawing.Point(21, 24)
        Me.btnLoadSample.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnLoadSample.Name = "btnLoadSample"
        Me.btnLoadSample.Size = New System.Drawing.Size(107, 24)
        Me.btnLoadSample.TabIndex = 2
        Me.btnLoadSample.Text = "عرض التحاليل"
        Me.btnLoadSample.UseVisualStyleBackColor = False
        '
        'cmbSample
        '
        Me.cmbSample.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSample.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbSample.ForeColor = System.Drawing.Color.Black
        Me.cmbSample.FormattingEnabled = True
        Me.cmbSample.Location = New System.Drawing.Point(137, 26)
        Me.cmbSample.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbSample.Name = "cmbSample"
        Me.cmbSample.Size = New System.Drawing.Size(292, 24)
        Me.cmbSample.TabIndex = 1
        '
        'lblSample
        '
        Me.lblSample.AutoSize = True
        Me.lblSample.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSample.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblSample.Location = New System.Drawing.Point(437, 29)
        Me.lblSample.Name = "lblSample"
        Me.lblSample.Size = New System.Drawing.Size(70, 14)
        Me.lblSample.TabIndex = 3
        Me.lblSample.Text = "رقم العينة:"
        '
        'cmbStatusFilter
        '
        Me.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusFilter.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbStatusFilter.ForeColor = System.Drawing.Color.Black
        Me.cmbStatusFilter.FormattingEnabled = True
        Me.cmbStatusFilter.Items.AddRange(New Object() {"الكل", "مسجلة", "قيد التحليل", "مكتملة", "معتمدة"})
        Me.cmbStatusFilter.Location = New System.Drawing.Point(536, 26)
        Me.cmbStatusFilter.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbStatusFilter.Name = "cmbStatusFilter"
        Me.cmbStatusFilter.Size = New System.Drawing.Size(189, 22)
        Me.cmbStatusFilter.TabIndex = 0
        '
        'lblStatusFilter
        '
        Me.lblStatusFilter.AutoSize = True
        Me.lblStatusFilter.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblStatusFilter.Location = New System.Drawing.Point(733, 29)
        Me.lblStatusFilter.Name = "lblStatusFilter"
        Me.lblStatusFilter.Size = New System.Drawing.Size(123, 14)
        Me.lblStatusFilter.TabIndex = 2
        Me.lblStatusFilter.Text = "تصفية حسب الحالة:"
        '
        'grpResultsGrid
        '
        Me.grpResultsGrid.BackColor = System.Drawing.Color.White
        Me.grpResultsGrid.Controls.Add(Me.lblLegend)
        Me.grpResultsGrid.Controls.Add(Me.dgvResults)
        Me.grpResultsGrid.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpResultsGrid.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpResultsGrid.Location = New System.Drawing.Point(17, 164)
        Me.grpResultsGrid.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpResultsGrid.Name = "grpResultsGrid"
        Me.grpResultsGrid.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpResultsGrid.Size = New System.Drawing.Size(874, 288)
        Me.grpResultsGrid.TabIndex = 2
        Me.grpResultsGrid.TabStop = False
        Me.grpResultsGrid.Text = "جدول التحاليل والنتائج"
        '
        'lblLegend
        '
        Me.lblLegend.AutoSize = True
        Me.lblLegend.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblLegend.ForeColor = System.Drawing.Color.FromArgb(CType(CType(175, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblLegend.Location = New System.Drawing.Point(21, 263)
        Me.lblLegend.Name = "lblLegend"
        Me.lblLegend.Size = New System.Drawing.Size(333, 14)
        Me.lblLegend.TabIndex = 1
        Me.lblLegend.Text = "ملاحظة: يتم تمييز القيم الأعلى أو الأقل من المدى المرجعي تلقائياً"
        '
        'dgvResults
        '
        Me.dgvResults.AllowUserToAddRows = False
        Me.dgvResults.AllowUserToDeleteRows = False
        Me.dgvResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvResults.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvResults.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.dgvResults.Location = New System.Drawing.Point(17, 24)
        Me.dgvResults.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvResults.MultiSelect = False
        Me.dgvResults.Name = "dgvResults"
        Me.dgvResults.RowHeadersWidth = 35
        Me.dgvResults.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.dgvResults.Size = New System.Drawing.Size(840, 229)
        Me.dgvResults.TabIndex = 0
        '
        'btnPrintReport
        '
        Me.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrintReport.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnPrintReport.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnPrintReport.Location = New System.Drawing.Point(17, 463)
        Me.btnPrintReport.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnPrintReport.Name = "btnPrintReport"
        Me.btnPrintReport.Size = New System.Drawing.Size(159, 32)
        Me.btnPrintReport.TabIndex = 5
        Me.btnPrintReport.Text = "طباعة التقرير"
        Me.btnPrintReport.UseVisualStyleBackColor = False
        '
        'btnApproveResults
        '
        Me.btnApproveResults.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnApproveResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnApproveResults.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnApproveResults.ForeColor = System.Drawing.Color.White
        Me.btnApproveResults.Location = New System.Drawing.Point(182, 463)
        Me.btnApproveResults.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnApproveResults.Name = "btnApproveResults"
        Me.btnApproveResults.Size = New System.Drawing.Size(176, 32)
        Me.btnApproveResults.TabIndex = 4
        Me.btnApproveResults.Text = "اعتماد النتائج (الطبيب)"
        Me.btnApproveResults.UseVisualStyleBackColor = False
        '
        'btnSaveResults
        '
        Me.btnSaveResults.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnSaveResults.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveResults.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnSaveResults.ForeColor = System.Drawing.Color.White
        Me.btnSaveResults.Location = New System.Drawing.Point(364, 463)
        Me.btnSaveResults.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSaveResults.Name = "btnSaveResults"
        Me.btnSaveResults.Size = New System.Drawing.Size(189, 32)
        Me.btnSaveResults.TabIndex = 3
        Me.btnSaveResults.Text = "حفظ النتائج"
        Me.btnSaveResults.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Black
        Me.Button1.Location = New System.Drawing.Point(719, 463)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(151, 32)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "عودة"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'frmResults
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(909, 509)
        Me.Controls.Add(Me.btnPrintReport)
        Me.Controls.Add(Me.btnApproveResults)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnSaveResults)
        Me.Controls.Add(Me.grpResultsGrid)
        Me.Controls.Add(Me.grpSampleInfo)
        Me.Controls.Add(Me.pnlHeader)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmResults"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "إدخال واعتماد النتائج - منظومة مختبر التحليل الطبي"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpSampleInfo.ResumeLayout(False)
        Me.grpSampleInfo.PerformLayout()
        Me.grpResultsGrid.ResumeLayout(False)
        Me.grpResultsGrid.PerformLayout()
        CType(Me.dgvResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents grpSampleInfo As GroupBox
    Friend WithEvents lblSampleStatus As Label
    Friend WithEvents lblPatientDetails As Label
    Friend WithEvents btnLoadSample As Button
    Friend WithEvents cmbSample As ComboBox
    Friend WithEvents lblSample As Label
    Friend WithEvents cmbStatusFilter As ComboBox
    Friend WithEvents lblStatusFilter As Label
    Friend WithEvents grpResultsGrid As GroupBox
    Friend WithEvents lblLegend As Label
    Friend WithEvents dgvResults As DataGridView
    Friend WithEvents btnPrintReport As Button
    Friend WithEvents btnApproveResults As Button
    Friend WithEvents btnSaveResults As Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class