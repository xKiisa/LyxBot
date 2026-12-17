using dotenv.net;
using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Processors.TextCommands.Parsing;
using DSharpPlus.Entities;
using DSharpPlus.Interactivity;
using DSharpPlus.Interactivity.Extensions;

namespace LyxBot
{
    class Program
    {
        static async Task Main()
        {
			// Initiliaze the DB
			LyxBot.Modules.DatabaseConnection.Initialize();
            // Load environment variables from .env file
            DotEnv.Load();
            // Get the token from environment variables
            string? token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");
            string? prefix = Environment.GetEnvironmentVariable("COMMAND_PREFIX");
            // Check if token and command prefix is set
            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("The DISCORD_TOKEN is not set, please add it");
                return;
            }
            if (string.IsNullOrWhiteSpace(prefix))
            {
                Console.WriteLine("The COMMAND_PREFIX is not set, please add it");
                return;
            }
            // Create the Discord client
            DiscordClientBuilder builder = DiscordClientBuilder.CreateDefault(token, DiscordIntents.AllUnprivileged | DiscordIntents.MessageContents | DiscordIntents.GuildPresences);

            builder.ConfigureEventHandlers(b => b.HandleGuildAvailable(async (s, e) =>
            {
                await Console.Out.WriteLineAsync($"Guild available: {e.Guild.Name}");
            }));

            builder.UseCommands((serviceProvider, extension) =>
            {
                extension.AddCommands(typeof(Program).Assembly);
                extension.AddProcessor(new TextCommandProcessor(new()
                {
                    PrefixResolver = new DefaultPrefixResolver(true, prefix).ResolvePrefixAsync
                }));
            }, new CommandsConfiguration { RegisterDefaultCommandProcessors = true });

            builder.UseInteractivity(new InteractivityConfiguration { Timeout = TimeSpan.FromMinutes(1) });

            DiscordClient client = builder.Build();

            // Set Bot Status
            DiscordActivity status = new($"\"{prefix}\" | Lyxbot" , DiscordActivityType.ListeningTo);
            // Connect the Discord client
            await client.ConnectAsync(status, DiscordUserStatus.Online);
            await Task.Delay(-1);
        }
    }
}