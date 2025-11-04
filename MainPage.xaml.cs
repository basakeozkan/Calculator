namespace MauiApp1;

public partial class MainPage : ContentPage
{
    double firstNumber = 0;
    string operation = "";

    public MainPage()
    {
        InitializeComponent();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        if (double.TryParse(NumberEntry.Text, out firstNumber))
        {
            operation = "add";
            NumberEntry.Text = "";
        }
        else
        {
            DisplayAlert("Error", "Please enter a valid number.", "OK");
        }
    }

    private void OnSubtractClicked(object sender, EventArgs e)
    {
        if (double.TryParse(NumberEntry.Text, out firstNumber))
        {
            operation = "subtract";
            NumberEntry.Text = "";
        }
        else
        {
            DisplayAlert("Error", "Please enter a valid number.", "OK");
        }
    }

    private void OnMultiplyClicked(object sender, EventArgs e)
    {
        if (double.TryParse(NumberEntry.Text, out firstNumber))
        {
            operation = "multiply";
            NumberEntry.Text = "";
        }
        else
        {
            DisplayAlert("Error", "Please enter a valid number.", "OK");
        }
    }

    private void OnDivideClicked(object sender, EventArgs e)
    {
        if (double.TryParse(NumberEntry.Text, out firstNumber))
        {
            operation = "divide";
            NumberEntry.Text = "";
        }
        else
        {
            DisplayAlert("Error", "Please enter a valid number.", "OK");
        }
    }

    private void OnEqualsClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(NumberEntry.Text, out double secondNumber))
        {
            DisplayAlert("Error", "Please enter a valid number.", "OK");
            return;
        }

        double result = 0;

        switch (operation)
        {
            case "add":
                result = firstNumber + secondNumber;
                break;
            case "subtract":
                result = firstNumber - secondNumber;
                break;
            case "multiply":
                result = firstNumber * secondNumber;
                break;
            case "divide":
                if (secondNumber == 0)
                {
                    DisplayAlert("Error", "Please create a valid operation.", "OK");
                    return;
                }
                result = firstNumber / secondNumber;
                break;
            default:
                DisplayAlert("Error", "Please select an operation.", "OK");
                return;
        }

        ResultLabel.Text = $"Result: {result}";
        NumberEntry.Text = "";
        firstNumber = result;
    }
}
