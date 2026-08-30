namespace CITA255_HelloWorld
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"Clicked {count} time";
            if (count >= 1000)
                CounterBtn.Text = $"Ok maybe you should stop ({count})";
            if (count >= 500 && count < 1000)
                CounterBtn.Text = $"Now thats a LOT of clicks! ({count})";
            if (count >= 250 && count < 500)
                CounterBtn.Text = $"Thats a lot of clicks! ({count})";
            if (count >= 100 && count < 250)
                CounterBtn.Text = $"Way to go! ({count})";
            else
                CounterBtn.Text = $"Clicked {count} times";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }
    }
}