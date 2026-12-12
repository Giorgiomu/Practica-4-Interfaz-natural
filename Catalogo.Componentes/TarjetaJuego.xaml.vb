Imports System.ComponentModel
Imports System.IO
Imports System.Windows
Imports System.Windows.Controls
Imports System.Windows.Media.Imaging

Public Partial Class TarjetaJuego
        Inherits UserControl

        Public Event AgregadoAlCarrito As EventHandler(Of CarritoEventArgs)

        Public Sub New()
            InitializeComponent()
            UpdateView()
        End Sub

        <Category("Datos"), Description("Identificador del juego en la base de datos.")>
        Public Property JuegoId As Integer
            Get
                Return CInt(GetValue(JuegoIdProperty))
            End Get
            Set(value As Integer)
                SetValue(JuegoIdProperty, value)
            End Set
        End Property

        Public Shared ReadOnly JuegoIdProperty As DependencyProperty =
            DependencyProperty.Register(NameOf(JuegoId), GetType(Integer), GetType(TarjetaJuego), New PropertyMetadata(0, AddressOf OnPropertyChanged))

        <Category("Datos"), Description("Título que se muestra en la tarjeta.")>
        Public Property Titulo As String
            Get
                Return CStr(GetValue(TituloProperty))
            End Get
            Set(value As String)
                SetValue(TituloProperty, value)
            End Set
        End Property

        Public Shared ReadOnly TituloProperty As DependencyProperty =
            DependencyProperty.Register(NameOf(Titulo), GetType(String), GetType(TarjetaJuego), New PropertyMetadata("Nuevo juego", AddressOf OnPropertyChanged))

        <Category("Datos"), Description("Plataforma del juego.")>
        Public Property Plataforma As String
            Get
                Return CStr(GetValue(PlataformaProperty))
            End Get
            Set(value As String)
                SetValue(PlataformaProperty, value)
            End Set
        End Property

        Public Shared ReadOnly PlataformaProperty As DependencyProperty =
            DependencyProperty.Register(NameOf(Plataforma), GetType(String), GetType(TarjetaJuego), New PropertyMetadata("PC", AddressOf OnPropertyChanged))

        <Category("Datos"), Description("Precio del juego.")>
        Public Property Precio As Decimal
            Get
                Return CDec(GetValue(PrecioProperty))
            End Get
            Set(value As Decimal)
                SetValue(PrecioProperty, value)
            End Set
        End Property

        Public Shared ReadOnly PrecioProperty As DependencyProperty =
            DependencyProperty.Register(NameOf(Precio), GetType(Decimal), GetType(TarjetaJuego), New PropertyMetadata(0D, AddressOf OnPropertyChanged))

        <Category("Datos"), Description("Nombre del archivo de imagen de la carátula.")>
        Public Property Imagen As String
            Get
                Return CStr(GetValue(ImagenProperty))
            End Get
            Set(value As String)
                SetValue(ImagenProperty, value)
            End Set
        End Property

        Public Shared ReadOnly ImagenProperty As DependencyProperty =
            DependencyProperty.Register(NameOf(Imagen), GetType(String), GetType(TarjetaJuego), New PropertyMetadata(String.Empty, AddressOf OnPropertyChanged))

        Private Shared Sub OnPropertyChanged(d As DependencyObject, e As DependencyPropertyChangedEventArgs)
            DirectCast(d, TarjetaJuego).UpdateView()
        End Sub

        Private Sub UpdateView()
            If TitleText Is Nothing Then Return

            TitleText.Text = Titulo
            PlatformText.Text = Plataforma
            PriceText.Text = Precio.ToString("C2")
            GameImage.Source = LoadImage(Imagen)
        End Sub

        Private Shared Function LoadImage(fileName As String) As BitmapImage
            If String.IsNullOrWhiteSpace(fileName) Then Return Nothing

            Dim uri = New Uri("/Practica 1;component/Images/" & fileName, UriKind.Relative)
            Try
                Return New BitmapImage(uri)
            Catch
                Return Nothing
            End Try
        End Function

        Private Sub AddButton_Click(sender As Object, e As RoutedEventArgs)
            RaiseEvent AgregadoAlCarrito(Me, New CarritoEventArgs(JuegoId, Titulo, Plataforma, Precio, Imagen))
        End Sub
    End Class
