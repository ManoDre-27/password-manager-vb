Public Class frmLoad
    Private Const IncrementValue As Integer = 10
    Private Const MaxProgress As Integer = 100

    Private Sub frmLoad_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Timer1.Interval = 200
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        If pbLoad.Value < MaxProgress Then
            pbLoad.Increment(IncrementValue)
            Select Case pbLoad.Value
                Case 10
                    lblStatus.Text = "A carregar módulos..."
                Case 30
                    lblStatus.Text = "A carregar base de dados..."
                Case 60
                    lblStatus.Text = "A verificar permissões..."
                Case 90
                    lblStatus.Text = "A iniciar o sistema..."
                Case MaxProgress
                    Timer1.Stop()
                    Me.Hide()
                    frmLogin.ShowDialog()
            End Select
        Else
            Timer1.Stop()
            Me.Hide()
            frmLogin.ShowDialog()
        End If
    End Sub
End Class