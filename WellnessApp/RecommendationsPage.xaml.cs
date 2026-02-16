using System;

namespace Module4;

public partial class RecommendationsPage : ContentPage
{

    private readonly string _gender;
    private readonly string _status;

    public RecommendationsPage(string gender, string status)
    {
        InitializeComponent();

        _gender = gender;
        _status = status;

        HeaderLabel.Text = $"{_status} — {_gender}";
        RecommendationLabel.Text = GetRecommendation(_gender, _status);
    }

    private static string GetRecommendation(string gender, string status)
    {
        bool isMale = string.Equals(gender, "Male", StringComparison.OrdinalIgnoreCase);

        return status switch
        {
            "Excellent" => isMale
                ? "Maintain routine; include resistance training 2–3× per week; ensure protein intake across meals."
                : "Keep strong habits; add yoga/pilates for recovery; prioritize calcium + vitamin D intake.",

            "Good" => isMale
                ? "Improve recovery with an earlier bedtime; add 15 min of light cardio or stretching; keep hydration steady."
                : "Boost energy with a balanced breakfast; add 15 min of walking; focus on iron-rich foods if feeling low.",

            "Fair" => isMale
                ? "Aim for +1 hour of sleep; reduce caffeine after noon; schedule light mobility or an easy walk."
                : "Increase sleep consistency; reduce evening screen time; include calming routines like meditation or journaling.",

            _ => isMale
                ? "Rest today; avoid strenuous workouts; focus on hydration and 20–30 min of gentle walking."
                : "Prioritize rest and self-care; consider a short nap if possible; gentle yoga/stretching only."
        };
    }

    private async void OnBackToResultsClicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private async void OnBackToInputsClicked(object sender, EventArgs e)
    {
        Navigation.PopToRootAsync();

    }
}

   

