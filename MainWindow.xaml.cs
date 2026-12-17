using System.Windows;

namespace ProjectTAU
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void bc_structure(object sender, RoutedEventArgs e)
        {
            Structure_Window window = new Structure_Window();
            window.Show();
        }

        private void bc_support(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Данная программа работает с линейными системами до 5 порядка (в качестве исследуемых САУ рекомендуется выбирать минимально фазовые). С помощью данного ПО вы сможете построить АЧХ, ФЧХ, АФЧХ и ЛАФЧХ системы. Для построения частотных характеристик нажмите на кнопку 'Старт' и введите коэффициенты передаточной функции (a - коэффициенты знаменателя, b - коэффициенты числителя). Для наиболее продуктивного использования программы рекомендуется работать с передаточными функциями замкнутых разомкнутых систем, а не отдельных участков. Также просим учитывать возможные неточности при анализе АФЧХ, данные неточности связаны с описанием функции арктенгенса.", "Справка", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void bc_start(object sender, RoutedEventArgs e)
        {
            Work_Window window1 = new Work_Window();
            window1.Show();
        }

        private void bc_exit(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
