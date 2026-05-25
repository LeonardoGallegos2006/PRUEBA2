using System;

namespace SimuT3.Models
{
    public class Alumno
    {
        public string Dni {  get; set; }
        public string Nombre { get; set; }
        public int Edad {  get; set; }
        public Alumno() { }
        public Alumno(String dni, string nombre, int edad) 
        {
            this.Dni = dni;
            this.Nombre = nombre;
            this.Edad = edad;
        }
    }
}