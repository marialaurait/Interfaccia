namespace Interfaccia.Models
{
    public class Calcolatrice2 : ICalcolatrice2
    {
        //implemento tutti i metodi(funzionalità
        public double Divisione(double a, double b)
        {
            return a / b;
        }

        public double Prodotto(double a, double b)
        {
            return a * b;
        }

        public double Somma(double a, double b)
        {
            return a + b; 
        }

        public double Sottrazione(double a, double b)
        {
            return a - b;
        }
    }
}
