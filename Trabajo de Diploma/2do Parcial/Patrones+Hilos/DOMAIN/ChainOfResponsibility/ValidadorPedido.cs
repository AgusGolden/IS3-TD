using DOMAIN.Entities;

namespace DOMAIN.ChainOfResponsibility
{
    public abstract class ValidadorPedido
    {
        protected ValidadorPedido _siguiente;

        /// <summary>
        /// Enlaza el siguiente eslabón de la cadena y lo devuelve para encadenamiento fluido.
        /// </summary>
        public ValidadorPedido SetSiguiente(ValidadorPedido siguiente)
        {
            _siguiente = siguiente;
            return siguiente;
        }

        /// <summary>
        /// Procesa el pedido.
        /// Si devuelve null → no hay error y continúa la cadena.
        /// Si devuelve string → es el mensaje de error y se detiene la cadena.
        /// </summary>
        public virtual string Validar(Pedido pedido)
        {
            if (_siguiente != null)
                return _siguiente.Validar(pedido);

            return null; // sin errores
        }

        public abstract void Procesar(Pedido pedido);
    }
}
