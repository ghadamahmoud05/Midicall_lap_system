Imports System.Data
Imports System.Data.SqlClient
Imports System.Security.Cryptography
Imports System.Text

Public Class frmUsers

    Private selectedUserID As Integer = 0
    Private selectedIsActive As Boolean = True

    Private Sub frmUsers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cmbRole.Items.Count = 0 Then
            cmbRole.Items.AddRange(New Object() {"Admin", "Reception", "Technician", "Doctor"})
        End If
        LoadUsers()
        ClearFields()
    End Sub

    Private Sub LoadUsers(Optional keyword As String = "")
        Try
            Dim sql As String
            Dim dt As DataTable

            If String.IsNullOrWhiteSpace(keyword) Then
                sql = "SELECT UserID, FullName, Username, Role, IsActive, CreatedAt " &
                      "FROM Users ORDER BY UserID DESC"
                dt = DbHelper.ExecuteQuery(sql)
            Else
                sql = "SELECT UserID, FullName, Username, Role, IsActive, CreatedAt " &
                      "FROM Users " &
                      "WHERE FullName LIKE @kw OR Username LIKE @kw OR Role LIKE @kw " &
                      "ORDER BY UserID DESC"
                dt = DbHelper.ExecuteQuery(sql, New SqlParameter("@kw", "%" & keyword.Trim() & "%"))
            End If

            dgvUsers.DataSource = dt
            FormatUsersGrid()

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل المستخدمين: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatUsersGrid()
        If dgvUsers.Columns.Contains("UserID") Then dgvUsers.Columns("UserID").HeaderText = "الرقم"
        If dgvUsers.Columns.Contains("FullName") Then dgvUsers.Columns("FullName").HeaderText = "الاسم الكامل"
        If dgvUsers.Columns.Contains("Username") Then dgvUsers.Columns("Username").HeaderText = "اسم المستخدم"
        If dgvUsers.Columns.Contains("Role") Then dgvUsers.Columns("Role").HeaderText = "الدور"
        If dgvUsers.Columns.Contains("IsActive") Then dgvUsers.Columns("IsActive").HeaderText = "نشط"
        If dgvUsers.Columns.Contains("CreatedAt") Then dgvUsers.Columns("CreatedAt").HeaderText = "تاريخ الإنشاء"
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim fullName As String = txtFullName.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If String.IsNullOrWhiteSpace(fullName) OrElse String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrWhiteSpace(password) Then
            MessageBox.Show("يرجى إدخال الاسم الكامل، اسم المستخدم، وكلمة المرور.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If cmbRole.SelectedItem Is Nothing Then
            MessageBox.Show("يرجى اختيار دور المستخدم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim existsCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Username = @Username",
                    New SqlParameter("@Username", username)
                )
            )

            If existsCount > 0 Then
                MessageBox.Show("اسم المستخدم مستخدم مسبقاً، يرجى اختيار اسم آخر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim passwordHash As String = ComputeSha256(password)

            Dim sql As String =
                "INSERT INTO Users (FullName, Username, PasswordHash, Role, IsActive) " &
                "VALUES (@FullName, @Username, @PasswordHash, @Role, @IsActive)"

            DbHelper.ExecuteNonQuery(
                sql,
                New SqlParameter("@FullName", fullName),
                New SqlParameter("@Username", username),
                New SqlParameter("@PasswordHash", passwordHash),
                New SqlParameter("@Role", cmbRole.SelectedItem.ToString()),
                New SqlParameter("@IsActive", If(chkIsActive.Checked, 1, 0))
            )

            MessageBox.Show("تمت إضافة المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers(txtSearch.Text)
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر إضافة المستخدم: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedUserID = 0 Then
            MessageBox.Show("يرجى اختيار مستخدم من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim fullName As String = txtFullName.Text.Trim()
        Dim username As String = txtUsername.Text.Trim()

        If String.IsNullOrWhiteSpace(fullName) OrElse String.IsNullOrWhiteSpace(username) Then
            MessageBox.Show("يرجى إدخال الاسم الكامل واسم المستخدم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If cmbRole.SelectedItem Is Nothing Then
            MessageBox.Show("يرجى اختيار دور المستخدم.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim existsCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Users WHERE Username = @Username AND UserID <> @UserID",
                    New SqlParameter("@Username", username),
                    New SqlParameter("@UserID", selectedUserID)
                )
            )

            If existsCount > 0 Then
                MessageBox.Show("اسم المستخدم مستخدم مسبقاً لحساب آخر.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim sql As String
            Dim params As New List(Of SqlParameter)()

            If Not String.IsNullOrWhiteSpace(txtPassword.Text) Then
                sql = "UPDATE Users SET FullName = @FullName, Username = @Username, PasswordHash = @PasswordHash, Role = @Role, IsActive = @IsActive WHERE UserID = @UserID"
                params.Add(New SqlParameter("@FullName", fullName))
                params.Add(New SqlParameter("@Username", username))
                params.Add(New SqlParameter("@PasswordHash", ComputeSha256(txtPassword.Text)))
                params.Add(New SqlParameter("@Role", cmbRole.SelectedItem.ToString()))
                params.Add(New SqlParameter("@IsActive", If(chkIsActive.Checked, 1, 0)))
                params.Add(New SqlParameter("@UserID", selectedUserID))
            Else
                sql = "UPDATE Users SET FullName = @FullName, Username = @Username, Role = @Role, IsActive = @IsActive WHERE UserID = @UserID"
                params.Add(New SqlParameter("@FullName", fullName))
                params.Add(New SqlParameter("@Username", username))
                params.Add(New SqlParameter("@Role", cmbRole.SelectedItem.ToString()))
                params.Add(New SqlParameter("@IsActive", If(chkIsActive.Checked, 1, 0)))
                params.Add(New SqlParameter("@UserID", selectedUserID))
            End If

            DbHelper.ExecuteNonQuery(sql, params.ToArray())

            MessageBox.Show("تم تحديث بيانات المستخدم بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers(txtSearch.Text)
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر تحديث بيانات المستخدم: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnToggleActive_Click(sender As Object, e As EventArgs) Handles btnToggleActive.Click
        If selectedUserID = 0 Then
            MessageBox.Show("يرجى اختيار مستخدم من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If selectedUserID = frmLogin.CurrentUserID AndAlso selectedIsActive Then
            MessageBox.Show("لا يمكنك تعطيل حسابكِ الحالي أثناء تسجيل الدخول.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim newStatus As Integer = If(selectedIsActive, 0, 1)

            DbHelper.ExecuteNonQuery(
                "UPDATE Users SET IsActive = @IsActive WHERE UserID = @UserID",
                New SqlParameter("@IsActive", newStatus),
                New SqlParameter("@UserID", selectedUserID)
            )

            Dim msg As String = If(newStatus = 1, "تم تفعيل الحساب بنجاح.", "تم تعطيل الحساب بنجاح.")
            MessageBox.Show(msg, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadUsers(txtSearch.Text)
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر تغيير حالة الحساب: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadUsers(txtSearch.Text)
    End Sub

    Private Sub dgvUsers_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUsers.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvUsers.Rows(e.RowIndex)
        selectedUserID = Convert.ToInt32(row.Cells("UserID").Value)
        txtUserId.Text = selectedUserID.ToString()

        txtFullName.Text = If(row.Cells("FullName").Value Is Nothing, "", row.Cells("FullName").Value.ToString())
        txtUsername.Text = If(row.Cells("Username").Value Is Nothing, "", row.Cells("Username").Value.ToString())
        txtPassword.Clear()

        Dim roleVal As String = If(row.Cells("Role").Value Is Nothing, "", row.Cells("Role").Value.ToString())
        If cmbRole.Items.Contains(roleVal) Then
            cmbRole.SelectedItem = roleVal
        Else
            cmbRole.SelectedIndex = -1
        End If

        If row.Cells("IsActive").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("IsActive").Value) Then
            selectedIsActive = Convert.ToBoolean(row.Cells("IsActive").Value)
        Else
            selectedIsActive = True
        End If
        chkIsActive.Checked = selectedIsActive
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub ClearFields()
        selectedUserID = 0
        selectedIsActive = True
        txtUserId.Clear()
        txtFullName.Clear()
        txtUsername.Clear()
        txtPassword.Clear()
        cmbRole.SelectedIndex = -1
        chkIsActive.Checked = True
        txtFullName.Focus()
    End Sub

    Private Function ComputeSha256(input As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            Dim bytes() As Byte = sha256.ComputeHash(Encoding.UTF8.GetBytes(input))
            Dim sb As New System.Text.StringBuilder()
            For Each b As Byte In bytes
                sb.Append(b.ToString("x2"))
            Next
            Return sb.ToString()
        End Using
    End Function

End Class
