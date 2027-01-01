using UnityEngine;
using System.Text.RegularExpressions;
using System.Collections.Generic;
namespace Console
{
    public class CubeCommand : ConsoleCommandWithArguments
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }
        public override Dictionary<string, string> Arguments { get; protected set; }

        public CubeCommand()
        {
            Name = "Cube";
            Command = "cube";
            Description = "Instantiates a Cube.";
            Help = "Options " +
            "\n - x =< value > where<value> is the integer value of the x coordinate" +
            "\n - y =< value > where<value> is the integer value of the y coordinate" +
            "\n - z =< value > where<value> is the integer value of the z coordinate";
            SetDefaultArgs();
            AddCommandToConsole();
        }

        public static CubeCommand CreateCommand()
        {
            return new CubeCommand();
        }

        protected override void RunCommandWithArgs()
        {
            Debug.Log($"Loaded a cube at position: {Arguments["x"]},{Arguments["y"]},{Arguments["z"]}");
        }

        protected override void SetDefaultArgs()
        {
            Arguments = new()
            {
                { "x", "0" },
                { "y", "0" },
                { "z", "0" }
            };
        }
    }

}
