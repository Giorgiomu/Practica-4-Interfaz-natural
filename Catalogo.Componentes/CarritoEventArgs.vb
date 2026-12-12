Public Class CarritoEventArgs
    Inherits EventArgs

    Public Sub New(juegoId As Integer, titulo As String, plataforma As String, precio As Decimal, imagen As String)
        Me.JuegoId = juegoId
        Me.Titulo = titulo
        Me.Plataforma = plataforma
        Me.Precio = precio
        Me.Imagen = imagen
    End Sub

    Public ReadOnly Property JuegoId As Integer
    Public ReadOnly Property Titulo As String
    Public ReadOnly Property Plataforma As String
    Public ReadOnly Property Precio As Decimal
    Public ReadOnly Property Imagen As String
End Class
