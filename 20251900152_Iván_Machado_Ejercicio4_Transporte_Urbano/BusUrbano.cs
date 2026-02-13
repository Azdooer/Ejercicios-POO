using System;
using System.Collections.Generic;
using System.Text;

namespace _20251900152_Iván_Machado_Ejercicio4_Transporte_Urbano
{
    public class BusUrbano : Vehiculo
    {
        public int TarifaPorKM;
        public string TipoDeVehiculo;
        public BusUrbano(string tipoDeVehiculo, string placa, int capacidadDePasajero, int velocidadMaxima, int kilometrosRecorridos, int tarifaPorKM) : base(placa, capacidadDePasajero, velocidadMaxima, kilometrosRecorridos)
        {
            TarifaPorKM = tarifaPorKM;
            TipoDeVehiculo = tipoDeVehiculo;
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Tipo de vehículo: {TipoDeVehiculo}");
            Console.WriteLine($"Placa del vehículo: {Placa}");
            Console.WriteLine($"Capacidad de pasajero del vehículo: {CapacidadDePasajeros}");
            Console.WriteLine($"Velocidad maxima del vehículo: {VelocidadMaxima} km/h");
        }

        public override void Calcularcosto()
        {
            int costo = KilometrosRecorridos * TarifaPorKM;
            Console.WriteLine($"El costo del viaje en bus urbano es de: {costo} lempiras");
        }
        public void recorrerKilometors()
        {
            Console.WriteLine($"El auto ha recorrido {KilometrosRecorridos} km");
        }
    }
}
