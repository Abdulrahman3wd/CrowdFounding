namespace CrowdFounding
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }


        public void TapGestureRecognizer_Tapped(object sender , TappedEventArgs e)
        {
            DisplayAlert("Alert", "Register Clicked!", "Cancel");
        }



    }

}
