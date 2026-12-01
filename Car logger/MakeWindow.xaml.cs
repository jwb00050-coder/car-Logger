using System.Windows;

namespace Car_logger
{
    public partial class MakeWindow : Window
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public MakeWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void ToyotaButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Toyota was pressed", _dateTimeGenerator);
        }

        private void FordButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Ford was pressed", _dateTimeGenerator);
        }

        private void HondaButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Make button Honda was pressed", _dateTimeGenerator);
        }
    }
}
