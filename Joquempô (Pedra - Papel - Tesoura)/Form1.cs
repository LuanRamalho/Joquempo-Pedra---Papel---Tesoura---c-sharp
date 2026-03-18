using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace JokenpoGame
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new GameForm());
        }
    }

    public class GameForm : Form
    {
        private Label lblPlacar;
        private Label lblResultado;
        private PictureBox pbJogador;
        private PictureBox pbCPU;
        private int pontosJogador = 0;
        private int pontosCPU = 0;

        // Caminhos para as imagens (certifique-se de que os arquivos existam na pasta do executável)
        private string pathPedra = "pedra.png";
        private string pathPapel = "papel.png";
        private string pathTesoura = "tesoura.png";

        public GameForm()
        {
            this.Text = "Jokenpô - Pedra, Papel e Tesoura";
            this.Size = new Size(500, 450); // Aumentado para acomodar as imagens
            this.StartPosition = FormStartPosition.CenterScreen;

            // Verifica se as imagens existem antes de iniciar
            if (!File.Exists(pathPedra) || !File.Exists(pathPapel) || !File.Exists(pathTesoura))
            {
                MessageBox.Show("Certifique-se de que os arquivos 'pedra.png', 'papel.png' e 'tesoura.png' estejam na mesma pasta do executável.", "Imagens Não Encontradas", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }

            ConfigurarInterface();
        }

        private void ConfigurarInterface()
        {
            // Label de Placar
            lblPlacar = new Label() { Text = "Jogador: 0 | CPU: 0", Top = 20, Left = 150, Width = 200, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 12, FontStyle.Bold) };
            
            // Label de Resultado da Rodada
            lblResultado = new Label() { Text = "Escolha uma opção!", Top = 60, Left = 50, Width = 400, Height = 40, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Arial", 10, FontStyle.Bold) };

            // PictureBoxes para mostrar as escolhas
            Label lblEscolhaJogador = new Label() { Text = "Sua Escolha:", Top = 110, Left = 80, Width = 100, TextAlign = ContentAlignment.MiddleCenter };
            pbJogador = new PictureBox() { Top = 140, Left = 80, Width = 100, Height = 100, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            Label lblEscolhaCPU = new Label() { Text = "Escolha da CPU:", Top = 110, Left = 300, Width = 100, TextAlign = ContentAlignment.MiddleCenter };
            pbCPU = new PictureBox() { Top = 140, Left = 300, Width = 100, Height = 100, SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle };

            // Botões com texto e (opcionalmente) ícones pequenos
            Button btnPedra = new Button() { Text = "Pedra", Top = 280, Left = 80, Width = 100, Height = 40 };
            Button btnPapel = new Button() { Text = "Papel", Top = 280, Left = 200, Width = 100, Height = 40 };
            Button btnTesoura = new Button() { Text = "Tesoura", Top = 280, Left = 320, Width = 100, Height = 40 };

            // Eventos
            btnPedra.Click += (s, e) => Jogar(0);   // 0 = Pedra
            btnPapel.Click += (s, e) => Jogar(1);   // 1 = Papel
            btnTesoura.Click += (s, e) => Jogar(2); // 2 = Tesoura

            this.Controls.Add(lblPlacar);
            this.Controls.Add(lblResultado);
            this.Controls.Add(lblEscolhaJogador);
            this.Controls.Add(pbJogador);
            this.Controls.Add(lblEscolhaCPU);
            this.Controls.Add(pbCPU);
            this.Controls.Add(btnPedra);
            this.Controls.Add(btnPapel);
            this.Controls.Add(btnTesoura);
        }

        private void Jogar(int escolhaJogador)
        {
            string[] opcoes = { "Pedra", "Papel", "Tesoura" };
            string[] caminhosImagens = { pathPedra, pathPapel, pathTesoura };

            Random rand = new Random();
            int escolhaCPU = rand.Next(0, 3);

            // Atualiza as imagens das escolhas
            pbJogador.Image = Image.FromFile(caminhosImagens[escolhaJogador]);
            pbCPU.Image = Image.FromFile(caminhosImagens[escolhaCPU]);

            string resultado = "";

            if (escolhaJogador == escolhaCPU)
            {
                resultado = $"EMPATE! Ambos escolheram {opcoes[escolhaJogador]}.";
            }
            else if ((escolhaJogador == 0 && escolhaCPU == 2) || // Pedra quebra Tesoura
                     (escolhaJogador == 1 && escolhaCPU == 0) || // Papel embrulha Pedra
                     (escolhaJogador == 2 && escolhaCPU == 1))   // Tesoura corta Papel
            {
                resultado = $"VOCÊ VENCEU! {opcoes[escolhaJogador]} vence {opcoes[escolhaCPU]}.";
                pontosJogador++;
            }
            else
            {
                resultado = $"CPU VENCEU! {opcoes[escolhaCPU]} vence {opcoes[escolhaJogador]}.";
                pontosCPU++;
            }

            lblResultado.Text = resultado;
            lblPlacar.Text = $"Jogador: {pontosJogador} | CPU: {pontosCPU}";
        }
    }
}