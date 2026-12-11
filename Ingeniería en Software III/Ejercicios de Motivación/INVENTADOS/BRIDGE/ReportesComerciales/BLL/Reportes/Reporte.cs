using System;
using Services.Renderizado;

namespace BLL.Reportes
{
    /// <summary>
    /// ABSTRACTION del Bridge: QUÉ se informa (qué datos, qué columnas, qué totales).
    /// CÓMO se escribe lo resuelve el IRenderizador, que se puede cambiar en tiempo de ejecución.
    /// Reportes y formatos crecen por separado: 3 reportes + 4 formatos = 7 clases, no 12.
    /// </summary>
    public abstract class Reporte
    {
        private IRenderizador _renderizador;

        protected Reporte(IRenderizador renderizador)
        {
            Renderizador = renderizador;
        }

        public IRenderizador Renderizador
        {
            get => _renderizador;
            set => _renderizador = value ?? throw new ArgumentNullException(nameof(value));
        }

        public abstract string Titulo { get; }

        public string Generar()
        {
            Renderizador.Iniciar(Titulo);
            EscribirCuerpo(Renderizador);
            return Renderizador.Finalizar();
        }

        protected abstract void EscribirCuerpo(IRenderizador salida);
    }
}
