using System;
using Microsoft.Maui.Controls;
using System.Globalization;


namespace app02
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }


        private void OnCalcularSumaClicked(object sender, EventArgs e)
        {
            // Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) &&
                int.TryParse(Numero2Entry.Text, out int numero2))
            {
                // Calcular la suma
                int suma = numero1 + numero2;
                // Mostrar el resultado en la etiqueta
                ResultadoLabel.Text = $"La suma es: {suma}";
            }
            else
            {
                // Mostrar un mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }

        private void OnCalcularRestaClicked(object sender, EventArgs e)
        {
            // Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) &&
                int.TryParse(Numero2Entry.Text, out int numero2))
            {
                // Calcular la resta
                int resta = numero1 - numero2;
                // Mostrar el resultado en la etiqueta
                ResultadoLabel.Text = $"La resta es: {resta}";
            }
            else
            {
                // Mostrar un mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }

        private void OnCalcularMultiplicaClicked(object sender, EventArgs e)
        {
            // Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) &&
                int.TryParse(Numero2Entry.Text, out int numero2))
            {
                // Calcular la multiplicación
                int multiplicacion = numero1 * numero2;
                // Mostrar el resultado en la etiqueta
                ResultadoLabel.Text = $"La multiplicación es: {multiplicacion}";
            }
            else
            {
                // Mostrar un mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }

        }

        private void OnCalcularDivideClicked(object sender, EventArgs e)
        {
            // Obtener los números ingresados por el usuario
            if (int.TryParse(Numero1Entry.Text, out int numero1) &&
                int.TryParse(Numero2Entry.Text, out int numero2))
            {
                // Verificar que el divisor no sea cero
                if (numero2 != 0)
                {
                    // Calcular la división
                    double division = (double)numero1 / numero2;
                    // Mostrar el resultado en la etiqueta
                    ResultadoLabel.Text = $"La división es: {division.ToString("F2", CultureInfo.InvariantCulture)}";
                }
                else
                {
                    // Mostrar un mensaje de error si el divisor es cero
                    ResultadoLabel.Text = "Error: No se puede dividir entre cero.";
                }
            }
            else
            {
                // Mostrar un mensaje de error si la entrada no es válida
                ResultadoLabel.Text = "Por favor, ingrese números válidos.";
            }
        }
    }
}