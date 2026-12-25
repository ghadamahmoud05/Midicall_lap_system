Imports System.Data
Imports System.Data.SqlClient

Public Class frmPatients

    Private selectedPatientID As Integer = 0

    Private Sub frmPatients_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cmbGender.Items.Count = 0 Then
            cmbGender.Items.AddRange(New Object() {"ذكر", "أنثى"})
        End If
        LoadPatients()
        ClearFields()
    End Sub

    Private Sub LoadPatients(Optional keyword As String = "")
        Try
            Dim sql As String
            Dim dt As DataTable

            If String.IsNullOrWhiteSpace(keyword) Then
                sql = "SELECT PatientID, FullName, Gender, BirthDate, Phone, Address, CreatedAt " &
                      "FROM Patients ORDER BY PatientID DESC"
                dt = DbHelper.ExecuteQuery(sql)
            Else
                sql = "SELECT PatientID, FullName, Gender, BirthDate, Phone, Address, CreatedAt " &
                      "FROM Patients " &
                      "WHERE FullName LIKE @kw OR Phone LIKE @kw " &
                      "ORDER BY PatientID DESC"
                dt = DbHelper.ExecuteQuery(sql, New SqlParameter("@kw", "%" & keyword.Trim() & "%"))
            End If

            dgvPatients.DataSource = dt
            FormatPatientsGrid()

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل بيانات المرضى: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatPatientsGrid()
        If dgvPatients.Columns.Contains("PatientID") Then dgvPatients.Columns("PatientID").HeaderText = "الرقم"
        If dgvPatients.Columns.Contains("FullName") Then dgvPatients.Columns("FullName").HeaderText = "الاسم الكامل"
        If dgvPatients.Columns.Contains("Gender") Then dgvPatients.Columns("Gender").HeaderText = "الجنس"
        If dgvPatients.Columns.Contains("BirthDate") Then dgvPatients.Columns("BirthDate").HeaderText = "تاريخ الميلاد"
        If dgvPatients.Columns.Contains("Phone") Then dgvPatients.Columns("Phone").HeaderText = "الهاتف"
        If dgvPatients.Columns.Contains("Address") Then dgvPatients.Columns("Address").HeaderText = "العنوان"
        If dgvPatients.Columns.Contains("CreatedAt") Then dgvPatients.Columns("CreatedAt").HeaderText = "تاريخ الإضافة"
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        If String.IsNullOrWhiteSpace(txtFullName.Text) Then
            MessageBox.Show("يرجى إدخال اسم المريض.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim sql As String =
                "INSERT INTO Patients (FullName, Gender, BirthDate, Phone, Address) " &
                "VALUES (@FullName, @Gender, @BirthDate, @Phone, @Address)"

            DbHelper.ExecuteNonQuery(
                sql,
                New SqlParameter("@FullName", txtFullName.Text.Trim()),
                New SqlParameter("@Gender", If(cmbGender.SelectedItem Is Nothing, DBNull.Value, CObj(cmbGender.SelectedItem.ToString()))),
                New SqlParameter("@BirthDate", dtpBirthDate.Value.Date),
                New SqlParameter("@Phone", txtPhone.Text.Trim()),
                New SqlParameter("@Address", txtAddress.Text.Trim())
            )

            MessageBox.Show("تمت إضافة المريض بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPatients(txtSearch.Text)
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر إضافة المريض: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedPatientID = 0 Then
            MessageBox.Show("يرجى اختيار مريض من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If String.IsNullOrWhiteSpace(txtFullName.Text) Then
            MessageBox.Show("يرجى إدخال اسم المريض.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim sql As String =
                "UPDATE Patients " &
                "SET FullName = @FullName, Gender = @Gender, BirthDate = @BirthDate, Phone = @Phone, Address = @Address " &
                "WHERE PatientID = @PatientID"

            DbHelper.ExecuteNonQuery(
                sql,
                New SqlParameter("@FullName", txtFullName.Text.Trim()),
                New SqlParameter("@Gender", If(cmbGender.SelectedItem Is Nothing, DBNull.Value, CObj(cmbGender.SelectedItem.ToString()))),
                New SqlParameter("@BirthDate", dtpBirthDate.Value.Date),
                New SqlParameter("@Phone", txtPhone.Text.Trim()),
                New SqlParameter("@Address", txtAddress.Text.Trim()),
                New SqlParameter("@PatientID", selectedPatientID)
            )

            MessageBox.Show("تم تحديث بيانات المريض بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadPatients(txtSearch.Text)
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر تعديل بيانات المريض: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedPatientID = 0 Then
            MessageBox.Show("يرجى اختيار مريض من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            ' منع حذف مريض مرتبط بعينات مسجلة
            Dim sampleCountObj As Object = DbHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM Samples WHERE PatientID = @PatientID",
                New SqlParameter("@PatientID", selectedPatientID)
            )
            Dim sampleCount As Integer = Convert.ToInt32(sampleCountObj)

            If sampleCount > 0 Then
                MessageBox.Show("لا يمكن حذف هذا المريض لوجود عينات مسجلة باسمه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If MessageBox.Show("هل أنتِ متأكدة من حذف بيانات المريض؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                DbHelper.ExecuteNonQuery(
                    "DELETE FROM Patients WHERE PatientID = @PatientID",
                    New SqlParameter("@PatientID", selectedPatientID)
                )

                MessageBox.Show("تم حذف المريض بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadPatients(txtSearch.Text)
                ClearFields()
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر حذف المريض: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadPatients(txtSearch.Text)
    End Sub

    Private Sub btnResetSearch_Click(sender As Object, e As EventArgs) Handles btnResetSearch.Click
        txtSearch.Clear()
        LoadPatients()
    End Sub

    Private Sub dgvPatients_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvPatients.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvPatients.Rows(e.RowIndex)
        selectedPatientID = Convert.ToInt32(row.Cells("PatientID").Value)
        txtPatientId.Text = selectedPatientID.ToString()

        txtFullName.Text = If(row.Cells("FullName").Value Is Nothing, "", row.Cells("FullName").Value.ToString())

        Dim genderVal As String = If(row.Cells("Gender").Value Is Nothing, "", row.Cells("Gender").Value.ToString())
        If cmbGender.Items.Contains(genderVal) Then
            cmbGender.SelectedItem = genderVal
        Else
            cmbGender.SelectedIndex = -1
        End If

        If row.Cells("BirthDate").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("BirthDate").Value) Then
            dtpBirthDate.Value = Convert.ToDateTime(row.Cells("BirthDate").Value)
        End If

        txtPhone.Text = If(row.Cells("Phone").Value Is Nothing, "", row.Cells("Phone").Value.ToString())
        txtAddress.Text = If(row.Cells("Address").Value Is Nothing, "", row.Cells("Address").Value.ToString())
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub ClearFields()
        selectedPatientID = 0
        txtPatientId.Clear()
        txtFullName.Clear()
        cmbGender.SelectedIndex = -1
        dtpBirthDate.Value = Date.Today
        txtPhone.Clear()
        txtAddress.Clear()
        txtFullName.Focus()
    End Sub

End Class
