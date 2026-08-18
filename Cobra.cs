
    public class Cobra
    {
        private string _cor;
        private int _tamanho;
        private string _dna;


        public Cobra(string cor, int tamanho, string dna)
        {
            _cor = cor;
            _tamanho = tamanho;
            _dna = dna;
        }

        public string getCor() {return _cor;}
        public void setCor(string cor) {this._cor = cor;}
        public int getTamanho() {return _tamanho;}
        public void setTamanho(int tamanho) {this._tamanho = tamanho;}
        public string getDna() {return _dna;}
        public void setDna(string dna) {this._dna = dna;}



        public void Morde()
    {
        Console.WriteLine("Mordendo...");
    }

        public void anda()
    {
        Console.WriteLine("Andando...");
    }

    
    }
