Imports System.Data
Imports System.Data.SqlClient

Public Class frmResults

    Private isLoadingCombos As Boolean = False
    Private currentSampleId As Integer = 0
    Private currentSampleStatus As String = ""

    Private Sub frmResults_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If cmbStatusFilter.Items.Count = 0 Then
            cmbStatusFilter.Items.AddRange(New Object() {"الكل", "مسجلة", "قيد التحليل", "مكتملة", "معتمدة"})
        End If

        isLoadingCombos = True
        cmbStatusFilter.SelectedIndex = 0
        isLoadingCombos = False

        ' ضبط صلاحية زر الاعتماد حسب الدور
        If Not String.IsNullOrWhiteSpace(frmLogin.CurrentRole) Then
            btnApproveResults.Enabled = (frmLogin.CurrentRole = "Doctor" OrElse frmLogin.CurrentRole = "Admin")
        End If

        LoadSamples()
    End Sub

    Private Sub cmbStatusFilter_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbStatusFilter.SelectedIndexChanged
        If isLoadingCombos Then Exit Sub
        LoadSamples()
    End Sub

    Private Sub LoadSamples(Optional selectSampleId As Integer = 0)
        Try
            isLoadingCombos = True

            Dim sql As String =
                "SELECT s.SampleID, s.Status, s.SampleType, s.CollectedAt, p.FullName AS PatientName, p.Gender, " &
                "CAST(s.SampleID AS nvarchar(20)) + ' - ' + p.FullName + ' (' + s.Status + ')' AS DisplayText " &
                "FROM Samples s " &
                "INNER JOIN Patients p ON s.PatientID = p.PatientID " &
                "WHERE 1=1 "

            Dim params As New List(Of SqlParameter)()

            If cmbStatusFilter.SelectedItem IsNot Nothing AndAlso cmbStatusFilter.SelectedItem.ToString() <> "الكل" Then
                sql &= "AND s.Status = @Status "
                params.Add(New SqlParameter("@Status", cmbStatusFilter.SelectedItem.ToString()))
            End If

            sql &= "ORDER BY s.SampleID DESC"

            Dim dt As DataTable = DbHelper.ExecuteQuery(sql, params.ToArray())

            cmbSample.DataSource = dt
            cmbSample.DisplayMember = "DisplayText"
            cmbSample.ValueMember = "SampleID"

            If dt.Rows.Count > 0 Then
                If selectSampleId > 0 Then
                    cmbSample.SelectedValue = selectSampleId
                Else
                    cmbSample.SelectedIndex = 0
                End If
                LoadSampleDetailsAndResults()
            Else
                cmbSample.SelectedIndex = -1
                currentSampleId = 0
                currentSampleStatus = ""
                lblPatientDetails.Text = "المريض: --   |   الجنس: --   |   نوع العينة: --   |   تاريخ السحب: --"
                lblSampleStatus.Text = "حالة العينة: --"
                dgvResults.DataSource = Nothing
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل العينات: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isLoadingCombos = False
        End Try
    End Sub

    Private Sub btnLoadSample_Click(sender As Object, e As EventArgs) Handles btnLoadSample.Click
        LoadSampleDetailsAndResults()
    End Sub

    Private Sub cmbSample_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbSample.SelectedIndexChanged
        If isLoadingCombos Then Exit Sub
        LoadSampleDetailsAndResults()
    End Sub

    Private Sub LoadSampleDetailsAndResults()
        If cmbSample.SelectedValue Is Nothing OrElse Not TypeOf cmbSample.SelectedItem Is DataRowView Then
            Exit Sub
        End If

        Dim drv As DataRowView = DirectCast(cmbSample.SelectedItem, DataRowView)
        currentSampleId = Convert.ToInt32(drv("SampleID"))
        currentSampleStatus = If(IsDBNull(drv("Status")), "", drv("Status").ToString())

        Dim patientName As String = If(IsDBNull(drv("PatientName")), "--", drv("PatientName").ToString())
        Dim gender As String = If(IsDBNull(drv("Gender")), "--", drv("Gender").ToString())
        Dim sampleType As String = If(IsDBNull(drv("SampleType")), "--", drv("SampleType").ToString())
        Dim collectedAtText As String = "--"
        If Not IsDBNull(drv("CollectedAt")) Then
            collectedAtText = Convert.ToDateTime(drv("CollectedAt")).ToString("yyyy/MM/dd HH:mm")
        End If

        lblPatientDetails.Text = "المريض: " & patientName & "   |   الجنس: " & gender & "   |   نوع العينة: " & sampleType & "   |   تاريخ السحب: " & collectedAtText
        lblSampleStatus.Text = "حالة العينة: " & currentSampleStatus

        Try
            Dim sql As String =
                "SELECT st.SampleTestID, st.TestID, t.TestName, t.Unit, t.RefMin, t.RefMax, st.ResultValue, st.ResultFlag AS Flag " &
                "FROM SampleTests st " &
                "INNER JOIN Tests t ON st.TestID = t.TestID " &
                "WHERE st.SampleID = @SampleID " &
                "ORDER BY st.SampleTestID"

            Dim dt As DataTable = DbHelper.ExecuteQuery(sql, New SqlParameter("@SampleID", currentSampleId))
            dgvResults.DataSource = dt
            FormatResultsGrid()
            HighlightAbnormalRows()

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل تحاليل العينة: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub FormatResultsGrid()
        If dgvResults.Columns.Count = 0 Then Exit Sub

        If dgvResults.Columns.Contains("SampleTestID") Then dgvResults.Columns("SampleTestID").Visible = False
        If dgvResults.Columns.Contains("TestID") Then dgvResults.Columns("TestID").Visible = False

        If dgvResults.Columns.Contains("TestName") Then
            dgvResults.Columns("TestName").HeaderText = "اسم التحليل"
            dgvResults.Columns("TestName").ReadOnly = True
        End If
        If dgvResults.Columns.Contains("Unit") Then
            dgvResults.Columns("Unit").HeaderText = "الوحدة"
            dgvResults.Columns("Unit").ReadOnly = True
        End If
        If dgvResults.Columns.Contains("RefMin") Then
            dgvResults.Columns("RefMin").HeaderText = "الحد الأدنى"
            dgvResults.Columns("RefMin").ReadOnly = True
        End If
        If dgvResults.Columns.Contains("RefMax") Then
            dgvResults.Columns("RefMax").HeaderText = "الحد الأعلى"
            dgvResults.Columns("RefMax").ReadOnly = True
        End If
        If dgvResults.Columns.Contains("ResultValue") Then
            dgvResults.Columns("ResultValue").HeaderText = "النتيجة"
            dgvResults.Columns("ResultValue").ReadOnly = (currentSampleStatus = "معتمدة")
        End If
        If dgvResults.Columns.Contains("Flag") Then
            dgvResults.Columns("Flag").HeaderText = "المؤشر"
            dgvResults.Columns("Flag").ReadOnly = True
        End If
    End Sub

    Private Sub dgvResults_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles dgvResults.CellEndEdit
        If e.RowIndex < 0 Then Exit Sub
        UpdateRowFlag(dgvResults.Rows(e.RowIndex))
        HighlightAbnormalRows()
    End Sub

    Private Sub UpdateRowFlag(row As DataGridViewRow)
        Dim resultText As String = If(row.Cells("ResultValue").Value Is Nothing OrElse IsDBNull(row.Cells("ResultValue").Value), "", row.Cells("ResultValue").Value.ToString().Trim())
        If String.IsNullOrWhiteSpace(resultText) Then
            row.Cells("Flag").Value = DBNull.Value
            Exit Sub
        End If

        Dim val As Decimal
        If Not Decimal.TryParse(resultText, val) Then
            row.Cells("Flag").Value = "نصي"
            Exit Sub
        End If

        Dim hasMin As Boolean = Not IsDBNull(row.Cells("RefMin").Value) AndAlso row.Cells("RefMin").Value IsNot Nothing
        Dim hasMax As Boolean = Not IsDBNull(row.Cells("RefMax").Value) AndAlso row.Cells("RefMax").Value IsNot Nothing

        If hasMin AndAlso val < Convert.ToDecimal(row.Cells("RefMin").Value) Then
            row.Cells("Flag").Value = "منخفض (L)"
        ElseIf hasMax AndAlso val > Convert.ToDecimal(row.Cells("RefMax").Value) Then
            row.Cells("Flag").Value = "مرتفع (H)"
        Else
            row.Cells("Flag").Value = "طبيعي (N)"
        End If
    End Sub

    Private Sub HighlightAbnormalRows()
        For Each row As DataGridViewRow In dgvResults.Rows
            If row.IsNewRow Then Continue For
            Dim flagVal As String = If(row.Cells("Flag").Value Is Nothing OrElse IsDBNull(row.Cells("Flag").Value), "", row.Cells("Flag").Value.ToString())

            If flagVal.Contains("H") OrElse flagVal.Contains("L") Then
                row.DefaultCellStyle.BackColor = Drawing.Color.FromArgb(255, 232, 232)
                row.DefaultCellStyle.ForeColor = Drawing.Color.FromArgb(150, 20, 20)
            ElseIf flagVal.Contains("N") Then
                row.DefaultCellStyle.BackColor = Drawing.Color.FromArgb(236, 250, 242)
                row.DefaultCellStyle.ForeColor = Drawing.Color.FromArgb(20, 100, 60)
            Else
                row.DefaultCellStyle.BackColor = Drawing.Color.White
                row.DefaultCellStyle.ForeColor = Drawing.Color.Black
            End If
        Next
    End Sub

    Private Sub btnSaveResults_Click(sender As Object, e As EventArgs) Handles btnSaveResults.Click
        If currentSampleId = 0 OrElse dgvResults.Rows.Count = 0 Then
            MessageBox.Show("يرجى اختيار عينة تحتوي على تحاليل أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If currentSampleStatus = "معتمدة" Then
            MessageBox.Show("هذه العينة معتمدة ولا يمكن تعديل نتائجها.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            dgvResults.EndEdit()

            Dim anyResultEntered As Boolean = False
            Dim allResultsEntered As Boolean = True

            Dim userId As Integer = frmLogin.CurrentUserID
            If userId <= 0 Then
                Dim fallbackObj As Object = DbHelper.ExecuteScalar("SELECT TOP 1 UserID FROM Users WHERE IsActive=1 ORDER BY UserID")
                userId = If(fallbackObj Is Nothing OrElse IsDBNull(fallbackObj), 1, Convert.ToInt32(fallbackObj))
            End If

            For Each row As DataGridViewRow In dgvResults.Rows
                If row.IsNewRow Then Continue For
                UpdateRowFlag(row)

                Dim sampleTestId As Integer = Convert.ToInt32(row.Cells("SampleTestID").Value)
                Dim resObj As Object = row.Cells("ResultValue").Value
                Dim resStr As String = If(resObj Is Nothing OrElse IsDBNull(resObj), "", resObj.ToString().Trim())
                Dim flagObj As Object = row.Cells("Flag").Value

                If String.IsNullOrWhiteSpace(resStr) Then
                    allResultsEntered = False
                Else
                    anyResultEntered = True
                End If

                DbHelper.ExecuteNonQuery(
                    "UPDATE SampleTests SET ResultValue = @ResultValue, ResultFlag = @Flag, EnteredBy = @EnteredBy, EnteredAt = GETDATE() WHERE SampleTestID = @ID",
                    New SqlParameter("@ResultValue", If(String.IsNullOrWhiteSpace(resStr), CObj(DBNull.Value), CObj(resStr))),
                    New SqlParameter("@Flag", If(flagObj Is Nothing OrElse IsDBNull(flagObj), CObj(DBNull.Value), CObj(flagObj.ToString()))),
                    New SqlParameter("@EnteredBy", userId),
                    New SqlParameter("@ID", sampleTestId)
                )
            Next

            Dim newStatus As String = If(allResultsEntered, "مكتملة", If(anyResultEntered, "قيد التحليل", "مسجلة"))

            DbHelper.ExecuteNonQuery(
                "UPDATE Samples SET Status = @Status WHERE SampleID = @SampleID",
                New SqlParameter("@Status", newStatus),
                New SqlParameter("@SampleID", currentSampleId)
            )

            MessageBox.Show("تم حفظ النتائج وتحديث حالة العينة إلى: " & newStatus, "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSamples(currentSampleId)

        Catch ex As Exception
            MessageBox.Show("تعذر حفظ النتائج: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnApproveResults_Click(sender As Object, e As EventArgs) Handles btnApproveResults.Click
        If currentSampleId = 0 OrElse dgvResults.Rows.Count = 0 Then
            MessageBox.Show("يرجى اختيار عينة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        For Each row As DataGridViewRow In dgvResults.Rows
            If row.IsNewRow Then Continue For
            Dim resObj As Object = row.Cells("ResultValue").Value
            If resObj Is Nothing OrElse IsDBNull(resObj) OrElse String.IsNullOrWhiteSpace(resObj.ToString()) Then
                MessageBox.Show("لا يمكن اعتماد العينة قبل إدخال جميع النتائج.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        Next

        If MessageBox.Show("هل أنتِ متأكدة من اعتماد نتائج هذه العينة؟ لن يمكن تعديلها بعد الاعتماد.", "تأكيد الاعتماد", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Exit Sub
        End If

        Try
            Dim doctorId As Integer = frmLogin.CurrentUserID
            If doctorId <= 0 Then
                Dim fallbackObj As Object = DbHelper.ExecuteScalar("SELECT TOP 1 UserID FROM Users WHERE IsActive=1 ORDER BY UserID")
                doctorId = If(fallbackObj Is Nothing OrElse IsDBNull(fallbackObj), 1, Convert.ToInt32(fallbackObj))
            End If

            DbHelper.ExecuteNonQuery(
                "UPDATE SampleTests SET ApprovedBy = @ApprovedBy, ApprovedAt = GETDATE() WHERE SampleID = @SampleID",
                New SqlParameter("@ApprovedBy", doctorId),
                New SqlParameter("@SampleID", currentSampleId)
            )

            DbHelper.ExecuteNonQuery(
                "UPDATE Samples SET Status = N'معتمدة' WHERE SampleID = @SampleID",
                New SqlParameter("@SampleID", currentSampleId)
            )

            MessageBox.Show("تم اعتماد النتائج بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadSamples(currentSampleId)

        Catch ex As Exception
            MessageBox.Show("تعذر اعتماد النتائج: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnPrintReport_Click(sender As Object, e As EventArgs) Handles btnPrintReport.Click
        If currentSampleId = 0 Then
            MessageBox.Show("يرجى اختيار عينة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Using f As New frmReport()
            f.ShowDialog()
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

End Class
