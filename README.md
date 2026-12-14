# P&G Grid Challenge

## About the Project

I developed this project after encountering a grid-based assessment during my internship application at **Procter & Gamble (P&G)**. I found the test concept interesting and decided to recreate a similar challenge as a personal learning project.

Although the application is relatively small, implementing its random selection and timing logic required careful thought and experimentation.

## How It Works

- The application dynamically generates 30 checkboxes and places them at randomized positions within a panel.
- To reduce overlapping, checkbox positions are selected using predefined X coordinates and randomly generated Y coordinates.
- A timer randomly selects three different checkboxes, keeping track of previously selected ones to avoid duplicates.
- A second timer controls the waiting period through a progress bar.
- Once the progress bar is complete, a random image is displayed.
- Displayed images are removed from the image collection to prevent them from appearing again.

The main selection and timing logic is implemented in `Form1.cs`.

## Technologies

- C#
- Windows Forms (.NET Framework 4.7.2)
- Guna UI2 WinForms

## Running the Project

1. Clone the repository.
2. Open `P & G Grid Game.sln` in Visual Studio.
3. Build and run the project.

## Purpose

This project was an opportunity to explore randomization, collection management, Windows Forms timers, and event-driven application logic through a practical exercise.
