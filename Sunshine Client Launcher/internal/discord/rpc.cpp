#define DISCORDPP_IMPLEMENTATION
#include "discordpp.h"
#include <iostream>
#include <memory>

static std::unique_ptr<discordpp::Client> g_client;

void UpdatePresence(discordpp::Client* client, bool isMinecraftRunning, bool isEmpirecraft)
{
    discordpp::Activity activity;
    activity.SetType(discordpp::ActivityTypes::Playing);
    activity.SetState(isEmpirecraft
        ? "Playing Empirecraft"
        : isMinecraftRunning ? "Playing Minecraft" : "Idling In Launcher");

    discordpp::ActivityTimestamps timestamps;
    timestamps.SetStart(1797724861ULL);
    activity.SetTimestamps(timestamps);

    if (isEmpirecraft)
    {
        discordpp::ActivityButton joinButton;
        joinButton.SetLabel("Join Empirecraft");
        joinButton.SetUrl("https://realms.gg/cjvsgtgPV64");
        activity.AddButton(joinButton);
    }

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
        UpdatePresence(g_client.get(), false, false);
    }

    __declspec(dllexport) void UpdateDiscordPresence(bool isMinecraftRunning, bool isEmpirecraft)
    {
        if (g_client)
        {
            UpdatePresence(g_client.get(), isMinecraftRunning, isMinecraftRunning && isEmpirecraft);
        }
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
