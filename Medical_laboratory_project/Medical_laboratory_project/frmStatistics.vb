Imports System.Data
Imports System.Data.SqlClient
Imports System.Drawing

Public Class frmStatistics

    Private topTestsData As DataTable

    Private Sub frmStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dtpFromDate.Value = DateTime.Today.AddMonths(-1)
        dtpToDate.Value = DateTime.Today
        LoadStatistics()
    End Sub

    Private Sub dtpFromDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpFromDate.ValueChanged
        If dtpFromDate.Value.Date > dtpToDate.Value.Date Then
            dtpToDate.Value = dtpFromDate.Value
            Exit Sub
        End If
        LoadStatistics()
    End Sub

    Private Sub dtpToDate_ValueChanged(sender As Object, e As EventArgs) Handles dtpToDate.ValueChanged
        If dtpToDate.Value.Date < dtpFromDate.Value.Date Then
            dtpFromDate.Value = dtpToDate.Value
            Exit Sub
        End If
        LoadStatistics()
    End Sub

    Private Sub LoadStatistics()
        Try
            Dim fromDate As DateTime = dtpFromDate.Value.Date
            Dim toDate As DateTime = dtpToDate.Value.Date.AddDays(1).AddSeconds(-1)

            ' 1. إجمالي المرضى
            Dim patientsCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar("SELECT COUNT(*) FROM Patients")
            )

            ' 2. إجمالي العينات خلال الفترة
            Dim samplesCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Samples WHERE CollectedAt BETWEEN @FromDate AND @ToDate",
                    New SqlParameter("@FromDate", fromDate),
                    New SqlParameter("@ToDate", toDate)
                )
            )

            ' 3. العينات المعتمدة خلال الفترة
            Dim approvedCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Samples WHERE Status = N'معتمدة' AND CollectedAt BETWEEN @FromDate AND @ToDate",
                    New SqlParameter("@FromDate", fromDate),
                    New SqlParameter("@ToDate", toDate)
                )
            )

            ' 4. النتائج غير الطبيعية (مرتفع أو منخفض) خلال الفترة
            Dim abnormalCount As Integer = Convert.ToInt32(
                DbHelper.ExecuteScalar(
                    "SELECT COUNT(*) " &
                    "FROM SampleTests st " &
                    "INNER JOIN Samples s ON st.SampleID = s.SampleID " &
                    "WHERE s.CollectedAt BETWEEN @FromDate AND @ToDate " &
                    "AND (st.ResultFlag LIKE N'%H%' OR st.ResultFlag LIKE N'%L%' OR st.ResultFlag LIKE N'%مرتفع%' OR st.ResultFlag LIKE N'%منخفض%')",
                    New SqlParameter("@FromDate", fromDate),
                    New SqlParameter("@ToDate", toDate)
                )
            )

            lblKpi1Value.Text = patientsCount.ToString()
            lblKpi2Value.Text = samplesCount.ToString()
            lblKpi3Value.Text = approvedCount.ToString()
            lblKpi4Value.Text = abnormalCount.ToString()

            ' 5. أكثر التحاليل طلباً
            topTestsData = DbHelper.ExecuteQuery(
                "SELECT TOP 10 t.TestName AS [اسم التحليل], COUNT(st.SampleTestID) AS [عدد الطلبات] " &
                "FROM SampleTests st " &
                "INNER JOIN Tests t ON st.TestID = t.TestID " &
                "INNER JOIN Samples s ON st.SampleID = s.SampleID " &
                "WHERE s.CollectedAt BETWEEN @FromDate AND @ToDate " &
                "GROUP BY t.TestName " &
                "ORDER BY COUNT(st.SampleTestID) DESC",
                New SqlParameter("@FromDate", fromDate),
                New SqlParameter("@ToDate", toDate)
            )

            dgvStats.DataSource = topTestsData
            pnlChartContainer.Invalidate()

        Catch ex As Exception
            MessageBox.Show("تعذر تحميل الإحصائيات: " & ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub pnlChartContainer_Paint(sender As Object, e As PaintEventArgs) Handles pnlChartContainer.Paint
        If topTestsData Is Nothing OrElse topTestsData.Rows.Count = 0 Then
            lblChartHint.Visible = True
            lblChartHint.Text = "لا توجد بيانات كافية لعرض المخطط البياني"
            Exit Sub
        End If

        lblChartHint.Visible = False

        Dim g As Graphics = e.Graphics
        g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

        Dim rowsCount As Integer = Math.Min(topTestsData.Rows.Count, 6)
        Dim maxVal As Integer = 1

        For i As Integer = 0 To rowsCount - 1
            Dim v As Integer = Convert.ToInt32(topTestsData.Rows(i)("عدد الطلبات"))
            If v > maxVal Then maxVal = v
        Next

        Dim marginLeft As Integer = 16
        Dim marginRight As Integer = 16
        Dim marginTop As Integer = 28
        Dim marginBottom As Integer = 42
        Dim usableWidth As Integer = pnlChartContainer.ClientSize.Width - marginLeft - marginRight
        Dim usableHeight As Integer = pnlChartContainer.ClientSize.Height - marginTop - marginBottom

        If usableWidth <= 40 OrElse usableHeight <= 40 Then Exit Sub

        Dim barSlot As Single = CSng(usableWidth) / rowsCount
        Dim barWidth As Single = Math.Max(18.0F, barSlot * 0.55F)

        Using axisPen As New Pen(Color.FromArgb(180, 190, 200), 1.5F)
            g.DrawLine(axisPen, marginLeft, marginTop + usableHeight, marginLeft + usableWidth, marginTop + usableHeight)
        End Using

        Using barBrush As New SolidBrush(Color.FromArgb(18, 90, 130))
            Using textBrush As New SolidBrush(Color.FromArgb(45, 55, 65))
                Using labelFont As New Font("Tahoma", 8.0!, FontStyle.Regular)
                    Using valueFont As New Font("Tahoma", 8.5!, FontStyle.Bold)
                        Using sfCenter As New StringFormat()
                            sfCenter.Alignment = StringAlignment.Center

                            For i As Integer = 0 To rowsCount - 1
                                Dim testName As String = topTestsData.Rows(i)("اسم التحليل").ToString()
                                Dim countVal As Integer = Convert.ToInt32(topTestsData.Rows(i)("عدد الطلبات"))

                                Dim barHeight As Single = (CSng(countVal) / maxVal) * (usableHeight - 10)
                                Dim x As Single = marginLeft + (i * barSlot) + ((barSlot - barWidth) / 2.0F)
                                Dim y As Single = marginTop + usableHeight - barHeight

                                g.FillRectangle(barBrush, x, y, barWidth, barHeight)
                                g.DrawString(countVal.ToString(), valueFont, textBrush, x + (barWidth / 2.0F), y - 18, sfCenter)

                                Dim shortName As String = If(testName.Length > 10, testName.Substring(0, 10) & "..", testName)
                                g.DrawString(shortName, labelFont, textBrush, x + (barWidth / 2.0F), marginTop + usableHeight + 6, sfCenter)
                            Next
                        End Using
                    End Using
                End Using
            End Using
        End Using
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        Me.Close()
    End Sub

End Class
