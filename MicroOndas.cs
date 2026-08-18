
    public class MicroOndas
    {
        private string _marca;
        private string _material;
        private int _voltagem;

        public MicroOndas(string marca, string material, int voltagem)
        {
            _marca = marca;
            _material = material;
            _voltagem = voltagem;
        }


        public string getmarca() {return _marca;}
        public string setmarca(string _marca) {this._marca = marca;}
        public string getmaterial() {return _material;}
        public string setmaterial(string _material) {this._material = material;}
        public int getvoltagem() {return _voltagem;}
        public int setvoltagem(int _voltagem) {this._voltagem = voltagem;}

        public void ligar()
        {
            Console.WriteLine("Ligando...");
        }

        public void pressionarBotao()
        {
            Console.WriteLine("Pressionando botão...");
        }

        public void esquentar()
        {
            Console.WriteLine("Esquentando...");
        }

        public void fechar()
        {
            Console.WriteLine("Fechando...");
        }
    }