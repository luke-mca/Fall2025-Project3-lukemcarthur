using Azure;
using Azure.AI.OpenAI;
using OpenAI.Chat;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Schema;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using VaderSharp2;

public class TwitterSimulationService
{
    private readonly ChatClient _client;

    public TwitterSimulationService(ChatClient client)
    {
        _client = client;
    }

    public record class Tweet(
        [property: JsonRequired] string Username,
        [property: JsonRequired] string Text
    );

    public record class Tweets(
        [property: JsonRequired] Tweet[] Items
    );

    public async Task<Tweets> GenerateTweetsAsync(string actorName)
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.General)
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

        JsonNode schema = options.GetJsonSchemaAsNode(typeof(Tweets), new()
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
            new UserChatMessage($"Generate 20 tweets about the actor {actorName}.")
        };

        var result = await _client.CompleteChatAsync(messages, chatOptions);

        string json = result.Value.Content.FirstOrDefault()?.Text
            ?? @"{""Items"":[]}";

        return JsonSerializer.Deserialize<Tweets>(json) ?? new(new Tweet[0]);
    }
}
