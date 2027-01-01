# Programming Guidelines & Best Practices

# Jira Ticket Types

Every new card should have a **title** and, whenever possible, a **description**.

| **Type** | **Description** | **Example** |
| --- | --- | --- |
| Epic | A major milestone or game system that spans weeks. | Combat System, Main Menu & UI, Level 1, etc. |
| Story | A feature from the player's perspective (more abstract/general). | Player can dash through enemies |
| Task | Concrete technical work or chores. | Configure Unity Input System action maps |
| Subtask | A smaller, concrete piece of a Story or Task. | Implement X Controller.csMake VFX prefab |
| Bug | Broken behavior in an existing, merged feature on main. Always include steps to reproduce. | Player clips through slopes |

> **Programmer–Artist Collaboration:** If a feature needs both code and art, create one parent **Story** and break it into separate **Subtasks** for programming and art. (Or just communicate it to the art/programming team)

# Jira Workflow

- **Keep statuses up to date:** Move your ticket to **In Progress** when you start, and **In Review** once it's ready and a PR is open. **Done** is strictly for work that has been merged into `main`.
- **Use the card ID:** Drop the ticket key (e.g., `GTB-123`) in your branches, PR titles so Jira links everything to the card automatically.
- **Break down big bois:** If a card feels like it needs a lot of steps, split it into smaller **Subtasks** inside the card.
- **Flag blockers & use comments:** If you're stuck on a missing art asset, a design decision, or a bug, add a **Flag** to the card and `@` the relevant person in the comments. Keep updates and decisions inside Jira comments so they don't get buried in Discord DMs.

# Git, Unity & Jira Integration

Jira automatically detects and links your branches, commits, and PRs to your ticket as long as you follow the naming conventions below.

### Naming Conventions

| **Item** | **Format** | **Example** | **Notes** |
| --- | --- | --- | --- |
| Branches | `[TICKET-ID]-branch-name` | `GTB-15-branch-name` | OptionalAlternative: PLEASE PUT THE BRANCH NAME IN THE CARD |
| Pull Requests | `[TICKET-ID]` in PR title | `[GTB-15]` Title Yap | REQUIRED |

### Git Conventions

> **NEVER commit directly to **`main`**. PRETTY PLEASE.** Everything going into `main` must come through a Pull Request from your own branch. 

- **One branch per ticket:** Give every ticket its own branch if necessary to keep work isolated and protect `main`. PLEASE PUT WHICH BRANCH YOU’RE WORKING ON IN THE CARD DESCRIPTION.
- **Commit often:** Commits are checkpoints we can easily revert to if something breaks.
- **Write semi-descriptive commit messages:** Since commits are checkpoints, make them readable at a glance. I will hang myself if I'm sifting through checkpoints named `QWERTY12345` trying to figure out where to revert. 
- **Merge **`main`** into your branch before opening a PR:** We want to resolve all merge conflicts on your branch, never on `main`.

# Scene & Prefab Conflict Prevention

- **Warn us about shared scenes & assets:** Duplicate it if you can and work on it separately! If you're going to touch a shared Unity scene or asset,    state it explicitly in the ticket description or comments and communicate with everyone involved so we don't edit the same scene at once. Scene merge conflicts are pain au chocolat, let's avoid them. 
- **Work in prefabs and test scenes:** Keep work isolated in dedicated prefabs or test scenes rather than editing the master scene directly.

# Programming Standards/Conventions

- Public variables - camelCase
    - ex. `varName`
    - PREFERRED: `[SerializeField] private _varName` instead of `public varName`
- Private variables (statics are included) - \_camelCase
    - ex. `_varName`
- Constants - ALLCAPS
    - ex. `VAR_NAME`
- Properties - PascalCase
    - Public - `VarName`
    - Private - `_VarName`
        - almost never used
- Public static variables - PascalCase
    - ex. VarName
- Functions - PascalCase
    - ex. `FunctionName`

# Programming Documentation

- Document any public functions and non-self-explanatory functions!
- Use XML on functions/classes to describe what they do and their inputs
    - In editors like VSCode, typing ‘///’ above a function will autofill a lot of what you need
    - To figure out how exactly to write something, reference: <https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/xmldoc/recommended-tags> 
    - You should only really have to use \<summary\>, \<param\>, \<value\>, and \<returns\>
    - 

```html
/// <summary>
///
/// </summary>
void ExampleFunction()
```
- Make sure your functions/classes/whatever are black boxes
    - Defined by inputs/outputs
    - Do one specific thing whose effects are well-documented
    - Whoever is using your thing shouldn’t need to understand what goes on under the hood!

# Folder Structure

Assets

- Scripts
    - Player
- Art (models/textures)
- Animation (animation stuff frfr)
- Fonts
- Materials
- Prefabs
- Scenes
- Settings
- Audio
