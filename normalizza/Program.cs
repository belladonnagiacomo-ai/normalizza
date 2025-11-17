namespace normalizza
{
    internal class Program
    {
        static double[] normalizza(int [] vet)
        {
            double[] vetR = new double[vet.Length];
            for(int i = 0; i < vetR.Length; i++)
            {
                if (i == 0)
                {
                    vetR[i] = (vet[i] + vet[i] + vet[i + 1]) / 3;
                }
                else if (i == vet.Length)
                {
                    vetR[i] = (vet[i] + vet[i] + vet[i - 1]) / 3;
                }
                vetR[i] = (vet[i] + vet[i - 1] + vet[i + 1]) / 3;
            }
            Console.WriteLine("il vettore finale e: " + vetR);
            return vetR;
        }
        static void Main(string[] args)
        {
            int[] vet = { 4, 5, 2, 8, 5 };
            Console.WriteLine(normalizza(vet));

        }
    }
}
