namespace Interfaccia.Models
{
    public class Calcolatrice
    {
        private int a { get; set; }
        private int b { get; set; }
        public Calcolatrice (int x, int y)
        {
            this.a = x;
            this.b = y;
        }//Calcolatrice

        //public int Operazione(int c, int d)
        //{
        //    int risultato = 0;

        //    return risultato;
        //}//Operazione

        public int Somma()
        {
            int risultato = 0;
            risultato = this.a + this.b;
            return risultato;
        }//Somma

        public int Sottrazione()
        {
            int risultato = 0;
            risultato = this.a - this.b;
            return risultato;
        }//Sottrazione

    }
}
