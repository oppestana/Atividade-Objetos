

    public class Barco
    {
        private string _tamanho;
        private string _Design;
        private int _peso;


        public Barco(string tamanho, string design, int peso)
        {
            _tamanho = tamanho;
            _Design = design;
            _peso = peso;
        }


        public string getTamanho() {return _tamanho;}

        public void setTamanho(string tamanho) {this._tamanho = tamanho;}
        public string getDesign() {return _Design;}
        public void setDesign(string design) {this._Design = design;}
        public int getpeso() {return _peso;}
        public void setpeso(int peso) {this._peso = peso;}


        public void navegar()
        {
            Console.WriteLine("Navegando...");
        }

        public void Boiar()
        {
        Console.WriteLine("Boiando...");
        }

        public void navegar()
    {
        Console.WriteLine();
    }
    
    }

