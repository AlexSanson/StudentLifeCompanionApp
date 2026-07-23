namespace StudentLifeCompanionApp
{
    public partial class PlannerPage : ContentPage
    {
        string selectedSubject;
        string studyDate;
        string studyTime;
        int stepperNumber;
        string checkboxChecked;

        public PlannerPage()
        {
            InitializeComponent();
            PlannerDatePicker.MaximumDate = DateTime.Today.AddDays(30);
            PlannerDatePicker.MinimumDate = DateTime.Today;
            PlannerDatePicker.Date = DateTime.Today;
        }

        public void StepperUpdate(object sender, ValueChangedEventArgs e)
        {
            stepperNumber = (int)e.NewValue;
            SessionAmount.Text = stepperNumber.ToString();
        }

        private void SavePlanClicked(object sender, EventArgs e)
        {
            selectedSubject = PlannerPicker.SelectedItem?.ToString();
            studyDate = PlannerDatePicker.Date.ToString("dddd, MMMM");
            DateTime time = DateTime.Today.Add(PlannerTimePicker.Time);
            studyTime = time.ToString("hh:mm tt");
            stepperNumber = (int)PlannerStepper.Value;
            checkboxChecked = PlannerCheckBox.IsChecked ? "Yes" : "No";

            if (string.IsNullOrEmpty(selectedSubject))
            {
                DisplayAlert("Error", "Please select a subject.", "OK");
                return;
            }

            PlanResults.Text = $"Subject: {selectedSubject}\n" +
                $"Date: {studyDate}\n" +
                $"Time: {studyTime}\n" +
                $"Study sessions: {stepperNumber}\n" +
                $"Plan Confirmed: {checkboxChecked}";
        }
    }
}