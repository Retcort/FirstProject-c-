using ProjectTAU.Class;
using System.ComponentModel;
using System.Windows;


namespace ProjectTAU
{
    /// <summary>
    /// Логика взаимодействия для Work_Window.xaml
    /// </summary>
    public partial class Work_Window : Window, INotifyPropertyChanged
    {
        #region INotify

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion

        private Coefficients _polyCoefficients;
        public Coefficients PolyCoefficients
        {
            get { return _polyCoefficients; }
            set
            {
                _polyCoefficients = value;
                OnPropertyChanged(nameof(PolyCoefficients));
            }
        }

        public Work_Window()
        {
            InitializeComponent();
            DataContext = this;
            PolyCoefficients = new Coefficients();
        }
        
        private void bc_back(object sender, RoutedEventArgs e)
        {
            Close();
        }

        /// <summary>
        /// Метод, при нажатии на кнопку ПОСТРОЕНИЕ ЧАСТОТНЫХ ХАРАКТЕРИСТИК, происходит построение АЧХ, ФЧХ, АФЧХ, ЛАЧХ (происходит открытие страницы)
        /// </summary>
        private void bc_build(object sender, RoutedEventArgs e)
        {
            if (PolyCoefficients.ANullCheck())
            {
                MessageBox.Show("Нулевой знаменатель недопустим!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                chFrame.Content = new CH_Page(this, PolyCoefficients);
            }
  
        }
        /// <summary>
        /// Метод, при нажатии на кнопку ПОСТРОЕНИЕ ПЕРЕДАТОЧНОЙ ФУНКЦИИ, происходит построение передаточной функции, с использованных введённых пользователем коэффициентов A1,A2,A3,A4,A5
        /// </summary>
        private void bc_function(object sender, RoutedEventArgs e)
        {
            if(PolyCoefficients.ANullCheck())
            {
                MessageBox.Show("Нулевой знаменатель недопустим!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show($"Передаточная функция: W(P)=({PolyCoefficients.B0.ToString()}*p^5+{PolyCoefficients.B1.ToString()}*p^4+{PolyCoefficients.B2.ToString()}*p^3+{PolyCoefficients.B3.ToString()}*p^2+{PolyCoefficients.B4.ToString()}*p+{PolyCoefficients.B5.ToString()})/({PolyCoefficients.A0.ToString()}*p^5+{PolyCoefficients.A1.ToString()}*p^4+{PolyCoefficients.A2.ToString()}*p^3+{PolyCoefficients.A3.ToString()}*p^2+{PolyCoefficients.A4.ToString()}*p+{PolyCoefficients.A5.ToString()})", "Передаточная функция", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void bc_theory(object sender, RoutedEventArgs e)
        {
            chFrame.Content = new Theory_Page(this);
        }

        private void bc_sustainability(object sender, RoutedEventArgs e)
        {
            if (PolyCoefficients.ANullCheck())
            {
                MessageBox.Show("Нулевой знаменатель недопустим!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Примечание: данную функцию программы рекомендуется использовать только для передаточных функций замкнутых систем! Учитывайте, что данная программа определяет устойчивость по алгебраическим критериям, могут быть расхождения с частотными!", "Внимание!", MessageBoxButton.OK, MessageBoxImage.Warning);
                MessageBox.Show(PolyCoefficients.IsSustainability(), "Оценка устойчивости", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
