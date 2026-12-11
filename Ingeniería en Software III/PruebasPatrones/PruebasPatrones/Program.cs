using System;
using System.Collections.Generic;
using PruebasPatrones.P01_Singleton.UI;
using PruebasPatrones.P02_AbstractFactory.UI;
using PruebasPatrones.P03_FactoryMethod.UI;
using PruebasPatrones.P04_Builder.UI;
using PruebasPatrones.P05_Prototype.UI;
using PruebasPatrones.P06_Adapter.UI;
using PruebasPatrones.P07_Bridge.UI;
using PruebasPatrones.P08_Composite.UI;
using PruebasPatrones.P09_Decorator.UI;
using PruebasPatrones.P10_Facade.UI;
using PruebasPatrones.P11_Flyweight.UI;
using PruebasPatrones.P12_Proxy.UI;
using PruebasPatrones.P13_ChainOfResponsibility.UI;
using PruebasPatrones.P14_Command.UI;
using PruebasPatrones.P15_Interpreter.UI;
using PruebasPatrones.P16_Iterator.UI;
using PruebasPatrones.P17_Mediator.UI;
using PruebasPatrones.P18_Memento.UI;
using PruebasPatrones.P19_Observer.UI;
using PruebasPatrones.P20_State.UI;
using PruebasPatrones.P21_Strategy.UI;
using PruebasPatrones.P22_TemplateMethod.UI;
using PruebasPatrones.P23_Visitor.UI;
using PruebasPatrones.P24_Repository.UI;

namespace PruebasPatrones
{
    internal class Program
    {
        private struct OpcionPatron
        {
            public string Nombre;
            public string Categoria;
            public Action Ejecutar;
        }

        // El diccionario ordenado mantiene el menú en el orden numérico de los patrones.
        private static readonly SortedDictionary<int, OpcionPatron> Patrones = new SortedDictionary<int, OpcionPatron>
        {
            { 1,  new OpcionPatron { Nombre = "Singleton",               Categoria = "Creacional",     Ejecutar = P01_Singleton_DemoSingleton.Ejecutar } },
            { 2,  new OpcionPatron { Nombre = "Abstract Factory",        Categoria = "Creacional",     Ejecutar = P02_AbstractFactory_DemoAbstractFactory.Ejecutar } },
            { 3,  new OpcionPatron { Nombre = "Factory Method",          Categoria = "Creacional",     Ejecutar = P03_FactoryMethod_DemoFactoryMethod.Ejecutar } },
            { 4,  new OpcionPatron { Nombre = "Builder",                 Categoria = "Creacional",     Ejecutar = P04_Builder_DemoBuilder.Ejecutar } },
            { 5,  new OpcionPatron { Nombre = "Prototype",               Categoria = "Creacional",     Ejecutar = P05_Prototype_DemoPrototype.Ejecutar } },
            { 6,  new OpcionPatron { Nombre = "Adapter",                 Categoria = "Estructural",    Ejecutar = P06_Adapter_DemoAdapter.Ejecutar } },
            { 7,  new OpcionPatron { Nombre = "Bridge",                  Categoria = "Estructural",    Ejecutar = P07_Bridge_DemoBridge.Ejecutar } },
            { 8,  new OpcionPatron { Nombre = "Composite",               Categoria = "Estructural",    Ejecutar = P08_Composite_DemoComposite.Ejecutar } },
            { 9,  new OpcionPatron { Nombre = "Decorator",               Categoria = "Estructural",    Ejecutar = P09_Decorator_DemoDecorator.Ejecutar } },
            { 10, new OpcionPatron { Nombre = "Facade",                  Categoria = "Estructural",    Ejecutar = P10_Facade_DemoFacade.Ejecutar } },
            { 11, new OpcionPatron { Nombre = "Flyweight",               Categoria = "Estructural",    Ejecutar = P11_Flyweight_DemoFlyweight.Ejecutar } },
            { 12, new OpcionPatron { Nombre = "Proxy",                   Categoria = "Estructural",    Ejecutar = P12_Proxy_DemoProxy.Ejecutar } },
            { 13, new OpcionPatron { Nombre = "Chain of Responsibility", Categoria = "Comportamiento", Ejecutar = P13_ChainOfResponsibility_DemoChainOfResponsibility.Ejecutar } },
            { 14, new OpcionPatron { Nombre = "Command",                 Categoria = "Comportamiento", Ejecutar = P14_Command_DemoCommand.Ejecutar } },
            { 15, new OpcionPatron { Nombre = "Interpreter",             Categoria = "Comportamiento", Ejecutar = P15_Interpreter_DemoInterpreter.Ejecutar } },
            { 16, new OpcionPatron { Nombre = "Iterator",                Categoria = "Comportamiento", Ejecutar = P16_Iterator_DemoIterator.Ejecutar } },
            { 17, new OpcionPatron { Nombre = "Mediator",                Categoria = "Comportamiento", Ejecutar = P17_Mediator_DemoMediator.Ejecutar } },
            { 18, new OpcionPatron { Nombre = "Memento",                 Categoria = "Comportamiento", Ejecutar = P18_Memento_DemoMemento.Ejecutar } },
            { 19, new OpcionPatron { Nombre = "Observer",                Categoria = "Comportamiento", Ejecutar = P19_Observer_DemoObserver.Ejecutar } },
            { 20, new OpcionPatron { Nombre = "State",                   Categoria = "Comportamiento", Ejecutar = P20_State_DemoState.Ejecutar } },
            { 21, new OpcionPatron { Nombre = "Strategy",                Categoria = "Comportamiento", Ejecutar = P21_Strategy_DemoStrategy.Ejecutar } },
            { 22, new OpcionPatron { Nombre = "Template Method",         Categoria = "Comportamiento", Ejecutar = P22_TemplateMethod_DemoTemplateMethod.Ejecutar } },
            { 23, new OpcionPatron { Nombre = "Visitor",                 Categoria = "Comportamiento", Ejecutar = P23_Visitor_DemoVisitor.Ejecutar } },
            { 24, new OpcionPatron { Nombre = "Repository (+ Factory)",  Categoria = "Arquitectura",   Ejecutar = P24_Repository_DemoRepository.Ejecutar } }
        };

