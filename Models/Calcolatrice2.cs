namespace Interfaccia.Models
{
    public class Calcolatrice2 : ICalcolatrice2
    {
        //implemento tutti i metodi(funzionalità
        public double? Divisione(int a, int b)
        {
            if (b != 0)
            {
                return (double)a / (double)b;
            }
            else
            {
                return null;
            }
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
        //metodo privato, non è accessibile dall'esterno, è una funzionalità che serve solo all'interno della classe
        private string Concatena(string s1, string s2)
        {
            return s1 + s2; 
        }
    }
}
