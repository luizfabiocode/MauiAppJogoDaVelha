namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";
        Button[,] matriz;
        int contagem = 0;

        public MainPage()
        {
            InitializeComponent();

            // Inicializa a matriz para que o verificador possa percorrer os botões
            matriz = new Button[3, 3] {
                { btn10, btn11, btn12 },
                { btn13, btn14, btn15 },
                { btn16, btn17, btn18 }
            };
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;
            btn.Text = vez;
            contagem++; // Aumenta 1 a cada jogada

            if (VerificarGanhador(vez))
            {
                await DisplayAlert("Parabéns!", $"O {vez} ganhou!", "OK");
                Zerar();
            }
            // Se não houve ganhador e já foram 9 jogadas, é empate
            else if (contagem == 9)
            {
                await DisplayAlert("Empate!", "Deu Velha!", "OK");
                Zerar();
            }
            else
            {
                vez = (vez == "X") ? "O" : "X";
            }
        }

        // Este é o método que o botão "Reiniciar Partida" do XAML vai chamar
        private void BtnReiniciar_Clicked(object sender, EventArgs e)
        {
            Zerar();
        }

        void Zerar()
        {
            // Em vez de limpar um por um, usamos a matriz que você já tem
            foreach (var b in matriz)
            {
                b.Text = "";
                b.IsEnabled = true;
            }

            // Reinicia as variáveis de controle
            vez = "X";
            contagem = 0;
        }

        bool VerificarGanhador(string v)
        {
            // Verifica Linhas e Colunas usando laço de repetição
            for (int i = 0; i < 3; i++)
            {
                if (matriz[i, 0].Text == v && matriz[i, 1].Text == v && matriz[i, 2].Text == v) return true;
                if (matriz[0, i].Text == v && matriz[1, i].Text == v && matriz[2, i].Text == v) return true;
            }

            // Verifica Diagonais
            if (matriz[0, 0].Text == v && matriz[1, 1].Text == v && matriz[2, 2].Text == v) return true;
            if (matriz[0, 2].Text == v && matriz[1, 1].Text == v && matriz[2, 0].Text == v) return true;

            return false;
        }

    } // Fecha Classe
} // Fecha Namespace