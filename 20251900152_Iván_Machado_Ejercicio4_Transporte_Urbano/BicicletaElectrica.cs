using System;
using System.Collections.Generic;
using System.Text;

namespace _20251900152_Iván_Machado_Ejercicio4_Transporte_Urbano
{
    public class BicicletaElectrica : Vehiculo
    {
        public int CosteDeEnergiaPorKM;
        public string TipoDeVehiculo;
        public BicicletaElectrica(string tipoDeVehiculo, string placa, int capacidadDePasajero, int velocidadMaxima, int kilometrosRecorridos, int costeDeEnergiaPorKM) : base(placa, capacidadDePasajero, velocidadMaxima, kilometrosRecorridos)
        {
            CosteDeEnergiaPorKM = costeDeEnergiaPorKM;
            TipoDeVehiculo = tipoDeVehiculo;
        }

        public override void Calcularcosto()
        {
            int costo = KilometrosRecorridos * CosteDeEnergiaPorKM;
            Console.WriteLine($"El costo de viaje en taxi es de {costo} lempiras");
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Tipo de vehículo: {TipoDeVehiculo}");
            Console.WriteLine($"Placa del vehículo: {Placa}");
            Console.WriteLine($"Capacidad de pasajero del vehículo: {CapacidadDePasajeros}");
            Console.WriteLine($"Velocidad maxima del vehículo: {VelocidadMaxima} km/h");
        }
        public void recorrerKilometors()
        {
            Console.WriteLine($"El auto ha recorrido {KilometrosRecorridos} km");
        }
    }
}
