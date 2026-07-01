using System;

namespace ConsoleApp1
{
    internal class Invernadero
    {
    
        private string _nombreSector;
        private int _temperaturaActual;
        private int _humedadSuelo;
        private bool _sistemaRiegoActivo;
        private bool _calefaccionActiva;
        private string _tipoCultivo;


        public string REPORTE_ESTADO
        {
            get
            {
                string alerta = "PARAMETROS OK";

                if (_tipoCultivo == "TROPICAL")
                {
                    if (_humedadSuelo < 60)
                    {
                        alerta = "BAJA HUMEDAD";
                    }
                    else if (_temperaturaActual < 20 || _temperaturaActual > 28)
                    {
                        alerta = "TEMPERATURA INCORRECTA";
                    }
                }
                else if (_tipoCultivo == "DESERTICO")
                {
                    if (_humedadSuelo > 20)
                    {
                        alerta = "MUCHA HUMEDAD";
                    }
                    else if (_temperaturaActual < 25 || _temperaturaActual > 35)
                    {
                        alerta = "TEMPERATURA INCORRECTA";
                    }
                }

                return $"SECTOR: {_nombreSector.ToUpper()} - CULTIVO: {_tipoCultivo} - ALERTA: {alerta}";
            }
        }

    
        public int TemperaturaActual => _temperaturaActual;
        public int HumedadSuelo => _humedadSuelo;
        public bool SistemaRiegoActivo => _sistemaRiegoActivo;
        public bool CalefaccionActiva => _calefaccionActiva;


        public Invernadero(string nombreSector, string tipoCultivo)
        {
            _nombreSector = nombreSector;
           
            _tipoCultivo = tipoCultivo.ToUpper() == "DESERTICO" ? "DESERTICO" : "TROPICAL";

         
            _temperaturaActual = 25;
            _humedadSuelo = 50;
            _sistemaRiegoActivo = false;
            _calefaccionActiva = false;
        }

   
        public void SimularClima()
        {
            SimularClima(_humedadSuelo - 5, _temperaturaActual + 1);
        }

      
        public void SimularClima(int humedad, int temperatura)
        {
            _humedadSuelo = humedad;
            _temperaturaActual = temperatura;

     
            if (_humedadSuelo < 0) _humedadSuelo = 0;
            if (_humedadSuelo > 100) _humedadSuelo = 100;
        }
       
        public void ControlAutomatico()
        {
    
            if (_tipoCultivo == "TROPICAL")
            {
                _sistemaRiegoActivo = _humedadSuelo < 60;
                _calefaccionActiva = _temperaturaActual < 20;
            }
            else if (_tipoCultivo == "DESERTICO")
            {
                _sistemaRiegoActivo = _humedadSuelo < 20; 
                _calefaccionActiva = _temperaturaActual < 25;
            }

         
            if (_humedadSuelo == 100 && _sistemaRiegoActivo)
            {
                _sistemaRiegoActivo = false;
                Console.WriteLine("BLOQUEO: Humedad al 100%. Se desactivó el riego por seguridad.");
            }

            if (_temperaturaActual > 45 && _calefaccionActiva)
            {
                _calefaccionActiva = false;
                Console.WriteLine("BLOQUEO: Temperatura mayor a 45°C. Se desactivó la calefacción.");
            }
        }
    }
}