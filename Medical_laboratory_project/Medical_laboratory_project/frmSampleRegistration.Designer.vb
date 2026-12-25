<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSampleRegistration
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
        Me.grpPatientSample = New System.Windows.Forms.GroupBox()
        Me.txtNotes = New System.Windows.Forms.TextBox()
        Me.lblNotes = New System.Windows.Forms.Label()
        Me.dtpCollectedAt = New System.Windows.Forms.DateTimePicker()
        Me.lblCollectedAt = New System.Windows.Forms.Label()
        Me.cmbSampleType = New System.Windows.Forms.ComboBox()
        Me.lblSampleType = New System.Windows.Forms.Label()
        Me.txtSampleId = New System.Windows.Forms.TextBox()
        Me.lblSampleId = New System.Windows.Forms.Label()
        Me.lblPatientInfo = New System.Windows.Forms.Label()
        Me.btnNewPatient = New System.Windows.Forms.Button()
        Me.cmbPatient = New System.Windows.Forms.ComboBox()
        Me.lblPatient = New System.Windows.Forms.Label()
        Me.grpTests = New System.Windows.Forms.GroupBox()
        Me.lblTotalPrice = New System.Windows.Forms.Label()
        Me.lblSelectedCount = New System.Windows.Forms.Label()
        Me.clbTests = New System.Windows.Forms.CheckedListBox()
        Me.cmbFilterCategory = New System.Windows.Forms.ComboBox()
        Me.lblFilterCategory = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnSaveSample = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.grpPatientSample.SuspendLayout()
        Me.grpTests.SuspendLayout()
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
        Me.pnlHeader.Size = New System.Drawing.Size(874, 53)
        Me.pnlHeader.TabIndex = 0
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(210, Byte), Integer), CType(CType(235, Byte), Integer), CType(CType(248, Byte), Integer))
        Me.lblSubtitle.Location = New System.Drawing.Point(21, 29)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Size = New System.Drawing.Size(263, 14)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "ربط المريض بالعينة وتحديد التحاليل المخبرية المطلوبة"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Tahoma", 12.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(19, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(164, 21)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "تسجيل عينة جديدة"
        '
        'grpPatientSample
        '
        Me.grpPatientSample.BackColor = System.Drawing.Color.White
        Me.grpPatientSample.Controls.Add(Me.txtNotes)
        Me.grpPatientSample.Controls.Add(Me.lblNotes)
        Me.grpPatientSample.Controls.Add(Me.dtpCollectedAt)
        Me.grpPatientSample.Controls.Add(Me.lblCollectedAt)
        Me.grpPatientSample.Controls.Add(Me.cmbSampleType)
        Me.grpPatientSample.Controls.Add(Me.lblSampleType)
        Me.grpPatientSample.Controls.Add(Me.txtSampleId)
        Me.grpPatientSample.Controls.Add(Me.lblSampleId)
        Me.grpPatientSample.Controls.Add(Me.lblPatientInfo)
        Me.grpPatientSample.Controls.Add(Me.btnNewPatient)
        Me.grpPatientSample.Controls.Add(Me.cmbPatient)
        Me.grpPatientSample.Controls.Add(Me.lblPatient)
        Me.grpPatientSample.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpPatientSample.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpPatientSample.Location = New System.Drawing.Point(17, 67)
        Me.grpPatientSample.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpPatientSample.Name = "grpPatientSample"
        Me.grpPatientSample.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpPatientSample.Size = New System.Drawing.Size(377, 374)
        Me.grpPatientSample.TabIndex = 1
        Me.grpPatientSample.TabStop = False
        Me.grpPatientSample.Text = "بيانات المريض والعينة"
        '
        'txtNotes
        '
        Me.txtNotes.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtNotes.ForeColor = System.Drawing.Color.Black
        Me.txtNotes.Location = New System.Drawing.Point(19, 288)
        Me.txtNotes.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtNotes.Multiline = True
        Me.txtNotes.Name = "txtNotes"
        Me.txtNotes.Size = New System.Drawing.Size(339, 66)
        Me.txtNotes.TabIndex = 4
        '
        'lblNotes
        '
        Me.lblNotes.AutoSize = True
        Me.lblNotes.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblNotes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblNotes.Location = New System.Drawing.Point(296, 270)
        Me.lblNotes.Name = "lblNotes"
        Me.lblNotes.Size = New System.Drawing.Size(61, 14)
        Me.lblNotes.TabIndex = 11
        Me.lblNotes.Text = "ملاحظات:"
        '
        'dtpCollectedAt
        '
        Me.dtpCollectedAt.CustomFormat = "yyyy/MM/dd  hh:mm tt"
        Me.dtpCollectedAt.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.dtpCollectedAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpCollectedAt.Location = New System.Drawing.Point(19, 236)
        Me.dtpCollectedAt.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dtpCollectedAt.Name = "dtpCollectedAt"
        Me.dtpCollectedAt.Size = New System.Drawing.Size(339, 23)
        Me.dtpCollectedAt.TabIndex = 3
        '
        'lblCollectedAt
        '
        Me.lblCollectedAt.AutoSize = True
        Me.lblCollectedAt.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblCollectedAt.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblCollectedAt.Location = New System.Drawing.Point(236, 218)
        Me.lblCollectedAt.Name = "lblCollectedAt"
        Me.lblCollectedAt.Size = New System.Drawing.Size(122, 14)
        Me.lblCollectedAt.TabIndex = 10
        Me.lblCollectedAt.Text = "تاريخ ووقت السحب:"
        '
        'cmbSampleType
        '
        Me.cmbSampleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbSampleType.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbSampleType.ForeColor = System.Drawing.Color.Black
        Me.cmbSampleType.FormattingEnabled = True
        Me.cmbSampleType.Items.AddRange(New Object() {"دم (Blood)", "بول (Urine)", "براز (Stool)", "مسحة (Swab)", "أخرى"})
        Me.cmbSampleType.Location = New System.Drawing.Point(19, 185)
        Me.cmbSampleType.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbSampleType.Name = "cmbSampleType"
        Me.cmbSampleType.Size = New System.Drawing.Size(339, 24)
        Me.cmbSampleType.TabIndex = 2
        '
        'lblSampleType
        '
        Me.lblSampleType.AutoSize = True
        Me.lblSampleType.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSampleType.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblSampleType.Location = New System.Drawing.Point(283, 167)
        Me.lblSampleType.Name = "lblSampleType"
        Me.lblSampleType.Size = New System.Drawing.Size(67, 14)
        Me.lblSampleType.TabIndex = 9
        Me.lblSampleType.Text = "نوع العينة:"
        '
        'txtSampleId
        '
        Me.txtSampleId.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtSampleId.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtSampleId.Location = New System.Drawing.Point(19, 28)
        Me.txtSampleId.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSampleId.Name = "txtSampleId"
        Me.txtSampleId.ReadOnly = True
        Me.txtSampleId.Size = New System.Drawing.Size(112, 23)
        Me.txtSampleId.TabIndex = 8
        Me.txtSampleId.TabStop = False
        '
        'lblSampleId
        '
        Me.lblSampleId.AutoSize = True
        Me.lblSampleId.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSampleId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblSampleId.Location = New System.Drawing.Point(279, 31)
        Me.lblSampleId.Name = "lblSampleId"
        Me.lblSampleId.Size = New System.Drawing.Size(70, 14)
        Me.lblSampleId.TabIndex = 7
        Me.lblSampleId.Text = "رقم العينة:"
        '
        'lblPatientInfo
        '
        Me.lblPatientInfo.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.lblPatientInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblPatientInfo.Font = New System.Drawing.Font("Tahoma", 8.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblPatientInfo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(85, Byte), Integer))
        Me.lblPatientInfo.Location = New System.Drawing.Point(19, 109)
        Me.lblPatientInfo.Name = "lblPatientInfo"
        Me.lblPatientInfo.Padding = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.lblPatientInfo.Size = New System.Drawing.Size(339, 46)
        Me.lblPatientInfo.TabIndex = 6
        Me.lblPatientInfo.Text = "بيانات المريض: اختر مريضاً من القائمة لعرض الجنس والعمر ورقم الهاتف"
        '
        'btnNewPatient
        '
        Me.btnNewPatient.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnNewPatient.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnNewPatient.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnNewPatient.ForeColor = System.Drawing.Color.White
        Me.btnNewPatient.Location = New System.Drawing.Point(19, 77)
        Me.btnNewPatient.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnNewPatient.Name = "btnNewPatient"
        Me.btnNewPatient.Size = New System.Drawing.Size(31, 23)
        Me.btnNewPatient.TabIndex = 1
        Me.btnNewPatient.Text = "+"
        Me.btnNewPatient.UseVisualStyleBackColor = False
        '
        'cmbPatient
        '
        Me.cmbPatient.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cmbPatient.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cmbPatient.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbPatient.ForeColor = System.Drawing.Color.Black
        Me.cmbPatient.FormattingEnabled = True
        Me.cmbPatient.Location = New System.Drawing.Point(55, 79)
        Me.cmbPatient.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbPatient.Name = "cmbPatient"
        Me.cmbPatient.Size = New System.Drawing.Size(303, 24)
        Me.cmbPatient.TabIndex = 0
        '
        'lblPatient
        '
        Me.lblPatient.AutoSize = True
        Me.lblPatient.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblPatient.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblPatient.Location = New System.Drawing.Point(279, 60)
        Me.lblPatient.Name = "lblPatient"
        Me.lblPatient.Size = New System.Drawing.Size(83, 14)
        Me.lblPatient.TabIndex = 5
        Me.lblPatient.Text = "اختر المريض:"
        '
        'grpTests
        '
        Me.grpTests.BackColor = System.Drawing.Color.White
        Me.grpTests.Controls.Add(Me.lblTotalPrice)
        Me.grpTests.Controls.Add(Me.lblSelectedCount)
        Me.grpTests.Controls.Add(Me.clbTests)
        Me.grpTests.Controls.Add(Me.cmbFilterCategory)
        Me.grpTests.Controls.Add(Me.lblFilterCategory)
        Me.grpTests.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpTests.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpTests.Location = New System.Drawing.Point(411, 67)
        Me.grpTests.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpTests.Name = "grpTests"
        Me.grpTests.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpTests.Size = New System.Drawing.Size(446, 374)
        Me.grpTests.TabIndex = 2
        Me.grpTests.TabStop = False
        Me.grpTests.Text = "التحاليل المطلوبة للعينة"
        '
        'lblTotalPrice
        '
        Me.lblTotalPrice.AutoSize = True
        Me.lblTotalPrice.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTotalPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.lblTotalPrice.Location = New System.Drawing.Point(19, 341)
        Me.lblTotalPrice.Name = "lblTotalPrice"
        Me.lblTotalPrice.Size = New System.Drawing.Size(146, 17)
        Me.lblTotalPrice.TabIndex = 4
        Me.lblTotalPrice.Text = "إجمالي التكلفة: 0.00"
        '
        'lblSelectedCount
        '
        Me.lblSelectedCount.AutoSize = True
        Me.lblSelectedCount.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblSelectedCount.Location = New System.Drawing.Point(279, 342)
        Me.lblSelectedCount.Name = "lblSelectedCount"
        Me.lblSelectedCount.Size = New System.Drawing.Size(153, 16)
        Me.lblSelectedCount.TabIndex = 3
        Me.lblSelectedCount.Text = "عدد التحاليل المختارة: 0"
        '
        'clbTests
        '
        Me.clbTests.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(254, Byte), Integer))
        Me.clbTests.CheckOnClick = True
        Me.clbTests.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.clbTests.ForeColor = System.Drawing.Color.Black
        Me.clbTests.FormattingEnabled = True
        Me.clbTests.Location = New System.Drawing.Point(19, 67)
        Me.clbTests.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.clbTests.Name = "clbTests"
        Me.clbTests.Size = New System.Drawing.Size(409, 251)
        Me.clbTests.TabIndex = 2
        '
        'cmbFilterCategory
        '
        Me.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterCategory.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbFilterCategory.ForeColor = System.Drawing.Color.Black
        Me.cmbFilterCategory.FormattingEnabled = True
        Me.cmbFilterCategory.Location = New System.Drawing.Point(19, 29)
        Me.cmbFilterCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbFilterCategory.Name = "cmbFilterCategory"
        Me.cmbFilterCategory.Size = New System.Drawing.Size(296, 24)
        Me.cmbFilterCategory.TabIndex = 1
        '
        'lblFilterCategory
        '
        Me.lblFilterCategory.AutoSize = True
        Me.lblFilterCategory.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblFilterCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblFilterCategory.Location = New System.Drawing.Point(324, 32)
        Me.lblFilterCategory.Name = "lblFilterCategory"
        Me.lblFilterCategory.Size = New System.Drawing.Size(103, 14)
        Me.lblFilterCategory.TabIndex = 0
        Me.lblFilterCategory.Text = "تصفية بالتصنيف:"
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnClear.Location = New System.Drawing.Point(17, 453)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(137, 34)
        Me.btnClear.TabIndex = 4
        Me.btnClear.Text = "عينة جديدة"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnSaveSample
        '
        Me.btnSaveSample.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnSaveSample.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSaveSample.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnSaveSample.ForeColor = System.Drawing.Color.White
        Me.btnSaveSample.Location = New System.Drawing.Point(509, 453)
        Me.btnSaveSample.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSaveSample.Name = "btnSaveSample"
        Me.btnSaveSample.Size = New System.Drawing.Size(214, 34)
        Me.btnSaveSample.TabIndex = 3
        Me.btnSaveSample.Text = "حفظ وتسجيل العينة"
        Me.btnSaveSample.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(737, 453)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(116, 34)
        Me.Button1.TabIndex = 4
        Me.Button1.Text = "عودة"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'frmSampleRegistration
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(874, 502)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnSaveSample)
        Me.Controls.Add(Me.grpTests)
        Me.Controls.Add(Me.grpPatientSample)
        Me.Controls.Add(Me.pnlHeader)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmSampleRegistration"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "تسجيل عينة جديدة - منظومة مختبر التحليل الطبي"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpPatientSample.ResumeLayout(False)
        Me.grpPatientSample.PerformLayout()
        Me.grpTests.ResumeLayout(False)
        Me.grpTests.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents grpPatientSample As GroupBox
    Friend WithEvents txtNotes As TextBox
    Friend WithEvents lblNotes As Label
    Friend WithEvents dtpCollectedAt As DateTimePicker
    Friend WithEvents lblCollectedAt As Label
    Friend WithEvents cmbSampleType As ComboBox
    Friend WithEvents lblSampleType As Label
    Friend WithEvents txtSampleId As TextBox
    Friend WithEvents lblSampleId As Label
    Friend WithEvents lblPatientInfo As Label
    Friend WithEvents btnNewPatient As Button
    Friend WithEvents cmbPatient As ComboBox
    Friend WithEvents lblPatient As Label
    Friend WithEvents grpTests As GroupBox
    Friend WithEvents lblTotalPrice As Label
    Friend WithEvents lblSelectedCount As Label
    Friend WithEvents clbTests As CheckedListBox
    Friend WithEvents cmbFilterCategory As ComboBox
    Friend WithEvents lblFilterCategory As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnSaveSample As Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class