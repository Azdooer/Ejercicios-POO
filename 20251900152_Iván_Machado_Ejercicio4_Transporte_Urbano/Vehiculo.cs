using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace _20251900152_Iván_Machado_Ejercicio4_Transporte_Urbano
{
    public abstract class Vehiculo
    {
        //Atributos
        private string placa;
        private int capacidadDePasajeros;
        private int velocidadMaxima;
        private int kilometrosRecorridos;

        //Encapsulamiento
        public string Placa
        {
            get { return placa; }
            set { placa = value; }
        }
        public int CapacidadDePasajeros
        {
            get { return capacidadDePasajeros; }
            set { capacidadDePasajeros = value; }
        }
        public int VelocidadMaxima
        {
            get { return velocidadMaxima; }
            set { velocidadMaxima = value; }
        }
        public int KilometrosRecorridos
        {
            get { return kilometrosRecorridos; }
            set { kilometrosRecorridos = value; }
        }
        
        //Constructor
        public Vehiculo(string placa, int capacidadDePasajero, int velocidadMaxima, int kilometrosRecorridos)
        {
            Placa = placa;
            CapacidadDePasajeros = capacidadDePasajero;
            VelocidadMaxima = velocidadMaxima;
            KilometrosRecorridos = kilometrosRecorridos;
        }

        //Metodos
        public void recorrerKilometors()
        {
            Console.WriteLine($"El auto ha recorrido {KilometrosRecorridos} km");
        }
        public abstract void MostrarInfo();
        public abstract void Calcularcosto();
    }
}
