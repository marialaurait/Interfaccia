namespace Interfaccia.Models
{
    public interface ICalcolatrice2
    {
        //dichiara i metodi che permette usare dall utente
        public double Somma(int a, int b);
        public double Sottrazione(int a, int b);
        public double Prodotto(int a, int b);
        public double? Divisione(int a, int b);




    }
}
