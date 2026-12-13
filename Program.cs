using System.Text;
using FitnessClubSystem.Services;
using FitnessClubSystem.Storage;
using FitnessClubSystem.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var storage = new DataStorage("club_data.json");
var service = new FitnessClubService(storage);
var menu = new ConsoleMenu(service);

menu.Run();
