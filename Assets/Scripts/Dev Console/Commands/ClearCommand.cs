using UnityEngine;
namespace Console
{
    public class ClearCommand : ConsoleCommand
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }
        public ClearCommand()
        {
            Name = "Clear";
            Command = "clear";
            Description = "Erases console text";
            Help = "Use this command w/o arguments to erase console text";
            AddCommandToConsole();
        }
        public override void RunCommand(string[] args)
        {
            if (args != null && args.Length > 0)
            {
                Debug.LogWarning("Wrong amount of arguments");
                return;
            }
            DeveloperConsole.Instance.ClearConsole();
            Debug.Log("Console Cleared");
        }

        public static ClearCommand CreateCommand()
        {
            return new ClearCommand();
        }
    }

}
