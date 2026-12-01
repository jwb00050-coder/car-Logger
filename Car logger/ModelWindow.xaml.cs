using System.Windows;

namespace Car_logger
{
    public partial class ModelWindow : Window
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public ModelWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void SuvButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button SUV was pressed", _dateTimeGenerator);
        }

        private void TruckButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Truck was pressed", _dateTimeGenerator);
        }

        private void SedanButton_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Model button Sedan was pressed", _dateTimeGenerator);
        }
    }
}
