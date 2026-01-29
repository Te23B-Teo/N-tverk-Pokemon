// string content = "Hej";
// File.WriteAllText("grej.txt", content);

// string content = File.ReadAllText("grej.txt");
// Console.WriteLine(content);
// Console.ReadLine(); 

using System.Net.Http.Json;
using System.Text.Json;


// Santa nick = new();
// nick.Name = "Martin";
// nick.Beard = 2;
// nick.NumberOfPresents = 4;

// string content = JsonSerializer.Serialize(nick);

// File.WriteAllText("santa.Json", content);

// string content = File.ReadAllText("santa.Json");

// Santa nick = JsonSerializer.Deserialize<Santa>(content);

// Console.WriteLine(nick.Name);

HttpClient client = new();
client.BaseAddress = new Uri("https://pokeapi.co/api/v2/");
var result = client.GetAsync("pokemon/scraggy").Result;

Pokemon p = result.Content.ReadFromJsonAsync<Pokemon>().Result;

Console.WriteLine(p.weight);

// string content = result.Content.ReadAsStringAsync().Result;

// Console.WriteLine(content);

Console.ReadLine();