namespace MauiAppjogodavelha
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
                vez = "O";
            }
            else
            {
                btn.Text = "0";
                vez = "X";
            }//fechar o if
            /*Verificando se o X ganhou na primeira linha*/
            if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
            {
                DisplayAlert("Parabéns", "O jogador X ganhou!", "OK");
                Zerar();
            }//fechar o if

        }//fechar o método

        void Zerar()
                    {
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";
            

            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;
        }
    }//fechar a classe

}//fechar o namespace
