// See https://aka.ms/new-console-template for more information
/*
1 - Crear un programa que realice la siguiente funcionalidad:

Se pedirá por consola el nombre de una persona, su edad y su localidad,
se guardara en un archivo con el siguiente formato, nombre|edad|localidad; 
uno detrás del otro "|" separa datos ";" separa registros. 
Cuando se inserte, se pedirá si quiere introducir más personas,
"S o N", se podrán introducir personas hasta que se pulse en "N".
cuando se pulse en "N", se listaran todas las personas que están introducidas 
en el archivo.

una vez se salga del programa, si lo volvemos a ejecutar e introducimos mas personas, 
una vez pulsado de nuevo "N", tendrán que salir todas las personas , 
las introducidas en veces anteriores y las nuevas.

Requisitos: se tendrán que usar todos los componentes vistos hasta la fecha, 
clases (Clase persona), propiedades, Interfaces, métodos, funciones, bucles, 
condicionales control de excepciones y archivos.

Cuidado: tienes que realizar todas las comprobaciones necesarias de validaciones.
*/
using System.Linq;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
static class Program
{
    private static void Main(string[] args)
    {
        DatosPersona persona = new DatosPersona();
        List<DatosPersona> personas = new List<DatosPersona>();
        string cadena = "", caracterValido = "";
        string[] listaDeCaracteresValidos = { "a", "b", "c", "d", "e", "f", "g", "h", "i", "j", "k", "l", "m", "n", "ñ", "o", "p", "q", "r", "s", "t", "u", "v", "w", "x", "y", "z", " ", ",", ".", "#", "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
        int paso = 1;
        Menu();
        void Menu()
        {
            Etapa etapa = new Etapa();
            etapa = paso switch
            {
                1 => etapaUno(),
                2 => etapaDos(),
                3 => etapaTres(),
                _ => etapaDefault(),
            };
            Etapa etapaUno()
            {
                persona = new DatosPersona();
                etapa.NombreEtapa = " nombre: ";
                etapa.StartIndex = 0;
                etapa.EndIndex = 28;
                return etapa;
            }
            Etapa etapaDos()
            {
                etapa.NombreEtapa = "a edad: ";
                etapa.StartIndex = 31;
                etapa.EndIndex = 41;
                return etapa;
            }
            Etapa etapaTres()
            {
                etapa.NombreEtapa = "a dirección: ";
                etapa.StartIndex = 0;
                etapa.EndIndex = 41;
                return etapa;
            }

            Etapa etapaDefault()
            {
                return etapa;
            }
            LimpiarPantalla();
            Comprobaciones();
            void Comprobaciones()
            {
                caracterValido = Console.ReadKey().KeyChar.ToString().ToLower();
                if (listaDeCaracteresValidos[etapa.StartIndex..etapa.EndIndex].Contains(caracterValido))
                {
                    if (paso == 1 || paso == 3)
                    {
                        if (caracterValido == " ")
                        {
                            if (persona.Nombre == "" || persona.Direccion == "")
                            {
                                BloquearTeclado();
                                LimpiarPantalla();
                            }
                            else if ((persona.Nombre != null && persona.Nombre.EndsWith(" ")) || (persona.Direccion != null && persona.Direccion.EndsWith(" ")))
                            {
                                BloquearTeclado();
                                LimpiarPantalla();
                            }
                            else
                            {
                                ImprimirLetra();
                            }
                            Comprobaciones();
                        }

                        else
                        {
                            ImprimirLetra();
                            Comprobaciones();
                        }
                    }

                    if (paso == 2)
                    {

                        if (persona.Edad == "0")
                        {
                            BloquearTeclado();
                            LimpiarPantalla();
                            Comprobaciones();
                        }

                        else
                        {
                            ImprimirLetra();
                            Comprobaciones();
                        }
                    }
                }
                else
                {
                    switch (caracterValido)
                    {
                        case "\b":
                            if (persona.Nombre != null && persona.Nombre.Length > 0 && paso == 1)
                            {
                                persona.Nombre = persona.Nombre.Substring(0, persona.Nombre.Length - 1);
                                BloquearTeclado();
                                ImprimirLetra();
                            }
                            if (persona.Edad != null && persona.Edad.Length > 0 && paso == 2)
                            {
                                persona.Edad = persona.Edad.Substring(0, persona.Edad.Length - 1);
                                BloquearTeclado();
                                ImprimirLetra();
                            }
                            if (persona.Direccion != null && persona.Direccion.Length > 0 && paso == 3)
                            {
                                persona.Direccion = persona.Direccion.Substring(0, persona.Direccion.Length - 1);
                                BloquearTeclado();
                                ImprimirLetra();
                            }
                            Comprobaciones();
                            break;

                        case "\r":
                            BloquearTeclado();
                            switch (paso)
                            {
                                case 1: if (persona.Nombre != null && persona.Nombre.Length > 0) { cadena += persona.Nombre; paso = 2; BloquearTeclado(); Menu(); } break;
                                case 2: if (persona.Edad != null && persona.Edad.Length > 0) { cadena += (" | " + persona.Edad + " | "); paso = 3; BloquearTeclado(); Menu(); } break;
                                case 3: if (persona.Direccion != null && persona.Direccion.Length > 0) { cadena += (persona.Direccion + "; "); paso = 1; SeguirInsertandoRegistros(); } break;
                            }
                            break;

                        default:
                            BloquearTeclado();
                            ImprimirLetra();
                            Comprobaciones();
                            break;
                    }
                }
            }


            void BloquearTeclado()
            {
                caracterValido = "";

            }

            void ImprimirLetra()
            {
                if (paso == 1)
                {
                    persona.Nombre = persona.Nombre + caracterValido;
                }

                if (paso == 2)
                {
                    if (persona.Edad == null || persona.Edad.Length < 2)
                    {
                        persona.Edad = persona.Edad + caracterValido;
                    }
                }

                if (paso == 3)
                {
                    persona.Direccion = persona.Direccion + caracterValido;
                }
                LimpiarPantalla();
            }

            void LimpiarPantalla()
            {
                Console.Clear();
                Console.WriteLine("Por favor ingrese un nombre: ");
                Console.Write(persona.Nombre);
                if (paso == 2)
                {
                    Console.WriteLine("");
                    Console.WriteLine("Por favor ingrese su edad: ");
                    Console.Write(persona.Edad);
                }
                if (paso == 3)
                {
                    Console.WriteLine("");
                    Console.WriteLine("Por favor ingrese su edad: ");
                    Console.Write(persona.Edad);
                    Console.WriteLine("");
                    Console.WriteLine("Por favor ingrese su dirección: ");
                    Console.Write(persona.Direccion);
                }
            }


            void SeguirInsertandoRegistros()
            {
                Console.Clear();
                Console.WriteLine("Desea insertar más registros?\ny: sí.\nn: no.");
                string respuesta = Console.ReadKey().KeyChar.ToString().ToLower();
                switch (respuesta)
                {
                    case "y":
                        {
                            BloquearTeclado(); Menu();
                        }
                        break;
                    case "n":
                        FileStream fs = new FileStream("Regisgtros.txt", FileMode.Append);
                        try
                        {
                            fs.Write(ASCIIEncoding.ASCII.GetBytes(cadena), 0, cadena.Length);
                            fs.Close();
                            Console.Clear();
                            Console.WriteLine(cadena);
                            Console.ReadKey();
                        }
                        catch (Exception ex) { Console.WriteLine(ex.Message); }
                        break;
                    default:
                        SeguirInsertandoRegistros();
                        break;
                }
            }
        }
    }
}