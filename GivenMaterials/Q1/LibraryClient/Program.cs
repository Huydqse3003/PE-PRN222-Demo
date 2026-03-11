using System.Net.Sockets;
using System.Text;
using System.Text.Json;

namespace LibraryClient
{
    public class BorrowRecord
    {
        public string BookID { get; set; } = "";
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } = "";
    }

    public class Program
    {
        private const string ServerIP = "127.0.0.1";
        private const int ServerPort = 3000;

        public static async Task Main(string[] args)
        {
            Console.WriteLine("=== Library Client Application ===");
            Console.WriteLine();

            while (true)
            {
                Console.Write("Enter Reader ID (or press Enter to exit): ");
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Goodbye! Library client is shutting down.");
                    break;
                }

                if (!int.TryParse(input, out int readerId) || readerId <= 0)
                {
                    Console.WriteLine("Invalid input! Please enter a valid Reader ID (positive integer).");
                    continue;
                }

                await QueryBorrowHistory(readerId);
            }
        }

        private static async Task QueryBorrowHistory(int readerId)
        {
            try
            {
                using TcpClient client = new TcpClient();
                
                await client.ConnectAsync(ServerIP, ServerPort);
                NetworkStream stream = client.GetStream();

                byte[] data = Encoding.UTF8.GetBytes(readerId.ToString());
                await stream.WriteAsync(data, 0, data.Length);

                byte[] buffer = new byte[8192];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                string jsonResponse = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                var borrowHistory = JsonSerializer.Deserialize<List<BorrowRecord>>(jsonResponse);

                if (borrowHistory == null || borrowHistory.Count == 0)
                {
                    Console.WriteLine($"Reader with ID {readerId} does not exist.");
                }
                else
                {
                    Console.WriteLine($"=== Borrow History for Reader ID: {readerId} ===");
                    foreach (var record in borrowHistory)
                    {
                        Console.WriteLine($"Book ID: {record.BookID}");
                        Console.WriteLine($"Title: {record.Title}");
                        Console.WriteLine($"Author: {record.Author}");
                        Console.WriteLine($"Borrow Date: {record.BorrowDate:yyyy-MM-dd}");
                        
                        if (record.ReturnDate.HasValue)
                        {
                            Console.WriteLine($"Return Date: {record.ReturnDate.Value:yyyy-MM-dd}");
                        }
                        else
                        {
                            Console.WriteLine("Return Date: Not returned yet");
                        }
                        
                        Console.WriteLine($"Status: {record.Status}");
                        Console.WriteLine("---");
                    }
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Library server is not running. Please try again later.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }
    }
}
