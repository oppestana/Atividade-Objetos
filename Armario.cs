
    public class Armario
    {
        private string _tamano;
        private int _capacidade;
        private string _marca;

        public Armario(string tamano, int capacidade, string marca)
        {
            _tamano = tamano;
            _capacidade = capacidade;
            _marca = marca;
        }

        public string getTamanho() {return _tamano;}
        public void setTamanho(string tamano) {_tamano = tamano;}
        public int getCapacidade() {return _capacidade;}
        public void setCapacidade(int capacidade) {_capacidade = capacidade;}
        public string getMarca() {return _marca;}
        public void setMarca(string marca) {this._marca = marca;}

        public void Armazenar()
        {
            Console.WriteLine("Armazenando...");
        }

        public void Abrir()
        {
            Console.WriteLine("Abrindo...");
        }

        public void Fechar()
        {
            Console.WriteLine("Fechando...");
        }

    }
