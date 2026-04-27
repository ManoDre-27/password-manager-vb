<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmLogin))
        Me.lblUtilizador = New System.Windows.Forms.Label()
        Me.lblSenha = New System.Windows.Forms.Label()
        Me.txtUtilizador = New System.Windows.Forms.TextBox()
        Me.txtSenha = New System.Windows.Forms.TextBox()
        Me.btnEntrar = New System.Windows.Forms.Button()
        Me.btnCancelar = New System.Windows.Forms.Button()
        Me.lblErro = New System.Windows.Forms.Label()
        Me.cbBaseDeDados = New System.Windows.Forms.ComboBox()
        Me.Lblbd = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblUtilizador
        '
        Me.lblUtilizador.AutoSize = True
        Me.lblUtilizador.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold)
        Me.lblUtilizador.Location = New System.Drawing.Point(118, 49)
        Me.lblUtilizador.Name = "lblUtilizador"
        Me.lblUtilizador.Size = New System.Drawing.Size(96, 24)
        Me.lblUtilizador.TabIndex = 0
        Me.lblUtilizador.Text = "Utilizador"
        '
        'lblSenha
        '
        Me.lblSenha.AutoSize = True
        Me.lblSenha.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSenha.Location = New System.Drawing.Point(128, 133)
        Me.lblSenha.Name = "lblSenha"
        Me.lblSenha.Size = New System.Drawing.Size(70, 24)
        Me.lblSenha.TabIndex = 1
        Me.lblSenha.Text = "Senha"
        '
        'txtUtilizador
        '
        Me.txtUtilizador.Location = New System.Drawing.Point(44, 90)
        Me.txtUtilizador.Name = "txtUtilizador"
        Me.txtUtilizador.Size = New System.Drawing.Size(230, 20)
        Me.txtUtilizador.TabIndex = 2
        '
        'txtSenha
        '
        Me.txtSenha.Location = New System.Drawing.Point(44, 179)
        Me.txtSenha.Name = "txtSenha"
        Me.txtSenha.Size = New System.Drawing.Size(230, 20)
        Me.txtSenha.TabIndex = 3
        Me.txtSenha.UseSystemPasswordChar = True
        '
        'btnEntrar
        '
        Me.btnEntrar.Location = New System.Drawing.Point(44, 353)
        Me.btnEntrar.Name = "btnEntrar"
        Me.btnEntrar.Size = New System.Drawing.Size(93, 33)
        Me.btnEntrar.TabIndex = 4
        Me.btnEntrar.Text = "Entrar"
        Me.btnEntrar.UseVisualStyleBackColor = True
        '
        'btnCancelar
        '
        Me.btnCancelar.Location = New System.Drawing.Point(184, 353)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New System.Drawing.Size(90, 33)
        Me.btnCancelar.TabIndex = 5
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.UseVisualStyleBackColor = True
        '
        'lblErro
        '
        Me.lblErro.AutoSize = True
        Me.lblErro.Font = New System.Drawing.Font("Microsoft New Tai Lue", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblErro.ForeColor = System.Drawing.Color.Red
        Me.lblErro.Location = New System.Drawing.Point(12, 9)
        Me.lblErro.Name = "lblErro"
        Me.lblErro.Size = New System.Drawing.Size(51, 20)
        Me.lblErro.TabIndex = 6
        Me.lblErro.Text = "Senha"
        Me.lblErro.Visible = False
        '
        'cbBaseDeDados
        '
        Me.cbBaseDeDados.FormattingEnabled = True
        Me.cbBaseDeDados.Location = New System.Drawing.Point(43, 277)
        Me.cbBaseDeDados.Name = "cbBaseDeDados"
        Me.cbBaseDeDados.Size = New System.Drawing.Size(240, 21)
        Me.cbBaseDeDados.TabIndex = 7
        '
        'Lblbd
        '
        Me.Lblbd.AutoSize = True
        Me.Lblbd.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Lblbd.Location = New System.Drawing.Point(89, 234)
        Me.Lblbd.Name = "Lblbd"
        Me.Lblbd.Size = New System.Drawing.Size(151, 24)
        Me.Lblbd.TabIndex = 8
        Me.Lblbd.Text = "Base de Dados"
        '
        'frmLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(326, 421)
        Me.Controls.Add(Me.Lblbd)
        Me.Controls.Add(Me.cbBaseDeDados)
        Me.Controls.Add(Me.lblErro)
        Me.Controls.Add(Me.btnCancelar)
        Me.Controls.Add(Me.btnEntrar)
        Me.Controls.Add(Me.txtSenha)
        Me.Controls.Add(Me.txtUtilizador)
        Me.Controls.Add(Me.lblSenha)
        Me.Controls.Add(Me.lblUtilizador)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Name = "frmLogin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Entrar"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblUtilizador As Label
    Friend WithEvents lblSenha As Label
    Friend WithEvents txtUtilizador As TextBox
    Friend WithEvents txtSenha As TextBox
    Friend WithEvents btnEntrar As Button
    Friend WithEvents btnCancelar As Button
    Friend WithEvents lblErro As Label
    Friend WithEvents cbBaseDeDados As ComboBox
    Friend WithEvents Lblbd As Label
End Class
