using System.Windows;

namespace Car_logger
{
    public partial class YearWindow : Window
    {
        private readonly ILogger _logger;
        private readonly IDateTimeGenerator _dateTimeGenerator;

        public YearWindow(ILogger logger, IDateTimeGenerator dateTimeGenerator)
        {
            InitializeComponent();
            _logger = logger;
            _dateTimeGenerator = dateTimeGenerator;
        }

        private void Year2024Button_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2024 was pressed", _dateTimeGenerator);
        }

        private void Year2025Button_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2025 was pressed", _dateTimeGenerator);
        }

        private void Year2026Button_Click(object sender, RoutedEventArgs e)
        {
            _logger.LogMessage("Year button 2026 was pressed", _dateTimeGenerator);
        }
    }
}
