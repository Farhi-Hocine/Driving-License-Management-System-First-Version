
# DVLD – Driving & Vehicle License Department

### A Multi-Tier Desktop Application for Driving License Management
To See Demos : [Link1](https://lnkd.in/p/diJGMMXP) , [Link2](https://lnkd.in/p/dgf6TwbD) , [Link3](https://lnkd.in/p/dE69HPCv)
## Overview

DVLD is a desktop application designed to manage the core operations of a Driving & Vehicle License Department.

The system handles people and user management, driving license applications, test scheduling, examination results, and license issuance.

The main focus of this implementation is organizing business operations, enforcing application rules, and maintaining a clear separation of responsibilities between the different layers of the application.

## Technologies

- **Language:** C#
- **Framework:** .NET Framework
- **User Interface:** Windows Forms (WinForms)
- **Database:** Microsoft SQL Server
- **Architecture:** Multi-Tier Architecture

## Architecture & Structure

The application follows a Multi-Tier Architecture to separate responsibilities and keep the codebase organized and maintainable.

- **Presentation Layer:** Handles user interaction, forms, and displaying information.
- **Business Layer:** Contains business rules, validation, and application logic.
- **Data Access Layer:** Handles database operations and communication with SQL Server.

This separation keeps business logic independent of the user interface and avoids mixing database operations with application workflows.

## Main Features

### 1. People Management
- Add, view, update, and delete people.
- Search using the National Number.
- Prevent duplicate National Numbers.
- Manage personal information and photos.

### 2. User Management
- Create and manage system users.
- Associate users with existing people.
- Manage user information and account details.

### 3. Application Types & Test Types
- View and update application types.
- Manage test types and their fees.

### 4. Local Driving License Applications
- Create local driving license applications.
- Select the applicant and required license class.
- Validate the applicant's minimum age.
- Prevent duplicate incomplete applications for the same person and license class.
- Verify that the applicant does not already hold a license of the same class.

### 5. Test Scheduling & Examination Management

Manage the three required examinations in their correct sequence:

- **Vision Test:** Schedule appointments and record examination results.
- **Theory Test:** Allow scheduling only after passing the vision test and record the score and result.
- **Practical Test:** Allow scheduling only after passing the theory test and record the final result.

Additional functionality:
- Retake failed examinations.
- Associate retake appointments with previous tests.
- Maintain test history.
- Prevent duplicate appointments for the same test.
- Validate eligibility before scheduling examinations.
- Handle test fees and retake service fees.

### 6. Driver Management
- Create driver records when a person's first license is issued.
- Prevent duplicate driver records.
- Associate subsequent licenses with the same driver.

### 7. Driving License Management
- Issue driving licenses after completing the required examinations.
- Associate licenses with their owners and license classes.
- Manage license information and validity periods.
- Search for licenses using the National Number or License Number.

## Engineering Approach

The implementation emphasizes several software engineering principles:

- **Separation of Concerns:** Each application layer has a clearly defined responsibility.
- **Clean Code:** Keep methods focused, readable, and easy to understand.
- **Divide and Conquer:** Break complex workflows into smaller operations.
- **Reusable Components:** Avoid unnecessary duplication by centralizing common operations.
- **Business Rule Enforcement:** Validate operations before modifying application data.
- **Maintainability:** Organize classes and responsibilities to make future modifications easier.
- **Complexity Control:** Keep individual methods manageable rather than concentrating entire workflows in large methods.

Particular attention is given to handling different scenarios, not just the successful execution path.

## Key Outcomes

- Implemented the core people and user management operations.
- Built the local driving license application workflow.
- Implemented sequential examination scheduling and result management.
- Added retake functionality with its associated business rules.
- Connected drivers, applications, examinations, and licenses through their respective relationships.
- Structured the application using separate Presentation, Business, and Data Access layers.

## What This Is Not

- Not a collection of unrelated code snippets.
- Not a single-layer application with all logic inside forms.
- Not an interface-only implementation.
- Not a system that relies solely on the happy path without validating business conditions.

The focus is on building organized application workflows with clear responsibilities, controlled complexity, and maintainable business logic.
