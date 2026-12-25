Imports System.Data
Imports System.Data.SqlClient

Public Class DbHelper
    ' الاتصال بقاعدة البيانات المحلية داخل Visual Studio
    Private Shared ReadOnly ConnStr As String =
    "Server=(localdb)\ProjectsV12;Database=LabDB;Integrated Security=True;"

    Public Shared Function ExecuteQuery(sql As String, ParamArray params() As SqlParameter) As DataTable
        Using con As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params)
                Dim dt As New DataTable()
                Using da As New SqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
                Return dt
            End Using
        End Using
    End Function

    Public Shared Function ExecuteNonQuery(sql As String, ParamArray params() As SqlParameter) As Integer
        Using con As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params)
                con.Open()
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Shared Function ExecuteScalar(sql As String, ParamArray params() As SqlParameter) As Object
        Using con As New SqlConnection(ConnStr)
            Using cmd As New SqlCommand(sql, con)
                If params IsNot Nothing Then cmd.Parameters.AddRange(params)
                con.Open()
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function
End Class