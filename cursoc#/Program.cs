using System.Security.Cryptography.X509Certificates;
using System.Threading.Channels;

abstract class Objeto
{
    private string nombre;
    private int valor;

    public string Nombre { get => nombre; set => nombre = value; }
    public int Valor { get => valor; set => valor = value; }

    public abstract void Usar();
    public void MostrarInfo(string nombreObjeto, int valorObjeto)
    {
        Nombre = nombreObjeto;
        Valor = valorObjeto;
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Valor: " + Valor);
    }
}

class Arma:Objeto
{
    public int daño = 50;
    public override void Usar()
    {
        Console.WriteLine("Has equipado la espada");
        Console.WriteLine("Daño: " + daño);
    }
}

class Pocion : Objeto
{
    public override void Usar()
    {
        Console.WriteLine("Has utilizado la Poción");
        Console.WriteLine("Has recuperado 30 de vida");
    }
}


class Llave : Objeto
{
    public bool importante;
    public override void Usar()
    {
        Console.WriteLine("Has usado la llave");
    }
}


class Arco : Objeto
{
    public override void Usar()
    {
        Console.WriteLine("Has usado el arco");
    }
}



class PocionGrande : Objeto
{
    public override void Usar()
    {
        Console.WriteLine("Has usado la poción grande");
        Console.WriteLine("Has recuperado 50 de vida");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Objeto espada = new Arma();
        Objeto pocion = new Pocion();
        Objeto llave = new Llave();
        Objeto arco = new Arco();
        Objeto pocionGrande = new PocionGrande();

        espada.Nombre = "Arma";
        pocion.Nombre = "Pocion";
        llave.Nombre = "Llave";
        arco.Nombre = "Arco";
        pocionGrande.Nombre = "PocionGrande";

        espada.Valor = 20;
        pocion.Valor = 50;
        llave.Valor = 100;
        arco.Valor = 150;
        pocionGrande.Valor = 300;

        Objeto[] objetos = {espada, pocion, llave, arco, pocionGrande };

        void Inventario()
        {
            Console.WriteLine("===== INVENTARIO =====");
            for (int i = 0; i < objetos.Length; i++)
            {
                Console.WriteLine(objetos[i]);
                Console.WriteLine();
            }
        }
        void BuscarObjeto()
        {
            Console.WriteLine("¿Qué objeto quieres buscar?");
            string respuesta = Console.ReadLine();
            bool objetoEncontrado = false;
            for (int i = 0; i < objetos.Length; i++)
            {
                if (respuesta == objetos[i].Nombre)
                {
                    objetoEncontrado = true;
                    Console.WriteLine("Objeto encontrado");
                    Console.WriteLine(respuesta);
                    Console.WriteLine("¿Quieres utilizarlo? si/no");
                    respuesta = Console.ReadLine();
                    if (respuesta == "si")
                    {
                        objetos[i].Usar();
                        break;
                    }
                    else break;
                }
            }
            if(objetoEncontrado == false)
            {
                Console.WriteLine("Objeto no encontrado");
            }
        }

        int valorTotal()
        {
            int suma = 0;
            for (int i = 0; i < objetos.Length; i++)
            {
                suma += objetos[i].Valor;
                
            }
            return suma;

        }


        void valoresOrdenados()
        {
            Console.WriteLine("===== VALORES ORDENADOS =====");
            int[] valorObjetos = { espada.Valor, pocion.Valor, llave.Valor, arco.Valor, pocionGrande.Valor };
            Array.Sort(valorObjetos);
            foreach (int numero in valorObjetos)
            {
                Console.WriteLine(numero);
            }
        }
        while (true)
        {
            Console.WriteLine("========================\r\n      INVENTARIO RPG\r\n========================\r\n\r\n1. Mostrar inventario\r\n2. Buscar objeto y utilizarlo\r\n3. Mostrar valor total \r\n4.Mostrar valores ordenados \r\n5.Salir \r\n\r\nElige una opción:");

            Console.WriteLine();
            Console.WriteLine();

            string respuesta = Console.ReadLine();
            switch (respuesta)
            {
                case "1":
                    Inventario();
                    break;
                case "2":
                    BuscarObjeto();
                    break;
                case "3":
                    Console.WriteLine("Valor total del inventario " + valorTotal() + " monedas");
                    break;
                case "4":
                    valoresOrdenados();
                    break;
                case "5":
                    Console.WriteLine("Has cerrado el programa");
                    Environment.Exit(0);
                    break;
            }
            
        }

    }
}










