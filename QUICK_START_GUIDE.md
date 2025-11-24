# EventEase - Quick Start Guide

## Getting Started

### Prerequisites
- Visual Studio 2022 (or later)
- .NET 10 SDK
- Web browser (Chrome, Edge, Firefox, or Safari)

### Running the Application

1. **Open the Solution**
   - Double-click `EventEase.sln` in the root directory
   - Or open Visual Studio and select File > Open > Project/Solution

2. **Build the Solution**
   - Press `Ctrl+Shift+B` or select Build > Build Solution
   - Ensure the build completes successfully

3. **Run the Application**
   - Press `F5` to run with debugging
   - Or press `Ctrl+F5` to run without debugging
   - The application will open in your default web browser

4. **Navigate the Application**
   - Home page loads automatically at `https://localhost:xxxxx`
   - Use the navigation menu on the left to explore features

## Application Features

### 1. Home Page (`/`)
Welcome screen with overview of EventEase features and quick links.

**Quick Actions:**
- Click "Browse Events" to see all available events
- Click "My Dashboard" to view your session and registrations

---

### 2. Browse Events (`/events`)
View all upcoming events with filtering capabilities.

**Features:**
- Filter events by category (Technology, Business, Corporate, Social)
- View event details with capacity information
- Quick registration buttons
- Visual indicators for event status

**Try This:**
- Select different categories from the dropdown
- Click "View Details" on any event card
- Click "Register Now" to start registration

---

### 3. Event Details (`/events/{id}`)
Detailed view of a specific event.

**Information Displayed:**
- Full event description
- Date, time, and location
- Capacity and availability
- Event highlights
- Registration status

**Actions:**
- Register for the event
- View availability
- Navigate back to events list

**Try This:**
- From Browse Events, click "View Details" on "Tech Innovation Summit 2024"
- Check the capacity progress bar
- Click "Register Now" to proceed

---

### 4. Registration Form (`/register/{id}`)
Complete registration process with validation.

**Form Fields:**
- **Full Name** (required, 2-100 characters)
- **Email** (required, valid email format)
- **Phone** (required, valid phone format)
- **Number of Tickets** (1-10, based on availability)
- **Special Requirements** (optional)

**Validation Features:**
- Real-time field validation
- Error messages for invalid input
- Availability checking
- Success confirmation page

**Try This:**
1. Fill out the registration form with your information
2. Try submitting with invalid email (e.g., "notanemail") to see validation
3. Try requesting more tickets than available
4. Complete a valid registration to see confirmation

---

### 5. My Dashboard (`/dashboard`)
Personal dashboard showing your session and registrations.

**Statistics Displayed:**
- Total registrations
- Session duration
- Total tickets
- Upcoming events count

**Features:**
- View all your registrations
- Session information
- Quick links to events
- User information display

**Try This:**
- Register for an event first
- Navigate to Dashboard to see your registration
- Check session duration
- Click "View Event" to return to event details

---

### 6. Attendance Tracker (`/attendance`)
System-wide attendance monitoring and analytics.

**Metrics:**
- Total attendees across all events
- Average capacity percentage
- Your personal participation count

**Features:**
- Comprehensive attendance table
- Visual fill rate indicators
- Event status badges
- Summary statistics
- Your registrations highlighted

**Try This:**
- View all events and their attendance
- Check fill rates with progress bars
- See which events are full or have limited availability
- View summary statistics at the bottom

---

## Sample Data

The application includes 6 mock events:

1. **Tech Innovation Summit 2024** (Technology)
   - Capacity: 500 (342 registered)
   - 30 days from today

2. **Annual Marketing Conference** (Business)
   - Capacity: 300 (156 registered)
   - 45 days from today

3. **Developer Workshop: Cloud Architecture** (Technology)
   - Capacity: 200 (187 registered) - Limited!
   - 15 days from today

4. **Corporate Team Building Retreat** (Corporate)
   - Capacity: 100 (45 registered)
   - 60 days from today

5. **AI & Machine Learning Expo** (Technology)
   - Capacity: 600 (423 registered)
   - 20 days from today

6. **Holiday Gala & Networking** (Social)
   - Capacity: 250 (89 registered)
   - 90 days from today

---

## Testing Scenarios

