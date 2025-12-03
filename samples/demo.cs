#!/usr/bin/env dotnet run
// Run with: dotnet run demo.cs

#:project ../src/Sdk/Sdk.csproj
#:package Microsoft.Kiota.Bundle@1.21.0

using Microsoft.Kiota.Http.HttpClientLibrary;
using Microsoft.Kiota.Abstractions.Authentication;
using VictorFrye.SecretSanta.Sdk;

var baseUrl = args.Length > 0 ? args[0] : "https://localhost:7045";

Console.WriteLine("Secret Santa SDK Demo");
Console.WriteLine("=====================\n");
Console.WriteLine($"Fetching participants from {baseUrl}/api/participants...\n");

var client = new SantaApiClient(new HttpClientRequestAdapter(new AnonymousAuthenticationProvider())
{
    BaseUrl = baseUrl
});

try
{
    var participants = await client.Api.Participants.GetAsync();

    if (participants is null || participants.Count == 0)
    {
        Console.WriteLine("No participants found.");
    }
    else
    {
        Console.WriteLine($"Found {participants.Count} participant(s):\n");

        foreach (var participant in participants)
        {
            Console.WriteLine($"  ID:    {participant.Id}");
            Console.WriteLine($"  Name:  {participant.Name}");
            Console.WriteLine($"  Email: {participant.Email}");
            Console.WriteLine();
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error fetching participants: {ex.Message}");
}
