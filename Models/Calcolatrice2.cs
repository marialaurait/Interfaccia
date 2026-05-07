namespace Interfaccia.Models
{
    public class Calcolatrice2 : ICalcolatrice2
    {
        //implemento tutti i metodi(funzionalità
        public double Divisione(int a, int b)
        {
            return a / b;
        }

        public double Prodotto(int a, int b)
        {
            return a * b;
        }

        public double Somma(int a, int b)
        {
            return a + b; 
        }

        public double Sottrazione(int a, int b)
        {
            return a - b;
        }
    }
}
