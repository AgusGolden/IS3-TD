namespace PruebasPatrones.P04_Builder.Domain
{
    public class P04_Builder_Computadora
    {
        public string Tipo { get; set; }
        public string Procesador { get; set; }
        public int RamGb { get; set; }
        public string Almacenamiento { get; set; }
        public string PlacaVideo { get; set; }
    
        public override string ToString()
        {
            string gpu = string.IsNullOrEmpty(PlacaVideo) ? "Integrada" : PlacaVideo;
            return $"[{Tipo}] CPU: {Procesador} | RAM: {RamGb}GB | Disco: {Almacenamiento} | GPU: {gpu}";
        }
    }
}