        static void Main(string[] args)
        {
            // UTF-8 permite mostrar correctamente acentos y símbolos de las demos.
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            if (args.Length > 0 && args[0] == "--all")
            {
                EjecutarTodos();
                return;
            }

            while (true)
            {
                LimpiarPantalla();
                Console.WriteLine("=================================================================");
                Console.WriteLine("       GUÍA PRÁCTICA - 23 PATRONES GoF + REPOSITORY en 5 CAPAS     ");
                Console.WriteLine("=================================================================");
                foreach (KeyValuePair<int, OpcionPatron> kv in Patrones)
                {
                    Console.WriteLine($" {kv.Key,2}. [{kv.Value.Categoria,-14}] {kv.Value.Nombre}");
                }
                Console.WriteLine("-----------------------------------------------------------------");
                Console.WriteLine(" 99. Ejecutar TODOS los patrones");
                Console.WriteLine("  0. Salir");
                Console.Write("\nSeleccioná un número: ");

                string entrada = Console.ReadLine();
                if (entrada == null)   // se cerró la entrada: salir en lugar de repetir el menú para siempre
                    break;
                int opcion;
                if (!int.TryParse(entrada, out opcion))
                    continue;

                if (opcion == 0)
                    break;

                LimpiarPantalla();
                if (opcion == 99)
                {
                    EjecutarTodos();
                }
                else if (Patrones.ContainsKey(opcion))
                {
                    EjecutarSeguro(Patrones[opcion]);
                }
                else
                {
                    Console.WriteLine("Opción inválida.");
                }

                Console.WriteLine("\nPresioná ENTER para volver al menú...");
                Console.ReadLine();
            }
        }

        // Console.Clear falla si la salida está redirigida (por ejemplo a un archivo)
        private static void LimpiarPantalla()
        {
            if (!Console.IsOutputRedirected)
                Console.Clear();
        }

        // Si una demo falla, se informa el error y el menú sigue funcionando
        private static void EjecutarSeguro(OpcionPatron patron)
        {
            try
            {
                patron.Ejecutar();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error en la demo de {patron.Nombre}] {ex.GetType().Name}: {ex.Message}");
            }
        }

        private static void EjecutarTodos()
        {
            // Recorre el mismo catálogo que alimenta el menú, respetando su numeración.
            foreach (KeyValuePair<int, OpcionPatron> kv in Patrones)
            {
                EjecutarSeguro(kv.Value);
                Console.WriteLine();
            }
        }
    }
}
