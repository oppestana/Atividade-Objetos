

public class Garrafa
    {
        private string _cor;
        
        private string _fomato;
        
        private int _peso;


        public Garrafa (string cor, string formato, int peso)
        {
            _cor = cor;
            _fomato = formato;
            _peso = peso;
        }


    public string getCor() {return _cor;}
    
    public void setCor(string cor) {this._cor = cor;}

    public string getFormato() {return _fomato;}

    public void setFormato(string formato) {this._fomato = formato;}

    public int getPeso() {return _peso;}

    public void setPeso(int peso) {this._peso = peso;}

    public void beber()
    {
        Console.WriteLine("Bebendo...");
    }

    public void encher()
    {
        Console.WriteLine("Garrafa cheia");
    }
}
