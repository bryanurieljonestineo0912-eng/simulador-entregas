using System.Globalization;

namespace SimuladorEntregas
{
    internal class Program
    {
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
}