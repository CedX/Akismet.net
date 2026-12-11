using Belin.Akismet;
using System.Net.Http;
using System.Text;

// Checks a comment against the Akismet service.
try {
	var author = new Author(ipAddress: "192.168.123.456") {
		Email = "john.doe@domain.com",
		Name = "John Doe",
		Role = "guest",
		UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/159.0.0.0 Safari/537.36"
	};

	var comment = new Comment(author) {
		Content = "A user comment.",
		Date = DateTime.Now,
		Referrer = new Uri("https://github.com/CedX/Akismet.net"),
		Type = CommentType.ContactForm
	};

	var blog = new Blog("https://www.yourblog.com") { Charset = Encoding.UTF8, Languages = ["fr"] };
	using var client = new Client("123YourAPIKey", blog);
	Console.WriteLine(await client.CheckCommentAsync(comment) == CheckResult.Ham ? "The comment is ham." : "The comment is spam.");
}
catch (HttpRequestException e) {
	Console.Error.WriteLine($"An error occurred: {e.Message}");
}
