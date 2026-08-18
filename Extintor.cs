
    public class Extintor
    {
        private string _tipo;
        private string _tamanho;
        private string _pressao;

        public Extintor(string tipo, string tamanho, string pressao)
        {
            _tipo = tipo;
            _tamanho = tamanho;
            _pressao = pressao;
        }

        public string getTipo() {return _tipo;}
        public void setTipo(string tipo) {this._tipo = tipo;}
        public string getTamanho() {return _tamanho;}
        public void setTamanho(string tamanho) {this._tamanho = tamanho;}
        public string getPressao() {return _pressao;}
        public void setPressao(string pressao) {this._pressao = pressao;}


        public void apertar()
    {
        Console.WriteLine("Apertando...");
    }

        public void soltar()
    {
        Console.WriteLine("Soltando...");
    }

    }