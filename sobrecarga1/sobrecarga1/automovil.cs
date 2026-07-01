using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sobrecarga1
{
    public class Automovil
    {
       
        private string _marca;
        private bool _motorEncendido;
        private int _velocidadActual;
        private bool _cajaAutomatica;
        private bool _modoCrucero;

        public string IDENTIFICADOR => $"{_marca.Substring(0, 3).ToUpper()}-" + $"{(_cajaAutomatica ? "AUTO" : "MAN")}-2026";
        public bool MotorEncendido => _motorEncendido;
        public int VelocidadActual => _velocidadActual;
        public bool ModoCrucero => _modoCrucero;


        public Automovil(string marca, bool cajaAutomatica)
        {
            _marca = marca;
            _cajaAutomatica = cajaAutomatica;
            _motorEncendido = false;
            _velocidadActual = 0;
            _modoCrucero = false;
        }

       

        public void EncenderApagar()
        {
            _motorEncendido = !_motorEncendido;
            if (!_motorEncendido)
            {
                _velocidadActual = 0;
                _modoCrucero = false;
            }
        }

        public void Acelerar()
        {
            Acelerar(10); 
        }

        public void Acelerar(int km)
        {
            if (!_motorEncendido)
            {
                Console.WriteLine("Advertencia: No se puede acelerar con el motor apagado.");
                return;
            }

            _velocidadActual += km;

           
            int maxVelocidad = _cajaAutomatica ? 220 : 180;
            if (_velocidadActual > maxVelocidad)
            {
                _velocidadActual = maxVelocidad;
            }
        }

        public void Frenar()
        {
            if (!_motorEncendido)
            {
                Console.WriteLine("Advertencia: El motor ya está apagado.");
                return;
            }
            _velocidadActual = 0; 
            _modoCrucero = false;  
        }

        public void Frenar(int km)
        {
            if (!_motorEncendido)
            {
                Console.WriteLine("Advertencia: El motor está apagado.");
                return;
            }

            _velocidadActual -= km;
            if (_velocidadActual < 0) _velocidadActual = 0;

            _modoCrucero = false; 
        }

        public void ActivarModoCrucero()
        {
            
            if (_motorEncendido && _velocidadActual > 60)
            {
                _modoCrucero = true;
            }
            else
            {
                Console.WriteLine("No se puede activar el modo crucero (Debe ir a más de 60 km/h y motor ON).");
            }
        }
    }
}
