using System.Windows;
using System.Windows.Controls;

namespace ProjectTAU
{
    /// <summary>
    /// Логика взаимодействия для UserControl_Coefficients.xaml
    /// </summary>
    public partial class Coefficients_UserControl : UserControl
    {
        public static readonly DependencyProperty TextBoxTextProperty =
            DependencyProperty.Register(nameof(TextBoxText), typeof(int),
                typeof(Coefficients_UserControl),
                new FrameworkPropertyMetadata(0, OnTextBoxTextChanged));
        public int TextBoxText
        {
            get => (int)GetValue(TextBoxTextProperty);
            set => SetValue(TextBoxTextProperty, value);
        }
        public static readonly DependencyProperty LabelContentProperty =
                   DependencyProperty.Register(nameof(LabelContent), typeof(string),
                       typeof(Coefficients_UserControl),
                       new FrameworkPropertyMetadata(""));
        public string LabelContent
        {
            get => (string)GetValue(LabelContentProperty);
            set => SetValue(LabelContentProperty, value);
        }
        public Coefficients_UserControl()
        {
            InitializeComponent();
        }

        private static void OnTextBoxTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (Coefficients_UserControl)d;
        }

    }
}
