using System.Text.Json;
using Core.Interfaces;
using Domain.Common.Settings;
using Domain.Dtos;
using Microsoft.Extensions.Options;
using WebPush;

namespace Infrastructure.Services;

public class WebPushService : IPushNotificationService
{
    private readonly VapidConfig _config;

    public WebPushService(IOptions<VapidConfig> config)
    {
        _config = config.Value;
    }

    public async Task SendAsync(PushSubscriptionDto subscription, string title, string message)
    {
        var pushClient = new WebPushClient();

        var vapidDetails = new VapidDetails(
            _config.Subject,
            _config.PublicKey,
            _config.PrivateKey
        );

        var payload = JsonSerializer.Serialize(new
        {
            title,
            message
        });

        try
        {
            await pushClient.SendNotificationAsync(
                new PushSubscription(
                    subscription.Endpoint,
                    subscription.P256dh,
                    subscription.Auth
                ),
                payload,
                vapidDetails
            );
        }
        catch (WebPushException ex)
        {
            Console.WriteLine("Push error: " + ex.Message);
        }
    }
}