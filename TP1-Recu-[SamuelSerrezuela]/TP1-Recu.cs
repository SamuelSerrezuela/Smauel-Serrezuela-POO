/*Definir una clase Configuracion que almacene los parámetros de la simulación, como la cantidad de carriles (filas), el largo de la autopista (columnas), la velocidad base de actualización y la cantidad máxima de vehículos permitidos en simultáneo.
Definir una clase Vehiculo que modele el comportamiento de un auto. Cada vehículo debe tener una posición dentro de la consola (carril y columna), una velocidad propia y métodos para mostrarse, borrarse y desplazarse hacia la derecha.
Usar una lista (List<Vehiculo>) para administrar todos los vehículos activos durante la simulación.
Implementar una lógica que controle el avance de los vehículos evitando colisiones (dos vehículos nunca deben ocupar la misma posición). Si un vehículo intenta avanzar hacia una posición ocupada por otro más lento, deberá intentar cambiar a un carril adyacente libre o esperar en su lugar hasta poder avanzar.
Los vehículos deben circular con distintas velocidades entre sí para generar un flujo realista.
Cuando un vehículo llegue al final de la autopista (última columna), deberá eliminarse de la simulación para permitir el ingreso de nuevos vehículos. Los nuevos vehículos deben aparecer en la primera columna de forma aleatoria (tanto en el momento de aparición como en el carril), sin superponerse con otros que estén ingresando.
El programa debe ejecutarse en un ciclo continuo, generando una animación fluida que simule el tránsito circulando por la consola.*/





using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

class Configuracion
{
    public int Carriles { get; set; } = 6;
    public int Largo { get; set; } = 50;
    public int VelocidadBase { get; set; } = 60;   
    public int MaxVehiculos { get; set; } = 9;
}

class Vehiculo
{
    public int Carril { get; set; }
    public int Columna { get; set; }
    public int Velocidad { get; set; }   

    public Vehiculo(int carril, int velocidad)
    {
        Carril = carril;
        Columna = 0;
        Velocidad = velocidad;
    }

    public void Mostrar()
    {
        Console.SetCursorPosition(Columna, Carril + 1);
        Console.Write('>');
    }

    public void Borrar()
    {
        Console.SetCursorPosition(Columna, Carril + 1);
        Console.Write(' ');
    }

    public void MoverDerecha(int carrilDestino)
    {
        Borrar();
        Carril = carrilDestino;
        Columna++;
        Mostrar();
    }
}

class Program
{
    static Configuracion config = new Configuracion();
    static List<Vehiculo> vehiculos = new List<Vehiculo>();

    
    static bool Libre(int carril, int columna)
    {
        if (carril < 0 || carril >= config.Carriles) return false;
        for (int i = 0; i < vehiculos.Count; i++)
        {
            if (vehiculos[i].Carril == carril && vehiculos[i].Columna == columna)
                return false;
        }
        return true;
    }

    static void Main(string[] args)
    {
        Random azar = new Random();
        int vueltas = 0;

        Console.CursorVisible = false;
        for (int col = 0; col < config.Largo; col++)   
        {
            Console.SetCursorPosition(col, 0);
            Console.Write('=');
            Console.SetCursorPosition(col, config.Carriles + 1);
            Console.Write('=');
        }

        while (true)
        {
            vueltas++;
            for (int i = 0; i < vehiculos.Count; i++)
            {
                Vehiculo v = vehiculos[i];
                if (vueltas % v.Velocidad != 0) continue;   

                int sig = v.Columna + 1;
                if (sig >= config.Largo)                 
                {
                    v.Borrar();
                    vehiculos.RemoveAt(i);
                    i--;
                }
                else if (Libre(v.Carril, sig)) v.MoverDerecha(v.Carril);          
                else if (Libre(v.Carril - 1, sig)) v.MoverDerecha(v.Carril - 1);  
                else if (Libre(v.Carril + 1, sig)) v.MoverDerecha(v.Carril + 1);  
                
            }

            int carril = azar.Next(config.Carriles);
            if (vehiculos.Count < config.MaxVehiculos && azar.Next(100) < 35 && Libre(carril, 0))
            {
                Vehiculo nuevo = new Vehiculo(carril, azar.Next(1, 5));
                vehiculos.Add(nuevo);
                nuevo.Mostrar();
            }

            Thread.Sleep(config.VelocidadBase);
        }
    }
}



