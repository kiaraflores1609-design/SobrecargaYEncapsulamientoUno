using System;
using ConsoleApp1;
using sobrecarga1;

internal class Program
{
    private static void Main(string[] args)
    {
        int seleccionPrincipal = 0;

        while (seleccionPrincipal != 6)
        {
            Console.Clear();
            Console.WriteLine("========================================");
            Console.WriteLine("       MENÚ PRINCIPAL DE SIMULADORES    ");
            Console.WriteLine("========================================");
            Console.WriteLine("1 - Simulador de Automóvil");
            Console.WriteLine("2 - Simulador de SmartTV");
            Console.WriteLine("3 - Simulador de Microondas");
            Console.WriteLine("4 - Simulador de Invernadero Inteligente");
            Console.WriteLine("5 - Simulador de Batería de Smartphone");
            Console.WriteLine("6 - Salir General");
            Console.WriteLine("========================================");
            Console.Write("Seleccione qué simulador iniciar: ");

            int.TryParse(Console.ReadLine(), out seleccionPrincipal);

            switch (seleccionPrincipal)
            {
                case 1:
                    MenuAutomovil();
                    break;
                case 2:
                    MenuSmartTV();
                    break;
                case 3:
                    MenuMicroondas();
                    break;
                case 4:
                    MenuInvernadero();
                    break;
                case 5:
                    MenuBateria();
                    break;
                case 6:
                    Console.WriteLine("\nSaliendo del sistema de simulación. ¡Adiós!");
                    break;
                default:
                    Console.WriteLine("\nOpción no válida en el menú principal. Pruebe de nuevo.");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static void MenuAutomovil()
    {
        Console.Clear();
        Console.WriteLine("Ingrese la marca del automóvil:");
        string marca = Console.ReadLine();

        Console.WriteLine("¿Es automático? (true/false)");
        bool.TryParse(Console.ReadLine(), out bool cajaAutomatica);

        Automovil auto1 = new Automovil(marca, cajaAutomatica);
        int opcion = 0;

        while (opcion != 7)
        {
            Console.Clear();
            Console.WriteLine("===== TABLERO =====");
            Console.WriteLine("IDENTIFICADOR: " + auto1.IDENTIFICADOR);
            Console.WriteLine("Motor: " + (auto1.MotorEncendido ? "ON" : "OFF"));
            Console.WriteLine("Velocidad: " + auto1.VelocidadActual + " km/h");
            Console.WriteLine("Modo Crucero: " + (auto1.ModoCrucero ? "ACTIVO" : "INACTIVO"));
            Console.WriteLine();
            Console.WriteLine("1 - Encender/Apagar");
            Console.WriteLine("2 - Acelerar (+10)");
            Console.WriteLine("3 - Acelerar con parámetro");
            Console.WriteLine("4 - Frenar de emergencia");
            Console.WriteLine("5 - Frenar con parámetro");
            Console.WriteLine("6 - Activar modo crucero");
            Console.WriteLine("7 - Volver al Menú Principal");
            Console.WriteLine();
            Console.Write("Opción: ");
            int.TryParse(Console.ReadLine(), out opcion);

            Console.Clear();
            switch (opcion)
            {
                case 1:
                    auto1.EncenderApagar();
                    break;
                case 2:
                    auto1.Acelerar();
                    if (!auto1.MotorEncendido) Console.ReadKey();
                    break;
                case 3:
                    Console.WriteLine("¿Cuántos km/h desea acelerar?");
                    int.TryParse(Console.ReadLine(), out int kmAcelerar);
                    auto1.Acelerar(kmAcelerar);
                    if (!auto1.MotorEncendido) Console.ReadKey();
                    break;
                case 4:
                    auto1.Frenar();
                    break;
                case 5:
                    Console.WriteLine("¿Cuántos km/h desea frenar?");
                    int.TryParse(Console.ReadLine(), out int kmFrenar);
                    auto1.Frenar(kmFrenar);
                    break;
                case 6:
                    auto1.ActivarModoCrucero();
                    if (!auto1.ModoCrucero) Console.ReadKey();
                    break;
            }
        }
    }

    private static void MenuSmartTV()
    {
        Console.Clear();
        Console.WriteLine("Marca:");
        string marca = Console.ReadLine();

        Console.WriteLine("Pulgadas:");
        int.TryParse(Console.ReadLine(), out int pulgadas);

        Console.WriteLine("¿Es Premium? (true/false)");
        bool.TryParse(Console.ReadLine(), out bool premium);

        SmartTV tv = new SmartTV(marca, pulgadas, premium);
        int opcion = 0;

        while (opcion != 6)
        {
            Console.Clear();
            Console.WriteLine("CODIGO: " + tv.CODIGO_CONFIG);
            Console.WriteLine("TV: " + (tv.Encendido ? "ON" : "OFF"));
            Console.WriteLine("Canal: " + tv.CanalActual);
            Console.WriteLine("Volumen: " + (tv.Volumen == 0 ? "MUTE" : tv.Volumen.ToString()));
            Console.WriteLine();
            Console.WriteLine("1 - Power");
            Console.WriteLine("2 - Canal +");
            Console.WriteLine("3 - Ir a canal");
            Console.WriteLine("4 - Volumen +");
            Console.WriteLine("5 - Volumen -");
            Console.WriteLine("6 - Volver al Menú Principal");
            Console.WriteLine();
            Console.Write("Opción: ");
            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    tv.Power();
                    break;
                case 2:
                    tv.CambiarCanal();
                    if (!tv.Encendido) Console.ReadKey();
                    break;
                case 3:
                    if (!tv.Encendido)
                    {
                        tv.CambiarCanal(1);
                        Console.ReadKey();
                        break;
                    }
                    Console.WriteLine("Ingrese canal:");
                    int.TryParse(Console.ReadLine(), out int canal);
                    tv.CambiarCanal(canal);
                    break;
                case 4:
                    tv.RegularVolumen(true);
                    if (!tv.Encendido) Console.ReadKey();
                    break;
                case 5:
                    tv.RegularVolumen(false);
                    if (!tv.Encendido) Console.ReadKey();
                    break;
            }
        }
    }

    private static void MenuMicroondas()
    {
        int potencia = 0;
        while (potencia < 1 || potencia > 10)
        {
            Console.Clear();
            Console.Write("Ingrese potencia (1 al 10): ");
            int.TryParse(Console.ReadLine(), out potencia);
        }

        Microondas micro = new Microondas(potencia);
        int opcion = 0;

        while (opcion != 6)
        {
            Console.Clear();
            Console.WriteLine("===== SIMULADOR DE MICROONDAS =====");
            Console.WriteLine("Potencia Seleccionada: " + micro.Potencia);
            Console.WriteLine("DISPLAY TIEMPO:        " + micro.PANTALLA_TIEMPO);
            Console.WriteLine("Estado de la Puerta:   " + (micro.PuertaAbierta ? "ABIERTA" : "CERRADA"));
            Console.WriteLine("Estado del Equipo:     " + (micro.EnFuncionamiento ? "FUNCIONANDO" : "DETENIDO"));
            Console.WriteLine("===================================");
            Console.WriteLine();
            Console.WriteLine("1 - Agregar 30 segundos (+30s Rápido)");
            Console.WriteLine("2 - Agregar tiempo manual (parámetro)");
            Console.WriteLine("3 - Iniciar");
            Console.WriteLine("4 - Detener / Resetear");
            Console.WriteLine("5 - Abrir/Cerrar puerta");
            Console.WriteLine("6 - Volver al Menú Principal");
            Console.WriteLine();
            Console.Write("Presione un botón del panel: ");
            int.TryParse(Console.ReadLine(), out opcion);

            Console.Clear();
            switch (opcion)
            {
                case 1:
                    micro.AgregarTiempo();
                    break;
                case 2:
                    Console.Write("Ingrese la cantidad de segundos a sumar: ");
                    int.TryParse(Console.ReadLine(), out int segundos);
                    micro.AgregarTiempo(segundos);
                    break;
                case 3:
                    micro.Iniciar();
                    if (!micro.EnFuncionamiento)
                    {
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                    }
                    break;
                case 4:
                    micro.Detener();
                    break;
                case 5:
                    micro.AbrirCerrarPuerta();
                    break;
            }
        }
    }

    private static void MenuInvernadero()
    {
        Console.Clear();
        Console.WriteLine("=== CONFIGURACIÓN INICIAL DEL INVERNADERO ===");
        Console.Write("Ingrese nombre del sector: ");
        string sector = Console.ReadLine();

        Console.Write("Ingrese tipo de cultivo (TROPICAL / DESERTICO): ");
        string cultivo = Console.ReadLine();

        Invernadero invernadero = new Invernadero(sector, cultivo);
        int opcion = 0;

        while (opcion != 4)
        {
            Console.Clear();
            Console.WriteLine("================ PANEL AGRÓNOMO ================");
            Console.WriteLine(invernadero.REPORTE_ESTADO);
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine($"Sensor Temperatura: {invernadero.TemperaturaActual}°C");
            Console.WriteLine($"Sensor Humedad:     {invernadero.HumedadSuelo}%");
            Console.WriteLine($"Actuador Riego:     {(invernadero.SistemaRiegoActivo ? "ACTIVO" : "APAGADO")}");
            Console.WriteLine($"Actuador Calefac.:  {(invernadero.CalefaccionActiva ? "ACTIVA" : "APAGADA")}");
            Console.WriteLine("================================================");
            Console.WriteLine();
            Console.WriteLine("1 - Simular paso del tiempo natural (-5% Humedad / +1°C)");
            Console.WriteLine("2 - Forzar clima manualmente (Parámetros)");
            Console.WriteLine("3 - Ejecutar control automático");
            Console.WriteLine("4 - Volver al Menú Principal");
            Console.WriteLine();
            Console.Write("Seleccione opción: ");
            int.TryParse(Console.ReadLine(), out opcion);

            Console.Clear();
            switch (opcion)
            {
                case 1:
                    invernadero.SimularClima();
                    break;
                case 2:
                    Console.Write("Ingrese nuevo porcentaje de humedad (0-100): ");
                    int.TryParse(Console.ReadLine(), out int hum);
                    Console.Write("Ingrese nueva temperatura ambiente: ");
                    int.TryParse(Console.ReadLine(), out int temp);
                    invernadero.SimularClima(hum, temp);
                    break;
                case 3:
                    invernadero.ControlAutomatico();
                    Console.WriteLine("\nChequeo de sistemas finalizado. Presione una tecla...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static void MenuBateria()
    {
        Bateria bateria = new Bateria();
        int opcion = 0;

        while (opcion != 5)
        {
            Console.Clear();
            Console.WriteLine("===== SIMULADOR SMARTPHONE =====");
            Console.WriteLine(bateria.ESTADO_TEXTO);
            Console.WriteLine($"Modo Ahorro:    {(bateria.ModoAhorroEnergia ? "ACTIVO" : "INACTIVO")}");
            Console.WriteLine($"Salud Hardware: {bateria.SaludBateria}%");
            Console.WriteLine("================================");
            Console.WriteLine();
            Console.WriteLine("1 - Conectar / Desconectar cargador");
            Console.WriteLine("2 - Consumir energía normal (Reposó -1%)");
            Console.WriteLine("3 - Abrir app pesada / juego (Consumo manual)");
            Console.WriteLine("4 - Ejecutar Ciclo de Carga (+10%)");
            Console.WriteLine("5 - Volver al Menú Principal");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");
            int.TryParse(Console.ReadLine(), out opcion);

            Console.Clear();
            switch (opcion)
            {
                case 1:
                    bateria.AlternarCargador();
                    break;
                case 2:
                    bateria.ConsumirEnergia();
                    break;
                case 3:
                    Console.Write("Ingrese porcentaje de batería que consume la app: ");
                    if (int.TryParse(Console.ReadLine(), out int consumo))
                    {
                        bateria.ConsumirEnergia(consumo);
                    }
                    break;
                case 4:
                    bateria.CicloDeCarga();
                    break;
            }

            if (opcion != 5)
            {
                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}



