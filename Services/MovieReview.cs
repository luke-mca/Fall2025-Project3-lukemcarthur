using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VaderSharp2;

public class MovieReview
{
    private readonly ChatClient _client;

    public MovieReview(ChatClient client)
    {
        _client = client;
    }

    public record class Review(
        [property: JsonRequired] string Text
    );

    public record class Reviews(
        [property: JsonRequired] Review[] Items
    );

    public async Task<Reviews> GenerateReviewsAsync(string movieName, int movieYear)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.General)
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

        JsonNode schema = options.GetJsonSchemaAsNode(typeof(Reviews), new()
        {
            TreatNullObliviousAsNonNullable = true,
        });

        var chatOptions = new ChatCompletionOptions
        {
            ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                "TwitterApiFakeJson",
                BinaryData.FromString(schema.ToString()),
                jsonSchemaIsStrict: true)
        };

        var messages = new ChatMessage[]
        {
            new SystemChatMessage("Return ONLY JSON exactly matching the schema."),
            new UserChatMessage($"Generate 10 reviews from film critics, ranging from amazing to terrible,  on the movie {movieName} ({movieYear}).")
        };

        var result = await _client.CompleteChatAsync(messages, chatOptions);

        string json = result.Value.Content.FirstOrDefault()?.Text
            ?? @"{""Items"":[]}";

        return JsonSerializer.Deserialize<Reviews>(json) ?? new(new Review[0]);
    }
}
