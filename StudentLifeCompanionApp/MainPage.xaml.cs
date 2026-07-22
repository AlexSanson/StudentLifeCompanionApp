namespace StudentLifeCompanionApp
{
    public partial class MainPage : ContentPage
    {
        private int progressPercent = 0;

        public MainPage()
        {
            InitializeComponent();
            ProgressUpdate();
            StudyDatePicker.MinimumDate = DateTime.Today;
            StudyDatePicker.MaximumDate = DateTime.Today.AddMonths(2);
            StudyDatePicker.Date = DateTime.Today;
        }

        private async void IncreaseProgress(object sender, EventArgs e)
        {
            progressPercent = Math.Min(progressPercent + 10, 100);
            ProgressUpdate();

            await StudyProgressBar.ProgressTo(
                progressPercent / 100.0,
                200,
                Easing.CubicOut);
        }

        private async void DecreaseProgress(object sender, EventArgs e)
        {
            progressPercent = Math.Max(progressPercent - 10, 0);
            ProgressUpdate();

            await StudyProgressBar.ProgressTo(
                progressPercent / 100.0,
                200,
                Easing.CubicOut);
        }

        public void ProgressUpdate()
        {
            IncreaseButton.IsEnabled = progressPercent < 100;
            DecreaseButton.IsEnabled = progressPercent > 0;

            ProgressLabel.Text = $"{progressPercent}%";
        }
    }
}
