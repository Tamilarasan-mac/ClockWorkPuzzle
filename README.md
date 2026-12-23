# ClockWorkPuzzle

**ClockWorkPuzzle** is a Unity-based 2D puzzle game where players swap adjacent boxes to arrange them in the correct order and solve the puzzle. The game features a linked-list based box management system with smooth animation and win detection.

## Table of Contents

- [Gameplay](#gameplay)
- [Project Structure](#project-structure)
- [Core Scripts](#core-scripts)
- [Building and Running](#building-and-running)
- [Dependencies](#dependencies)

## Gameplay

### Objective
The goal of ClockWorkPuzzle is to arrange all boxes in the correct order by swapping adjacent boxes. When all boxes are in their correct positions, the player wins.

### Controls
- **Click on a box** - Select or interact with the box
- **Click Swap Button** - Swap two selected boxes
- The game automatically checks for win conditions after each move

### Mechanics
- Boxes are connected in a linked list structure
- Each box has a color that must match the starting configuration to win
- Boxes move smoothly to their target positions when swapped
- The game validates the win condition by checking if all starting boxes maintain their original color throughout the chain

### Win Condition
The player wins when all boxes in the starting configuration have their original color intact through the linked chain. The `Manager.winCheck()` method iterates through each starting box and verifies that the color remains consistent along the chain.

## Game Setup
Follow these steps to set up and start playing ClockWorkPuzzle:

1. **Build and Run the Game**
   - Open the project in Unity Hub
   - Select the appropriate scene in the Build Settings
   - Build the project for your target platform (StandaloneOSX by default)
   - Run the built application

2. **Starting the Game**
   - Upon launching, the game will display the puzzle board with boxes connected in a linked list
   - The boxes are initially arranged in a randomized or pre-configured state

3. **Game Controls**
   - **Click on a box** - Select or interact with that box
   - **Click the Swap Button** - This will swap the first two boxes from the manager's box list
   - After each swap, the game automatically checks if the puzzle has been solved

4. **How to Solve the Puzzle**
   - Observe the initial color configuration of the starting boxes
   - Swap adjacent boxes by clicking the Swap Button
   - The goal is to arrange all boxes so that the color chain from each starting box remains consistent
   - When all boxes maintain their original colors through the linked chain, you win!

5. **Win Condition**
   - The game validates the win condition after each move
   - You win when all starting boxes have their original color intact throughout their linked chain
   - The `Manager.winCheck()` method handles this validation automatically

## Project Structure

```
ClockWorkPuzzle/
├── Assets/
│   ├── Scripts/                  # C# game scripts
│   │   ├── Manager.cs           # Core game logic and win detection
│   │   ├── SwapButton.cs        # UI button for swapping boxes
│   │   ├── MainButton.cs        # Main game trigger button
│   │   ├── Box.cs               # Box class (not shown in preview)
│   │   └── Circle.cs            # Placeholder MonoBehaviour
│   ├── TutorialInfo/            # UI Toolkit readme asset
│   │   ├── Readme.cs            # ScriptableObject defining readme sections
│   │   └── StyleSheets/         # USS style sheets
│   ├── Scenes/                  # Unity scenes
│   └── UI/                      # UI prefabs and assets
├── ProjectSettings/             # Unity project settings
├── Library/                     # Unity Library cache
└── Temp/                        # Temporary build output
```

## Core Scripts

### Manager.cs
The brain of the puzzle game. Handles:
- Box initialization and linked list management
- Swap logic with linked list node manipulation
- Win condition checking
- Animation sequence control

Key methods:
- `winCheck()` - Validates if the puzzle is solved
- `getTargetPosition()` - Calculates target positions for all boxes
- `startmove()` - Initiates the movement animation sequence
- `Swapp()` - Swaps two boxes (updates references, links, and positions)
- `SwapLinkedNodes()` - Rewires the linked list connections

### SwapButton.cs
UI component that handles box swapping:
- OnMouseDown triggers the swap
- Calls `manager.Swapp()` with the first two boxes from its list
- Includes click animation feedback

### MainButton.cs
Primary game starter:
- OnMouseDown calls `manager.getTargetPosition()`
- Triggers the initial positioning and start of the game

### Box.cs
*(Not fully shown in preview)* - Likely contains:
- Box color property
- Linked list references (next, prev)
- Position/target position properties
- Move animation methods

### Circle.cs
Placeholder MonoBehaviour script - currently empty with Start() and Update() methods.

## Building and Running

### Prerequisites
- Unity 6000.7.1f1 or later
- macOS for StandaloneOSX builds (configured target)

### Build Instructions
1. Open the project in Unity Hub
2. Select the appropriate scene
3. Go to **File > Build Settings**
4. Add the desired scenes to the build list
5. Select build target (StandaloneOSX is configured by default)
6. Click **Build**

### Default Build Configuration
- **Target Platform**: StandaloneOSX:2
- **API Compatibility Level**: .NET Standard 2.1
- **Unity Version**: 6000.7.1f1

## Dependencies

### Unity Packages
The project uses standard Unity packages included with Unity 6000.7.1f1. Key namespaces used:
- `UnityEngine` - Core game functionality
- `UnityEngine.UIElements` - UI toolkit for Readme.cs

### Project Capabilities
- Unity Game Engine features
- Editor Game Services
- Cloud Services (ADS, Analytics, Purchasing, Ads)
- Input System
- Timeline
- VR support capability
- Localization support

## Configuration

### ScriptableObject Readme
The project includes a `Readme.cs` ScriptableObject asset that can be used to display project documentation within the Unity Editor using UI Toolkit. It supports:
- Multiple style sheets (light/dark/common)
- Custom icons
- Structured sections with headings and text
- Hyperlinks

To use or modify:
1. Create a new Readme asset via Create > TutorialInfo > Readme
2. Assign style sheets and icon as needed
3. Add sections with headings and content

## Known Notes

- The project is configured for **Unity 6000.7.1f1** - compatibility with other Unity versions may require namespace adjustments
- The `DefineConstants` include many Unity version compatibility defines spanning from Unity 5.3 to 6000
- The build target is **StandaloneOSX:2** - for Windows builds, the UnityProjectGenerator setting may need adjustment
- The project uses `<NoStandardLibraries>true</NoStandardLibraries>` and `<NoStdLib>true</NoStdLib>` - custom library management is in place
- CSS-like style sheets are used for the UI Toolkit Readme component