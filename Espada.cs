
    public class Espada
    {
        private string tamanho;
        private string material;
        private string fiolamina;

        public Espada(string tamanho, string material, string fiolamina)
        {
            _tamanho = tamanho;
            _material = material;
            _fiolamina = fiolamina;
        }


        public string getTamanho() {return _tamanho;}
        public void setTamanho(string tamanho) {this._tamanho = tamanho;}
        public string getMaterial() {return _material;}
        public void setMaterial(string material) {this._material = material;}
        public string getFioLamina() {return _fiolamina;}
        public void setFioLamina(string fiolamina) {this._fiolamina = fiolamina;}


        public void cortar()
        {
            Console.WriteLine("Cortando...");
        }

        public void poderzinho()
    {
        Console.WriteLine("Soltando poderzinho...");
    }
    }