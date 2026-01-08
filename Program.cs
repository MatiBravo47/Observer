using System;
using System.Collections.Generic;

namespace Observer
{
    public interface IObservador
    {
        void Actualizar(int temperatura);
    }

    public interface IClima
    {
        void Suscribir(IObservador observador);
        void Desuscribir(IObservador observador);
        void Notificar();
    }

    public class EstacionClimatica : IClima
    {
        private List<IObservador> _observadores = new List<IObservador>();
        private int _temperatura;

        public void Suscribir(IObservador observador)
        {
            _observadores.Add(observador);
            Console.WriteLine("Observador suscripto");
        }

        public void Desuscribir(IObservador observador)
        {
            _observadores.Remove(observador);
            Console.WriteLine("Observador eliminado");
        }

        public void CambiarTemperatura(int nuevaTemperatura)
        {
            Console.WriteLine($"Temperatura actualizada a {nuevaTemperatura}°C");
            _temperatura = nuevaTemperatura;
            Notificar();
        }

        public void Notificar()
        {
            foreach (var observador in _observadores)
            {
                observador.Actualizar(_temperatura);
            }
        }
    }

    public class PantallaCelular : IObservador
    {
        public void Actualizar(int temperatura)
        {
            Console.WriteLine($"Celular: temperatura recibida -> {temperatura}°C");
        }
    }

    public class PantallaWeb : IObservador
    {
        public void Actualizar(int temperatura)
        {
            if (temperatura > 30)
            {
                Console.WriteLine("Web: Alerta! Temperatura alta");
            }
            else
            {
                Console.WriteLine($"Web: temperatura normal --> {temperatura}°C");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            EstacionClimatica estacion = new EstacionClimatica();

            IObservador celular = new PantallaCelular();
            IObservador web = new PantallaWeb();

            estacion.Suscribir(celular);
            estacion.Desuscribir(web);

            estacion.CambiarTemperatura(25);
            estacion.CambiarTemperatura(35);

            estacion.Desuscribir(web);

            estacion.CambiarTemperatura(20);

            Console.ReadKey();
        }
    }
}
