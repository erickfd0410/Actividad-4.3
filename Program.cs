using System;

namespace LogicaDifusaControlTemperatura
{
    internal class Program
    {
        // Devuelve un grado de pertenencia entre 0.0 y 1.0 para "temperatura alta"
        static double GradoCalor(double temp)
        {
            if (temp <= 25.0)
                return 0.0;
            if (temp >= 45.0)
                return 1.0;

            return (temp - 25.0) / (45.0 - 25.0);
        }

        // Regla difusa: a mayor grado de calor, mayor potencia proporcional del ventilador
        static (double nivelCalor, double potenciaVentilador) ControlarEnfriamiento(double temperaturaC)
        {
            double nivelCalor = GradoCalor(temperaturaC);
            double potenciaVentilador = Math.Round(nivelCalor * 100.0, 1);
            return (nivelCalor, potenciaVentilador);
        }

        static void Main()
        {
            double[] lecturasTemperatura = { 22, 30, 35, 48 };

            foreach (double t in lecturasTemperatura)
            {
                var (grado, potencia) = ControlarEnfriamiento(t);
                Console.WriteLine($"Temp: {t}°C | Grado calor: {grado:F2} | Ventilador: {potencia}%");
            }
        }
    }
}