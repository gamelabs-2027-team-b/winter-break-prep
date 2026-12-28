using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Console
{
    public abstract class ConsoleCommand
    {
        public abstract string Name { get; protected set; }
        public abstract string Command { get; protected set; }
        public abstract string Description { get; protected set; } // If we do a command help, to know what the command does
        public abstract string Help { get; protected set; }
        public void AddCommandToConsole()
        {
            string addMessage = " command has been added to the console.";

            DeveloperConsole.AddCommandsToConsole(this.Command, this);
            Debug.Log(this.Name + addMessage);
        }
        public abstract void RunCommand(string[] args);

    }
    public abstract class ConsoleCommandWithArguments : ConsoleCommand
    {
        public abstract Dictionary<string, float> Arguments { get; protected set; }
        protected abstract void SetDefaultArgs();
        protected bool ReadArguments(string[] args)
        {
            if (args.Length > Arguments.Count)
            {
                Debug.Log(args.Length);
                Debug.LogWarning("Wrong number of inputs");
            }
            for (int i = 0; i < args.Length; i++)
            {
                string arguments = args[i];
                string[] argSplit = Regex.Split(arguments, @"\=");
                if (!argSplit[0].StartsWith('-'))
                {
                    Debug.LogWarning($"Wrong argument syntax");
                    return false;
                }
                string argName = argSplit[0][1..]; // Remove the '-' from the argument
                if (!Arguments.ContainsKey(argName))
                {
                    Debug.LogWarning($"Argument \" {argSplit[0]} \"Not recognized");
                    return false;
                }
                Arguments[argName] = float.Parse(argSplit[1]);
            }
            return true;
        }
        protected abstract void RunCommandWithArgs();
        public override void RunCommand(string[] args)
        {
            SetDefaultArgs();
            if (!ReadArguments(args)) return;
            RunCommandWithArgs();
        }
    }
}

