using System;

namespace ConsoleApp1
{
    internal class Bateria
    {
       
        private int _porcentajeCarga;
        private int _saludBateria;
        private bool _conectadoCargador;
        private bool _modoAhorroEnergia;
        private int _cargaAcumulada;
        private int _residuoConsumo; 

      
        public string ESTADO_TEXTO
        {
            get
            {
                if (_conectadoCargador)
                {
                    return $"CARGANDO - BATERIA: {_porcentajeCarga}%";
                }
                else
                {
                    return $"BATERIA: {_porcentajeCarga}%";
                }
            }
        }

        public bool ModoAhorroEnergia => _modoAhorroEnergia;
        public int SaludBateria => _saludBateria;

 
        public Bateria()
        {
            _porcentajeCarga = 100;
            _saludBateria = 100;
            _conectadoCargador = false;
            _modoAhorroEnergia = false;
            _cargaAcumulada = 0;
            _residuoConsumo = 0;
        }

        public void AlternarCargador()
        {
            _conectadoCargador = !_conectadoCargador;
        }

      
        public void ConsumirEnergia()
        {
            ConsumirEnergia(1);
        }

        
        public void ConsumirEnergia(int porcentaje)
        {
            int consumoReal = porcentaje;

            if (_modoAhorroEnergia)
            {
           
                int sumaConsumo = consumoReal + _residuoConsumo;
                consumoReal = sumaConsumo / 2;
                _residuoConsumo = sumaConsumo % 2;
            }

            _porcentajeCarga -= consumoReal;

            if (_porcentajeCarga < 0)
            {
                _porcentajeCarga = 0;
            }

            VerificarModoAhorro();
        }

        public void CicloDeCarga()
        {
            if (!_conectadoCargador)
            {
                Console.WriteLine("Error: El cargador no está conectado.");
                return;
            }

            
            if (_porcentajeCarga >= _saludBateria)
            {
                Console.WriteLine("Información: Carga máxima alcanzada según la salud de la batería.");
                return;
            }

            _porcentajeCarga += 10;
            _cargaAcumulada += 10;

            if (_porcentajeCarga > _saludBateria)
            {
                _porcentajeCarga = _saludBateria;
            }

     
            if (_cargaAcumulada >= 100)
            {
                _saludBateria--;
                if (_saludBateria < 0) _saludBateria = 0;

                _cargaAcumulada = 0;
                Console.WriteLine("Notificación: ¡Ciclo de carga completo! La salud de la batería se redujo 1%.");
            }

            VerificarModoAhorro();
        }

        private void VerificarModoAhorro()
        {
            if (_porcentajeCarga < 20)
            {
                _modoAhorroEnergia = true;
            }
            else if (_porcentajeCarga > 50)
            {
                _modoAhorroEnergia = false;
            }
        }
    }
}