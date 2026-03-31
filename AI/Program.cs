using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using OpenAI;
using OpenAI.Chat;
using OpenAI.Images;

namespace AI_Lab_Assignment
{
    class Program
    {
        // SECURE KEY HANDLING: Use environment variables in production
        private static readonly string ApiKey = Environment.GetEnvironmentVariable("OPEN_API_KEY");
        private static readonly OpenAIClient Client = new OpenAIClient(ApiKey);

        static async Task Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- AI Lab: Working with APIs ---");
                Console.WriteLine("1. Test Text Generation (Single)");
                Console.WriteLine("2. Conversation Mode");
                Console.WriteLine("3. Generate Image (Base64)");
                Console.WriteLine("4. Exit");
                Console.Write("\nSelect an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": await SingleChatCompletion(); break;
                    case "2": await PersistentConversation(); break;
                    case "3": await GenerateBase64Image(); break;
                    case "4": return;
                }
                Console.WriteLine("\nPress any key to return to menu...");
                Console.ReadKey();
            }
        }

        
        static async Task SingleChatCompletion()
        {
            ChatClient chatClient = Client.GetChatClient("gpt-5-mini");

            Console.Write("Enter your prompt: ");
            string input = Console.ReadLine();

            var messages = new ChatMessage[]
            {
        ChatMessage.CreateUserMessage(input)
            };

            try
            {
                // Pass the message collection instead of a string
                ChatCompletion completion = await chatClient.CompleteChatAsync(messages);

                Console.WriteLine($"\nAI: {completion.Content[0].Text}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }

        static async Task PersistentConversation()
        {
            ChatClient chatClient = Client.GetChatClient("gpt-5-mini");
            List<ChatMessage> history = new List<ChatMessage>();

            Console.WriteLine("\n--- Conversation Mode (Press ENTER on an empty line to exit) ---");

            while (true)
            {
                Console.Write("You: ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input)) break;

                history.Add(ChatMessage.CreateUserMessage(input));

                ChatCompletion completion = await chatClient.CompleteChatAsync(history);
                string response = completion.Content[0].Text;

                Console.WriteLine($"AI: {response}");
                history.Add(ChatMessage.CreateAssistantMessage(response));
            }
        }

        static async Task GenerateBase64Image()
        {
            ImageClient imageClient = Client.GetImageClient("gpt-image-1-mini");
            Console.Write("Enter image description: ");
            string prompt = Console.ReadLine();

            try
            {
                Console.WriteLine("Generating image... please wait.");
                GeneratedImage image = await imageClient.GenerateImageAsync(prompt);

                // Convert the full image data to Base64
                string base64String = Convert.ToBase64String(image.ImageBytes.ToArray());

                // 1. SAVE TO FILE: This preserves the full string for decoding
                string filePath = "./../../../generated_image_base64.txt";
                await System.IO.File.WriteAllTextAsync(filePath, base64String);

                // 2. PRINT TRUNCATED: Keeps the console clean for the user
                Console.WriteLine("\n--- Image Generated Successfully ---");
                Console.WriteLine($"Full Base64 string saved to: {System.IO.Path.GetFullPath(filePath)}");
                Console.WriteLine($"Preview: {base64String.Substring(0, 100)}...");

                // 3. LAB REQUIREMENT: Direct user to the decoder
                Console.WriteLine("\nTo view your image:");
                Console.WriteLine($"1. Open {filePath}");
                Console.WriteLine("2. Copy ALL content (Ctrl+A, Ctrl+C)");
                Console.WriteLine("3. Paste it here: https://base64.guru/converter/decode/image");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Error]: {ex.Message}");
            }
        }
    }
}