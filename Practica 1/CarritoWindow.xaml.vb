Imports System.Windows
Imports System.Windows.Controls

Class CarritoWindow
    Public Sub New()
        InitializeComponent()
        AddHandler CarritoStore.Changed, AddressOf CarritoStore_Changed
        AddHandler Me.Closed, AddressOf CarritoWindow_Closed
        RefreshItems()
    End Sub

    Private Sub CarritoStore_Changed(sender As Object, e As EventArgs)
        RefreshItems()
    End Sub

    Private Sub RefreshItems()
        If ItemsList Is Nothing Then Return

        ItemsList.Items.Clear()
        For Each item In CarritoStore.Items
            Dim row As New DockPanel With {
                .LastChildFill = True,
                .Margin = New Thickness(8)
            }

            Dim removeButton As New Button With {
                .Content = "Quitar",
                .Tag = item,
                .Padding = New Thickness(8, 4, 8, 4),
                .Margin = New Thickness(8, 0, 0, 0)
            }
            AddHandler removeButton.Click, AddressOf RemoveButton_Click
            DockPanel.SetDock(removeButton, Dock.Right)
            row.Children.Add(removeButton)

            row.Children.Add(New TextBlock With {
                .Text = String.Format("{0} ({1}) - {2:C2}", item.Titulo, item.Plataforma, item.Precio),
                .Foreground = System.Windows.Media.Brushes.White,
                .VerticalAlignment = VerticalAlignment.Center
            })

            ItemsList.Items.Add(row)
        Next

        TotalText.Text = String.Format("Total: {0:C2} | Juegos: {1}", CarritoStore.Total, CarritoStore.Count)
    End Sub

    Private Sub RemoveButton_Click(sender As Object, e As RoutedEventArgs)
        Dim button = TryCast(sender, Button)
        If button?.Tag IsNot Nothing Then
            CarritoStore.Remove(DirectCast(button.Tag, CarritoItem))
        End If
    End Sub

    Private Sub ClearButton_Click(sender As Object, e As RoutedEventArgs)
        CarritoStore.Clear()
    End Sub

    Private Sub CloseButton_Click(sender As Object, e As RoutedEventArgs)
        Close()
    End Sub

    Private Sub CarritoWindow_Closed(sender As Object, e As EventArgs)
        RemoveHandler CarritoStore.Changed, AddressOf CarritoStore_Changed
    End Sub
End Class
