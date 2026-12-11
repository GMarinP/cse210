# Personal Fitness Tracker

Personal Fitness Tracker is a console-based C# application for recording
workouts, tracking fitness goals, and viewing progress reports.

The program first asks for a user name, age, and weight. It then displays a
menu with these options:

1. Set goal
2. Add workout
3. View progress
4. View report
5. Export report
6. Save data
7. Load data
8. Exit

## Recording workouts

The application supports three workout types:

- Running: date, duration, distance, and average pace
- Cycling: date, duration, distance, and speed
- Swimming: date, duration, number of laps, and pool length

Dates should be entered in a format such as `2026-12-10`. Leaving the date
blank uses today's date. Numeric values must be zero or greater.

## Goals

Goals can be created for:

- Workouts completed this week
- Running miles this month
- Calories burned

Multiple goals can be active at the same time. When a goal is created, the
current workout totals become its starting point, so workouts recorded before
the goal was created do not count toward it.

Completed goals are removed from the active progress and report displays. The
next report shows a congratulations message when a goal has just been
completed. That message is shown only once.

## Reports and saved data

The progress report includes total workouts, total exercise time, calories
burned, the most common workout type, active goals, and workout details.

- `Save data` writes the profile, goals, and workouts to `fitness-data.json`.
- `Load data` restores information from `fitness-data.json`.
- `Export report` writes the current report to `fitness-summary.txt`.

These files are created in the directory where the program is running.

## Project structure

- `Program.cs`: starts the application
- `FitnessManager.cs`: controls the menu and application workflow
- `User.cs` and `Goal.cs`: manage the profile and goals
- `Workout.cs`: contains the parent `Workout` class and all workout subclasses
- `WorkoutLog.cs`: stores and summarizes workouts
- `ProgressTracker.cs`: calculates progress statistics
- `ReportGenerator.cs`: creates and exports reports
