
    public class Livro
    {
        private string _autor;
        private string _genero;
        private int _qtdpaginas;

        public Livro(string autor, string genero, int qtdpaginas)
        {
            _autor = autor;
            _genero = genero;
            _qtdpaginas = qtdpaginas;
        }

        public string getautor() {return _autor;}
        public string setautor(string _autor) {this._autor = autor;}
        public string getgenero() {return _genero;}
        public string setgenero(string _genero) {this._genero = genero;}
        public int getqtdpaginas() {return _qtdpaginas;}
        public int setqtdpaginas(int _qtdpaginas) {this._qtdpaginas = qtdpaginas;}


        public void abrir()
        {
            Console.WriteLine("Abrindo...");
        }

        public void ler()
        {
            Console.WriteLine("Lendo...");
        }

        public void escrever()
        {
            Console.WriteLine("Escrevendo...");
        }

    }