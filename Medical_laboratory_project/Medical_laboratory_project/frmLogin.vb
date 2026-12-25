Imports System.Data
Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class frmLogin

    ' متغيرات عامة لحفظ هوية المستخدم الحالي وصلاحيته
    Public Shared CurrentUserID As Integer = 0
    Public Shared CurrentUserName As String = ""
    Public Shared CurrentRole As String = ""

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim passwordHash As String = ComputeSha256(password)

            Dim sql As String =
                "SELECT UserID, FullName, Role " &
                "FROM Users " &
                "WHERE Username = @u AND PasswordHash = @p AND IsActive = 1"

            Dim dt As DataTable = DbHelper.ExecuteQuery(
                sql,
                New SqlParameter("@u", username),
                New SqlParameter("@p", passwordHash)
            )

            If dt.Rows.Count = 1 Then
                CurrentUserID = Convert.ToInt32(dt.Rows(0)("UserID"))
                CurrentUserName = dt.Rows(0)("FullName").ToString()
                CurrentRole = dt.Rows(0)("Role").ToString()

                txtPassword.Clear()

                Dim mainForm As New frmMain()
                mainForm.Show()
                Me.Hide()
            Else
                MessageBox.Show("بيانات الدخول غير صحيحة أو الحساب معطّل.", "فشل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر الاتصال بقاعدة البيانات: " & ex.Message, "خطأ اتصال", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtPassword.UseSystemPasswordChar = True
    End Sub

    Private Function ComputeSha256(input As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes() As Byte = sha256.ComputeHash(Encoding.UTF8.GetBytes(input))
            Dim sb As New StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function
End Class