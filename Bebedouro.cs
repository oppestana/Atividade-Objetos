
    public class Bebedouro
    {
        private string _material;
        private string _forca;
        private int _volume;

        public Bebedouro(string material, string forca, int volume)
        {
            _material = material;
            _forca = forca;
            _volume = volume;
        }

        public string getMaterial() {return _material;}
        public void setMaterial(string material) {this._material = material;}
        public string getForca() {return _forca;}
        public void setForca(string forca) {this._forca = forca;}
        public int getVolume() {return _volume;}
        public void setVolume(int volume) {this._volume = volume;}

        public void abrir()
        {
            Console.WriteLine("Abrindo...");
        }

        public void fechar()
        {
            Console.WriteLine("Fechando...");
        }
    }
