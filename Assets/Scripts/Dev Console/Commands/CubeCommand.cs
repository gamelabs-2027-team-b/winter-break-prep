using UnityEngine;
using System.Text.RegularExpressions;
namespace Console
{
    public class CubeCommand : ConsoleCommand
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }
        

        public CubeCommand()
        {
            Name = "Cube";
            Command = "cube";
            Description = "Instantiates a Cube.";
            Help = "Options " +
            "\n - x =< value > where<value> is the integer value of the x coordinate" +
            "\n - y =< value > where<value> is the integer value of the y coordinate" +
            "\n - z =< value > where<value> is the integer value of the z coordinate";
            AddCommandToConsole();
        }
        public override void RunCommand(string[] args)
        {
            if(args.Length > 3)
            {
                Debug.LogWarning("Wrong number of inputs");
            }
            int x = 0, y = 0, z = 0; // Default values

            for (int i = 0; i < args.Length; i++)
            {
                string arguments = args[i];
                string[] argSplit = Regex.Split(arguments, @"\=");
                switch (argSplit[0])
                {
                    case "-x":
                        x = int.Parse(argSplit[1]);
                        break;
                    case "-y":
                        y = int.Parse(argSplit[1]);
                        break;
                    case "-z":
                        z = int.Parse(argSplit[1]);
                        break;
                    default:
                        Debug.LogWarning($"Argument \" {argSplit[0]} \"Not recognized");
                        return;
                }
            }

            // Load Prefab
            Debug.Log($"Loaded a cube at position: {x},{y},{z}");

        }

        public static CubeCommand CreateCommand()
        {
            return new CubeCommand();
        }
    }

}
