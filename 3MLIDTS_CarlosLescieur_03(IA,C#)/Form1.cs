using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace ConverTemp
{
    public partial class Form1 : Form
    {
        private const float ABSOLUTE_ZERO_CELSIUS = -273.15f;
        private const float ABSOLUTE_ZERO_FAHRENHEIT = -459.67f;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                // Determinar cuál campo tiene entrada y convertir
                if (HasValidInput(txtCel.Text))
                {
                    ConvertFromCelsius();
                }
                else if (HasValidInput(txtFah.Text))
                {
                    ConvertFromFahrenheit();
                }
                else if (HasValidInput(txtKel.Text))
                {
                    ConvertFromKelvin();
                }
                else
                {
                    MessageBox.Show("Por favor, ingrese un valor numérico válido en uno de los campos.",
                                  "Entrada Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error durante la conversión: {ex.Message}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Métodos de Conversión

        private void ConvertFromCelsius()
        {
            if (!TryParseTemperature(txtCel.Text, out float celsius))
                return;

            if (!IsValidCelsius(celsius))
            {
                ShowInvalidTemperatureMessage("Celsius", ABSOLUTE_ZERO_CELSIUS);
                return;
            }

            float fahrenheit = CelsiusToFahrenheit(celsius);
            float kelvin = CelsiusToKelvin(celsius);

            txtFah.Text = FormatTemperature(fahrenheit);
            txtKel.Text = FormatTemperature(kelvin);
        }

        private void ConvertFromFahrenheit()
        {
            if (!TryParseTemperature(txtFah.Text, out float fahrenheit))
                return;

            if (!IsValidFahrenheit(fahrenheit))
            {
                ShowInvalidTemperatureMessage("Fahrenheit", ABSOLUTE_ZERO_FAHRENHEIT);
                return;
            }

            float celsius = FahrenheitToCelsius(fahrenheit);
            float kelvin = CelsiusToKelvin(celsius);

            txtCel.Text = FormatTemperature(celsius);
            txtKel.Text = FormatTemperature(kelvin);
        }

        private void ConvertFromKelvin()
        {
            if (!TryParseTemperature(txtKel.Text, out float kelvin))
                return;

            if (!IsValidKelvin(kelvin))
            {
                ShowInvalidTemperatureMessage("Kelvin", 0);
                return;
            }

            float celsius = KelvinToCelsius(kelvin);
            float fahrenheit = CelsiusToFahrenheit(celsius);

            txtCel.Text = FormatTemperature(celsius);
            txtFah.Text = FormatTemperature(fahrenheit);
        }

        #endregion

        #region Fórmulas de Conversión

        private static float CelsiusToFahrenheit(float celsius) => (celsius * 9.0f / 5.0f) + 32.0f;

        private static float FahrenheitToCelsius(float fahrenheit) => (fahrenheit - 32.0f) * 5.0f / 9.0f;

        private static float CelsiusToKelvin(float celsius) => celsius + 273.15f;

        private static float KelvinToCelsius(float kelvin) => kelvin - 273.15f;

        #endregion

        #region Métodos de Validación

        private static bool HasValidInput(string input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }

        private static bool TryParseTemperature(string input, out float temperature)
        {
            return float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out temperature);
        }

        private static bool IsValidCelsius(float celsius) => celsius >= ABSOLUTE_ZERO_CELSIUS;

        private static bool IsValidFahrenheit(float fahrenheit) => fahrenheit >= ABSOLUTE_ZERO_FAHRENHEIT;

        private static bool IsValidKelvin(float kelvin) => kelvin >= 0;

        #endregion

        #region Métodos de Utilidad

        private static string FormatTemperature(float temperature)
        {
            return temperature.ToString("F2", CultureInfo.InvariantCulture);
        }

        private void ClearAllFields()
        {
            txtCel.Clear();
            txtFah.Clear();
            txtKel.Clear();
            txtCel.Focus(); // Colocar el cursor en el primer campo
        }

        private static void ShowInvalidTemperatureMessage(string scale, float minimumValue)
        {
            MessageBox.Show($"La temperatura en {scale} no puede ser menor a {minimumValue:F2}°.",
                          "Temperatura Inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        #endregion

        private void btnClean_Click_1(object sender, EventArgs e)
        {
            ClearAllFields();
        }
    }
}
