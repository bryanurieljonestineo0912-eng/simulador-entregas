using System.Diagnostics;
using System.Threading.Tasks;
using System.Globalization;

namespace SimuladorEntregas
{
    class Program
    {

        const int Semilla = 12345; // semilla fija: así siempre salen los mismos datos (mantiene los datos en cada ejecucion)
        const int Mediciones = 5; // 5 mediciones; es impar para que la mediana sea la del medio (es la cantidad de pruebas para calcular la mediana)


        static void Main(string[] args)
        {

            int[] tamanos = { 10000, 100000, 1000000 };//tamano de las pruebas

            //para ver los nucleos logicos disponibles del equipo
            Console.WriteLine("Núcleos lógicos: " + Environment.ProcessorCount);
             
            ProbarEjemplo();//para comprobar el ejemplo del enunciado

            foreach (int n in tamanos)// para recorrer cada cantidad de simulaciones
            {
                byte[] datos = Simulador.GenerarDatos(n, Semilla);//aqui se generan los datos que usaran ambas versiones 

                // calentamiento: se corre una vez cada versión (secuencial y paralela) y no se mide
                Simulador.Secuencial(datos, n);

                Simulador.Paralelo(datos, n);

                //aqui se estan guardando los tiempos de cada version
                double[] tiemposSecuencial = new double[Mediciones];
                Resultado secuencial = new Resultado();

                double[] tiemposParalelo = new double[Mediciones];
                Resultado paralelo = new Resultado();


                //con estos bucles medimos 5 veces cada version
                for (int k = 0; k < Mediciones; k++)
                {
                    // El Stopwatch mide solo el cálculo, sin generar datos ni imprimir
                    Stopwatch reloj = Stopwatch.StartNew();
                    secuencial = Simulador.Secuencial(datos, n);
                    reloj.Stop();
                    tiemposSecuencial[k] = reloj.Elapsed.TotalMilliseconds;
                }

                for (int k = 0; k < Mediciones; k++)
                {
                    Stopwatch reloj = Stopwatch.StartNew();
                    paralelo = Simulador.Paralelo(datos, n);
                    reloj.Stop();
                    tiemposParalelo[k] = reloj.Elapsed.TotalMilliseconds;
                }

                string listaParalelo = "";// aqui se prepara la lista para mostrar los tiempos paralelos

                //para guardar los tiempos con tres decimales
                for (int k = 0; k < Mediciones; k++)
                {
                    listaParalelo += tiemposParalelo[k].ToString("F3") + "  ";
                }

                Array.Sort(tiemposParalelo);
                double medianaParalelo = tiemposParalelo[Mediciones / 2];

                // El promedio y los porcentajes se calculan al final, con los totales
                double promedio = secuencial.SumaSegundos / (double)secuencial.Cantidad / 60;
                double porcentajeBajo = 100.0 * secuencial.HastaTreinta / secuencial.Cantidad;
                double porcentajeAlto = 100.0 * secuencial.MasDeCuarentaYCinco / secuencial.Cantidad;

                string lista = "";
                for (int k = 0; k < Mediciones; k++)
                {
                    lista += tiemposSecuencial[k].ToString("F3") + "  ";
                }

                // Ordeno los 5 tiempos y tomo el del medio (posición 2)
                Array.Sort(tiemposSecuencial);
                double mediana = tiemposSecuencial[Mediciones / 2];

                double speedup = mediana / medianaParalelo;

                bool coinciden =
                secuencial.Cantidad == paralelo.Cantidad &&
                secuencial.SumaSegundos == paralelo.SumaSegundos &&
                secuencial.Minimo == paralelo.Minimo &&
                secuencial.Maximo == paralelo.Maximo &&
                secuencial.HastaTreinta == paralelo.HastaTreinta &&
                secuencial.MasDeCuarentaYCinco == paralelo.MasDeCuarentaYCinco;

               
                Console.WriteLine("--- " + n.ToString("N0") + " simulaciones ---");
                Console.WriteLine("Estadísticas coinciden     : " + (coinciden ? "SÍ" : "NO"));
                Console.WriteLine("Cantidad de entregas        : " + secuencial.Cantidad.ToString("N0"));
                Console.WriteLine("Suma total de segundos      : " + secuencial.SumaSegundos.ToString("N0"));
                Console.WriteLine("Tiempo promedio de entrega  : " + promedio.ToString("F2") + " minutos");
                Console.WriteLine("Tiempo mínimo / máximo      : " + (secuencial.Minimo / 60.0).ToString("F2") + " / " + (secuencial.Maximo / 60.0).ToString("F2") + " minutos");
                Console.WriteLine("Entregas hasta 30 minutos   : " + secuencial.HastaTreinta.ToString("N0") + " (" + porcentajeBajo.ToString("F2") + " %)");
                Console.WriteLine("Entregas de más de 45 min   : " + secuencial.MasDeCuarentaYCinco.ToString("N0") + " (" + porcentajeAlto.ToString("F2") + " %)");
                Console.WriteLine("Mediciones (ms)             : " + lista);
                Console.WriteLine("Mediana del tiempo          : " + mediana.ToString("F3") + " ms");
                Console.WriteLine("Mediciones paralelas (ms)   : " + listaParalelo);
                Console.WriteLine("Mediana paralela            : " + medianaParalelo.ToString("F3") + " ms");
                Console.WriteLine("Speedup                     : " + speedup.ToString("F2") + "x");
                Console.WriteLine();

            }
        }

