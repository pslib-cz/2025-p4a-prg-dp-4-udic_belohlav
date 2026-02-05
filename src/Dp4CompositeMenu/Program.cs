using Dp4CompositeMenu;

var root = new MenuGroup("Main Menu");
root.Add(new ActionMenuItem("Start", () => Console.WriteLine("Starting...")));
root.Add(new ActionMenuItem("Load", () => Console.WriteLine("Loading...")));

var settings = new MenuGroup("Settings");
settings.Add(new ActionMenuItem("Audio", () => Console.WriteLine("Audio settings")));
settings.Add(new ActionMenuItem("Video", () => Console.WriteLine("Video settings")));

var tools = new MenuGroup("Tools");
var diagnostics = new MenuGroup("Diagnostics");
diagnostics.Add(new ActionMenuItem("Export Logs", () => Console.WriteLine("Exporting logs")));

tools.Add(diagnostics);
settings.Add(tools);
root.Add(settings);
root.Add(new ActionMenuItem("Exit", () => Console.WriteLine("Exiting...")));

root.Zobraz();
