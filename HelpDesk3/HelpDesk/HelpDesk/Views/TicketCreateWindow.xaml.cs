using System.Data.Common;
using System.Windows;

namespace HelpDesk.Views
{

    public partial class TicketCreateWindow : Window
    {
        public TicketCreateWindow()
        {
            InitializeComponent();
        }

        private void SevaButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка категории
            if (CategoryComboBox.SelectedIndex <= 0)
            {
                MessageBox.Show(
                    "Выберите категорию заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка описания 
            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show(
                    "Введите описание проблемыю",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка приоритета
            if (PriorityComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите Приоритет заявок.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }
            // Пока данные в БД не сохраняем
            MessageBox.Show(
                "Данные заявок заполнены корректно. \n" +
                "на следующих занятиях заявка будет сохранятся в MS SQL Server.",
                "HelpDesk",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}