        // Prueba del enunciado: normal (10), moderada (75) y congestionada (95) deben dar 36 min
        static void ProbarEjemplo()
        {
            byte[] ejemplo = { 10, 75, 95 };
            int segundos = Reglas.TiempoEntrega(ejemplo, 0);
            Console.WriteLine("Ejemplo del enunciado (normal, moderada, congestionada)");
            Console.WriteLine("Resultado: " + segundos / 60 + " minutos (esperado: 36)");
            Console.WriteLine();
        }
    }

    static class Simulador
    {
        // Genera 3 números de 0 a 99 por entrega, una sola vez y antes de medir
        // Genera los mismos datos para las pruebas secuenciales y paralelas.
    
        public static byte[] GenerarDatos(int n, int semilla)
        {
            Random rnd = new Random(semilla);
            byte[] datos = new byte[n * 3];

            for (int i = 0; i < datos.Length; i++)
            {
                datos[i] = (byte)rnd.Next(0, 100);
            }

            return datos;
        }

        // Procesa todas las entregas una por una y calcula sus estadísticas.
        public static Resultado Secuencial(byte[] datos, int n)
        {
            Resultado r = new Resultado();

            for (int i = 0; i < n; i++)
            {
                int segundos = Reglas.TiempoEntrega(datos, i); r.Agregar(segundos);

            }

            return r;
        }

        // Procesa las entregas en paralelo utilizando acumuladores locales.
        public static Resultado Paralelo(byte[] datos, int n)
        {
            Resultado resultadoFinal = new Resultado();

            //controla el acceso al resultado compartido
            object bloqueo = new object();

            //aqui iniciamos la distribucion d elas simulaciones entre varios hilos
            Parallel.For(
                0, n, () => new Resultado(), (i, estado, local) =>
                {
                    int segundos = Reglas.TiempoEntrega(datos, i);
                    local.Agregar(segundos);
                    return local;
                },
                local =>
                {
                    lock (bloqueo)
                    {
                        resultadoFinal.Combinar(local);
                    }
                });

            return resultadoFinal;
        }
    }

    static class Reglas
    {
        public static readonly int[] TiempoBaseSeg = { 8 * 60, 12 * 60, 5 * 60 };

        public const int LimiteBajoSeg = 30 * 60;
        public const int LimiteAltoSeg = 45 * 60;

        //calcula el tiempo del tramo segun el nivel de trafico
        // 0 a 59: normal | 60 a 89: aumenta 50 % | 90 a 99: se duplica
        public static int TiempoTramo(int baseSeg, int valor)
        {
            if (valor < 60)
            {
                return baseSeg;
            }
            if (valor < 90)
            {
                return baseSeg * 3 / 2;
            }
            return baseSeg * 2;
        }
        // Calcula el tiempo total de una entrega sumando sus tres tramos.
        // Suma los 3 tramos de la entrega i; sus valores están en las posiciones 3i, 3i+1 y 3i+2
        public static int TiempoEntrega(byte[] datos, int i)
        {
            int pos = i * 3;
            int total = 0;

            for (int t = 0; t < 3; t++)
            {
                total += TiempoTramo(TiempoBaseSeg[t], datos[pos + t]);
            }

            return total;
        }
    }

    // Resultado: guarda los seis datos que pide el enunciado
    class Resultado
    {
        public int Cantidad; // entregas procesadas
        public long SumaSegundos;  // long porque la suma de 1 000 000 de entregas es muy grande
        public int Minimo = int.MaxValue; // empieza alto para que el primer tiempo lo reemplace
        public int Maximo = 0; // empieza en 0 porque ningún tiempo es negativo
        public int HastaTreinta;
        public int MasDeCuarentaYCinco;

        //actualiza las estadisticas con el tiempo de una entrega
        public void Agregar(int segundos)
        {
            Cantidad++;
            SumaSegundos += segundos;

            if (segundos < Minimo)
            {
                Minimo = segundos;
            }
            if (segundos > Maximo)
            {
                Maximo = segundos;
            }
            if (segundos <= Reglas.LimiteBajoSeg) // hasta 30 minutos, inclusive
            {
                HastaTreinta++;
            }
            if (segundos > Reglas.LimiteAltoSeg) // más de 45: una entrega de exactamente 45 no cuenta
            {
                MasDeCuarentaYCinco++;
            }
        }

        //combina las estadisticas de los acumuladores locales
        public void Combinar(Resultado otro)
        {
            if (otro.Cantidad == 0)
            {
                return;
            }

            Cantidad += otro.Cantidad;
            SumaSegundos += otro.SumaSegundos;

            if (otro.Minimo < Minimo)
            {
                Minimo = otro.Minimo;
            }

            if (otro.Maximo > Maximo)
            {
                Maximo = otro.Maximo;
            }

            HastaTreinta += otro.HastaTreinta;
            MasDeCuarentaYCinco += otro.MasDeCuarentaYCinco;
        }
    }
}