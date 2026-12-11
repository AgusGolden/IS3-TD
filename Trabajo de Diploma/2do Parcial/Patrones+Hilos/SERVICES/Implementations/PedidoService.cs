using DAL.Repositories;
using DOMAIN.Entities;
using DOMAIN.Memento;
using DOMAIN.States;
using DOMAIN.Strategy;
using DOMAIN.TemplateMethod;
using SERVICES.Adapter;
using SERVICES.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SERVICES.Implementations
{
    /// <summary>
    /// Fachada principal que aplica:
    /// - Singleton
    /// - Memento
    /// - State
    /// - Observer (al pedir.Notificar())
    /// - Template Method
    /// - Strategy
    /// - Threading (Task + CancellationToken)
    /// </summary>
    public class PedidoService : IPedidoService
    {
        private static readonly PedidoService _instancia = new PedidoService();
        public static PedidoService Instancia => _instancia;

        private readonly PedidoRepository _repo = PedidoRepository.Instancia;
        private readonly Dictionary<Guid, CancellationTokenSource> _tokens = new Dictionary<Guid, CancellationTokenSource>();
        private readonly PedidoHistorial _historial = new PedidoHistorial();

        private PedidoService() { }

        public Pedido CrearPedido(string cliente)
        {
            var pedido = new Pedido { Cliente = cliente };
            _repo.Add(pedido);
            return pedido;
        }

        public IEnumerable<Pedido> ListarPedidos() => _repo.GetAll();

        public Pedido ObtenerPorId(Guid id) => _repo.GetById(id);

        public void EliminarPedido(Guid id)
        {
            var p = _repo.GetById(id);
            if (p != null) _repo.Remove(p);
        }

        public void IniciarProduccion(Guid pedidoId)
        {
            var pedido = _repo.GetById(pedidoId);
            if (pedido == null) return;

            _historial.GuardarEstado(pedido);

            var cts = new CancellationTokenSource();
            _tokens[pedido.Id] = cts;
            var token = cts.Token;

            pedido.Estado.Avanzar();

            Task.Run(() =>
            {
                try
                {
                    for (int i = 0; i <= 100; i++)
                    {
                        if (token.IsCancellationRequested)
                            throw new OperationCanceledException();

                        pedido.Progreso = i;
                        pedido.Notificar();
                        Thread.Sleep(50);
                    }

                    pedido.Estado.Avanzar();
                    pedido.Notificar();
                    _tokens.Remove(pedido.Id);
                }
                catch (OperationCanceledException)
                {
                    _historial.RestaurarEstado(pedido);
                    pedido.Notificar();
                }
            }, token);
        }

        public void CancelarProduccion(Guid pedidoId)
        {
            if (_tokens.ContainsKey(pedidoId))
            {
                _tokens[pedidoId].Cancel();
                _tokens.Remove(pedidoId);
            }
        }

        public double CalcularCosto(Guid pedidoId, ICostoStrategy strategy)
        {
            var p = _repo.GetById(pedidoId);
            return p == null ? 0 : strategy.CalcularCosto(p);
        }

        public void EjecutarProcesoTemplate(Guid pedidoId)
        {
            var p = _repo.GetById(pedidoId);
            if (p == null) return;

            var proceso = new ProcesoProduccionEstandar();
            proceso.EjecutarProceso(p);
        }

        public void ExportarPedidos(IExportador exportador, string path)
        {
            var pedidos = _repo.GetAll();
            exportador.Exportar(pedidos, path);
        }
    }
}