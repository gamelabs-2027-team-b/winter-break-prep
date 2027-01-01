using UnityEngine;
using System.Text.RegularExpressions;
using System.Collections.Generic;
namespace Console
{
    public class PlayerDamageCommand : ConsoleCommandWithArguments
    {
        public override string Name { get; protected set; }
        public override string Command { get; protected set; }
        public override string Description { get; protected set; }
        public override string Help { get; protected set; }
        public override Dictionary<string, string> Arguments { get; protected set; }
        public PlayerDamageCommand()
        {
            Name = "PlayerDamage";
            Command = "playerdamage";
            Description = "Deals -x={float} amount of damage to the -target={string} gameObject.";
            Help = "Additional arguments: " +
            "\n -x=<value> where <value> is the float value of the damage to deal to the player. Defaults to 1." +
            "\n -target=<value> where <value> is the string value of the gameObject with a PlayerHealth component (could be in children) that will take damage. Defaults to \"Player1\".";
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

            if (!float.TryParse(Arguments["x"], out float damage))
            {
                Debug.LogWarning($"Invalid damage value: '{Arguments["x"]}'.");
                return;
            }
            playerHealth.TakeDamage(damage);
            Debug.Log($"Dealt {damage} damage to {targetName}.");
        }

        public static PlayerDamageCommand CreateCommand()
        {
            return new PlayerDamageCommand();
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
