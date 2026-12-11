namespace PruebasPatrones.P21_Strategy.Domain
{
    public class P21_Strategy_Alarma
    {
        public int Frecuencia { get; set; }
        public int Timbre { get; set; }
        private P21_Strategy_IEstrategiaDisparo _estrategia;
    
        public P21_Strategy_Alarma(int frecuencia, int timbre, P21_Strategy_IEstrategiaDisparo estrategiaInicial)
        {
            Frecuencia = frecuencia;
            Timbre = timbre;
            _estrategia = estrategiaInicial ?? throw new System.ArgumentNullException(nameof(estrategiaInicial));
        }
    
        // Permite cambiar de abono/algoritmo dinámicamente en tiempo de ejecución
        public void CambiarEstrategia(P21_Strategy_IEstrategiaDisparo nuevaEstrategia)
        {
            _estrategia = nuevaEstrategia ?? throw new System.ArgumentNullException(nameof(nuevaEstrategia));
        }
    
        public string Disparar()
        {
            return _estrategia.Disparar(Frecuencia, Timbre);
        }
    }
}
