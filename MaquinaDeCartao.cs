
    public class MaquinaDeCartao
    {
        private string _modelo;
        private string _formato;
        private string _cor;

        public MaquinaDeCartao(string modelo, string formato, string cor)
        {
            _modelo = modelo;
            _formato = formato;
            _cor = cor;
        }

        public string getmodelo() {return _modelo;}
        public string setmodelo(string modelo) {_modelo = modelo;}
        public string getformato() {return _formato;}
        public string setformato(string formato) {_formato = formato;}
        public string getcor() {return _cor;}
        public string setcor(string cor) {_cor = cor;}

        public void pressionar()
    {
        Console.WriteLine("pressionado...");
    }

    public void carregar()
    {
        Console.WriteLine("Carregado...");
    }

    public void inserrir()
    {
        Console.WriteLine("Inserido...");
    }

    }
