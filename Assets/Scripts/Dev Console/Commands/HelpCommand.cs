using UnityEngine;
namespace Console
{
    public class HelpCommand : ConsoleCommand
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }
        public HelpCommand()
        {
            Name = "Help";
            Command = "help";
            Description = "Shows the help command of all available commands";
            Help = "Use this command w/o arguments to get the description of all other commands";
            AddCommandToConsole();
        }
        public override void RunCommand(string[] args)
        {
            DeveloperConsole.Instance.AddMessageToConsole("====================");
            foreach (var command in DeveloperConsole.Commands)
            {
                if (command.Key.Equals(this.Command)) continue;

                DeveloperConsole.Instance.GetHelpOnCommand(command.Key, true);
            }
        }

        public static HelpCommand CreateCommand()
        {
            return new HelpCommand();
        }
    }

}
