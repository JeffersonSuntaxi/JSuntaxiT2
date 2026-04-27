namespace JSuntaxiT2.Views;

using System.Linq;
public partial class Principal : ContentPage
{
	public Principal()
	{
        InitializeComponent();
        //Estudiante por defecto
        estudiantes.SelectedIndex = 0;

        //Fecha actual
        dPFecha.Date = DateTime.Now;


    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Obtener datos de la fecha y la lista 
            string estudiante = estudiantes.SelectedItem?.ToString() ?? "Sin selección";
            string fecha = estudiantes.Items[estudiantes.SelectedIndex].ToString();

            // Convertir a números y crear las variables al mismo tiempo
            bool n1Valida = double.TryParse(txtNota1.Text, out double notaSeg1);
            bool e1Valido = double.TryParse(txtExamen1.Text, out double examen1);
            bool n2Valida = double.TryParse(txtNota2.Text, out double notaSeg2);
            bool e2Valido = double.TryParse(txtExamen2.Text, out double examen2);

            // Validacion que sean números
            if (!n1Valida || !e1Valido || !n2Valida || !e2Valido)
            {
                DisplayAlert("Error", "Ingrese valores numéricos en todas las notas.", "OK");
                return;
            }

            // Rangos de las notas
            double[] notas = { notaSeg1, examen1, notaSeg2, examen2 };
            if (notas.Any(n => n < 0 || n > 10))
            {
                DisplayAlert("Error", "Las notas deben estar entre 0 y 10.", "OK");
                return;
            }

            // Cálculos para las notas finales
            double parcial1 = (notaSeg1 * 0.3) + (examen1 * 0.2);
            double parcial2 = (notaSeg2 * 0.3) + (examen2 * 0.2);
            double notaFinal = parcial1 + parcial2;

            // Mostrar los resultados en los campos de notas parciales
            txtParcial1.Text = parcial1.ToString("F2");
            txtParcial2.Text = parcial2.ToString("F2");

            // Validar el estado del estudiante
            string estado = "";
            if (notaFinal >= 7) estado = "APROBADO";
            else if (notaFinal >= 5) estado = "COMPLEMENTARIO";
            else estado = "REPROBADO";

            // Mensaje
            string mensaje = $"Nombre: {estudiante}\nFecha: {fecha}\n" +
                             $"Parcial 1: {parcial1:F2}\nParcial 2: {parcial2:F2}\n" +
                             $"Nota Final: {notaFinal:F2}\nEstado: {estado}";

            DisplayAlert("Resumen", mensaje, "OK");
        }
        catch (Exception ex)
        {
           DisplayAlert("Error", "Ocurrió un error al calcular el promedio.", "OK");
        }
    }
}
		
