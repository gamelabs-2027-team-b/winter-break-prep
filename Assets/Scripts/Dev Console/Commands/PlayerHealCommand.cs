using UnityEngine;
using System.Text.RegularExpressions;
using System.Collections.Generic;
namespace Console
{
    public class PlayerHealCommand : ConsoleCommandWithArguments
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }
        public override Dictionary<string, string> Arguments { get; protected set; }
        public PlayerHealCommand()
        {
            Name = "PlayerHeal";
            Command = "playerheal";
            Description = "Heals -x={float} amount to the -target={string} gameObject.";
            Help = "Additional arguments: " +
            "\n -x=<value> where <value> is the float value to heal to the player. Defaults to 1." +
            "\n -target=<value> where <value> is the string value of the gameObject with a PlayerHealth component (could be in children) that will heal. Defaults to \"Player1\".";
            SetDefaultArgs();
            AddCommandToConsole();
        }

        protected override void RunCommandWithArgs()
        {
            string targetName = Arguments["target"];
            GameObject targetObj = GameObject.Find(targetName);
            if (targetObj == null)
            {
                Debug.LogWarning($"Could not find GameObject '{targetName}'.");
                return;
            }
            PlayerHealth playerHealth = targetObj.GetComponentInChildren<PlayerHealth>();
            if (playerHealth == null)
            {
                Debug.LogWarning($"Could not find a PlayerHealth.cs component on '{targetName}' or its children.");
                return;
            }

            if (!float.TryParse(Arguments["x"], out float heal))
            {
                Debug.LogWarning($"Invalid healing value: '{Arguments["x"]}'.");
                return;
            }
            playerHealth.Heal(heal);
            Debug.Log($"Healed {heal} hp to {targetName}.");
        }

        public static PlayerHealCommand CreateCommand()
        {
            return new PlayerHealCommand();
        }

        protected override void SetDefaultArgs()
        {
            Arguments = new()
            {
                { "x", "1" },
                { "target", "Player1" }
            };
        }
    }

}
