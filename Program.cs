// Program.cs
using System;
using System.ComponentModel;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

// ---------- Herramienta funcional (función C# convertida a herramienta) ----------
[Description("Get the weather for a given location.")]
static string GetWeather([Description("The location to get the weather for.")] string location)
    => $"The weather in {location} is cloudy with a high of 15°C.";

// ---------- Crear el agente con la herramienta funcional ----------
AIAgent agent = new AzureOpenAIClient(
        new Uri("https://myaiserviceluiscoco.openai.azure.com"),
        new AzureCliCredential())
    .GetChatClient("gpt-4o-mini")
    .CreateAIAgent(
        instructions: "You are a helpful assistant.",
        tools: [AIFunctionFactory.Create(GetWeather)]
    );

// ---------- Ejecutar el agente (usará la herramienta si lo necesita) ----------
try
{
    Console.WriteLine(await agent.RunAsync("What is the weather like in Las Rozas in Madrid?"));
}
catch (Exception ex)
{
    Console.WriteLine("Error: " + ex.Message);
}
