using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ThemesWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Список доступных тем
            List<string> styles = new List<string> { "light", "dark", "green" };

            // Настраиваем ComboBox
            styleBox.SelectionChanged += ThemeChange;
            styleBox.ItemsSource = styles;

            // Устанавливаем тему по умолчанию
            styleBox.SelectedItem = "dark";

            // Применяем тему по умолчанию
            ApplyTheme("dark");
        }

        private void ThemeChange(object sender, SelectionChangedEventArgs e)
        {
            if (styleBox.SelectedItem is string selectedStyle)
            {
                ApplyTheme(selectedStyle);
            }
        }

        private void ApplyTheme(string styleName)
        {
            try
            {
                // Определяем путь к файлу ресурсов
                var uri = new Uri($"{styleName}.xaml", UriKind.Relative);

                // Загружаем словарь ресурсов
                ResourceDictionary resourceDict = Application.LoadComponent(uri) as ResourceDictionary;

                if (resourceDict != null)
                {
                    // Очищаем текущие ресурсы приложения
                    Application.Current.Resources.Clear();

                    // Добавляем загруженный словарь ресурсов
                    Application.Current.Resources.MergedDictionaries.Add(resourceDict);
                }
                else
                {
                    MessageBox.Show($"Не удалось загрузить тему: {styleName}", "Ошибка");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке темы {styleName}: {ex.Message}", "Ошибка");
            }
        }
    }
}