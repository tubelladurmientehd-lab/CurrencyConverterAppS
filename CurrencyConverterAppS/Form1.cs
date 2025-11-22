using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public class Form1 : Form
    {
        private TextBox txtAmount;
        private ComboBox cbFrom;
        private ComboBox cbTo;
        private Label lblResult;
        private Button btnConvert;

        public Form1()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            // 1. Configuración de la Ventana (Estilo Dark Moderno)
            Text = "Conversor de Divisas";
            Size = new Size(380, 300); // Un poco más alto para que respire
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(32, 32, 32); // Gris oscuro elegante
            FormBorderStyle = FormBorderStyle.FixedDialog; // Ventana fija
            MaximizeBox = false;

            // Fuente general
            Font defaultFont = new Font("Segoe UI", 10);

            // Label: Amount
            var labelAmount = new Label
            {
                Text = "Monto:",
                Location = new Point(30, 30),
                AutoSize = true,
                ForeColor = Color.White, // Texto blanco
                Font = defaultFont
            };

            // Input: TextBox
            txtAmount = new TextBox
            {
                Location = new Point(30, 55),
                Width = 300, // Más ancho y alineado
                Font = defaultFont
            };

            // Dropdown: De (From)
            cbFrom = new ComboBox
            {
                Location = new Point(30, 100),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = defaultFont
            };

            // Dropdown: A (To)
            cbTo = new ComboBox
            {
                Location = new Point(190, 100), // Alineado a la derecha del primero
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = defaultFont
            };

            // Llenar datos
            cbFrom.Items.AddRange(new object[] { "USD", "EUR", "GBP" });
            cbTo.Items.AddRange(new object[] { "USD", "EUR", "GBP" });
            cbFrom.SelectedIndex = 0;
            cbTo.SelectedIndex = 1;

            // Botón: Estilo "Dinero"
            btnConvert = new Button
            {
                Text = "CONVERTIR",
                Location = new Point(30, 150),
                Width = 300,
                Height = 40, // Más alto para clic fácil
                FlatStyle = FlatStyle.Flat, // Estilo plano moderno
                BackColor = Color.ForestGreen, // Verde dinero
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnConvert.FlatAppearance.BorderSize = 0; // Sin borde 3D feo
            btnConvert.Click += ConvertCurrency;

            // Resultado: Grande y llamativo
            lblResult = new Label
            {
                Location = new Point(30, 210),
                AutoSize = true,
                ForeColor = Color.Gold, // Color dorado para el resultado
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Text = "---"
            };

            // Agregar controles
            Controls.Add(labelAmount);
            Controls.Add(txtAmount);
            Controls.Add(cbFrom);
            Controls.Add(cbTo);
            Controls.Add(btnConvert);
            Controls.Add(lblResult);
        }

        private void ConvertCurrency(object sender, EventArgs e)
        {
            // Validación
            if (!double.TryParse(txtAmount.Text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double amount))
            {
                MessageBox.Show("Por favor, introduce un número válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tasas fijas (Ejemplo)
            double usdToEur = 0.92;
            double usdToGbp = 0.78;

            // Lógica local
            double ToUSD(string currency, double value) =>
                currency switch
                {
                    "USD" => value,
                    "EUR" => value / usdToEur,
                    "GBP" => value / usdToGbp,
                    _ => value
                };

            double FromUSD(string currency, double value) =>
                currency switch
                {
                    "USD" => value,
                    "EUR" => value * usdToEur,
                    "GBP" => value * usdToGbp,
                    _ => value
                };

            string from = cbFrom.Text;
            string to = cbTo.Text;

            double valueInUsd = ToUSD(from, amount);
            double result = FromUSD(to, valueInUsd);

            // Mostrar resultado
            lblResult.Text = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1} = {2:F2} {3}", amount, from, result, to);
        }
    }
}
