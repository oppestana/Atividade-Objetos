
    public class ChapeuRock
    {
        private string _cor;
        private int _tamanho;
        private int _altura;


        public ChapeuRock(string cor, int tamanho, int altura)
        {
            _cor = cor;
            _tamanho = tamanho;
            _altura = altura;
        }

        public string getCor() {return _cor;}
        public void setCor(string cor) {return _tamanho;}
        public string getTamanho() {return _tamanho;}
        public void setTamanho(int _tamanho) {return _tamanho;}
        public string getAltura() {return _altura;}
        public void setaltura(int _altura) {return _altura;}


        public void vestir()
    {
        COnsole.WriteLine("Vestindo...");
    }

        public void cobrir()
    {
        Console.WriteLine("Cobrindo...");
    }

    }