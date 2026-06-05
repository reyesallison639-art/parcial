Public Class aerolinea

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "✈  Sistema de Reservas — AeroVuelos"
        Me.BackColor = Color.FromArgb(240, 245, 255)

        For i As Integer = 0 To destinoNombres.Length - 1
            ComboBoxPaises.Items.Add($"{destinoNombres(i)}  —  ${destinoPrecios(i):F2}")
        Next

        lblPrecioBase.Text = "Precio base: —"
    End Sub
    Private destinoNombres() As String = {
        "Mexico", "Colombia", "Argentina", "Panama",
        "España", "Francia", "Puerto Rico", "Italia"
    }
    Private destinoPrecios() As Double = {
        360.0, 150.0, 400.0, 200.0,
        800.0, 920.0, 410.0, 780.0
    }
    Private Const RUTA_IMAGENES As String = "recursoss\"
    'Ruta de imagenes
    Private imagenesCiudad As New Dictionary(Of String, String) From {
        {"Colombia", "colombia.jpg"},
        {"Italia", "italia.jpg"},
        {"Puerto Rico", "puertorico.jpg"},
        {"Panama", "panama.jpg"},
        {"España", "españa.jpg"},
        {"Chile", "chile.jpg"},
        {"Mexico", "mexico.jpg"},
        {"Francia", "francia.jpg"}
        }
    Private Sub comboBoxboPaises_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxPaises.SelectedIndexChanged
        Dim idx As Integer = ComboBoxPaises.SelectedIndex
        LblprecioBase.Text = $"Precio base: ${destinoPrecios(idx):F2}"

        Dim ruta As String = System.IO.Path.Combine(
            Application.StartupPath, imagenesCiudad(idx))

        If System.IO.File.Exists(ruta) Then
            PictureBox1.Image = Image.FromFile(ruta)
        Else
            PictureBox1.Image = Nothing
            PictureBox1.BackColor = Color.LightSteelBlue
        End If
    End Sub

    Private Sub BtnCalcular_Click(sender As Object, e As EventArgs) Handles BtnCalcular.Click
        If String.IsNullOrWhiteSpace(TxtNombre.Text) Then
            MsgBox("Por favor ingrese el nombre completo.", MsgBoxStyle.Exclamation)
            txtNombre.Focus() : Exit Sub
        End If

        Dim edad As Integer
        If Not Integer.TryParse(txtEdad.Text, edad) OrElse edad <= 0 OrElse edad > 120 Then
            MsgBox("Ingrese una edad valida (1–120).", MsgBoxStyle.Exclamation)
            txtEdad.Focus() : Exit Sub
        End If

        If String.IsNullOrWhiteSpace(Txtcedula.Text) Then
            MsgBox("Ingrese el número de identificación.", MsgBoxStyle.Exclamation)
            TxtCedula.Focus() : Exit Sub
        End If

        If comboBoxPaises.SelectedIndex < 0 Then
            MsgBox("Seleccione un destino.", MsgBoxStyle.Exclamation)
            ComboBoxPaises.Focus() : Exit Sub
        End If

        Dim idx As Integer = comboBoxPaises.SelectedIndex
        Dim precioBase As Double = destinoPrecios(idx)
        Dim destino As String = destinoNombres(idx)
        Dim nombre As String = txtNombre.Text.Trim
        Dim idCliente As String = TxtCedula.Text.Trim
        Dim esFrecuente As Boolean = CBoxSi.Checked
        Dim pctDescuento As Double = 0.0
        Dim tipoDescuento As String = "Ninguno"

        If edad < 18 Then
            pctDescuento = 0.25
            tipoDescuento = "Menor de edad (25 %)"
        ElseIf edad >= 60 Then
            pctDescuento = 0.15
            tipoDescuento = "Adulto mayor (15 %)"
        End If

        If esFrecuente Then
            pctDescuento += 0.1
            tipoDescuento &= If(tipoDescuento = "Ninguno",
                                "Cliente frecuente (10 %)",
                                " + Cliente frecuente (10 %)")
        End If

        Dim montoDescuento As Double = precioBase * pctDescuento
        Dim subtotal As Double = precioBase - montoDescuento
        Dim impuesto As Double = subtotal * 0.07
        Dim total As Double = subtotal + impuesto

        InformacionDeViaje.Items.Clear()

        InformacionDeViaje.Items.Add("Resumen de reserva")
        InformacionDeViaje.Items.Add($"  Nombre       : {nombre}")
        InformacionDeViaje.Items.Add($"  Cedula          : {idCliente}")
        InformacionDeViaje.Items.Add($"  Edad         : {edad} años")
        InformacionDeViaje.Items.Add($"  Destino      : {destino}")
        InformacionDeViaje.Items.Add($"  Cliente frecuente: {If(esFrecuente, "Si", "No")}")
        InformacionDeViaje.Items.Add($"  Precio base  : ${precioBase:F2}")
        InformacionDeViaje.Items.Add($"  Descuento  :  {tipoDescuento}")
        InformacionDeViaje.Items.Add($"  Monto descuento  -${montoDescuento:F2}")
        InformacionDeViaje.Items.Add($"  Subtotal    ${subtotal:F2}")
        InformacionDeViaje.Items.Add($"  Impuesto    +${impuesto:F2}")
        InformacionDeViaje.Items.Add($"  TOTAL       ${total:F2}")

        LblResultado.Text = $"Total: ${total:F2}   |   Descuento: {pctDescuento * 100:0}%   |   Destino: {destino}"
        LblResultado.ForeColor = Color.DarkGreen

        GuardarEnArchivo(nombre, idCliente, edad, destino, esFrecuente,
                         precioBase, tipoDescuento, montoDescuento,
                         subtotal, impuesto, total)

    End Sub
    Private Sub GuardarEnArchivo(nombre As String, id As String, edad As Integer,
                                 destino As String, frecuente As Boolean,
                                 base As Double, tipoDesc As String,
                                 descMonto As Double, sub_ As Double,
                                 imp As Double, total As Double)
        Try
            Dim ruta As String = System.IO.Path.Combine(
                Application.StartupPath, "reservas.txt")

            Using sw As New System.IO.StreamWriter(ruta, append:=True,
                                                   encoding:=System.Text.Encoding.UTF8)
                sw.WriteLine("══════════════════════════════════════════════")
                sw.WriteLine($"  Fecha/Hora : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                sw.WriteLine($"  Nombre     : {nombre}")
                sw.WriteLine($"  ID         : {id}")
                sw.WriteLine($"  Edad       : {edad}")
                sw.WriteLine($"  Destino    : {destino}")
                sw.WriteLine($"  Frecuente  : {If(frecuente, "Sí", "No")}")
                sw.WriteLine($"  Precio base: ${base:F2}")
                sw.WriteLine($"  Descuento  : {tipoDesc}")
                sw.WriteLine($"  Mto. desc. : -${descMonto:F2}")
                sw.WriteLine($"  Subtotal   : ${sub_:F2}")
                sw.WriteLine($"  Impuesto   : +${imp:F2}")
                sw.WriteLine($"  TOTAL      : ${total:F2}")
                sw.WriteLine("══════════════════════════════════════════════")
                sw.WriteLine()
            End Using

        Catch ex As Exception
            MsgBox("Error al guardar: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles Btnlimpiar.Click
        TxtNombre.Clear()
        TxtEdad.Clear()
        TxtCedula.Clear()
        ComboBoxPaises.SelectedIndex = -1
        CBoxSi.Checked = False
        InformacionDeViaje.Items.Clear()
        PictureBox1.Image = Nothing
        PictureBox1.BackColor = Color.LightSteelBlue
        LblprecioBase.Text = "Precio base: —"
        LblResultado.Text = ""
        TxtNombre.Focus()
    End Sub
End Class