### Scenario 1: Complete Registration Flow
1. Start at Home page
2. Click "Browse Events"
3. Filter by "Technology" category
4. Select "AI & Machine Learning Expo"
5. Click "Register Now"
6. Fill out the form with your details
7. Submit registration
8. View confirmation
9. Navigate to Dashboard to see registration
10. Check Attendance Tracker to see your participation

### Scenario 2: Explore All Features
1. Browse all events
2. Try filtering by each category
3. View details for multiple events
4. Register for 2-3 different events
5. Check Dashboard for your registrations
6. View Attendance Tracker for system-wide statistics

### Scenario 3: Test Validation
1. Go to any registration form
2. Try submitting empty form (see required field errors)
3. Enter invalid email format
4. Enter invalid phone number
5. Request 15 tickets (exceeds max of 10)
6. For "Developer Workshop" - try requesting 20 tickets (exceeds availability)
7. Fill form correctly and submit

### Scenario 4: Navigation Testing
1. Navigate through all menu items
2. Use breadcrumb/back links on detail pages
3. Test programmatic navigation (buttons)
4. Verify active menu highlighting

---

## Troubleshooting

### Build Errors
- Ensure .NET 10 SDK is installed
- Try Clean Solution (Build > Clean Solution)
- Rebuild Solution (Build > Rebuild Solution)

### Application Won't Start
- Check that both projects are set to build
- Verify EventEase is set as startup project
- Check for port conflicts (try different port)

### Features Not Working
- Clear browser cache
- Try different browser
- Restart Visual Studio
- Check Output window for errors

### Data Not Persisting
- Note: This app uses in-memory storage
- Data resets when application restarts
- This is expected behavior for the demo

---

## Project Structure

```
EventEase/
??? EventEase/                      # Server project
?   ??? Models/                     # Data models
?   ?   ??? Event.cs
?   ?   ??? Registration.cs
?   ?   ??? UserSession.cs
?   ??? Services/                   # Business logic
?   ?   ??? EventService.cs
?   ?   ??? UserSessionService.cs
?   ??? Components/
?   ?   ??? Shared/                 # Reusable components
?   ?   ?   ??? EventCard.razor
?   ?   ??? Pages/                  # Route pages
?   ?   ?   ??? Home.razor
?   ?   ?   ??? Events.razor
?   ?   ?   ??? EventDetails.razor
?   ?   ?   ??? Register.razor
?   ?   ?   ??? Dashboard.razor
?   ?   ?   ??? Attendance.razor
?   ?   ??? Layout/                 # Layout components
?   ?       ??? MainLayout.razor
?   ?       ??? NavMenu.razor
?   ??? Program.cs                  # App configuration
??? EventEase.Client/               # WebAssembly project
??? README.md                       # Project documentation
??? COPILOT_ASSISTANCE_SUMMARY.md  # Copilot details
??? PROJECT_CHECKLIST.md           # Requirements verification
??? QUICK_START_GUIDE.md           # This file
```

---

## Tips for Best Experience

1. **Start with Home Page** - Get an overview of features
2. **Register for Events** - Try the registration flow to see all features
3. **Use Dashboard** - Track your registrations and session
4. **Check Attendance** - See system-wide statistics
5. **Test Validation** - Try invalid inputs to see validation in action
6. **Explore Categories** - Filter events to see different types
7. **Multiple Registrations** - Register for several events to see tracking

---

## Support & Documentation

- **README.md** - Project overview and features
- **COPILOT_ASSISTANCE_SUMMARY.md** - Details on how Copilot helped
- **PROJECT_CHECKLIST.md** - Requirements verification

---

## Next Steps for Development

If you want to extend this project:

1. **Add Database**
   - Replace mock data with Entity Framework Core
   - Add SQL Server or SQLite database
   - Implement data persistence

2. **Add Authentication**
   - Implement user login/registration
   - Add Identity framework
   - Secure user-specific data

3. **Add Real-time Updates**
   - Use SignalR for live attendance updates
   - Real-time capacity changes
   - Notifications

4. **Add Email Notifications**
   - Send confirmation emails
   - Reminders before events
   - Cancellation notifications

5. **Add Payment Processing**
   - Integrate Stripe or PayPal
   - Handle ticket purchases
   - Generate receipts

6. **Add Search**
   - Full-text search for events
   - Advanced filtering
   - Date range selection

7. **Add Admin Panel**
   - Event management
   - User management
   - Analytics dashboard

---

**Enjoy exploring EventEase!** ??

For questions or issues, refer to the documentation files or check the code comments.
