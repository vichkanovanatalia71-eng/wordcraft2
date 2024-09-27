using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.Extensions.Options;
using WordCraft.Constants;

namespace WordCraft.Firebase.Services;

public class FirebaseService : IFirebaseService
{
    private readonly FirebaseOptions _options;
    
    public FirebaseService(IOptions<FirebaseOptions> firebaseOptions)
    {
        _options = firebaseOptions.Value;
        if (string.IsNullOrEmpty(_options.ServiceAccountKey))
        {
            throw new InvalidOperationException("Firebase service account configuration is missing.");
        }

        if (FirebaseApp.DefaultInstance == null)
        {
            FirebaseApp.Create(new AppOptions()
            {
                Credential = GoogleCredential.FromJson(_options.ServiceAccountKey)
            });
        }
    }
    
    public async Task SendToFirebaseAsync(List<string> deviceTokens, string body)
    {
        const int batchSize = 500;  // FCM allows max 500 tokens per request

        // Split the device tokens into batches of 500
        var tokenBatches = SplitIntoBatches(deviceTokens, batchSize);

        int totalSuccess = 0;
        int totalFailure = 0;

        foreach (var tokenBatch in tokenBatches)
        {
            var message = new MulticastMessage()
            {
                Tokens = tokenBatch,
                Notification = new Notification()
                {
                    Title = "Нове повідомлення",
                    Body = body
                }
            };

            // Send notification to the current batch
            var response = await FirebaseMessaging.DefaultInstance.SendEachForMulticastAsync(message);

            totalSuccess += response.SuccessCount;
            totalFailure += response.FailureCount;
        }

        // Summary of the total result
        Console.WriteLine($"Total successful messages: {totalSuccess}, Total failed messages: {totalFailure}");
    }
    
    private static IEnumerable<List<T>> SplitIntoBatches<T>(List<T> items, int batchSize)
    {
        for (var i = 0; i < items.Count; i += batchSize)
        {
            yield return items.GetRange(i, Math.Min(batchSize, items.Count - i));
        }
    }
}