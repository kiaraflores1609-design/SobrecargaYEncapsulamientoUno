using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sobrecarga1
{

 internal class SmartTV
    {
        private string _marca;
        private int _pulgadas;
        private bool _encendido;
        private int _canalActual;
        private int _volumen;
        private bool _esPremium;

        public string CODIGO_CONFIG
        {
            get
            {
                if (_esPremium == true)
                {
                    return _marca.ToUpper() + "-" + _pulgadas + "-PREM";
                }
                else
                {
                    return _marca.ToUpper() + "-" + _pulgadas + "-STD";
                }
            }
        }

        public bool Encendido
        {
            get { return _encendido; }
        }

        public int CanalActual
        {
            get { return _canalActual; }
        }

        public int Volumen
        {
            get { return _volumen; }
        }

        public SmartTV(string marca, int pulgadas, bool esPremium)
        {
            _marca = marca;
            _pulgadas = pulgadas;
            _esPremium = esPremium;

            _encendido = false;
            _canalActual = 1;
            _volumen = 20;
        }

        public void Power()
        {
            _encendido = !_encendido;
        }

        public void CambiarCanal()
        {
            if (_encendido == false)
            {
                Console.WriteLine("La TV está apagada");
                return;
            }

            _canalActual++;

            if (_esPremium == true && _canalActual > 500)
            {
                _canalActual = 1;
            }

            if (_esPremium == false && _canalActual > 100)
            {
                _canalActual = 1;
            }
        }

        public void CambiarCanal(int canal)
        {
            if (_encendido == false)
            {
                Console.WriteLine("La TV está apagada");
                return;
            }

            if (_esPremium == true)
            {
                if (canal >= 1 && canal <= 500)
                {
                    _canalActual = canal;
                }
            }
            else
            {
                if (canal >= 1 && canal <= 100)
                {
                    _canalActual = canal;
                }
            }
        }

        public void RegularVolumen(bool subir)
        {
            if (_encendido == false)
            {
                Console.WriteLine("La TV está apagada");
                return;
            }

            if (subir == true)
            {
                _volumen += 2;

                if (_volumen > 100)
                {
                    _volumen = 100;
                }
            }
            else
            {
                _volumen -= 2;

                if (_volumen < 0)
                {
                    _volumen = 0;
                }
            }
        }
    }
}
