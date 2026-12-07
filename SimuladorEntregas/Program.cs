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
