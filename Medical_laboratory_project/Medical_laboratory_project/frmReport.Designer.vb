<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmReport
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
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.btnPreviewReport = New System.Windows.Forms.Button()
        Me.cmbSample = New System.Windows.Forms.ComboBox()
        Me.lblSample = New System.Windows.Forms.Label()
        Me.cmbPatient = New System.Windows.Forms.ComboBox()
        Me.lblPatient = New System.Windows.Forms.Label()
        Me.grpReportViewer = New System.Windows.Forms.GroupBox()
        Me.pnlReportContainer = New System.Windows.Forms.Panel()
        Me.lblPlaceholder = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.grpFilter.SuspendLayout()
        Me.grpReportViewer.SuspendLayout()
        Me.pnlReportContainer.SuspendLayout()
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
        Me.pnlHeader.Size = New System.Drawing.Size(891, 53)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(21, 29)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(210, 14)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "معاينة وطباعة تقرير نتائج التحاليل للمريض"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Tahoma", 12.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(19, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(117, 21)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "طباعة التقرير"
        '
        'grpFilter
        '
        Me.grpFilter.BackColor = System.Drawing.Color.White
        Me.grpFilter.Controls.Add(Me.btnPrint)
        Me.grpFilter.Controls.Add(Me.btnPreviewReport)
        Me.grpFilter.Controls.Add(Me.cmbSample)
        Me.grpFilter.Controls.Add(Me.lblSample)
        Me.grpFilter.Controls.Add(Me.cmbPatient)
        Me.grpFilter.Controls.Add(Me.lblPatient)
        Me.grpFilter.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpFilter.Location = New System.Drawing.Point(17, 67)
        Me.grpFilter.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpFilter.Name = "grpFilter"
        Me.grpFilter.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpFilter.Size = New System.Drawing.Size(857, 67)
        Me.grpFilter.TabIndex = 1
        Me.grpFilter.TabStop = False
        Me.grpFilter.Text = "تحديد المريض والعينة"
        '
        'btnPrint
        '
        Me.btnPrint.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnPrint.ForeColor = System.Drawing.Color.White
        Me.btnPrint.Location = New System.Drawing.Point(17, 26)
        Me.btnPrint.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(107, 28)
        Me.btnPrint.TabIndex = 3
        Me.btnPrint.Text = "طباعة مباشرة"
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'btnPreviewReport
        '
        Me.btnPreviewReport.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnPreviewReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPreviewReport.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnPreviewReport.ForeColor = System.Drawing.Color.White
        Me.btnPreviewReport.Location = New System.Drawing.Point(133, 26)
        Me.btnPreviewReport.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnPreviewReport.Name = "btnPreviewReport"
        Me.btnPreviewReport.Size = New System.Drawing.Size(116, 28)
        Me.btnPreviewReport.TabIndex = 2
        Me.btnPreviewReport.Text = "عرض التقرير"
        Me.btnPreviewReport.UseVisualStyleBackColor = False
        '
        'cmbSample
        '
        Me.cmbSample.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSample.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbSample.ForeColor = System.Drawing.Color.Black
        Me.cmbSample.FormattingEnabled = True
        Me.cmbSample.Location = New System.Drawing.Point(261, 29)
        Me.cmbSample.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbSample.Name = "cmbSample"
        Me.cmbSample.Size = New System.Drawing.Size(189, 24)
        Me.cmbSample.TabIndex = 1
        '
        'lblSample
        '
        Me.lblSample.AutoSize = True
        Me.lblSample.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSample.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblSample.Location = New System.Drawing.Point(456, 32)
        Me.lblSample.Name = "lblSample"
        Me.lblSample.Size = New System.Drawing.Size(44, 14)
        Me.lblSample.TabIndex = 3
        Me.lblSample.Text = "العينة:"
        '
        'cmbPatient
        '
        Me.cmbPatient.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbPatient.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbPatient.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbPatient.ForeColor = System.Drawing.Color.Black
        Me.cmbPatient.FormattingEnabled = True
        Me.cmbPatient.Location = New System.Drawing.Point(536, 29)
        Me.cmbPatient.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbPatient.Name = "cmbPatient"
        Me.cmbPatient.Size = New System.Drawing.Size(228, 24)
        Me.cmbPatient.TabIndex = 0
        '
        'lblPatient
        '
        Me.lblPatient.AutoSize = True
        Me.lblPatient.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblPatient.Location = New System.Drawing.Point(770, 32)
        Me.lblPatient.Name = "lblPatient"
        Me.lblPatient.Size = New System.Drawing.Size(55, 14)
        Me.lblPatient.TabIndex = 2
        Me.lblPatient.Text = "المريض:"
        '
        'grpReportViewer
        '
        Me.grpReportViewer.BackColor = System.Drawing.Color.White
        Me.grpReportViewer.Controls.Add(Me.pnlReportContainer)
        Me.grpReportViewer.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpReportViewer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpReportViewer.Location = New System.Drawing.Point(17, 145)
        Me.grpReportViewer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpReportViewer.Name = "grpReportViewer"
        Me.grpReportViewer.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpReportViewer.Size = New System.Drawing.Size(840, 308)
        Me.grpReportViewer.TabIndex = 2
        Me.grpReportViewer.TabStop = False
        Me.grpReportViewer.Text = "معاينة التقرير"
        '
        'pnlReportContainer
        '
        Me.pnlReportContainer.BackColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.pnlReportContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pnlReportContainer.Controls.Add(Me.lblPlaceholder)
        Me.pnlReportContainer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlReportContainer.Location = New System.Drawing.Point(3, 18)
        Me.pnlReportContainer.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.pnlReportContainer.Name = "pnlReportContainer"
        Me.pnlReportContainer.Size = New System.Drawing.Size(834, 288)
        Me.pnlReportContainer.TabIndex = 0
        '
        'lblPlaceholder
        '
        Me.lblPlaceholder.AutoSize = True
        Me.lblPlaceholder.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblPlaceholder.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.lblPlaceholder.Location = New System.Drawing.Point(266, 150)
        Me.lblPlaceholder.Name = "lblPlaceholder"
        Me.lblPlaceholder.Size = New System.Drawing.Size(317, 17)
        Me.lblPlaceholder.TabIndex = 0
        Me.lblPlaceholder.Text = "مساحة عرض التقرير (ReportViewer أو معاينة الطباعة)"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Black
        Me.Button1.Location = New System.Drawing.Point(750, 465)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(107, 28)
        Me.Button1.TabIndex = 3
        Me.Button1.Text = "عودة"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'frmReport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(891, 504)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.grpReportViewer)
        Me.Controls.Add(Me.grpFilter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmReport"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "طباعة التقرير - منظومة مختبر التحليل الطبي"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpFilter.ResumeLayout(False)
        Me.grpFilter.PerformLayout()
        Me.grpReportViewer.ResumeLayout(False)
        Me.pnlReportContainer.ResumeLayout(False)
        Me.pnlReportContainer.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents grpFilter As GroupBox
    Friend WithEvents btnPrint As Button
    Friend WithEvents btnPreviewReport As Button
    Friend WithEvents cmbSample As ComboBox
    Friend WithEvents lblSample As Label
    Friend WithEvents cmbPatient As ComboBox
    Friend WithEvents lblPatient As Label
    Friend WithEvents grpReportViewer As GroupBox
    Friend WithEvents pnlReportContainer As Panel
    Friend WithEvents lblPlaceholder As Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class