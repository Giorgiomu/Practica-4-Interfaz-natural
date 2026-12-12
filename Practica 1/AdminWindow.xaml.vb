Imports System.Globalization
Imports System.Windows
Imports MySql.Data.MySqlClient

Class AdminWindow
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub SaveButton_Click(sender As Object, e As RoutedEventArgs)
        Dim title = TitleBox.Text.Trim()
        Dim platform = PlatformBox.Text.Trim()
        Dim image = ImageBox.Text.Trim()
        Dim price As Decimal

        If String.IsNullOrWhiteSpace(title) OrElse String.IsNullOrWhiteSpace(platform) OrElse String.IsNullOrWhiteSpace(image) Then
            MessageBox.Show("Rellene todos los campos.", "Nuevo juego", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If

        If Not Decimal.TryParse(PriceBox.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, price) OrElse price < 0D Then
            MessageBox.Show("Introduzca un precio válido.", "Nuevo juego", MessageBoxButton.OK, MessageBoxImage.Warning)
            Return
        End If

        Try
            DatabaseHelper.CreateGame(title, platform, price, image)
            MessageBox.Show("Juego insertado correctamente.", "Nuevo juego", MessageBoxButton.OK, MessageBoxImage.Information)
            DialogResult = True
            Close()
        Catch ex As MySqlException
            MessageBox.Show("No se pudo insertar el juego en MySQL.", "Error de base de datos", MessageBoxButton.OK, MessageBoxImage.Error)
        End Try
    End Sub

    Private Sub CloseButton_Click(sender As Object, e As RoutedEventArgs)
        Close()
    End Sub
End Class
