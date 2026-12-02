using System;
using System.IO;

try
{
    Directory.SetCurrentDirectory(AppContext.BaseDirectory);   // see note below
    using var game = new game_project_3.Game1();   // use your actual game class name
    game.Run();
}
catch (Exception ex)
{
    File.WriteAllText(Path.Combine(AppContext.BaseDirectory, "crash.txt"), ex.ToString());
    throw;
}