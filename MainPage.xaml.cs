using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace Aplicaciones_Moviles;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        UpdateColor();
    }

    private void UpdateColor()
    {
        int r = (int)RedSlider.Value;
        int g = (int)GreenSlider.Value;
        int b = (int)BlueSlider.Value;

        Color color = Color.FromRgb(r, g, b);
        this.BackgroundColor = color;

        string hex = $"#{r:X2}{g:X2}{b:X2}";
        HexLabel.Text = hex;
    }

    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateColor();
    }

    private async void OnGenerateClicked(object sender, EventArgs e)
    {
        Random rand = new Random();
        RedSlider.Value = rand.Next(0, 256);
        GreenSlider.Value = rand.Next(0, 256);
        BlueSlider.Value = rand.Next(0, 256);
        // UpdateColor is called automatically via ValueChanged
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        await Clipboard.Default.SetTextAsync(HexLabel.Text);
        await DisplayAlert("Copied", "Color copied to clipboard", "OK");
    }
}
