using System;
using System.Diagnostics;
using AspectInjector.Broker;

namespace Services.Aspectos
{
    /// <summary>
    /// Versión b) Escribe UNA sola línea al terminar el método, con lo que tardó.
    /// Usa un advice Around: envuelve la llamada original y la mide.
    /// Se registra aunque el método termine con una excepción.
    /// </summary>
    [Aspect(Scope.Global)]
    [Injection(typeof(CronometradoAttribute))]
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class CronometradoAttribute : Attribute
    {
        [Advice(Kind.Around, Targets = Target.Method)]
        public object Medir(
            [Argument(Source.Type)] Type tipo,
            [Argument(Source.Name)] string metodo,
            [Argument(Source.Arguments)] object[] argumentos,
            [Argument(Source.Target)] Func<object[], object> original)
        {
            Stopwatch reloj = Stopwatch.StartNew();
            bool ok = false;
            try
            {
                object resultado = original(argumentos);
                ok = true;
                return resultado;
            }
            finally
            {
                reloj.Stop();
                ArchivoBitacora.Escribir($"TIEMPO  {tipo.Name}.{metodo} tardó {reloj.ElapsedMilliseconds} ms{(ok ? "" : " (con error)")}");
            }
        }
    }
}
