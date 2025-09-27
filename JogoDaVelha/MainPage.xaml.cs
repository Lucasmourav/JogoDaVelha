namespace JogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                vez = "o";
            }
            else
            {
                btn.Text = "o";
                vez = "X";
            }

            if (btn10.Text == "X" &&
                btn11.Text == "X" &&
                btn12.Text == "X")
            {
                DisplayAlert("PARABENS", "O X ganhou", "zerar");
                limpar();
            }

            if (btn20.Text == "X" &&
                btn21.Text == "X" &&
                btn22.Text == "X")
            {
                DisplayAlert("PARABENS", "O X ganhou", "zerar");
                limpar();
            }

            if (btn30.Text == "X" &&
                btn31.Text == "X" &&
                btn32.Text == "X")
            {
                DisplayAlert("PARABENS", "O X ganhou", "zerar");
                limpar();
            }

            if (btn10.Text == "O" &&
                btn11.Text == "O" &&
                btn12.Text == "O")
            {
                DisplayAlert("PARABENS", "O O ganhou", "zerar");
                limpar();
            }

            if (btn20.Text == "O" &&
                btn21.Text == "O" &&
                btn22.Text == "O")
            {
                DisplayAlert("PARABENS", "O O ganhou", "zerar");
                limpar();
            }

            if (btn30.Text == "O" &&
                btn31.Text == "O" &&
                btn32.Text == "O")
            {
                DisplayAlert("PARABENS", "O O ganhou", "zerar");
                limpar();
            }
        }


        void limpar()
        {

        }
    }

}
