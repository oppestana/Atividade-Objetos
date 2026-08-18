
    public class Projetor
    {
        private string _marca;
        private string _resolucao;
        private string _tamanho;


        public Projetor(string marca, string resolucao, string tamanho)
        {
            _marca = marca;
            _resolucao = resolucao;
            _tamanho = tamanho;
        }

        public string getmarca() {return _marca;}
        public string setmarca(string marca) {_marca = marca;}
        public string getresolucao() {return _resolucao;}
        public string setresolucao(string resolucao) {_resolucao = resolucao;}
        public string gettamanho() {return _tamanho;}
        public string settamanho(string tamanho) {_tamanho = tamanho;}

        public void projetar()
        {
            Console.WriteLine("Projetando...");
        }

        public void desligar()
        {
            Console.WriteLine("Desligando...");
        }

        public void ligar()
        {
            Console.WriteLine("Ligando...");
        }

    }