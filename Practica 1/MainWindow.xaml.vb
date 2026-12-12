Imports System.Windows
Imports System.Windows.Controls
Imports System.IO
Imports System.Windows.Media.Imaging
Imports System.Globalization
Imports System.Speech.Recognition
Imports System.Speech.Synthesis
Imports MySql.Data.MySqlClient
Imports Catalogo.Componentes

Class MainWindow
    Private voiceRecognizer As SpeechRecognitionEngine
    Private voiceSynthesizer As SpeechSynthesizer
    Private voiceIsActive As Boolean

    Public Sub New()
        InitializeComponent()
        AddHandler Me.Loaded, AddressOf MainWindow_Loaded
        AddHandler CarritoStore.Changed, AddressOf CarritoStore_Changed
        AddHandler Me.Closed, AddressOf MainWindow_Closed
    End Sub

    Private Sub MainWindow_Loaded(sender As Object, e As RoutedEventArgs)
        ' Intentar cargar imágenes desde varias ubicaciones si no aparecen en tiempo de ejecución
        Dim mapping = New Dictionary(Of String, String) From {
            {"logoImage", "Blizzard.png"},
            {"jamelLogo", "jamel.png"},
            {"userImage", "user.png"},
            {"img1", "game1.jpg"},
            {"img2", "game2.jpg"},
            {"img3", "game3.jpg"},
            {"img4", "game4.jpg"},
            {"img5", "game5.png"},
            {"img6", "game6.jpg"},
            {"img7", "game7.jpg"},
            {"img8", "game8.jpg"},
            {"img9", "game9.jpg"},
            {"img10", "game10.jpg"},
            {"img11", "game11.jpg"},
            {"img12", "game12.jpg"}
        }

        For Each kvp In mapping
            Dim elementName = kvp.Key
            Dim fileName = kvp.Value
            Dim imgControl = TryCast(Me.FindName(elementName), Image)
            If imgControl IsNot Nothing Then
                If imgControl.Source Is Nothing Then
                    Dim bmp = TryLoadBitmap(fileName)
                    If bmp IsNot Nothing Then
                        imgControl.Source = bmp
                    End If
                End If
            End If
        Next

        LoadGamesFromDatabase()
        InitializeVoiceRecognition()
    End Sub

    Private Sub InitializeVoiceRecognition()
        Try
            If voiceRecognizer IsNot Nothing Then Return

            voiceRecognizer = New SpeechRecognitionEngine(New CultureInfo("es-ES"))
            voiceSynthesizer = New SpeechSynthesizer()

            Dim commands As New Choices()
            commands.Add("catálogo")
            commands.Add("ver carrito")
            commands.Add("abrir carrito")
            commands.Add("añadir al carrito")

            voiceRecognizer.LoadGrammar(New Grammar(New GrammarBuilder(commands)))
            voiceRecognizer.SetInputToDefaultAudioDevice()
            AddHandler voiceRecognizer.SpeechRecognized, AddressOf VoiceRecognizer_SpeechRecognized
            AddHandler voiceRecognizer.SpeechRecognitionRejected, AddressOf VoiceRecognizer_SpeechRecognitionRejected

            VoiceStatusText.Text = "Voz lista. Pulsa Activar voz."
        Catch ex As Exception
            VoiceStatusText.Text = "Voz no disponible: comprueba el micrófono."
            VoiceButton.IsEnabled = False
        End Try
    End Sub

    Private Sub VoiceButton_Click(sender As Object, e As RoutedEventArgs)
        If voiceRecognizer Is Nothing Then
            InitializeVoiceRecognition()
        End If

        If voiceRecognizer Is Nothing Then Return

        Try
            If voiceIsActive Then
                voiceRecognizer.RecognizeAsyncCancel()
                voiceIsActive = False
                VoiceButton.Content = "Activar voz"
                VoiceStatusText.Text = "Voz detenida."
            Else
                voiceRecognizer.RecognizeAsync(RecognizeMode.Multiple)
                voiceIsActive = True
                VoiceButton.Content = "Detener voz"
                VoiceStatusText.Text = "Escuchando... Di: ver carrito"
            End If
        Catch ex As Exception
            voiceIsActive = False
            VoiceStatusText.Text = "No se pudo activar el micrófono."
        End Try
    End Sub

    Private Sub VoiceRecognizer_SpeechRecognized(sender As Object, e As SpeechRecognizedEventArgs)
        Dispatcher.Invoke(Sub()
                              Dim command = e.Result.Text.ToLowerInvariant()
                              VoiceStatusText.Text = "Reconocido: " & command

                              Select Case command
                                  Case "ver carrito", "abrir carrito"
                                      Speak("Abriendo el carrito")
                                      OpenCartWindow()
                                  Case "añadir al carrito"
                                      VoiceStatusText.Text = "Usa el botón Añadir al carrito de una tarjeta."
                                      Speak("Selecciona un juego para añadirlo")
                                  Case "catálogo"
                                      Speak("Catálogo abierto")
                              End Select
                          End Sub)
    End Sub

    Private Sub VoiceRecognizer_SpeechRecognitionRejected(sender As Object, e As SpeechRecognitionRejectedEventArgs)
        Dispatcher.Invoke(Sub()
                              VoiceStatusText.Text = "Interacción no reconocida"
                              Speak("Interacción no reconocida")
                          End Sub)
    End Sub

    Private Sub Speak(text As String)
        Try
            voiceSynthesizer?.SpeakAsyncCancelAll()
            voiceSynthesizer?.SpeakAsync(text)
        Catch
        End Try
    End Sub

    Private Sub OpenCartWindow()
        Dim cartWindow As New CarritoWindow With {
            .Owner = Me
        }
        cartWindow.ShowDialog()
    End Sub

    Private Function TryLoadBitmap(fileName As String) As BitmapImage
        ' Intentar ruta directa en el directorio del workspace (ruta conocida del usuario)
        Try
            Dim workspaceImages = Path.Combine("C:\\Users\\Jorge\\source\\repos\\Practica 1", "Images", fileName)
            If File.Exists(workspaceImages) Then
                Dim bi As New BitmapImage()
                bi.BeginInit()
                bi.UriSource = New Uri(workspaceImages, UriKind.Absolute)
                bi.CacheOption = BitmapCacheOption.OnLoad
                bi.EndInit()
                bi.Freeze()
                Return bi
            End If
        Catch
        End Try

        ' Intentar URIs del ensamblado
        Dim asmUri = "/Practica 1;component/Images/" & fileName
        Try
            Dim bi As New BitmapImage(New Uri(asmUri, UriKind.Relative))
            Return bi
        Catch
        End Try

        Dim packUri = "pack://application:,,,/Images/" & fileName
        Try
            Dim bi As New BitmapImage(New Uri(packUri, UriKind.Absolute))
            Return bi
        Catch
        End Try

        ' Intentar en la carpeta de salida (bin)
        Dim baseDir = AppDomain.CurrentDomain.BaseDirectory
        Dim candidate = Path.Combine(baseDir, "Images", fileName)
        If File.Exists(candidate) Then
            Try
                Dim bi As New BitmapImage()
                bi.BeginInit()
                bi.UriSource = New Uri(candidate, UriKind.Absolute)
                bi.CacheOption = BitmapCacheOption.OnLoad
                bi.EndInit()
                bi.Freeze()
                Return bi
            Catch
            End Try
        End If

        ' Subir directorios buscando la carpeta Images (proyecto u otras ubicaciones)
        Dim dirInfo As DirectoryInfo = New DirectoryInfo(baseDir)
        For i As Integer = 0 To 6
            If dirInfo Is Nothing Then Exit For
            candidate = Path.Combine(dirInfo.FullName, "Images", fileName)
            If File.Exists(candidate) Then
                Try
                    Dim bi As New BitmapImage()
                    bi.BeginInit()
                    bi.UriSource = New Uri(candidate, UriKind.Absolute)
                    bi.CacheOption = BitmapCacheOption.OnLoad
                    bi.EndInit()
                    bi.Freeze()
                    Return bi
                Catch
                End Try
            End If
            dirInfo = dirInfo.Parent
        Next

        Return Nothing
    End Function

    Private Sub AddToCart_Click(sender As Object, e As RoutedEventArgs)
        Dim btn = TryCast(sender, Button)
        If btn IsNot Nothing Then
            Dim itemName = If(btn.Tag, "elemento")
            MessageBox.Show(String.Format("{0} añadido al carrito.", itemName), "Carrito", MessageBoxButton.OK, MessageBoxImage.Information)
        End If
    End Sub

    Public Sub SetWelcome(usuario As String)
        Try
            If WelcomeText IsNot Nothing Then
                WelcomeText.Text = "Bienvenido, " & usuario
            End If
            If SidebarWelcomeText IsNot Nothing Then
                SidebarWelcomeText.Text = "Bienvenido, " & usuario
            End If
        Catch
        End Try
    End Sub

    Private Sub LogoutButton_Click(sender As Object, e As RoutedEventArgs)
        ' Cerrar MainWindow y volver al LoginWindow
        Dim lw = New LoginWindow()
        lw.Show()
        Me.Close()
    End Sub

    Private Sub ExitAppButton_Click(sender As Object, e As RoutedEventArgs)
        ' TC06: cerrar la aplicación
        Application.Current.Shutdown()
    End Sub

    Private Sub LoadGamesFromDatabase()
        GamesPanel.Children.Clear()

        Try
            For Each game In DatabaseHelper.GetGames()
                Dim card As New TarjetaJuego With {
                    .JuegoId = game.Id,
                    .Titulo = game.Titulo,
                    .Plataforma = game.Plataforma,
                    .Precio = game.Precio,
                    .Imagen = game.Imagen
                }

                AddHandler card.AgregadoAlCarrito, AddressOf GameCard_AgregadoAlCarrito
                GamesPanel.Children.Add(card)
            Next
        Catch ex As MySqlException
            MessageBox.Show("No se pudieron cargar los juegos desde MySQL. Compruebe la conexión y ejecute database.sql.", "Error de catálogo", MessageBoxButton.OK, MessageBoxImage.Error)
        End Try
    End Sub

    Private Sub GameCard_AgregadoAlCarrito(sender As Object, e As CarritoEventArgs)
        CarritoStore.Add(e)
        UpdateCartButton()
    End Sub

    Private Sub CarritoStore_Changed(sender As Object, e As EventArgs)
        UpdateCartButton()
    End Sub

    Private Sub UpdateCartButton()
        If CartButton IsNot Nothing Then
            CartButton.Content = String.Format("Carrito ({0})", CarritoStore.Count)
        End If
    End Sub

    Private Sub CartButton_Click(sender As Object, e As RoutedEventArgs)
        Dim cartWindow As New CarritoWindow With {
            .Owner = Me
        }
        cartWindow.ShowDialog()
    End Sub

    Private Sub AdminButton_Click(sender As Object, e As RoutedEventArgs)
        Dim adminWindow As New AdminWindow With {
            .Owner = Me
        }

        If adminWindow.ShowDialog() = True Then
            LoadGamesFromDatabase()
        End If
    End Sub

    Private Sub MainWindow_Closed(sender As Object, e As EventArgs)
        If voiceRecognizer IsNot Nothing Then
            voiceRecognizer.RecognizeAsyncCancel()
            voiceRecognizer.Dispose()
        End If

        If voiceSynthesizer IsNot Nothing Then
            voiceSynthesizer.Dispose()
        End If

        RemoveHandler CarritoStore.Changed, AddressOf CarritoStore_Changed
    End Sub

End Class
