<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class aerolinea
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.LblTitulo = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GBdatos = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CBoxSi = New System.Windows.Forms.CheckBox()
        Me.TxtCedula = New System.Windows.Forms.TextBox()
        Me.TxtEdad = New System.Windows.Forms.TextBox()
        Me.TxtNombre = New System.Windows.Forms.TextBox()
        Me.LblCedula = New System.Windows.Forms.Label()
        Me.LblEdad = New System.Windows.Forms.Label()
        Me.LblNombre = New System.Windows.Forms.Label()
        Me.LblMensaje = New System.Windows.Forms.Label()
        Me.ComboBoxPaises = New System.Windows.Forms.ComboBox()
        Me.GBoxPaises = New System.Windows.Forms.GroupBox()
        Me.LblPais = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.InformacionDeViaje = New System.Windows.Forms.ListBox()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.BtnCalcular = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.LblResultado = New System.Windows.Forms.Label()
        Me.LblprecioBase = New System.Windows.Forms.Label()
        Me.Btnlimpiar = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.GBdatos.SuspendLayout()
        Me.GBoxPaises.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblTitulo
        '
        Me.LblTitulo.AutoSize = True
        Me.LblTitulo.Font = New System.Drawing.Font("Consolas", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.Location = New System.Drawing.Point(204, 8)
        Me.LblTitulo.Name = "LblTitulo"
        Me.LblTitulo.Size = New System.Drawing.Size(194, 28)
        Me.LblTitulo.TabIndex = 0
        Me.LblTitulo.Text = "Aerolinea Cans"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel1.Controls.Add(Me.LblTitulo)
        Me.Panel1.Location = New System.Drawing.Point(-3, 1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(674, 43)
        Me.Panel1.TabIndex = 1
        '
        'GBdatos
        '
        Me.GBdatos.Controls.Add(Me.Label1)
        Me.GBdatos.Controls.Add(Me.CBoxSi)
        Me.GBdatos.Controls.Add(Me.TxtCedula)
        Me.GBdatos.Controls.Add(Me.TxtEdad)
        Me.GBdatos.Controls.Add(Me.TxtNombre)
        Me.GBdatos.Controls.Add(Me.LblCedula)
        Me.GBdatos.Controls.Add(Me.LblEdad)
        Me.GBdatos.Controls.Add(Me.LblNombre)
        Me.GBdatos.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GBdatos.Location = New System.Drawing.Point(13, 78)
        Me.GBdatos.Name = "GBdatos"
        Me.GBdatos.Size = New System.Drawing.Size(303, 182)
        Me.GBdatos.TabIndex = 2
        Me.GBdatos.TabStop = False
        Me.GBdatos.Text = "Datos del cliente"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(48, 131)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(182, 15)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "¿Es un cliente frecuente?"
        '
        'CBoxSi
        '
        Me.CBoxSi.AutoSize = True
        Me.CBoxSi.Location = New System.Drawing.Point(70, 149)
        Me.CBoxSi.Name = "CBoxSi"
        Me.CBoxSi.Size = New System.Drawing.Size(40, 19)
        Me.CBoxSi.TabIndex = 6
        Me.CBoxSi.Text = "Si"
        Me.CBoxSi.UseVisualStyleBackColor = True
        '
        'TxtCedula
        '
        Me.TxtCedula.Location = New System.Drawing.Point(123, 90)
        Me.TxtCedula.Name = "TxtCedula"
        Me.TxtCedula.Size = New System.Drawing.Size(174, 23)
        Me.TxtCedula.TabIndex = 5
        '
        'TxtEdad
        '
        Me.TxtEdad.Location = New System.Drawing.Point(124, 56)
        Me.TxtEdad.Name = "TxtEdad"
        Me.TxtEdad.Size = New System.Drawing.Size(173, 23)
        Me.TxtEdad.TabIndex = 4
        '
        'TxtNombre
        '
        Me.TxtNombre.Location = New System.Drawing.Point(126, 23)
        Me.TxtNombre.Name = "TxtNombre"
        Me.TxtNombre.Size = New System.Drawing.Size(171, 23)
        Me.TxtNombre.TabIndex = 3
        '
        'LblCedula
        '
        Me.LblCedula.AutoSize = True
        Me.LblCedula.Location = New System.Drawing.Point(10, 90)
        Me.LblCedula.Name = "LblCedula"
        Me.LblCedula.Size = New System.Drawing.Size(49, 15)
        Me.LblCedula.TabIndex = 2
        Me.LblCedula.Text = "Cedula"
        '
        'LblEdad
        '
        Me.LblEdad.AutoSize = True
        Me.LblEdad.Location = New System.Drawing.Point(10, 56)
        Me.LblEdad.Name = "LblEdad"
        Me.LblEdad.Size = New System.Drawing.Size(35, 15)
        Me.LblEdad.TabIndex = 1
        Me.LblEdad.Text = "Edad"
        '
        'LblNombre
        '
        Me.LblNombre.AutoSize = True
        Me.LblNombre.Location = New System.Drawing.Point(7, 23)
        Me.LblNombre.Name = "LblNombre"
        Me.LblNombre.Size = New System.Drawing.Size(112, 15)
        Me.LblNombre.TabIndex = 0
        Me.LblNombre.Text = "Nombre Completo"
        '
        'LblMensaje
        '
        Me.LblMensaje.AutoSize = True
        Me.LblMensaje.Location = New System.Drawing.Point(13, 51)
        Me.LblMensaje.Name = "LblMensaje"
        Me.LblMensaje.Size = New System.Drawing.Size(39, 13)
        Me.LblMensaje.TabIndex = 3
        Me.LblMensaje.Text = "Label1"
        '
        'ComboBoxPaises
        '
        Me.ComboBoxPaises.FormattingEnabled = True
        Me.ComboBoxPaises.Location = New System.Drawing.Point(20, 42)
        Me.ComboBoxPaises.Name = "ComboBoxPaises"
        Me.ComboBoxPaises.Size = New System.Drawing.Size(238, 23)
        Me.ComboBoxPaises.TabIndex = 4
        '
        'GBoxPaises
        '
        Me.GBoxPaises.Controls.Add(Me.LblPais)
        Me.GBoxPaises.Controls.Add(Me.ComboBoxPaises)
        Me.GBoxPaises.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GBoxPaises.Location = New System.Drawing.Point(341, 86)
        Me.GBoxPaises.Name = "GBoxPaises"
        Me.GBoxPaises.Size = New System.Drawing.Size(279, 71)
        Me.GBoxPaises.TabIndex = 5
        Me.GBoxPaises.TabStop = False
        Me.GBoxPaises.Text = "Paises Destino"
        '
        'LblPais
        '
        Me.LblPais.AutoSize = True
        Me.LblPais.Location = New System.Drawing.Point(6, 19)
        Me.LblPais.Name = "LblPais"
        Me.LblPais.Size = New System.Drawing.Size(252, 15)
        Me.LblPais.TabIndex = 5
        Me.LblPais.Text = "Elija el pais de su proximo destino"
        '
        'PictureBox1
        '
        Me.PictureBox1.Location = New System.Drawing.Point(322, 163)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(313, 254)
        Me.PictureBox1.TabIndex = 6
        Me.PictureBox1.TabStop = False
        '
        'InformacionDeViaje
        '
        Me.InformacionDeViaje.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InformacionDeViaje.FormattingEnabled = True
        Me.InformacionDeViaje.ItemHeight = 14
        Me.InformacionDeViaje.Location = New System.Drawing.Point(13, 277)
        Me.InformacionDeViaje.Name = "InformacionDeViaje"
        Me.InformacionDeViaje.Size = New System.Drawing.Size(303, 158)
        Me.InformacionDeViaje.TabIndex = 7
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Font = New System.Drawing.Font("Consolas", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnGuardar.Location = New System.Drawing.Point(26, 441)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(75, 23)
        Me.BtnGuardar.TabIndex = 8
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = True
        '
        'BtnCalcular
        '
        Me.BtnCalcular.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCalcular.Location = New System.Drawing.Point(121, 441)
        Me.BtnCalcular.Name = "BtnCalcular"
        Me.BtnCalcular.Size = New System.Drawing.Size(75, 23)
        Me.BtnCalcular.TabIndex = 9
        Me.BtnCalcular.Text = "Calcular"
        Me.BtnCalcular.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Consolas", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(221, 441)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 10
        Me.Button1.Text = "Salir"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'LblResultado
        '
        Me.LblResultado.AutoSize = True
        Me.LblResultado.Location = New System.Drawing.Point(33, 470)
        Me.LblResultado.Name = "LblResultado"
        Me.LblResultado.Size = New System.Drawing.Size(39, 13)
        Me.LblResultado.TabIndex = 12
        Me.LblResultado.Text = "Label2"
        '
        'LblprecioBase
        '
        Me.LblprecioBase.AutoSize = True
        Me.LblprecioBase.Location = New System.Drawing.Point(335, 444)
        Me.LblprecioBase.Name = "LblprecioBase"
        Me.LblprecioBase.Size = New System.Drawing.Size(19, 13)
        Me.LblprecioBase.TabIndex = 13
        Me.LblprecioBase.Text = "La"
        '
        'Btnlimpiar
        '
        Me.Btnlimpiar.Location = New System.Drawing.Point(338, 422)
        Me.Btnlimpiar.Name = "Btnlimpiar"
        Me.Btnlimpiar.Size = New System.Drawing.Size(75, 23)
        Me.Btnlimpiar.TabIndex = 14
        Me.Btnlimpiar.Text = "Limpiar"
        Me.Btnlimpiar.UseVisualStyleBackColor = True
        '
        'aerolinea
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(653, 492)
        Me.Controls.Add(Me.Btnlimpiar)
        Me.Controls.Add(Me.LblprecioBase)
        Me.Controls.Add(Me.LblResultado)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.BtnCalcular)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.InformacionDeViaje)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.GBoxPaises)
        Me.Controls.Add(Me.LblMensaje)
        Me.Controls.Add(Me.GBdatos)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "aerolinea"
        Me.Text = "Aerolinea"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GBdatos.ResumeLayout(False)
        Me.GBdatos.PerformLayout()
        Me.GBoxPaises.ResumeLayout(False)
        Me.GBoxPaises.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents LblTitulo As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GBdatos As GroupBox
    Friend WithEvents LblEdad As Label
    Friend WithEvents LblNombre As Label
    Friend WithEvents LblMensaje As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents CBoxSi As CheckBox
    Friend WithEvents TxtCedula As TextBox
    Friend WithEvents TxtEdad As TextBox
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents LblCedula As Label
    Friend WithEvents ComboBoxPaises As ComboBox
    Friend WithEvents GBoxPaises As GroupBox
    Friend WithEvents LblPais As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents InformacionDeViaje As ListBox
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCalcular As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents LblResultado As Label
    Friend WithEvents LblprecioBase As Label
    Friend WithEvents Btnlimpiar As Button
End Class
