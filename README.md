# WorkOut - Exercise Tracker

A Windows Forms application for tracking workout exercises with detailed information including Exercise ID, Name, Intensity levels, and Status.

## Features

- **Add Exercises**: Enter exercise details and add them to your workout list
- **Clear Fields**: Quickly clear all input fields to enter new exercises
- **Exit Confirmation**: Safe exit with confirmation dialog
- **Exercise Management**: Track exercises with the following properties:
  - Exercise ID
  - Exercise Name
  - Intensity (Low, Medium, High)
  - Status (Pending, In Progress, Completed)

## System Requirements

- Windows Operating System
- .NET Framework 4.7.2 or higher, OR .NET 6.0 or higher
- Visual Studio 2019 or later (for development)

## Installation

### Option 1: Using Visual Studio

1. Clone or download this repository
2. Open `WorkOut.csproj` or `WorkOut.sln` in Visual Studio
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

### Option 2: Using .NET CLI

```bash
# Navigate to the project directory
cd WorkOut

# Build the project
dotnet build

# Run the application
dotnet run
```

## Usage

1. **Adding an Exercise**:
   - Enter the Exercise ID in the first field
   - Enter the Exercise Name
   - Select the Intensity level from the dropdown (Low, Medium, High)
   - Select the Status from the dropdown (Pending, In Progress, Completed)
   - Click the **Add** button
   - A confirmation message will appear

2. **Clearing Fields**:
   - Click the **Clear** button to reset all input fields
   - A confirmation message will appear

3. **Exiting the Application**:
   - Click the **Exit** button
   - A confirmation dialog will appear asking if you want to exit
   - Click **Yes** to close the application or **No** to continue

## Project Structure

```
WorkOut/
├── Exercise.cs          # Exercise data model class
├── Form1.cs             # Main form logic and event handlers
├── Form1.Designer.cs    # UI component definitions
├── Program.cs           # Application entry point
├── WorkOut.csproj       # Project configuration file
└── README.md            # This file
```

## Technical Details

- **Language**: C#
- **Framework**: .NET 6.0 / .NET Framework
- **UI Framework**: Windows Forms
- **Design Pattern**: Model-View pattern with separate data model

## Features in Detail

### Input Validation
- Validates that Exercise ID is not empty
- Validates that Exercise Name is not empty
- Shows appropriate warning messages for invalid input

### User Interface
- Clean, modern design with grouped controls
- Color-coded buttons (Green for Add, Yellow for Clear, Red for Exit)
- Organized layout with separate sections for input and exercise list
- Professional fonts (Segoe UI)

### Data Management
- Exercises stored in a List<Exercise> collection
- Display exercises in a ListBox with formatted output
- Automatic field clearing after successful addition

## Screenshots

The application features a clean, user-friendly interface with:
- Title header
- Input section with labels and controls
- Action buttons (Add, Clear, Exit)
- Exercise list display area

## Author

Created as part of GRAC course assignment

## License

This project is created for educational purposes.
