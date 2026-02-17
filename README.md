# Multi-threaded Prime Number Calculator (WinForms)

This project demonstrates the implementation of multi-threading in a C# Windows Forms environment to maintain UI responsiveness during CPU-intensive tasks.

## The Problem

In desktop applications, running heavy calculations (like prime number generation) on the Main (UI) Thread causes the interface to freeze, preventing user interaction and giving the appearance of a crashed application.

## The Solution

This application offloads the calculation logic to background threads. To ensure thread safety, the application uses the `.Invoke` method to safely marshal data back to the UI thread for list updates and control state changes.

## Key Technical Features

- **Thread Isolation**: Calculations run on dedicated `System.Threading.Thread` instances.
- **UI Responsiveness**: The window remains interactive (movable/resizable) during processing.
- **Thread-Safe UI Updates**: Uses `Control.Invoke` to prevent cross-thread operation exceptions.
- **Background Persistence**: Threads are marked as `IsBackground = true` to ensure they terminate gracefully when the application is closed.
- **Control Management**: UI buttons are disabled during execution to prevent "thread explosion" from multiple clicks.

## How to Run

1. Open the solution in Visual Studio.
2. Build and run the project.
3. Enter a maximum number in either textbox and click the "Calculate" buttons to see simultaneous, non-blocking calculations.
