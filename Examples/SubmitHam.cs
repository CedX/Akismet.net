using Belin.Akismet;
using System.Net.Http;

// Submits ham to the Akismet service.
try {
	var author = new Author("192.168.123.456") { UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36" };
	var comment = new Comment(author) { Content = "I'm testing out the Service API." };

	using var client = new Client("123YourAPIKey", "https://www.yourblog.com");
	await client.SubmitHamAsync(comment);
	Console.WriteLine("The comment was successfully submitted as ham.");
}
catch (HttpRequestException e) {
	Console.Error.WriteLine($"An error occurred: {e.Message}");
}
