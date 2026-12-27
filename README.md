DetailEase – Luxury Car Detailing Management System

1. Project Overview

DetailEase is a web-based car detailing management system designed to provide customers with a convenient and professional platform to explore car care services, create customized service packages, and book appointments.

The system also provides an administrative portal through which administrators can manage services, packages, customer bookings, and reviews.

DetailEase combines a luxury user interface with a structured backend and database to simplify the car detailing process.

2. Project Objectives

- Provide an easy-to-use platform for car detailing services.
- Allow customers to explore available services and prices.
- Enable customers to create customized service packages.
- Provide an online appointment booking system.
- Verify customer email addresses through OTP during registration.
- Allow administrators to manage bookings and services.
- Maintain customer, booking, and service information in a centralized database.

3. Technologies Used

Frontend

- HTML5
- CSS3
- JavaScript

Backend

- C#
- ASP.NET Core Web API
- Entity Framework Core

Database

- Microsoft SQL Server

Development Tools

- Visual Studio Code
- SQL Server Management Studio (SSMS)
- Git and GitHub

4. Main Features

4.1 Customer Portal

- Customer registration and login.
- Email verification through a six-digit OTP.
- Browse available car detailing services.
- View service descriptions and prices.
- Create customized service packages.
- Select multiple services for a booking.
- Book appointments by selecting available dates and time slots.
- Choose showroom visit or pickup/drop-off service.
- Access customer-related booking information.

4.2 Email OTP Verification

DetailEase uses email-based OTP verification to confirm a customer's email address during first-time registration.

Registration Workflow:

1. Customer enters their full name, email, phone number, and password.
2. The backend generates a six-digit OTP.
3. The OTP is sent to the customer's email address.
4. The customer is redirected to a separate OTP verification page.
5. The customer enters the received OTP.
6. The backend verifies the OTP and its expiry.
7. After successful verification, the customer account is saved in the Users table.

OTP Security Features:

- Six-digit OTP generation.
- Five-minute OTP validity.
- Resend OTP functionality.
- Sixty-second resend cooldown.
- Limit on incorrect verification attempts.
- Secure password hashing.

4.3 Admin Portal

- Administrator login.
- View customer bookings.
- View booking details.
- Manage booking statuses.
- Manage available services and packages.
- Review customer feedback.

4.4 Booking Management

Customers can:

- Select one or multiple detailing services.
- Choose an appointment date.
- Select an available time slot.
- Choose a service collection option.
- Submit their booking request.

The system stores booking details and selected services in the database.

4.5 Customized Package Builder

Customers can create their own service combinations instead of being restricted to predefined packages.

For example, a customer can combine Paint Protection Film (PPF) with other available detailing services.

5. System Architecture

DetailEase follows a three-layer web application structure.

Frontend Layer

HTML, CSS, and JavaScript provide the user interface and communicate with the backend through API requests.

Backend Layer

ASP.NET Core Web API handles application logic, customer registration, OTP verification, login, and booking operations.

Database Layer

Microsoft SQL Server stores customer information, services, packages, bookings, reviews, and related records.

6. Project Folder Structure

DetailEase/
│
├── DetailEase.Api/
│   ├── Controllers/
│   ├── Data/
│   ├── Models/
│   ├── Services/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── DetailEase.Web/
│   ├── HTML/
│   │   ├── index.html
│   │   ├── user.html
│   │   ├── verify-otp.html
│   │   ├── services.html
│   │   ├── booking.html
│   │   └── admin.html
│   │
│   ├── CSS/
│   │   └── style.css
│   │
│   ├── JavaScript/
│   │   └── script.js
│   │
│   └── pictures/
│
└── README.md

This represents the main project organization. Actual files may vary as development continues.

7. Database Design

DetailEase uses Microsoft SQL Server for data storage.

The database includes tables for:

- Users
- Services
- Packages
- PackageServices
- Bookings
- BookingServices
- TimeSlots
- Reviews
- Vehicles
- PendingCustomerRegistrations

The database uses primary keys and foreign keys to establish relationships between related records.

BookingServices: Connects bookings with selected services, allowing one booking to contain multiple services.

PackageServices: Connects packages with their associated services.

PendingCustomerRegistrations: Temporarily stores registration details and OTP verification information until the customer's email is successfully verified.

8. API Functionality

The ASP.NET Core Web API provides communication between the frontend and backend.

Main API operations include:

- Customer registration.
- OTP verification.
- OTP resend.
- Customer login.
- Service retrieval.
- Booking creation.
- Booking retrieval.
- Administrative booking management.

The frontend communicates with these endpoints using JavaScript Fetch API requests.

9. Installation and Setup

Requirements

Install the following tools before running the project:

- .NET SDK compatible with the project.
- Microsoft SQL Server.
- SQL Server Management Studio.
- Visual Studio Code.
- Live Server extension for VS Code.

Step 1: Clone the Repository

git clone YOUR_GITHUB_REPOSITORY_URL

Step 2: Open the Backend

Open the "DetailEase.Api" folder in VS Code.

Open the integrated terminal and run:

dotnet restore

Step 3: Configure the Database

Configure the "DefaultConnection" connection string according to your SQL Server setup.

Make sure the required database and tables exist.

Step 4: Configure Email Settings

Configure Gmail SMTP credentials using .NET User Secrets.

Never upload Gmail App Passwords or other private credentials to GitHub.

Step 5: Run the Backend

From the "DetailEase.Api" folder, run:

dotnet run

The API will run at the configured local address.

Step 6: Run the Frontend

Open the "DetailEase.Web/HTML" folder in VS Code.

Right-click "index.html" and select Open with Live Server.

The website will open in your browser.

10. Security Considerations

- Customer passwords are stored as password hashes rather than plain text.
- Email OTP verification is required during first-time registration.
- OTP verification uses an expiry time and limits incorrect attempts.
- Gmail credentials are stored securely using User Secrets.
- Backend endpoints validate incoming requests.

11. Future Enhancements

Possible future improvements include:

- Customer booking history.
- Online payment integration.
- Automated booking confirmation emails.
- Advanced admin reports and analytics.
- Improved appointment scheduling.
- More detailed customer feedback management.

12. Project Team

Project Name: DetailEase
Project Type: Web-Based Car Detailing Management System
Department: Software Engineering

Developed By

1. Eman Fatima
2. Sanabil Fatima
3. Gulab Askari
4. Faiza Ejaz

13. Conclusion

DetailEase provides a centralized platform for managing car detailing services and appointments.

By combining a customer-friendly frontend, an ASP.NET Core backend, email OTP verification, and SQL Server database management, the project demonstrates the practical application of web development, object-oriented programming, API integration, and database management concepts.
