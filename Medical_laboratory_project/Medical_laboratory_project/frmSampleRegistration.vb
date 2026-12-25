Imports System.Data
Imports System.Data.SqlClient

Public Class frmSampleRegistration

    Private isLoadingCombos As Boolean = False
    Private selectedTestIds As New HashSet(Of Integer)()
    Private testPrices As New Dictionary(Of Integer, Decimal)()

    Private Sub frmSampleRegistration_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cmbSampleType.Items.Count = 0 Then
            cmbSampleType.Items.AddRange(New Object() {"دم (Blood)", "بول (Urine)", "براز (Stool)", "مسحة (Swab)", "أخرى"})
        End If
        dtpCollectedAt.Value = DateTime.Now

        LoadPatients()
        LoadCategories()
        LoadTests()
        ClearForm()
    End Sub

    Private Sub LoadPatients(Optional selectPatientId As Integer = 0)
        Try
            isLoadingCombos = True
            Dim dt As DataTable = DbHelper.ExecuteQuery(
                "SELECT PatientID, FullName, Gender, BirthDate, Phone " &
                "FROM Patients ORDER BY FullName"
            )

            cmbPatient.DataSource = dt
            cmbPatient.DisplayMember = "FullName"
            cmbPatient.ValueMember = "PatientID"
            cmbPatient.SelectedIndex = -1

            If selectPatientId > 0 Then
                cmbPatient.SelectedValue = selectPatientId
                UpdatePatientInfo()
            End If
        Catch ex As Exception
            MessageBox.Show("تعذر تحميل قائمة المرضى: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isLoadingCombos = False
        End Try
    End Sub

    Private Sub LoadCategories()
        Try
            isLoadingCombos = True
            Dim dt As DataTable = DbHelper.ExecuteQuery(
                "SELECT CategoryID, CategoryName FROM TestCategories ORDER BY CategoryName"
            )

            Dim allRow As DataRow = dt.NewRow()
            allRow("CategoryID") = 0
            allRow("CategoryName") = "الكل"
            dt.Rows.InsertAt(allRow, 0)

            cmbFilterCategory.DataSource = dt
            cmbFilterCategory.DisplayMember = "CategoryName"
            cmbFilterCategory.ValueMember = "CategoryID"
            cmbFilterCategory.SelectedValue = 0
        Catch ex As Exception
            MessageBox.Show("تعذر تحميل التصنيفات: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isLoadingCombos = False
        End Try
    End Sub

    Private Sub LoadTests()
        Try
            Dim sql As String = "SELECT TestID, TestName, Price FROM Tests WHERE 1=1 "
            Dim params As New List(Of SqlParameter)()

            Dim catId As Integer = 0
            If cmbFilterCategory.SelectedValue IsNot Nothing AndAlso Not TypeOf cmbFilterCategory.SelectedValue Is DataRowView Then
                Integer.TryParse(cmbFilterCategory.SelectedValue.ToString(), catId)
            End If

            If catId > 0 Then
                sql &= "AND CategoryID = @catId "
                params.Add(New SqlParameter("@catId", catId))
            End If

            sql &= "ORDER BY TestName"

            Dim dt As DataTable = DbHelper.ExecuteQuery(sql, params.ToArray())

            For Each row As DataRow In dt.Rows
                Dim id As Integer = Convert.ToInt32(row("TestID"))
                Dim price As Decimal = If(IsDBNull(row("Price")), 0D, Convert.ToDecimal(row("Price")))
                testPrices(id) = price
            Next

            clbTests.Items.Clear()
            For Each row As DataRow In dt.Rows
                Dim item As New TestItem With {
                    .TestID = Convert.ToInt32(row("TestID")),
                    .TestName = row("TestName").ToString(),
                    .Price = If(IsDBNull(row("Price")), 0D, Convert.ToDecimal(row("Price")))
                }
                Dim idx As Integer = clbTests.Items.Add(item)
                If selectedTestIds.Contains(item.TestID) Then
                    clbTests.SetItemChecked(idx, True)
                End If
            Next

            UpdateSummary()
        Catch ex As Exception
            MessageBox.Show("تعذر تحميل التحاليل: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub cmbPatient_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPatient.SelectedIndexChanged
        If isLoadingCombos Then Exit Sub
        UpdatePatientInfo()
    End Sub

    Private Sub UpdatePatientInfo()
        If cmbPatient.SelectedIndex < 0 OrElse Not TypeOf cmbPatient.SelectedItem Is DataRowView Then
            lblPatientInfo.Text = "بيانات المريض: اختر مريضاً من القائمة لعرض الجنس والعمر ورقم الهاتف"
            Exit Sub
        End If

        Dim drv As DataRowView = DirectCast(cmbPatient.SelectedItem, DataRowView)
        Dim gender As String = If(IsDBNull(drv("Gender")), "-", drv("Gender").ToString())
        Dim phone As String = If(IsDBNull(drv("Phone")), "-", drv("Phone").ToString())
        Dim ageText As String = "-"

        If Not IsDBNull(drv("BirthDate")) Then
            Dim bd As DateTime = Convert.ToDateTime(drv("BirthDate"))
            Dim age As Integer = DateTime.Today.Year - bd.Year
            If bd.Date > DateTime.Today.AddYears(-age) Then age -= 1
            ageText = age.ToString() & " سنة"
        End If

        lblPatientInfo.Text = "الجنس: " & gender & "  |  العمر: " & ageText & "  |  الهاتف: " & phone
    End Sub

    Private Sub cmbFilterCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterCategory.SelectedIndexChanged
        If isLoadingCombos Then Exit Sub
        LoadTests()
    End Sub

    Private Sub clbTests_ItemCheck(sender As Object, e As ItemCheckEventArgs) Handles clbTests.ItemCheck
        Dim item As TestItem = TryCast(clbTests.Items(e.Index), TestItem)
        If item Is Nothing Then Exit Sub

        Me.BeginInvoke(New Action(Sub()
                                      If clbTests.GetItemChecked(e.Index) Then
                                          selectedTestIds.Add(item.TestID)
                                      Else
                                          selectedTestIds.Remove(item.TestID)
                                      End If
                                      UpdateSummary()
                                  End Sub))
    End Sub

    Private Sub UpdateSummary()
        Dim total As Decimal = 0D
        For Each id As Integer In selectedTestIds
            If testPrices.ContainsKey(id) Then total += testPrices(id)
        Next

        lblSelectedCount.Text = "عدد التحاليل المختارة: " & selectedTestIds.Count.ToString()
        lblTotalPrice.Text = "إجمالي التكلفة: " & total.ToString("N2")
    End Sub

    Private Sub btnNewPatient_Click(sender As Object, e As EventArgs) Handles btnNewPatient.Click
        Using f As New frmPatients()
            f.ShowDialog()
        End Using
        LoadPatients()
    End Sub

    Private Sub btnSaveSample_Click(sender As Object, e As EventArgs) Handles btnSaveSample.Click
        If cmbPatient.SelectedValue Is Nothing OrElse cmbPatient.SelectedIndex < 0 Then
            MessageBox.Show("يرجى اختيار المريض أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If cmbSampleType.SelectedItem Is Nothing Then
            MessageBox.Show("يرجى اختيار نوع العينة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If selectedTestIds.Count = 0 Then
            MessageBox.Show("يرجى اختيار تحليل واحد على الأقل للعينة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Try
            Dim userId As Integer = frmLogin.CurrentUserID
            If userId <= 0 Then
                Dim fallbackObj As Object = DbHelper.ExecuteScalar("SELECT TOP 1 UserID FROM Users WHERE IsActive=1 ORDER BY UserID")
                If fallbackObj Is Nothing OrElse IsDBNull(fallbackObj) Then
                    MessageBox.Show("لا يوجد مستخدم فعّال لتسجيل العينة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
                userId = Convert.ToInt32(fallbackObj)
            End If

            Dim sampleIdObj As Object = DbHelper.ExecuteScalar(
                "INSERT INTO Samples (PatientID, SampleType, CollectedAt, Status, RegisteredBy, Notes) " &
                "VALUES (@PatientID, @SampleType, @CollectedAt, N'مسجلة', @RegisteredBy, @Notes); " &
                "SELECT SCOPE_IDENTITY();",
                New SqlParameter("@PatientID", Convert.ToInt32(cmbPatient.SelectedValue)),
                New SqlParameter("@SampleType", cmbSampleType.SelectedItem.ToString()),
                New SqlParameter("@CollectedAt", dtpCollectedAt.Value),
                New SqlParameter("@RegisteredBy", userId),
                New SqlParameter("@Notes", txtNotes.Text.Trim())
            )

            Dim sampleId As Integer = Convert.ToInt32(sampleIdObj)
            txtSampleId.Text = sampleId.ToString()

            For Each testId As Integer In selectedTestIds
                DbHelper.ExecuteNonQuery(
                    "INSERT INTO SampleTests (SampleID, TestID) VALUES (@SampleID, @TestID)",
                    New SqlParameter("@SampleID", sampleId),
                    New SqlParameter("@TestID", testId)
                )
            Next

            MessageBox.Show("تم تسجيل العينة بنجاح برقم: " & sampleId.ToString(), "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("تعذر حفظ العينة: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub ClearForm()
        txtSampleId.Clear()
        cmbPatient.SelectedIndex = -1
        lblPatientInfo.Text = "بيانات المريض: اختر مريضاً من القائمة لعرض الجنس والعمر ورقم الهاتف"
        cmbSampleType.SelectedIndex = -1
        dtpCollectedAt.Value = DateTime.Now
        txtNotes.Clear()
        selectedTestIds.Clear()

        For i As Integer = 0 To clbTests.Items.Count - 1
            clbTests.SetItemChecked(i, False)
        Next
        UpdateSummary()
    End Sub

    Private Class TestItem
        Public Property TestID As Integer
        Public Property TestName As String
        Public Property Price As Decimal

        Public Overrides Function ToString() As String
            Return TestName & " (" & Price.ToString("N2") & ")"
        End Function
    End Class

End Class
