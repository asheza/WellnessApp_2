using System;

namespace Module4;
public partial class ResultsPage : ContentPage
{
    private readonly string _gender;
    private readonly string _status;

    public ResultsPage(string gender, double sleepHours, double stressLevel, double activityMinutes)
    {
        InitializeComponent();

        _gender = gender;

        int score = ComputeScore(sleepHours, stressLevel, activityMinutes);
        _status = GetStatus(score);

        ScoreLabel.Text = score.ToString();
        StatusLabel.Text = $"Status: {_status}";
    }

    private static int ComputeScore(double sleepHours, double stressLevel, double activityMinutes)
    {
        double ScoreLabel = (sleepHours * 8) - (stressLevel * 5) + (activityMinutes * 0.5);
        double clampedscore = Math.Max(0, Math.Min(100, ScoreLabel));
        return (int)Math.Round(clampedscore, MidpointRounding.AwayFromZero);
    }

    private static string GetStatus(int score)
    {
        if (score >= 80) return "Excellent";
        if (score >= 60) return "Good";
        if (score >= 40) return "Fair";
        return "Poor";
    }

    private async void OnRecommendationsClicked(object sender, EventArgs e)
    {
        Navigation.PushAsync(new RecommendationsPage(_gender, _status));
    }

    private async void OnBackToInputsClicked(object sender, EventArgs e)
    {
        Navigation.PopToRootAsync();
    }

}