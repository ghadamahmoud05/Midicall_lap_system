Public Class frmMain

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Not String.IsNullOrWhiteSpace(frmLogin.CurrentUserName) Then
            lblWelcome.Text = "مرحباً: " & frmLogin.CurrentUserName & " | الدور: " & frmLogin.CurrentRole & " — لوحة التحكم الرئيسية لمنظومة المختبر"
        End If
        ApplyPermissions()
    End Sub

    Private Sub ApplyPermissions()
        ' تعطيل جميع أزرار العمل أولاً (نترك btnLogout مفعلاً دائماً)
        btnPatients.Enabled = False
        btnTests.Enabled = False
        btnSampleReg.Enabled = False
        btnResults.Enabled = False
        btnReports.Enabled = False
        btnStatistics.Enabled = False
        btnUsers.Enabled = False

        Select Case frmLogin.CurrentRole
            Case "Admin"
                btnUsers.Enabled = True
                btnTests.Enabled = True
                btnStatistics.Enabled = True
                btnReports.Enabled = True

            Case "Reception"
                btnPatients.Enabled = True
                btnSampleReg.Enabled = True
                btnReports.Enabled = True

            Case "Technician"
                btnResults.Enabled = True

            Case "Doctor"
                btnResults.Enabled = True
                btnReports.Enabled = True
                btnStatistics.Enabled = True
        End Select
    End Sub

    Private Sub btnPatients_Click(sender As Object, e As EventArgs) Handles btnPatients.Click
        lblPageTitle.Text = "إدارة المرضى"
        frmPatients.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnTests_Click(sender As Object, e As EventArgs) Handles btnTests.Click
        lblPageTitle.Text = "إدارة التحاليل"
        frmTests.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnSampleReg_Click(sender As Object, e As EventArgs) Handles btnSampleReg.Click
        lblPageTitle.Text = "تسجيل عينة جديدة"
        frmSampleRegistration.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnResults_Click(sender As Object, e As EventArgs) Handles btnResults.Click
        lblPageTitle.Text = "إدخال واعتماد النتائج"
        frmResults.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        lblPageTitle.Text = "طباعة التقارير"
        frmReport.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click
        lblPageTitle.Text = "الإحصائيات"
        frmStatistics.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnUsers_Click(sender As Object, e As EventArgs) Handles btnUsers.Click
        lblPageTitle.Text = "إدارة المستخدمين"
        frmUsers.ShowDialog()
        lblPageTitle.Text = "الشاشة الرئيسية"
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        frmLogin.CurrentUserID = 0
        frmLogin.CurrentUserName = ""
        frmLogin.CurrentRole = ""

        Dim loginForm As New frmLogin()
        loginForm.Show()
        Me.Close()
    End Sub

End Class
