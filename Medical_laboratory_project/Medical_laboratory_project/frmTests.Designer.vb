<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmTests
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
        Me.grpForm = New System.Windows.Forms.GroupBox()
        Me.btnAddCategory = New System.Windows.Forms.Button()
        Me.txtPrice = New System.Windows.Forms.TextBox()
        Me.lblPrice = New System.Windows.Forms.Label()
        Me.txtRefMax = New System.Windows.Forms.TextBox()
        Me.lblRefMax = New System.Windows.Forms.Label()
        Me.txtRefMin = New System.Windows.Forms.TextBox()
        Me.lblRefMin = New System.Windows.Forms.Label()
        Me.txtUnit = New System.Windows.Forms.TextBox()
        Me.lblUnit = New System.Windows.Forms.Label()
        Me.txtTestName = New System.Windows.Forms.TextBox()
        Me.lblTestName = New System.Windows.Forms.Label()
        Me.cmbCategory = New System.Windows.Forms.ComboBox()
        Me.lblCategory = New System.Windows.Forms.Label()
        Me.txtTestId = New System.Windows.Forms.TextBox()
        Me.lblTestId = New System.Windows.Forms.Label()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnDelete = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.grpList = New System.Windows.Forms.GroupBox()
        Me.cmbFilterCategory = New System.Windows.Forms.ComboBox()
        Me.lblFilterCategory = New System.Windows.Forms.Label()
        Me.dgvTests = New System.Windows.Forms.DataGridView()
        Me.txtSearch = New System.Windows.Forms.TextBox()
        Me.lblSearch = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.pnlHeader.SuspendLayout()
        Me.grpForm.SuspendLayout()
        Me.grpList.SuspendLayout()
        CType(Me.dgvTests, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.lblSubtitle.Size = New System.Drawing.Size(243, 14)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "إدارة تصنيفات التحاليل، القيم المرجعية، والأسعار"
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Font = New System.Drawing.Font("Tahoma", 12.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTitle.ForeColor = System.Drawing.Color.White
        Me.lblTitle.Location = New System.Drawing.Point(19, 8)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(158, 21)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "إدارة أنواع التحاليل"
        '
        'grpForm
        '
        Me.grpForm.BackColor = System.Drawing.Color.White
        Me.grpForm.Controls.Add(Me.btnAddCategory)
        Me.grpForm.Controls.Add(Me.txtPrice)
        Me.grpForm.Controls.Add(Me.lblPrice)
        Me.grpForm.Controls.Add(Me.txtRefMax)
        Me.grpForm.Controls.Add(Me.lblRefMax)
        Me.grpForm.Controls.Add(Me.txtRefMin)
        Me.grpForm.Controls.Add(Me.lblRefMin)
        Me.grpForm.Controls.Add(Me.txtUnit)
        Me.grpForm.Controls.Add(Me.lblUnit)
        Me.grpForm.Controls.Add(Me.txtTestName)
        Me.grpForm.Controls.Add(Me.lblTestName)
        Me.grpForm.Controls.Add(Me.cmbCategory)
        Me.grpForm.Controls.Add(Me.lblCategory)
        Me.grpForm.Controls.Add(Me.txtTestId)
        Me.grpForm.Controls.Add(Me.lblTestId)
        Me.grpForm.Controls.Add(Me.btnClear)
        Me.grpForm.Controls.Add(Me.btnDelete)
        Me.grpForm.Controls.Add(Me.btnUpdate)
        Me.grpForm.Controls.Add(Me.btnAdd)
        Me.grpForm.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpForm.Location = New System.Drawing.Point(17, 67)
        Me.grpForm.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpForm.Name = "grpForm"
        Me.grpForm.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpForm.Size = New System.Drawing.Size(321, 427)
        Me.grpForm.TabIndex = 1
        Me.grpForm.TabStop = False
        Me.grpForm.Text = "بيانات التحليل"
        '
        'btnAddCategory
        '
        Me.btnAddCategory.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnAddCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAddCategory.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnAddCategory.ForeColor = System.Drawing.Color.White
        Me.btnAddCategory.Location = New System.Drawing.Point(17, 78)
        Me.btnAddCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnAddCategory.Name = "btnAddCategory"
        Me.btnAddCategory.Size = New System.Drawing.Size(29, 23)
        Me.btnAddCategory.TabIndex = 1
        Me.btnAddCategory.Text = "+"
        Me.btnAddCategory.UseVisualStyleBackColor = False
        '
        'txtPrice
        '
        Me.txtPrice.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtPrice.ForeColor = System.Drawing.Color.Black
        Me.txtPrice.Location = New System.Drawing.Point(17, 280)
        Me.txtPrice.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtPrice.Name = "txtPrice"
        Me.txtPrice.Size = New System.Drawing.Size(288, 23)
        Me.txtPrice.TabIndex = 6
        '
        'lblPrice
        '
        Me.lblPrice.AutoSize = True
        Me.lblPrice.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblPrice.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblPrice.Location = New System.Drawing.Point(253, 262)
        Me.lblPrice.Name = "lblPrice"
        Me.lblPrice.Size = New System.Drawing.Size(46, 14)
        Me.lblPrice.TabIndex = 17
        Me.lblPrice.Text = "السعر:"
        '
        'txtRefMax
        '
        Me.txtRefMax.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtRefMax.ForeColor = System.Drawing.Color.Black
        Me.txtRefMax.Location = New System.Drawing.Point(17, 232)
        Me.txtRefMax.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtRefMax.Name = "txtRefMax"
        Me.txtRefMax.Size = New System.Drawing.Size(133, 23)
        Me.txtRefMax.TabIndex = 5
        '
        'lblRefMax
        '
        Me.lblRefMax.AutoSize = True
        Me.lblRefMax.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblRefMax.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblRefMax.Location = New System.Drawing.Point(30, 214)
        Me.lblRefMax.Name = "lblRefMax"
        Me.lblRefMax.Size = New System.Drawing.Size(130, 14)
        Me.lblRefMax.TabIndex = 16
        Me.lblRefMax.Text = "الحد الأعلى الطبيعي:"
        '
        'txtRefMin
        '
        Me.txtRefMin.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtRefMin.ForeColor = System.Drawing.Color.Black
        Me.txtRefMin.Location = New System.Drawing.Point(171, 232)
        Me.txtRefMin.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtRefMin.Name = "txtRefMin"
        Me.txtRefMin.Size = New System.Drawing.Size(133, 23)
        Me.txtRefMin.TabIndex = 4
        '
        'lblRefMin
        '
        Me.lblRefMin.AutoSize = True
        Me.lblRefMin.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblRefMin.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblRefMin.Location = New System.Drawing.Point(184, 214)
        Me.lblRefMin.Name = "lblRefMin"
        Me.lblRefMin.Size = New System.Drawing.Size(128, 14)
        Me.lblRefMin.TabIndex = 15
        Me.lblRefMin.Text = "الحد الأدنى الطبيعي:"
        '
        'txtUnit
        '
        Me.txtUnit.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtUnit.ForeColor = System.Drawing.Color.Black
        Me.txtUnit.Location = New System.Drawing.Point(17, 185)
        Me.txtUnit.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtUnit.Name = "txtUnit"
        Me.txtUnit.Size = New System.Drawing.Size(288, 23)
        Me.txtUnit.TabIndex = 3
        '
        'lblUnit
        '
        Me.lblUnit.AutoSize = True
        Me.lblUnit.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblUnit.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblUnit.Location = New System.Drawing.Point(219, 167)
        Me.lblUnit.Name = "lblUnit"
        Me.lblUnit.Size = New System.Drawing.Size(86, 14)
        Me.lblUnit.TabIndex = 14
        Me.lblUnit.Text = "وحدة القياس:"
        '
        'txtTestName
        '
        Me.txtTestName.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtTestName.ForeColor = System.Drawing.Color.Black
        Me.txtTestName.Location = New System.Drawing.Point(17, 135)
        Me.txtTestName.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTestName.Name = "txtTestName"
        Me.txtTestName.Size = New System.Drawing.Size(288, 23)
        Me.txtTestName.TabIndex = 2
        '
        'lblTestName
        '
        Me.lblTestName.AutoSize = True
        Me.lblTestName.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTestName.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblTestName.Location = New System.Drawing.Point(223, 117)
        Me.lblTestName.Name = "lblTestName"
        Me.lblTestName.Size = New System.Drawing.Size(83, 14)
        Me.lblTestName.TabIndex = 13
        Me.lblTestName.Text = "اسم التحليل:"
        '
        'cmbCategory
        '
        Me.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbCategory.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbCategory.ForeColor = System.Drawing.Color.Black
        Me.cmbCategory.FormattingEnabled = True
        Me.cmbCategory.Location = New System.Drawing.Point(51, 80)
        Me.cmbCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbCategory.Name = "cmbCategory"
        Me.cmbCategory.Size = New System.Drawing.Size(253, 24)
        Me.cmbCategory.TabIndex = 0
        '
        'lblCategory
        '
        Me.lblCategory.AutoSize = True
        Me.lblCategory.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblCategory.Location = New System.Drawing.Point(210, 62)
        Me.lblCategory.Name = "lblCategory"
        Me.lblCategory.Size = New System.Drawing.Size(96, 14)
        Me.lblCategory.TabIndex = 12
        Me.lblCategory.Text = "تصنيف التحليل:"
        '
        'txtTestId
        '
        Me.txtTestId.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.txtTestId.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtTestId.Location = New System.Drawing.Point(17, 28)
        Me.txtTestId.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtTestId.Name = "txtTestId"
        Me.txtTestId.ReadOnly = True
        Me.txtTestId.Size = New System.Drawing.Size(95, 23)
        Me.txtTestId.TabIndex = 11
        Me.txtTestId.TabStop = False
        '
        'lblTestId
        '
        Me.lblTestId.AutoSize = True
        Me.lblTestId.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblTestId.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblTestId.Location = New System.Drawing.Point(219, 31)
        Me.lblTestId.Name = "lblTestId"
        Me.lblTestId.Size = New System.Drawing.Size(79, 14)
        Me.lblTestId.TabIndex = 10
        Me.lblTestId.Text = "رقم التحليل:"
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClear.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnClear.Location = New System.Drawing.Point(17, 367)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(137, 29)
        Me.btnClear.TabIndex = 10
        Me.btnClear.Text = "تفريغ الحقول"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnDelete
        '
        Me.btnDelete.BackColor = System.Drawing.Color.FromArgb(CType(CType(185, Byte), Integer), CType(CType(55, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.Location = New System.Drawing.Point(167, 367)
        Me.btnDelete.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(137, 29)
        Me.btnDelete.TabIndex = 9
        Me.btnDelete.Text = "حذف"
        Me.btnDelete.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(110, Byte), Integer))
        Me.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUpdate.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnUpdate.ForeColor = System.Drawing.Color.White
        Me.btnUpdate.Location = New System.Drawing.Point(17, 328)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(137, 29)
        Me.btnUpdate.TabIndex = 8
        Me.btnUpdate.Text = "تعديل"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnAdd
        '
        Me.btnAdd.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAdd.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.btnAdd.ForeColor = System.Drawing.Color.White
        Me.btnAdd.Location = New System.Drawing.Point(167, 328)
        Me.btnAdd.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(137, 29)
        Me.btnAdd.TabIndex = 7
        Me.btnAdd.Text = "إضافة تحليل"
        Me.btnAdd.UseVisualStyleBackColor = False
        '
        'grpList
        '
        Me.grpList.BackColor = System.Drawing.Color.White
        Me.grpList.Controls.Add(Me.cmbFilterCategory)
        Me.grpList.Controls.Add(Me.lblFilterCategory)
        Me.grpList.Controls.Add(Me.dgvTests)
        Me.grpList.Controls.Add(Me.txtSearch)
        Me.grpList.Controls.Add(Me.lblSearch)
        Me.grpList.Controls.Add(Me.Button1)
        Me.grpList.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.grpList.ForeColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(90, Byte), Integer), CType(CType(130, Byte), Integer))
        Me.grpList.Location = New System.Drawing.Point(353, 67)
        Me.grpList.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpList.Name = "grpList"
        Me.grpList.Padding = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.grpList.Size = New System.Drawing.Size(521, 427)
        Me.grpList.TabIndex = 2
        Me.grpList.TabStop = False
        Me.grpList.Text = "قائمة التحاليل المخبرية"
        '
        'cmbFilterCategory
        '
        Me.cmbFilterCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterCategory.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.cmbFilterCategory.ForeColor = System.Drawing.Color.Black
        Me.cmbFilterCategory.FormattingEnabled = True
        Me.cmbFilterCategory.Location = New System.Drawing.Point(15, 31)
        Me.cmbFilterCategory.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.cmbFilterCategory.Name = "cmbFilterCategory"
        Me.cmbFilterCategory.Size = New System.Drawing.Size(151, 22)
        Me.cmbFilterCategory.TabIndex = 2
        '
        'lblFilterCategory
        '
        Me.lblFilterCategory.AutoSize = True
        Me.lblFilterCategory.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblFilterCategory.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblFilterCategory.Location = New System.Drawing.Point(171, 34)
        Me.lblFilterCategory.Name = "lblFilterCategory"
        Me.lblFilterCategory.Size = New System.Drawing.Size(59, 14)
        Me.lblFilterCategory.TabIndex = 4
        Me.lblFilterCategory.Text = "التصنيف:"
        '
        'dgvTests
        '
        Me.dgvTests.AllowUserToAddRows = False
        Me.dgvTests.AllowUserToDeleteRows = False
        Me.dgvTests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTests.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(248, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer))
        Me.dgvTests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTests.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.dgvTests.Location = New System.Drawing.Point(15, 67)
        Me.dgvTests.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.dgvTests.MultiSelect = False
        Me.dgvTests.Name = "dgvTests"
        Me.dgvTests.ReadOnly = True
        Me.dgvTests.RowHeadersWidth = 35
        Me.dgvTests.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTests.Size = New System.Drawing.Size(490, 302)
        Me.dgvTests.TabIndex = 3
        '
        'txtSearch
        '
        Me.txtSearch.Font = New System.Drawing.Font("Tahoma", 9.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.txtSearch.ForeColor = System.Drawing.Color.Black
        Me.txtSearch.Location = New System.Drawing.Point(240, 31)
        Me.txtSearch.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.Size = New System.Drawing.Size(185, 23)
        Me.txtSearch.TabIndex = 1
        '
        'lblSearch
        '
        Me.lblSearch.AutoSize = True
        Me.lblSearch.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.lblSearch.ForeColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.lblSearch.Location = New System.Drawing.Point(430, 34)
        Me.lblSearch.Name = "lblSearch"
        Me.lblSearch.Size = New System.Drawing.Size(78, 14)
        Me.lblSearch.TabIndex = 0
        Me.lblSearch.Text = "بحث بالاسم:"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(178, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(65, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(15, 383)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(137, 29)
        Me.Button1.TabIndex = 10
        Me.Button1.Text = "عودة"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'frmTests
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(891, 509)
        Me.Controls.Add(Me.grpList)
        Me.Controls.Add(Me.grpForm)
        Me.Controls.Add(Me.pnlHeader)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Name = "frmTests"
        Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Me.RightToLeftLayout = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "إدارة أنواع التحاليل - منظومة مختبر التحليل الطبي"
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.grpForm.ResumeLayout(False)
        Me.grpForm.PerformLayout()
        Me.grpList.ResumeLayout(False)
        Me.grpList.PerformLayout()
        CType(Me.dgvTests, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents grpForm As GroupBox
    Friend WithEvents btnAddCategory As Button
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents lblPrice As Label
    Friend WithEvents txtRefMax As TextBox
    Friend WithEvents lblRefMax As Label
    Friend WithEvents txtRefMin As TextBox
    Friend WithEvents lblRefMin As Label
    Friend WithEvents txtUnit As TextBox
    Friend WithEvents lblUnit As Label
    Friend WithEvents txtTestName As TextBox
    Friend WithEvents lblTestName As Label
    Friend WithEvents cmbCategory As ComboBox
    Friend WithEvents lblCategory As Label
    Friend WithEvents txtTestId As TextBox
    Friend WithEvents lblTestId As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents btnDelete As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAdd As Button
    Friend WithEvents grpList As GroupBox
    Friend WithEvents cmbFilterCategory As ComboBox
    Friend WithEvents lblFilterCategory As Label
    Friend WithEvents dgvTests As DataGridView
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents lblSearch As Label
    Friend WithEvents Button1 As System.Windows.Forms.Button
End Class