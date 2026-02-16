using System;

namespace Module4;

public partial class WellnessApp : ContentPage
{
    private string _selectedGender = "Male";

    public WellnessApp()
    {
        InitializeComponent();
                
        SetGender(_selectedGender);
        UpdateLiveLabels();    
    }

    private void OnGenderTapped(object sender, TappedEventArgs e)
    {
        var gender = (sender as TapGestureRecognizer)?.CommandParameter?.ToString()
                      ?? e.Parameter?.ToString();

        if (string.IsNullOrWhiteSpace(gender)) return;
        SetGender(gender);
    }

    private void SetGender(string gender)
    {
        _selectedGender = gender;

        bool isMale = string.Equals(_selectedGender, "Male", StringComparison.OrdinalIgnoreCase);

        MaleBorder.Stroke = isMale ? Colors.DodgerBlue : Colors.LightGray;
        MaleBorder.BackgroundColor = isMale ? Color.FromArgb("#1A1E90FF") : Colors.Transparent;

        FemaleBorder.Stroke = !isMale ? Colors.HotPink : Colors.LightGray;
        FemaleBorder.BackgroundColor = !isMale ? Color.FromArgb("#1AFF69B4") : Colors.Transparent;

        _selectedGender = isMale ? "Male" : "Female";
    }

    private void OnAnySliderChanged(object sender, ValueChangedEventArgs e) => UpdateLiveLabels();


    private void UpdateLiveLabels()
    {
        SleepValueLabel.Text = $"{SleepSlider.Value:F1} h";
        StressValueLabel.Text = $"{Math.Round(StressSlider.Value):0}";
        ActivityValueLabel.Text = $"{Math.Round(ActivitySlider.Value):0} min";
    }

    private async void OnNextClicked(object sender, EventArgs e)
    {
       Navigation.PushAsync(new ResultsPage(_selectedGender, SleepSlider.Value, StressSlider.Value, ActivitySlider.Value));
    }

}
