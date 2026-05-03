#nullable enable
using System.ComponentModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace MauiAppJogoDaVelha.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string vez = "X";
        private string[,] matriz;
        private int contagem;

        public string TextoBotao1 => matriz[0, 0] ?? string.Empty;
        public string TextoBotao2 => matriz[0, 1] ?? string.Empty;
        public string TextoBotao3 => matriz[0, 2] ?? string.Empty;
        public string TextoBotao4 => matriz[1, 0] ?? string.Empty;
        public string TextoBotao5 => matriz[1, 1] ?? string.Empty;
        public string TextoBotao6 => matriz[1, 2] ?? string.Empty;
        public string TextoBotao7 => matriz[2, 0] ?? string.Empty;
        public string TextoBotao8 => matriz[2, 1] ?? string.Empty;
        public string TextoBotao9 => matriz[2, 2] ?? string.Empty;

        // Propriedade pública para expor a vez (corrige CS0103 ao usar nameof(Vez))
        public string Vez => vez;

        public ICommand FazerJogadaCommand { get; }
        public ICommand RestartCommand { get; }

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainViewModel()
        {
            matriz = new string[3, 3];
            FazerJogadaCommand = new Command<string>(OnCellClicked);
            RestartCommand = new Command(RestartGame);
        }

        private void OnCellClicked(string cellId)
        {
            var indices = cellId.Split(',');
            int row = int.Parse(indices[0]);
            int col = int.Parse(indices[1]);

            if (string.IsNullOrEmpty(matriz[row, col]))
            {
                matriz[row, col] = vez;
                contagem++;

                OnPropertyChanged($"TextoBotao{row * 3 + col + 1}");

                if (CheckWinner(vez))
                {
                    Application.Current.MainPage?.DisplayAlert("Parabéns!", $"O {vez} ganhou!", "OK");
                    RestartGame();
                }
                else if (contagem == 9)
                {
                    Application.Current.MainPage?.DisplayAlert("Empate!", "Deu Velha!", "OK");
                    RestartGame();
                }
                else
                {
                    vez = (vez == "X") ? "O" : "X";
                    OnPropertyChanged(nameof(Vez));
                }
            }
        }

        private void RestartGame()
        {
            matriz = new string[3, 3];
            contagem = 0;
            vez = "X";

            for (int i = 1; i <= 9; i++)
            {
                OnPropertyChanged($"TextoBotao{i}");
            }

            OnPropertyChanged(nameof(Vez));
        }

        private bool CheckWinner(string player)
        {
            for (int i = 0; i < 3; i++)
            {
                if (matriz[i, 0] == player && matriz[i, 1] == player && matriz[i, 2] == player) return true;
                if (matriz[0, i] == player && matriz[1, i] == player && matriz[2, i] == player) return true;
            }

            if (matriz[0, 0] == player && matriz[1, 1] == player && matriz[2, 2] == player) return true;
            if (matriz[0, 2] == player && matriz[1, 1] == player && matriz[2, 0] == player) return true;

            return false;
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}