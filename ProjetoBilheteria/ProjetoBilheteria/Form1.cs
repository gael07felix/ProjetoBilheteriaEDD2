using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ProjetoBilheteria
{
    public partial class Form1 : Form
    {
        // Matriz das poltronas
        // 0 = Vaga
        // 1 = Inteira
        // 2 = Meia entrada
        private int[,] poltronas = new int[15, 40];

        // Componentes criados dinamicamente
        private Button btnFaturamento;
        private Label lblFaturamento;

        public Form1()
        {
            InitializeComponent();

            CriarInterface();
        }

        // =========================================================
        // CRIAÇÃO DA INTERFACE
        // =========================================================

        private void CriarInterface()
        {
            // Configurações da janela
            this.Text = "Sistema de Bilheteria";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Cria as 600 poltronas
            CriarPoltronas();

            // Cria botão de faturamento
            CriarBotaoFaturamento();

            // Cria label do faturamento
            CriarLabelFaturamento();
        }

        // =========================================================
        // CRIAÇÃO DAS 600 POLTRONAS
        // =========================================================

        private void CriarPoltronas()
        {
            int largura = 22;
            int altura = 22;

            int espacamentoHorizontal = 3;
            int espacamentoVertical = 3;

            int inicioX = 30;
            int inicioY = 30;

            // 15 fileiras
            for (int fileira = 0; fileira < 15; fileira++)
            {
                // 40 poltronas por fileira
                for (int poltrona = 0; poltrona < 40; poltrona++)
                {
                    Button botao = new Button();

                    // Tamanho
                    botao.Width = largura;
                    botao.Height = altura;

                    // Posição
                    botao.Left = inicioX +
                                 poltrona * (largura + espacamentoHorizontal);

                    botao.Top = inicioY +
                                fileira * (altura + espacamentoVertical);

                    // Texto inicial
                    botao.Text = (poltrona + 1).ToString();

                    // Guarda a posição da poltrona no botão
                    botao.Tag = new int[] { fileira, poltrona };

                    // Evento de clique
                    botao.Click += BotaoPoltrona_Click;

                    // Adiciona o botão ao formulário
                    this.Controls.Add(botao);
                }
            }
        }

        // =========================================================
        // EVENTO DE CLIQUE DAS POLTRONAS
        // =========================================================

        private void BotaoPoltrona_Click(object sender, EventArgs e)
        {
            Button botao = (Button)sender;

            // Recupera a posição armazenada no Tag
            int[] posicao = (int[])botao.Tag;

            int fileira = posicao[0];
            int poltrona = posicao[1];

            // Verifica se as coordenadas são válidas
            if (fileira < 0 || fileira >= 15 ||
                poltrona < 0 || poltrona >= 40)
            {
                MessageBox.Show(
                    "Coordenada de poltrona inválida.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            // Verifica o estado da poltrona

            // 0 = Vaga
            if (poltronas[fileira, poltrona] == 0)
            {
                ReservarPoltrona(botao, fileira, poltrona);
            }

            // 1 = Inteira
            else if (poltronas[fileira, poltrona] == 1)
            {
                MessageBox.Show(
                    "Esta poltrona já está ocupada com uma entrada inteira.",
                    "Poltrona ocupada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }

            // 2 = Meia
            else if (poltronas[fileira, poltrona] == 2)
            {
                MessageBox.Show(
                    "Esta poltrona já está ocupada com uma meia entrada.",
                    "Poltrona ocupada",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        // =========================================================
        // RESERVA DA POLTRONA
        // =========================================================

        private void ReservarPoltrona(
            Button botao,
            int fileira,
            int poltrona)
        {
            DialogResult resultado = MessageBox.Show(
                "Deseja reservar esta poltrona como INTEIRA?\n\n" +
                "SIM = Entrada Inteira\n" +
                "NÃO = Meia Entrada\n" +
                "CANCELAR = Voltar",
                "Tipo de entrada",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question
            );

            // Cancelou
            if (resultado == DialogResult.Cancel)
            {
                return;
            }

            // Entrada inteira
            if (resultado == DialogResult.Yes)
            {
                poltronas[fileira, poltrona] = 1;

                botao.BackColor = Color.LightGreen;
                botao.Text = "I";
            }

            // Meia entrada
            else if (resultado == DialogResult.No)
            {
                poltronas[fileira, poltrona] = 2;

                botao.BackColor = Color.LightYellow;
                botao.Text = "M";
            }
        }

        // =========================================================
        // BOTÃO FATURAMENTO
        // =========================================================

        private void CriarBotaoFaturamento()
        {
            btnFaturamento = new Button();

            btnFaturamento.Text = "Faturamento";

            btnFaturamento.Width = 130;
            btnFaturamento.Height = 40;

            btnFaturamento.Left = 30;
            btnFaturamento.Top = 550;

            // Evento de clique
            btnFaturamento.Click += BtnFaturamento_Click;

            // Adiciona ao formulário
            this.Controls.Add(btnFaturamento);
        }

        // =========================================================
        // LABEL DO FATURAMENTO
        // =========================================================

        private void CriarLabelFaturamento()
        {
            lblFaturamento = new Label();

            lblFaturamento.AutoSize = true;

            lblFaturamento.Left = 180;
            lblFaturamento.Top = 562;

            lblFaturamento.Text =
                "Qtde de lugares ocupados: 0    " +
                "Valor da bilheteria: R$ 0,00";

            // Adiciona ao formulário
            this.Controls.Add(lblFaturamento);
        }

        // =========================================================
        // CÁLCULO DO FATURAMENTO
        // =========================================================

        private void BtnFaturamento_Click(object sender, EventArgs e)
        {
            int quantidadeOcupados = 0;

            decimal valorTotal = 0;

            // Percorre todas as 600 poltronas
            for (int fileira = 0; fileira < 15; fileira++)
            {
                for (int poltrona = 0; poltrona < 40; poltrona++)
                {
                    int estado = poltronas[fileira, poltrona];

                    // Entrada inteira
                    if (estado == 1)
                    {
                        quantidadeOcupados++;

                        valorTotal += CalcularPreco(
                            fileira,
                            false
                        );
                    }

                    // Meia entrada
                    else if (estado == 2)
                    {
                        quantidadeOcupados++;

                        valorTotal += CalcularPreco(
                            fileira,
                            true
                        );
                    }
                }
            }

            // Atualiza o Label
            lblFaturamento.Text =
                "Qtde de lugares ocupados: " +
                quantidadeOcupados +
                "    Valor da bilheteria: " +
                valorTotal.ToString(
                    "C2",
                    new CultureInfo("pt-BR")
                );
        }

        // =========================================================
        // CÁLCULO DO PREÇO
        // =========================================================

        private decimal CalcularPreco(
            int fileira,
            bool meiaEntrada)
        {
            decimal valor;

            /*
             * A matriz começa no índice 0.
             *
             * Índices:
             *
             * 0 a 4   = Fileiras 1 a 5
             * 5 a 9   = Fileiras 6 a 10
             * 10 a 14 = Fileiras 11 a 15
             */

            // Fileiras 1 a 5
            if (fileira >= 0 && fileira <= 4)
            {
                valor = 50.00m;
            }

            // Fileiras 6 a 10
            else if (fileira >= 5 && fileira <= 9)
            {
                valor = 30.00m;
            }

            // Fileiras 11 a 15
            else if (fileira >= 10 && fileira <= 14)
            {
                valor = 15.00m;
            }

            // Coordenada inválida
            else
            {
                return 0;
            }

            // Meia entrada custa 50% do valor
            if (meiaEntrada)
            {
                valor = valor / 2;
            }

            return valor;
        }

        // =========================================================
        // EVENTO ORIGINAL DO FORM
        // =========================================================

        // Esse método existe porque o Designer do seu projeto
        // já estava configurado para chamar Form1_Load.

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}