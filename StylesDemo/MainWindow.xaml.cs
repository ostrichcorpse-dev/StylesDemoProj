using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace StylesDemoProj
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Обработчики событий для вкладки 4
        private void EventButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button)
            {
                // Изменяем текст статуса
                var statusText = this.FindName("eventStatusText") as TextBlock;
                if (statusText != null)
                {
                    statusText.Text = $"Вы нажали: {button.Content}";
                }

                AddEventLog($"Клик на кнопке: {button.Content}");
            }
        }

        private void EventButton_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button button)
            {
                // Изменяем цвет кнопки при наведении
                button.Background = System.Windows.Media.Brushes.Green;
                AddEventLog($"Курсор над кнопкой: {button.Content}");
            }
        }

        private void EventButton_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Button button)
            {
                // Возвращаем исходный цвет кнопки
                button.Background = System.Windows.Media.Brushes.Orange;
                AddEventLog($"Курсор ушел с кнопки: {button.Content}");
            }
        }

        /// <summary>
        /// method for Logger 
        /// </summary>
        /// <param name="message"></param>
        private void AddEventLog(string message)
        {
            var listBox = this.FindName("eventLogListBox") as ListBox;
            if (listBox == null) return;

            // Очищаем начальное сообщение
            if (listBox.Items.Count > 0 &&
                listBox.Items[0] is ListBoxItem firstItem &&
                firstItem.Content.ToString().Contains("Журнал событий"))
            {
                listBox.Items.Clear();
            }

            // Добавляем новое сообщение с временем
            listBox.Items.Add($"{DateTime.Now:HH:mm:ss} - {message}");

            // Автопрокрутка к последнему элементу
            listBox.ScrollIntoView(listBox.Items[listBox.Items.Count - 1]);
        }
    }
}