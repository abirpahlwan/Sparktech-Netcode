

# Sparktech-Netcode

A lightweight Unity multiplayer prototype demonstrating networked player movement and client-authoritative animations using **Unity Netcode for GameObjects**. This project is designed for learning local host-client networking, input handling, and animation synchronization in Unity.

## Features
- 🔌 **Host/Client Networking**: Simple lobby setup to run as a Host or connect as a Client.
- 🎭 **Client-Authoritative Animations**: Custom `ClientNetworkAnimator` disables server authority for smoother, lag-free local animations.
- 🎮 **Input & Combat**: Movement via the horizontal axis with punch (`P`) and kick (`K`) triggers using the New Input System.
- 📦 **Modern Stack**: Built with Unity Netcode 2.7.0, Input System, and Multiplayer Tools.

## Requirements
- Unity Editor `2022.3 LTS` or newer (Project configured for `6000.3.2f1`)
- Unity Netcode for GameObjects
- Unity Input System Package

## Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/abirpahlwan/Sparktech-Netcode.git
   ```
2. Open the project folder in the Unity Editor.
3. Allow the Unity Package Manager to resolve and download dependencies (`com.unity.netcode.gameobjects`, `com.unity.inputsystem`, etc.).

## Usage

### Scene Setup
1. Add a `NetworkManager` component to a GameObject in your main scene.
2. Create a UI Canvas with two buttons for network initialization.
3. Attach the `SimpleNetworkJoin` script to a GameObject (e.g., the Canvas).
4. Assign the button events in the Inspector:
   - **Host Button**: Call `SimpleNetworkJoin.JoinPlayerOne()`
   - **Client Button**: Call `SimpleNetworkJoin.JoinPlayerTwo()`
5. Ensure your player prefab contains both the `PlayerController` and `ClientNetworkAnimator` components.
6. Link the player's `Animator` component in the `PlayerController` script and verify animation triggers are named `Punch` and `Kick`.

### Controls
| Input | Action |
|-------|--------|
| `Horizontal` Axis | Move Forward/Backward |
| `P` Key | Trigger Punch Animation |
| `K` Key | Trigger Kick Animation |

### Multiplayer Testing
1. **Run Host**: Open the scene in the Unity Editor, press Play, and click the **Player One** button.
2. **Build Client**: Build the project for your target platform (e.g., Windows Standalone) and run the executable.
3. **Connect**: In the standalone build, click the **Player Two** button. The client will automatically connect to the editor's host instance.
4. **Test**: Control the respective players. Animations will play locally on each client without server-side synchronization delays.

## Project Structure
```
Assets/Scripts/
├── ClientNetworkAnimator.cs  # Disables server authority for animations
├── PlayerController.cs        # Handles owner input & movement
└── SimpleNetworkJoin.cs      # Manages Host/Client startup
```

## License
This project is open-source and available for educational and prototyping purposes. Feel free to fork and modify! 🚀
