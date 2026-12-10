using IPCalculator.Core;

namespace IPCalculator.Tester;

internal static class Program
{
    private static void Main()
    {
        while (true)
        {
            try
            {
                CalculateNetworkAddress();
            }
            catch (Exception e)
            {
                Console.WriteLine("Błąd: \n");
                Console.WriteLine(e.Message);
                Console.ReadKey();
            }
            
        }
    }

    private static void CalculateNetworkAddress()
    {
        Console.Clear();

        Console.WriteLine("=== Kalkulator adresów IPv4 ===");
        Console.WriteLine();

        Console.Write("Podaj adres IP: ");
        string ipAddress = Console.ReadLine()!;

        Console.Write("Podaj maskę podsieci: ");
        string subnetMask = Console.ReadLine()!;

        long ipNumber = ipAddress.ToIPNumber();
        long maskNumber = subnetMask.ToIPNumber();

        long network = AddressCalculator.CalculateSubnetAddress(
            ipNumber, maskNumber);

        long broadcast = AddressCalculator.CalculateBroadcastAddress(
            ipNumber, maskNumber);

        int prefix = AddressCalculator.GetPrefixLengthFromSubnetMask(
            maskNumber);

        Console.WriteLine();
        Console.WriteLine($"Adres IP:          {ipNumber.ToIPAddress()}");
        Console.WriteLine($"Maska:             {maskNumber.ToIPAddress()}");
        Console.WriteLine($"Prefiks:           /{prefix}");
        Console.WriteLine($"Adres sieci:       {network.ToIPAddress()}");
        Console.WriteLine($"Adres broadcast:   {broadcast.ToIPAddress()}");
        Console.WriteLine();
        Console.WriteLine("Naciśnij Enter, aby wykonać kolejne obliczenie.");
        Console.ReadLine();
    }
}