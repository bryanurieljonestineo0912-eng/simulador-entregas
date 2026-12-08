using System.Diagnostics;
using System.Globalization;

namespace SimuladorEntregas
{
    class Program
    {
        const int Semilla = 12345;
        const int Mediciones = 5;


        static void Main(string[] args)
        {
            long[] tamanos = { 10000, 100000, 1000000 };
            Console.WriteLine("Núcleos lógicos: " + Environment.ProcessorCount);

            ProbarEjemplo();
            foreach (int n in tamanos)
            {
                byte[] datos = Simulador.GenerarDatos(n, Semilla);

                Simulador.Secuencial(datos, n);

                double[] tiemposSecuencial = new double[Mediciones];
                Resultado secuencial = new Resultado();

                for (int k = 0; k < Mediciones; k++)
                {
                    Stopwatch reloj = Stopwatch.StartNew();
                    secuencial = Simulador.Secuencial(datos, n);
                    reloj.Stop();
                    tiemposSecuencial[k] = reloj.Elapsed.TotalMilliseconds;
                }

                double promedio = secuencial.SumaSegundos / (double)secuencial.Cantidad / 60;
                double porcentajeBajo = 100.0 * secuencial.HastaTreinta / secuencial.Cantidad;
                double porcentajeAlto = 100.0 * secuencial.MasDeCuarentaYCinco / secuencial.Cantidad;

                string lista = "";
                for (int k = 0; k < Mediciones; k++)
                {
                    lista += tiemposSecuencial[k].ToString("F3") + "  ";
                }
                Array.Sort(tiemposSecuencial);
                double mediana = tiemposSecuencial[Mediciones / 2];

                Console.WriteLine("--- " + n.ToString("N0") + " simulaciones ---");
                Console.WriteLine("Cantidad de entregas        : " + secuencial.Cantidad.ToString("N0"));
                Console.WriteLine("Suma total de segundos      : " + secuencial.SumaSegundos.ToString("N0"));
                Console.WriteLine("Tiempo promedio de entrega  : " + promedio.ToString("F2") + " minutos");
                Console.WriteLine("Tiempo mínimo / máximo      : " + (secuencial.Minimo / 60.0).ToString("F2") + " / " + (secuencial.Maximo / 60.0).ToString("F2") + " minutos");
                Console.WriteLine("Entregas hasta 30 minutos   : " + secuencial.HastaTreinta.ToString("N0") + " (" + porcentajeBajo.ToString("F2") + " %)");
                Console.WriteLine("Entregas de más de 45 min   : " + secuencial.MasDeCuarentaYCinco.ToString("N0") + " (" + porcentajeAlto.ToString("F2") + " %)");
                Console.WriteLine("Mediciones (ms)             : " + lista);
                Console.WriteLine("Mediana del tiempo          : " + mediana.ToString("F3") + " ms");
                Console.WriteLine();

            }
        }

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

        public static Resultado Secuencial(byte[] datos, int n)
        {
            Resultado r = new Resultado();

            for (int i = 0; i < n; i++)
            {
                int segundos = Reglas.TiempoEntrega(datos, i);
                r.Agregar(segundos);
            }

            return r;
        }
    }

    static class Reglas
    {
        public static readonly int[] TiempoBaseSeg = { 8 * 60, 12 * 60, 5 * 60 };

        public const int LimiteBajoSeg = 30 * 60;
        public const int LimiteAltoSeg = 45 * 60;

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


        public static int TiempoEntrega(byte[] datos, long i)
        {
            long pos = i * 3;
            int total = 0;

            for (int t = 0; t < 3; t++)
            {
                total += TiempoTramo(TiempoBaseSeg[t], datos[pos + t]);
            }

            return total;
        }
    }

    class Resultado
    {
        public int Cantidad;
        public long SumaSegundos;
        public int Minimo = int.MaxValue;
        public int Maximo = 0;
        public int HastaTreinta;
        public int MasDeCuarentaYCinco;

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
            if (segundos <= Reglas.LimiteBajoSeg)
            {
                HastaTreinta++;
            }
            if (segundos > Reglas.LimiteAltoSeg)
            {
                MasDeCuarentaYCinco++;
            }
        }
    }
}
