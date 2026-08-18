
    public class ArCondicionado
    {
        private string _marca;
        private string _tamanho;
        private string _qtdpas;

        public ArCondicionado(string marca, string tamanho, string qtdpas)
        {
            _marca = marca;
            _tamanho = tamanho;
            _qtdpas = qtdpas;
        }

        public string getmarca() {return _marca;}
        public void setmarca(string marca) {this._marca = marca;}
        public string gettamanho() {return _tamanho;}
        public void settamanho(string tamanho) {this._tamanho = tamanho;}
        public string getqtdpas() {return _qtdpas;}
        public void setqtdpas(string qtdpas) {this._qtdpas = qtdpas;}

        public void ventilar()
        {
            Console.WriteLine("Ventilando...");
        }

        public void mudarTemperatura()
        {
            Console.WriteLine("Mudando temperatura...");
        }

    }