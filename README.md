# Baker Vacation Planner (CS4180 Project 05)

The Baker Vacation Planner is an ASP.NET Core MVC web application with a C# backend designed to organize and manage vacation trips. The application supports multi-step trip creation, relational data management, sorting, paging, validation, and a polished user interface built with clean MVC separation of concerns.

## Project Objectives
- Build a multi-page ASP.NET MVC web application
- Practice code-first database design with Entity Framework Core
- Implement multi-step data entry using TempData
- Apply sorting, paging, validation, and relational constraints
- Design an attractive and intuitive user interface

## Tech Stack
- **Framework:** ASP.NET Core MVC
- **Language:** C#
- **ORM:** Entity Framework Core (Code First)
- **UI:** Razor Views, Bootstrap, Custom CSS
- **Architecture:** MVC with ViewModels
- **Testing:** Unit Tests for core functionality

## Homepage (Trip Overview)
- Displays when the application first loads
- Includes:
  - Banner header
  - Area for status or confirmation messages
  - Table of existing trips showing:
    - Destination
    - Start Date
    - End Date
    - Accommodation
    - Activities
- Supports deleting existing trips
- Table headers are clickable to sort data:
  - Toggles between ascending and descending order
- Paging controls beneath the table
- Page size selectable (1–5 records per page)

## Adding a New Vacation (Two-Step Process)

### Step 1: Trip Details
- Destination (drop-down)
- Accommodation (drop-down)
- Start Date
- End Date
- Buttons:
  - **Next**
  - **Cancel** (returns to home page with message)

Data is stored using **TempData** and is not written to the database until completion.

### Step 2: Activities
- Displays destination name in the page heading
- Multi-select list of activities
- Supports selecting multiple activities via CTRL key
- Buttons:
  - **Save**
  - **Cancel**

Upon save or cancel, the user is returned to the homepage with an appropriate status message.

## Managing Destinations, Accommodations, and Activities
A single management page with two sections:
- **Add Section**
- **Delete Section**

### Add Rules
- Prevents adding multiple entity types at once
- Displays appropriate messages while preserving entered values
- Accommodation rules:
  - Name required
  - Phone/email alone does not create an accommodation

### Delete Rules
- Uses drop-down selections
- Prevents deleting multiple entity types at once
- Clears selections and displays helpful messages
- Successful deletes return the user to the homepage with confirmation

## Data Relationships
- **Location → Vacation** (One-to-Many)
  - Prevents deleting a location used by a vacation
- **Accommodation → Vacation** (One-to-Many)
  - Deleting accommodation sets related vacation accommodation to null
- **Activity ↔ Vacation** (Many-to-Many)

## Seed Data
The database is seeded with:
- 2 Destinations
- 3 Accommodations
- 4 Activities
- 2 Trips using seeded data

## User Feedback
- Confirmation and status messages are displayed using TempData
- Messages appear on the homepage after all add/delete actions

## Navigation & UI
- Consistent navigation across all pages
- Clean, intuitive layout
- Styled to be visually distinct and creative
- Avoids cookie-cutter templates

## Testing
- Unit tests verify:
  - Business logic
  - Validation rules
  - Correct relational behavior
