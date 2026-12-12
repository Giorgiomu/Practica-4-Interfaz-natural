Imports System.Collections.Generic
Imports System.Linq
Imports Catalogo.Componentes

Public Class CarritoItem
    Public Property JuegoId As Integer
    Public Property Titulo As String
    Public Property Plataforma As String
    Public Property Precio As Decimal
    Public Property Imagen As String
End Class

Public NotInheritable Class CarritoStore
    Private Shared ReadOnly _items As New List(Of CarritoItem)()

    Private Sub New()
    End Sub

    Public Shared Event Changed As EventHandler

    Public Shared ReadOnly Property Items As IReadOnlyList(Of CarritoItem)
        Get
            Return _items.AsReadOnly()
        End Get
    End Property

    Public Shared ReadOnly Property Count As Integer
        Get
            Return _items.Count
        End Get
    End Property

    Public Shared ReadOnly Property Total As Decimal
        Get
            Return _items.Sum(Function(item) item.Precio)
        End Get
    End Property

    Public Shared Sub Add(item As CarritoEventArgs)
        _items.Add(New CarritoItem With {
            .JuegoId = item.JuegoId,
            .Titulo = item.Titulo,
            .Plataforma = item.Plataforma,
            .Precio = item.Precio,
            .Imagen = item.Imagen
        })
        RaiseEvent Changed(Nothing, EventArgs.Empty)
    End Sub

    Public Shared Sub Remove(item As CarritoItem)
        _items.Remove(item)
        RaiseEvent Changed(Nothing, EventArgs.Empty)
    End Sub

    Public Shared Sub Clear()
        _items.Clear()
        RaiseEvent Changed(Nothing, EventArgs.Empty)
    End Sub
End Class
