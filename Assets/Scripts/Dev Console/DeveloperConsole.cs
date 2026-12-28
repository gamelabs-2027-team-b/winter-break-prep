using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;
using UnityEngine.UI;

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
    public class DeveloperConsole : MonoBehaviour
    {
        public static DeveloperConsole Instance { get; private set; }
        public static Dictionary<string, ConsoleCommand> Commands { get; private set; }

        [Header("UI Components")]
        [SerializeField] Canvas _consoleCanvas;
        [SerializeField] TMP_Text _consoleText;
        [SerializeField] TMP_Text _inputText;
        [SerializeField] TMP_InputField _consoleInput;


        void Awake()
        {
            if (Instance != null) return;
            Instance = this;
            Commands = new();
        }

        void Start()
        {
            _consoleCanvas.gameObject.SetActive(false);
            CreateCommands();
        }
        private void OnEnable()
        {
            Application.logMessageReceived += HandleLog;
        }
        private void OnDisable()
        {
            Application.logMessageReceived -= HandleLog;
        }
        private void HandleLog(string logMessage, string stackTrace, LogType type)
        {
            string message = $"[{type.ToString()}] {logMessage}";
            AddMessageToConsole(message);
        }
        /// <summary>
        /// Instantiation of all commands available for DeveloperConsole
        /// </summary>
        private void CreateCommands()
        {
            QuitCommand.CreateCommand();
            CubeCommand.CreateCommand();
            ClearCommand.CreateCommand();
            HelpCommand.CreateCommand();
        }

        public static void AddCommandsToConsole(string name, ConsoleCommand command)
        {
            if (!Commands.ContainsKey(name))
            {
                Commands.Add(name, command);
            }
        }
        void Update()
        {
            // Change this later for a proper input command
            if (Keyboard.current.backquoteKey.wasPressedThisFrame)
            {
                _consoleCanvas.gameObject.SetActive(!_consoleCanvas.gameObject.activeInHierarchy);
            }
            // Should do this with events tbh
            if (_consoleCanvas.gameObject.activeInHierarchy)
            {
                if (Keyboard.current.enterKey.wasPressedThisFrame)
                {
                    if (_inputText.text != "")
                    {
                        AddMessageToConsole(_inputText.text);
                        ParseInput(_inputText.text);
                        _consoleInput.text = "";
                    }
                }
            }
        }
        public void AddMessageToConsole(string msg)
        {
            _consoleText.text += msg + "\n";
        }
        public void ClearConsole()
        {
            _consoleText.text = "";
        }
        private void ParseInput(string input)
        {
            string[] _input = input[..^1].Split(' '); // remove last value because it will be an enter press

            if (_input.Length == 0 || _input == null || !Commands.ContainsKey(_input[0]))
            {
                Debug.LogWarning("Command not reconized.");
                return;
            }

            List<string> args = _input.ToList();
            args.RemoveAt(0);

            // Check if '-help' was passed
            if (args.Contains("-help"))
            {
                GetHelpOnCommand(_input[0]);
                return;
            }

            Commands[_input[0]].RunCommand(args.ToArray());
        }
        /// <summary>
        /// A direct way of passing the arg -help for a given function.
        /// </summary>
        /// <param name="command"></param>
        /// <param name="showCommandName"> Optional parameter, in case you want to show on console which function was called </param>
        public void GetHelpOnCommand(string command, bool showCommandName = false)
        {
            if (showCommandName)
            {
                AddMessageToConsole(Commands[command].Name);
            }
            AddMessageToConsole("--------------------------------------");
            AddMessageToConsole(Commands[command].Description);
            AddMessageToConsole("--------------------------------------");
            AddMessageToConsole(Commands[command].Help);
        }
    }
}
