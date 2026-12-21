#define DISCORDPP_IMPLEMENTATION
#include "discordpp.h"
#include <iostream>
#include <memory>

static std::unique_ptr<discordpp::Client> g_client;

void UpdatePresence(discordpp::Client* client)
{
    discordpp::Activity activity;
    activity.SetType(discordpp::ActivityTypes::Playing);
    activity.SetState("Idling In Launcher");

    discordpp::ActivityTimestamps timestamps;
    timestamps.SetStart(1797724861ULL);
    activity.SetTimestamps(timestamps);

    discordpp::ActivityButton button1;
    button1.SetLabel("Download Sunshine Client");
    button1.SetUrl("https://sunshine-client.github.io/download");
    activity.AddButton(button1);

    client->UpdateRichPresence(activity, [](discordpp::ClientResult result) {
        if (!result.Successful()) {
            std::cerr << "Failed to update Rich Presence\n";
        }
    });
}

extern "C" {
    __declspec(dllexport) void StartDiscordPresence(unsigned long long appId)
    {
        g_client = std::make_unique<discordpp::Client>();
        g_client->SetApplicationId(appId);
        UpdatePresence(g_client.get());
    }

    __declspec(dllexport) void TickDiscordPresence()
    {
        discordpp::RunCallbacks();
    }

    __declspec(dllexport) void StopDiscordPresence()
    {
        g_client.reset();
    }
}
