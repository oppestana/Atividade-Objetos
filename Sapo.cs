
    public class Sapo
    {
        private string _cor;
        private int _peso;
        private string _nome;


        public Sapo(string cor, int peso, string nome)
        {
            _cor = cor;
            _peso = peso;
            _nome = nome;
        }


        public string getcor() {return _cor;}

        public void setcor(string _cor) {this._cor = cor;}

        public int getpeso() {return peso;}
        
        public void setpeso (int peso) {this._peso = peso;}

        public string getnome() {return _nome;}

        public void setnome(string nome) {this._nome = nome;}

        public void pula()
    {
        Console.WriteLine("Pulando...");
    }

        public void falar()
    {
        Console.WriteLine("O Meste Sapo está falando...");
    }
        
    }