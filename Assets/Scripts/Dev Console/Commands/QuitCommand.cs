using UnityEngine;
namespace Console
{
    public class QuitCommand : ConsoleCommand
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }

        public QuitCommand()
        {
            Name = "Quit";
            Command = "quit";
            Description = "Quits the application";
            Help = "Use this command w/o arguments to quit application";
            AddCommandToConsole();
        }
        public override void RunCommand(string[] args)
        {

            if (args != null && args.Length > 0)
            {
                Debug.LogWarning("Wrong amount of arguments");
                return;
            }
            Debug.Log("Quit App");
            Application.Quit();
        }

        public static QuitCommand CreateCommand()
        {
            return new QuitCommand();
        }
    }

}
