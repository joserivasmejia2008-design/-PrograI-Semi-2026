Imports System

Public Class Form1

    '========================================================
    ' MATRIZ DEL IMPUESTO
    ' Columna 0 = DESDE
    ' Columna 1 = HASTA
    ' Columna 2 = PRECIO
    ' Columna 3 = ADICIONAL
    '========================================================

    Dim matriz(15, 3) As Double

    'Controles
    Dim lblTitulo As New Label()
    Dim lblMonto As New Label()
    Dim txtMonto As New TextBox()
    Dim btnCalcular As New Button()
    Dim btnLimpiar As New Button()
    Dim lblResultado As New Label()

    '========================================================
    ' CARGAR LOS DATOS DE LA MATRIZ
    '========================================================
    Private Sub CargarMatriz()

        ' DESDE       HASTA        PRECIO       ADICIONAL

        matriz(0, 0) = 0.01
        matriz(0, 1) = 500
        matriz(0, 2) = 1.5
        matriz(0, 3) = 0

        matriz(1, 0) = 500.01
        matriz(1, 1) = 1000
        matriz(1, 2) = 1.5
        matriz(1, 3) = 3

        matriz(2, 0) = 1000.01
        matriz(2, 1) = 2000
        matriz(2, 2) = 3
        matriz(2, 3) = 3

        matriz(3, 0) = 2000.01
        matriz(3, 1) = 3000
        matriz(3, 2) = 6
        matriz(3, 3) = 3

        matriz(4, 0) = 3000.01
        matriz(4, 1) = 6000
        matriz(4, 2) = 9
        matriz(4, 3) = 2

        matriz(5, 0) = 6000.01
        matriz(5, 1) = 8000
        matriz(5, 2) = 12
        matriz(5, 3) = 2

        matriz(6, 0) = 8000.01
        matriz(6, 1) = 18000
        matriz(6, 2) = 15
        matriz(6, 3) = 2

        matriz(7, 0) = 18000.01
        matriz(7, 1) = 30000
        matriz(7, 2) = 39
        matriz(7, 3) = 2

        matriz(8, 0) = 30000.01
        matriz(8, 1) = 60000
        matriz(8, 2) = 63
        matriz(8, 3) = 1

        matriz(9, 0) = 60000.01
        matriz(9, 1) = 100000
        matriz(9, 2) = 93
        matriz(9, 3) = 0.8

        matriz(10, 0) = 100000.01
        matriz(10, 1) = 200000
        matriz(10, 2) = 125
        matriz(10, 3) = 0.7

        matriz(11, 0) = 200000.01
        matriz(11, 1) = 300000
        matriz(11, 2) = 195
        matriz(11, 3) = 0.6

        matriz(12, 0) = 300000.01
        matriz(12, 1) = 400000
        matriz(12, 2) = 255
        matriz(12, 3) = 0.45

        matriz(13, 0) = 400000.01
        matriz(13, 1) = 500000
        matriz(13, 2) = 300
        matriz(13, 3) = 0.4

        matriz(14, 0) = 500000.01
        matriz(14, 1) = 1000000
        matriz(14, 2) = 340
        matriz(14, 3) = 0.3

        matriz(15, 0) = 1000000.01
        matriz(15, 1) = 99999999
        matriz(15, 2) = 490
        matriz(15, 3) = 0.18

    End Sub

    '========================================================
    ' FUNCIÓN CALCULAR IMPUESTO
    '========================================================
    Private Function CalcularImpuesto(ByVal monto As Double) As Double

        Dim impuesto As Double
        Dim desde As Double
        Dim hasta As Double
        Dim precio As Double
        Dim adicional As Double

        'Recorrer la matriz
        For i As Integer = 0 To 15

            desde = matriz(i, 0)
            hasta = matriz(i, 1)
            precio = matriz(i, 2)
            adicional = matriz(i, 3)

            'Verificar el rango
            If monto >= desde And monto <= hasta Then

                impuesto = ((monto - desde) / 1000) * adicional + precio

                Return impuesto

            End If

        Next

        Return -1

    End Function

    '========================================================
    ' CREAR FORMULARIO
    '========================================================
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Cargar matriz
        CargarMatriz()

        'Configuración del formulario
        Me.Text = "Impuesto a las Actividades Económicas"
        Me.Size = New Size(600, 400)
        Me.StartPosition = FormStartPosition.CenterScreen

        '---------------------------------------
        ' TÍTULO
        '---------------------------------------
        lblTitulo.Text = "IMPUESTO A LAS ACTIVIDADES ECONÓMICAS"
        lblTitulo.Font = New Font("Arial", 16, FontStyle.Bold)
        lblTitulo.AutoSize = True
        lblTitulo.Location = New Point(90, 40)

        '---------------------------------------
        ' ETIQUETA MONTO
        '---------------------------------------
        lblMonto.Text = "Ingrese el monto de la actividad económica:"
        lblMonto.AutoSize = True
        lblMonto.Location = New Point(80, 110)

        '---------------------------------------
        ' CAJA DE TEXTO
        '---------------------------------------
        txtMonto.Location = New Point(80, 140)
        txtMonto.Width = 300

        '---------------------------------------
        ' BOTÓN CALCULAR
        '---------------------------------------
        btnCalcular.Text = "CALCULAR IMPUESTO"
        btnCalcular.Location = New Point(80, 190)
        btnCalcular.Width = 180
        btnCalcular.Height = 40

        '---------------------------------------
        ' BOTÓN LIMPIAR
        '---------------------------------------
        btnLimpiar.Text = "LIMPIAR"
        btnLimpiar.Location = New Point(280, 190)
        btnLimpiar.Width = 100
        btnLimpiar.Height = 40

        '---------------------------------------
        ' RESULTADO
        '---------------------------------------
        lblResultado.Text = "Impuesto a pagar: $0.00"
        lblResultado.Font = New Font("Arial", 14, FontStyle.Bold)
        lblResultado.AutoSize = True
        lblResultado.Location = New Point(80, 260)

        'Agregar controles al formulario
        Me.Controls.Add(lblTitulo)
        Me.Controls.Add(lblMonto)
        Me.Controls.Add(txtMonto)
        Me.Controls.Add(btnCalcular)
        Me.Controls.Add(btnLimpiar)
        Me.Controls.Add(lblResultado)

        'Eventos de los botones
        AddHandler btnCalcular.Click, AddressOf Calcular_Click
        AddHandler btnLimpiar.Click, AddressOf Limpiar_Click

    End Sub

    '========================================================
    ' BOTÓN CALCULAR
    '========================================================
    Private Sub Calcular_Click(sender As Object, e As EventArgs)

        Dim monto As Double
        Dim impuesto As Double

        'Validar monto
        If Double.TryParse(txtMonto.Text, monto) Then

            If monto >= 0.01 And monto <= 99999999 Then

                impuesto = CalcularImpuesto(monto)

                If impuesto >= 0 Then

                    lblResultado.Text = "Impuesto a pagar: $" &
                                         impuesto.ToString("N2")

                Else

                    MessageBox.Show("No se encontró un rango para el monto.")

                End If

            Else

                MessageBox.Show("Ingrese un monto entre $0.01 y $99,999,999.")

            End If

        Else

            MessageBox.Show("Ingrese un número válido.")

        End If

    End Sub

    '========================================================
    ' BOTÓN LIMPIAR
    '========================================================
    Private Sub Limpiar_Click(sender As Object, e As EventArgs)

        txtMonto.Clear()
        lblResultado.Text = "Impuesto a pagar: $0.00"
        txtMonto.Focus()

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)

    End Sub
End Class