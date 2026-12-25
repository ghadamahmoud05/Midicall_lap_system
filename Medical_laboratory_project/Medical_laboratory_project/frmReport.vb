Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Drawing.Printing

Public Class frmReport

    Private isLoadingCombos As Boolean = False
    Private rtbPreview As RichTextBox
    Private WithEvents printDoc As New PrintDocument()
    Private reportText As String = ""

    Private Sub frmReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupPreviewControl()
        LoadPatients()
    End Sub

    Private Sub SetupPreviewControl()
        pnlReportContainer.Controls.Clear()

        rtbPreview = New RichTextBox()
        rtbPreview.Dock = DockStyle.Fill
        rtbPreview.ReadOnly = True
        rtbPreview.BackColor = Color.White
        rtbPreview.ForeColor = Color.FromArgb(30, 40, 50)
        rtbPreview.Font = New Font("Tahoma", 10.0!, FontStyle.Regular)
        rtbPreview.RightToLeft = RightToLeft.Yes
        rtbPreview.BorderStyle = BorderStyle.None
        rtbPreview.Text = "اختر المريض والعينة ثم اضغط (عرض التقرير) لمعاينة النتائج قبل الطباعة."

        pnlReportContainer.Controls.Add(rtbPreview)
    End Sub

    Private Sub LoadPatients()
        Try
            isLoadingCombos = True
            Dim dt As DataTable = DbHelper.ExecuteQuery(
                "SELECT DISTINCT p.PatientID, p.FullName " &
                "FROM Patients p " &
                "INNER JOIN Samples s ON p.PatientID = s.PatientID " &
                "ORDER BY p.FullName"
            )

            cmbPatient.DataSource = dt
            cmbPatient.DisplayMember = "FullName"
            cmbPatient.ValueMember = "PatientID"

            If dt.Rows.Count > 0 Then
                cmbPatient.SelectedIndex = 0
                LoadSamplesForPatient(Convert.ToInt32(dt.Rows(0)("PatientID")))
            Else
                cmbPatient.SelectedIndex = -1
                cmbSample.DataSource = Nothing
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل قائمة المرضى: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isLoadingCombos = False
        End Try
    End Sub

    Private Sub cmbPatient_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbPatient.SelectedIndexChanged
        If isLoadingCombos Then Exit Sub
        If cmbPatient.SelectedValue Is Nothing OrElse Not TypeOf cmbPatient.SelectedItem Is DataRowView Then Exit Sub

        Dim patientId As Integer = Convert.ToInt32(DirectCast(cmbPatient.SelectedItem, DataRowView)("PatientID"))
        LoadSamplesForPatient(patientId)
    End Sub

    Private Sub LoadSamplesForPatient(patientId As Integer)
        Try
            isLoadingCombos = True
            Dim dt As DataTable = DbHelper.ExecuteQuery(
                "SELECT SampleID, " &
                "CAST(SampleID AS nvarchar(20)) + ' - ' + SampleType + ' (' + Status + ')' AS DisplayText " &
                "FROM Samples " &
                "WHERE PatientID = @PatientID " &
                "ORDER BY SampleID DESC",
                New SqlParameter("@PatientID", patientId)
            )

            cmbSample.DataSource = dt
            cmbSample.DisplayMember = "DisplayText"
            cmbSample.ValueMember = "SampleID"

            If dt.Rows.Count > 0 Then
                cmbSample.SelectedIndex = 0
            Else
                cmbSample.SelectedIndex = -1
            End If

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل عينات المريض: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            isLoadingCombos = False
        End Try
    End Sub

    Private Sub btnPreviewReport_Click(sender As Object, e As EventArgs) Handles btnPreviewReport.Click
        If Not BuildReportText() Then Exit Sub

        rtbPreview.Text = reportText

        Using previewDlg As New PrintPreviewDialog()
            previewDlg.Document = printDoc
            previewDlg.WindowState = FormWindowState.Maximized
            previewDlg.ShowDialog()
        End Using
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If Not BuildReportText() Then Exit Sub

        rtbPreview.Text = reportText

        Using printDlg As New PrintDialog()
            printDlg.Document = printDoc
            If printDlg.ShowDialog() = DialogResult.OK Then
                printDoc.Print()
            End If
        End Using
    End Sub

    Private Function BuildReportText() As Boolean
        If cmbSample.SelectedValue Is Nothing OrElse Not TypeOf cmbSample.SelectedItem Is DataRowView Then
            MessageBox.Show("يرجى اختيار المريض والعينة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim sampleId As Integer = Convert.ToInt32(DirectCast(cmbSample.SelectedItem, DataRowView)("SampleID"))

        Try
            Dim dtSample As DataTable = DbHelper.ExecuteQuery(
                "SELECT s.SampleID, s.SampleType, s.CollectedAt, s.Status, s.Notes, " &
                "p.FullName, p.Gender, p.BirthDate, p.Phone, " &
                "(SELECT MAX(st.ApprovedAt) FROM SampleTests st WHERE st.SampleID = s.SampleID) AS ApprovedAt " &
                "FROM Samples s " &
                "INNER JOIN Patients p ON s.PatientID = p.PatientID " &
                "WHERE s.SampleID = @SampleID",
                New SqlParameter("@SampleID", sampleId)
            )

            If dtSample.Rows.Count = 0 Then
                MessageBox.Show("لم يتم العثور على بيانات العينة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return False
            End If

            Dim sRow As DataRow = dtSample.Rows(0)
            Dim collectedText As String = If(IsDBNull(sRow("CollectedAt")), "-", Convert.ToDateTime(sRow("CollectedAt")).ToString("yyyy/MM/dd HH:mm"))
            Dim approvedText As String = If(IsDBNull(sRow("ApprovedAt")), "لم يتم الاعتماد بعد", Convert.ToDateTime(sRow("ApprovedAt")).ToString("yyyy/MM/dd HH:mm"))
            Dim genderText As String = If(IsDBNull(sRow("Gender")), "-", sRow("Gender").ToString())
            Dim phoneText As String = If(IsDBNull(sRow("Phone")), "-", sRow("Phone").ToString())

            Dim dtTests As DataTable = DbHelper.ExecuteQuery(
                "SELECT t.TestName, t.Unit, t.RefMin, t.RefMax, st.ResultValue, st.ResultFlag AS Flag " &
                "FROM SampleTests st " &
                "INNER JOIN Tests t ON st.TestID = t.TestID " &
                "WHERE st.SampleID = @SampleID " &
                "ORDER BY st.SampleTestID",
                New SqlParameter("@SampleID", sampleId)
            )

            Dim sb As New System.Text.StringBuilder()
            sb.AppendLine("============================================================")
            sb.AppendLine("               منظومة مختبر التحليل الطبي")
            sb.AppendLine("                 تقرير نتائج التحاليل المخبرية")
            sb.AppendLine("============================================================")
            sb.AppendLine("اسم المريض : " & sRow("FullName").ToString() & "    |    الجنس : " & genderText)
            sb.AppendLine("رقم الهاتف : " & phoneText & "      |    رقم العينة : " & sampleId.ToString())
            sb.AppendLine("نوع العينة : " & sRow("SampleType").ToString() & "    |    الحالة : " & sRow("Status").ToString())
            sb.AppendLine("تاريخ السحب: " & collectedText)
            sb.AppendLine("تاريخ الاعتماد: " & approvedText)
            sb.AppendLine("------------------------------------------------------------")
            sb.AppendLine("التحليل                 | النتيجة | الوحدة | المدى المرجعي | المؤشر")
            sb.AppendLine("------------------------------------------------------------")

            For Each r As DataRow In dtTests.Rows
                Dim tName As String = r("TestName").ToString()
                Dim resVal As String = If(IsDBNull(r("ResultValue")), "-", r("ResultValue").ToString())
                Dim unitVal As String = If(IsDBNull(r("Unit")), "-", r("Unit").ToString())
                Dim minVal As String = If(IsDBNull(r("RefMin")), "-", r("RefMin").ToString())
                Dim maxVal As String = If(IsDBNull(r("RefMax")), "-", r("RefMax").ToString())
                Dim flagVal As String = If(IsDBNull(r("Flag")), "-", r("Flag").ToString())

                sb.AppendLine(tName & "  |  " & resVal & "  |  " & unitVal & "  |  " & minVal & " - " & maxVal & "  |  " & flagVal)
            Next

            sb.AppendLine("------------------------------------------------------------")
            If Not IsDBNull(sRow("Notes")) AndAlso Not String.IsNullOrWhiteSpace(sRow("Notes").ToString()) Then
                sb.AppendLine("ملاحظات: " & sRow("Notes").ToString())
            End If
            sb.AppendLine("تاريخ الطباعة: " & DateTime.Now.ToString("yyyy/MM/dd HH:mm"))
            sb.AppendLine("============================================================")

            reportText = sb.ToString()
            Return True

        Catch ex As Exception
            MessageBox.Show("تعذر تجهيز التقرير: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Sub printDoc_PrintPage(sender As Object, e As PrintPageEventArgs) Handles printDoc.PrintPage
        Using font As New Font("Tahoma", 10.5!, FontStyle.Regular)
            Using format As New StringFormat()
                format.FormatFlags = StringFormatFlags.DirectionRightToLeft

                Dim rect As New RectangleF(
                    e.MarginBounds.Left,
                    e.MarginBounds.Top,
                    e.MarginBounds.Width,
                    e.MarginBounds.Height
                )

                e.Graphics.DrawString(reportText, font, Brushes.Black, rect, format)
            End Using
        End Using
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

End Class
