Imports System.Data.Odbc

Public Class DatabaseManager
    Private Shared connectionString As String

    Public Shared Sub Initialize()
        Dim server = ConfigManager.LerConfig("Server")
        Dim database = ConfigManager.LerConfig("Database")
        Dim user = ConfigManager.LerConfig("User")
        Dim password = ConfigManager.LerConfig("Password")

        connectionString = $"Driver={{SQL Server}};Server={server};Database={database};UID={user};PWD={password}"
    End Sub

    Public Shared Function GetConnection() As OdbcConnection
        Return New OdbcConnection(connectionString)
    End Function

    Public Shared Function FazerLogin(user As String, pass As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM utilizador WHERE RTRIM(utilizador) = ? AND RTRIM(senha) = ?"

        Using conn As OdbcConnection = GetConnection()
            Try
                conn.Open()
                Using cmd As New OdbcCommand(query, conn)
                    cmd.Parameters.AddWithValue("@utilizador", user)
                    cmd.Parameters.AddWithValue("@senha", pass) ' Se usar senha encriptada, mudar para HashPassword(pass)

                    Return Convert.ToInt32(cmd.ExecuteScalar()) > 0
                End Using
            Catch ex As Exception
                MessageBox.Show("Erro ao conectar ao banco de dados: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function
End Class
