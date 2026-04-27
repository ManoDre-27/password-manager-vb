Imports System.Data.SqlClient
Imports System.Windows.Forms.DataVisualization.Charting

Public Class frmEstatisticas
    Private Sub frmEstatisticas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarEstatisticas()
        CarregarConfiguracoes()
    End Sub

    Dim server As String
    Dim database As String
    Dim uid As String
    Dim pwd As String
    Private Function CarregarConfiguracoes() As String
        server = ConfigManager.LerConfig("Server")
        database = ConfigManager.LerConfig("Database")
        uid = ConfigManager.LerConfig("User")
        pwd = ConfigManager.LerConfig("Password")
        Return $"Server={server};Database={database};User Id={uid};Password={pwd};"
    End Function
    Private Sub CarregarEstatisticas()
        Try
            Using connection As New SqlConnection(CarregarConfiguracoes())
                Dim query As String = "SELECT classifica, COUNT(*) AS total FROM dbo.passwords GROUP BY classifica"
                Using command As New SqlCommand(query, connection)
                    connection.Open()
                    Dim reader As SqlDataReader = command.ExecuteReader()
                    Dim dt As New DataTable()
                    dt.Load(reader)
                    Chart1.Series.Clear()
                    Dim series As New Series("Classificações") With {
    .ChartType = SeriesChartType.Pie ' Ou Column, Bar, etc.
}
                    For Each row As DataRow In dt.Rows
                        series.Points.AddXY(row("classifica"), row("total"))
                    Next
                    Chart1.Series.Add(series)
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Erro ao carregar estatísticas: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class