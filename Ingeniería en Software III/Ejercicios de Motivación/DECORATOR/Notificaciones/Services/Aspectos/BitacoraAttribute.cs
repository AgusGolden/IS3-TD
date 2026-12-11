using System;
using AspectInjector.Broker;

namespace Services.Aspectos
{
    /// <summary>
    /// Versión a) Registra en la bitácora cuándo un método empieza y cuándo termina.
    /// Se usa como atributo: [Bitacora] sobre el método. AspectInjector inyecta
    /// el código en tiempo de compilación, el método decorado no cambia.
    /// </summary>
    [Aspect(Scope.Global)]
    [Injection(typeof(BitacoraAttribute))]
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class BitacoraAttribute : Attribute
    {
        [Advice(Kind.Before, Targets = Target.Method)]
        public void AlIniciar([Argument(Source.Type)] Type tipo, [Argument(Source.Name)] string metodo)
            => ArchivoBitacora.Escribir($"INICIO  {tipo.Name}.{metodo}");

        [Advice(Kind.After, Targets = Target.Method)]
        public void AlFinalizar([Argument(Source.Type)] Type tipo, [Argument(Source.Name)] string metodo)
            => ArchivoBitacora.Escribir($"FIN     {tipo.Name}.{metodo}");
    }
}
