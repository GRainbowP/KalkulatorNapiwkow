namespace KalkulatorNapiwkow
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void calculateTip(object sender, EventArgs e)
        {
            if (billAmount.Text == null || !billAmount.Text.Trim().All(char.IsNumber))
            {
                totalAmount.Text = "Proszę wpisać poprawną kwotę!";
                return;
            }
            double bill = Convert.ToDouble(billAmount.Text);

            double tipPercentage = Convert.ToDouble(tipSlider.Value.ToString("0"));

            double tip = bill * (tipPercentage / 100);
            double total = bill + tip;

            tipAmount.Text = $"Napiwek: {tip.ToString("0.00")} zł";
            totalAmount.Text = $"Do zapłaty: {total.ToString("0.00")} zł";
        }

        private void tipSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            tipPercentageLabel.Text = $"{tipSlider.Value.ToString("0")}%";
        }

        private void clearFields(object sender, EventArgs e)
        {
            billAmount.Text = string.Empty;
            tipSlider.Value = 15;
            tipAmount.Text = string.Empty;
            totalAmount.Text = string.Empty;
        }
    }
}
