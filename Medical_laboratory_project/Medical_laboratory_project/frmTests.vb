Imports System.Data
Imports System.Data.SqlClient

Public Class frmTests

    Private selectedTestID As Integer = 0
    Private isLoadingCombos As Boolean = False

    Private Sub frmTests_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCategories()
        LoadTests()
        ClearFields()
    End Sub

    Private Sub LoadCategories(Optional selectCategoryId As Integer = 0)
        Try
            isLoadingCombos = True

            Dim dtCats As DataTable = DbHelper.ExecuteQuery(
                "SELECT CategoryID, CategoryName FROM TestCategories ORDER BY CategoryName"
            )

            ' تعبئة قائمة التصنيفات في نموذج الإدخال
            cmbCategory.DataSource = dtCats.Copy()
            cmbCategory.DisplayMember = "CategoryName"
            cmbCategory.ValueMember = "CategoryID"

            ' تعبئة قائمة الفلترة مع خيار "الكل"
            Dim dtFilter As DataTable = dtCats.Copy()
            Dim allRow As DataRow = dtFilter.NewRow()
            allRow("CategoryID") = 0
            allRow("CategoryName") = "الكل"
            dtFilter.Rows.InsertAt(allRow, 0)

            cmbFilterCategory.DataSource = dtFilter
            cmbFilterCategory.DisplayMember = "CategoryName"
            cmbFilterCategory.ValueMember = "CategoryID"
            cmbFilterCategory.SelectedValue = 0

            If selectCategoryId > 0 Then
                cmbCategory.SelectedValue = selectCategoryId
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل التصنيفات: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isLoadingCombos = False
        End Try
    End Sub

    Private Sub LoadTests()
        Try
            Dim sql As String =
                "SELECT t.TestID, t.CategoryID, c.CategoryName, t.TestName, t.Unit, t.RefMin, t.RefMax, t.Price " &
                "FROM Tests t " &
                "LEFT JOIN TestCategories c ON t.CategoryID = c.CategoryID " &
                "WHERE 1=1 "

            Dim params As New List(Of SqlParameter)()

            If Not String.IsNullOrWhiteSpace(txtSearch.Text) Then
                sql &= "AND t.TestName LIKE @kw "
                params.Add(New SqlParameter("@kw", "%" & txtSearch.Text.Trim() & "%"))
            End If

            Dim filterCatId As Integer = 0
            If cmbFilterCategory.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbFilterCategory.SelectedValue Is DataRowView Then
                Integer.TryParse(cmbFilterCategory.SelectedValue.ToString(), filterCatId)
            End If

            If filterCatId > 0 Then
                sql &= "AND t.CategoryID = @catId "
                params.Add(New SqlParameter("@catId", filterCatId))
            End If

            sql &= "ORDER BY t.TestID DESC"

            Dim dt As DataTable = DbHelper.ExecuteQuery(sql, params.ToArray())
            dgvTests.DataSource = dt
            FormatTestsGrid()

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل التحاليل: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatTestsGrid()
        If dgvTests.Columns.Contains("CategoryID") Then dgvTests.Columns("CategoryID").Visible = False
        If dgvTests.Columns.Contains("TestID") Then dgvTests.Columns("TestID").HeaderText = "الرقم"
        If dgvTests.Columns.Contains("CategoryName") Then dgvTests.Columns("CategoryName").HeaderText = "التصنيف"
        If dgvTests.Columns.Contains("TestName") Then dgvTests.Columns("TestName").HeaderText = "اسم التحليل"
        If dgvTests.Columns.Contains("Unit") Then dgvTests.Columns("Unit").HeaderText = "الوحدة"
        If dgvTests.Columns.Contains("RefMin") Then dgvTests.Columns("RefMin").HeaderText = "الحد الأدنى"
        If dgvTests.Columns.Contains("RefMax") Then dgvTests.Columns("RefMax").HeaderText = "الحد الأعلى"
        If dgvTests.Columns.Contains("Price") Then dgvTests.Columns("Price").HeaderText = "السعر"
    End Sub

    Private Sub btnAddCategory_Click(sender As Object, e As EventArgs) Handles btnAddCategory.Click
        Dim catName As String = InputBox("أدخلي اسم التصنيف الجديد (مثلاً: الهرمونات):", "إضافة تصنيف").Trim()
        If String.IsNullOrWhiteSpace(catName) Then Exit Sub

        Try
            Dim newIdObj As Object = DbHelper.ExecuteScalar(
                "INSERT INTO TestCategories (CategoryName) VALUES (@Name); SELECT SCOPE_IDENTITY();",
                New SqlParameter("@Name", catName)
            )
            Dim newId As Integer = Convert.ToInt32(newIdObj)

            MessageBox.Show("تمت إضافة التصنيف بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadCategories(newId)

        Catch ex As Exception
            MessageBox.Show("تعذر إضافة التصنيف: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim refMinVal As Decimal
        Dim refMaxVal As Decimal
        Dim priceVal As Decimal

        If Not ValidateTestInputs(refMinVal, refMaxVal, priceVal) Then Exit Sub

        Try
            Dim sql As String =
                "INSERT INTO Tests (CategoryID, TestName, Unit, RefMin, RefMax, Price) " &
                "VALUES (@CategoryID, @TestName, @Unit, @RefMin, @RefMax, @Price)"

            DbHelper.ExecuteNonQuery(
                sql,
                New SqlParameter("@CategoryID", Convert.ToInt32(cmbCategory.SelectedValue)),
                New SqlParameter("@TestName", txtTestName.Text.Trim()),
                New SqlParameter("@Unit", txtUnit.Text.Trim()),
                New SqlParameter("@RefMin", refMinVal),
                New SqlParameter("@RefMax", refMaxVal),
                New SqlParameter("@Price", priceVal)
            )

            MessageBox.Show("تمت إضافة التحليل بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadTests()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر إضافة التحليل: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If selectedTestID = 0 Then
            MessageBox.Show("يرجى اختيار تحليل من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim refMinVal As Decimal
        Dim refMaxVal As Decimal
        Dim priceVal As Decimal

        If Not ValidateTestInputs(refMinVal, refMaxVal, priceVal) Then Exit Sub

        Try
            Dim sql As String =
                "UPDATE Tests " &
                "SET CategoryID = @CategoryID, TestName = @TestName, Unit = @Unit, RefMin = @RefMin, RefMax = @RefMax, Price = @Price " &
                "WHERE TestID = @TestID"

            DbHelper.ExecuteNonQuery(
                sql,
                New SqlParameter("@CategoryID", Convert.ToInt32(cmbCategory.SelectedValue)),
                New SqlParameter("@TestName", txtTestName.Text.Trim()),
                New SqlParameter("@Unit", txtUnit.Text.Trim()),
                New SqlParameter("@RefMin", refMinVal),
                New SqlParameter("@RefMax", refMaxVal),
                New SqlParameter("@Price", priceVal),
                New SqlParameter("@TestID", selectedTestID)
            )

            MessageBox.Show("تم تحديث بيانات التحليل بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadTests()
            ClearFields()

        Catch ex As Exception
            MessageBox.Show("تعذر تعديل التحليل: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If selectedTestID = 0 Then
            MessageBox.Show("يرجى اختيار تحليل من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            ' منع حذف تحليل مستخدم في عينات سابقة
            Dim usedCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM SampleTests WHERE TestID = @TestID",
                    New SqlParameter("@TestID", selectedTestID)
                )
            )

            If usedCount > 0 Then
                MessageBox.Show("لا يمكن حذف هذا التحليل لأنه مرتبط بنتائج أو عينات مسجلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If MessageBox.Show("هل أنتِ متأكدة من حذف هذا التحليل؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
                DbHelper.ExecuteNonQuery(
                    "DELETE FROM Tests WHERE TestID = @TestID",
                    New SqlParameter("@TestID", selectedTestID)
                )

                MessageBox.Show("تم حذف التحليل بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadTests()
                ClearFields()
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر حذف التحليل: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidateTestInputs(ByRef refMinVal As Decimal, ByRef refMaxVal As Decimal, ByRef priceVal As Decimal) As Boolean
        If cmbCategory.SelectedValue Is Nothing Then
            MessageBox.Show("يرجى اختيار تصنيف التحليل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtTestName.Text) Then
            MessageBox.Show("يرجى إدخال اسم التحليل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If Not Decimal.TryParse(txtRefMin.Text.Trim(), refMinVal) OrElse Not Decimal.TryParse(txtRefMax.Text.Trim(), refMaxVal) Then
            MessageBox.Show("يرجى إدخال أرقام صحيحة للحد الأدنى والأعلى الطبيعي.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If refMinVal > refMaxVal Then
            MessageBox.Show("الحد الأدنى الطبيعي لا يمكن أن يكون أكبر من الحد الأعلى.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If Not Decimal.TryParse(txtPrice.Text.Trim(), priceVal) OrElse priceVal < 0D Then
            MessageBox.Show("يرجى إدخال سعر صحيح للتحليل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadTests()
    End Sub

    Private Sub cmbFilterCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterCategory.SelectedIndexChanged
        If isLoadingCombos Then Exit Sub
        LoadTests()
    End Sub

    Private Sub dgvTests_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTests.CellClick
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = dgvTests.Rows(e.RowIndex)
        selectedTestID = Convert.ToInt32(row.Cells("TestID").Value)
        txtTestId.Text = selectedTestID.ToString()

        If row.Cells("CategoryID").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("CategoryID").Value) Then
            cmbCategory.SelectedValue = Convert.ToInt32(row.Cells("CategoryID").Value)
        End If

        txtTestName.Text = If(row.Cells("TestName").Value Is Nothing, "", row.Cells("TestName").Value.ToString())
        txtUnit.Text = If(row.Cells("Unit").Value Is Nothing, "", row.Cells("Unit").Value.ToString())
        txtRefMin.Text = If(row.Cells("RefMin").Value Is Nothing, "", row.Cells("RefMin").Value.ToString())
        txtRefMax.Text = If(row.Cells("RefMax").Value Is Nothing, "", row.Cells("RefMax").Value.ToString())
        txtPrice.Text = If(row.Cells("Price").Value Is Nothing, "", row.Cells("Price").Value.ToString())
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub ClearFields()
        selectedTestID = 0
        txtTestId.Clear()
        txtTestName.Clear()
        txtUnit.Clear()
        txtRefMin.Clear()
        txtRefMax.Clear()
        txtPrice.Clear()
        If cmbCategory.Items.Count > 0 Then cmbCategory.SelectedIndex = 0
        txtTestName.Focus()
    End Sub

End Class
