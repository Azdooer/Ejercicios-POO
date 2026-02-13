using System;
using System.Collections.Generic;
using System.Text;

namespace _20251900152_Iván_Machado_Ejercicio4_Transporte_Urbano
{
    internal class Taxi : Vehiculo
    {
        public int TarifaPorKM;
        public int TarifaBase;
        public string TipoDeVehiculo;
        public Taxi(string tipoDeVehiculo, string placa, int capacidadDePasajero, int velocidadMaxima, int kilometrosRecorridos, int tarifaPorKM, int tarifaBase) : base(placa, capacidadDePasajero, velocidadMaxima, kilometrosRecorridos)
        {
            TarifaPorKM = tarifaPorKM;
            TarifaBase = tarifaBase;
            TipoDeVehiculo = tipoDeVehiculo;
        }

        public override void Calcularcosto()
        {
            int temp1 = KilometrosRecorridos * TarifaPorKM;
            int temp2 = TarifaBase + temp1;
            Console.WriteLine($"El costo de viaje en taxi es de {temp2} lempiras");
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Tipo de vehículo: {TipoDeVehiculo}");
            Console.WriteLine($"Placa del vehículo: {Placa}");
            Console.WriteLine($"Capacidad de pasajero del vehículo: {CapacidadDePasajeros}");
            Console.WriteLine($"Velocidad maxima del vehículo: {VelocidadMaxima}  km/h");
        }
        public void recorrerKilometors()
        {
            Console.WriteLine($"El auto ha recorrido {KilometrosRecorridos} km");
        }
    }
}
