namespace BmiApp;

public partial class MainPage : ContentPage
{
    bool _isImperial = false;

    public MainPage()
    {
        InitializeComponent();
    }

    void OnUnitToggled(object sender, ToggledEventArgs e)
    {
        _isImperial = e.Value;
        HeightEntry.Text = string.Empty;
        WeightEntry.Text = string.Empty;
        ResultCard.IsVisible = false;

        HeightLabel.Text = _isImperial ? "Height (inches)" : "Height (cm)";
        WeightLabel.Text = _isImperial ? "Weight (lbs)" : "Weight (kg)";
        HeightEntry.Placeholder = _isImperial ? "e.g. 69" : "e.g. 175";
        WeightEntry.Placeholder = _isImperial ? "e.g. 154" : "e.g. 70";
    }

    void OnCalculateClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(HeightEntry.Text, out double height) ||
            !double.TryParse(WeightEntry.Text, out double weight) ||
            height <= 0 || weight <= 0)
        {
            DisplayAlert("Invalid Input", "Please enter valid height and weight values.", "OK");
            return;
        }

        double bmi;
        if (_isImperial)
        {
            // BMI = (weight in lbs * 703) / (height in inches)^2
            bmi = (weight * 703) / (height * height);
        }
        else
        {
            // BMI = weight(kg) / height(m)^2
            double heightM = height / 100.0;
            bmi = weight / (heightM * heightM);
        }

        var (category, advice, color) = GetBmiInfo(bmi);

        BmiValueLabel.Text = bmi.ToString("F1");
        BmiCategoryLabel.Text = category;
        BmiAdviceLabel.Text = advice;
        BmiValueLabel.TextColor = color;
        BmiCategoryLabel.TextColor = color;
        ResultCard.IsVisible = true;
    }

    static (string category, string advice, Color color) GetBmiInfo(double bmi) => bmi switch
    {
        < 18.5 => ("Underweight", "Consider consulting a nutritionist to gain healthy weight.", Color.FromArgb("#2196F3")),
        < 25.0 => ("Normal Weight", "Great job! Maintain your healthy lifestyle.", Color.FromArgb("#4CAF50")),
        < 30.0 => ("Overweight", "A balanced diet and regular exercise can help.", Color.FromArgb("#FF9800")),
        _      => ("Obese", "Please consult a healthcare professional for guidance.", Color.FromArgb("#F44336"))
    };
}