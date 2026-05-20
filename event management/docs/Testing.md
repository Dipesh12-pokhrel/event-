# Community Event Management System - Testing Documentation

## Overview
This document outlines manual test cases for core workflows: CRUD operations, authentication, registration flow, and UI behavior.

## CRUD Test Cases

| Area | Test Case | Steps | Expected Result | Actual Result |
| --- | --- | --- | --- | --- |
| Events | Create event (Admin) | Login as Admin > Admin > Manage Events > Fill form > Save | Event appears in list and upcoming events page | Record during execution |
| Events | Edit event (Admin) | Admin > Manage Events > Edit row > Update fields > Save | Event updated and list refreshed | Record during execution |
| Events | Delete event (Admin) | Admin > Manage Events > Delete | Event removed from list | Record during execution |
| Venues | Create venue (Admin) | Admin > Manage Venues > Fill form > Save | Venue appears in list and public Venues page | Record during execution |
| Activities | Create activity (Admin) | Admin > Manage Activities > Fill form > Save | Activity appears in list and public Activities page | Record during execution |
| Participants | View participants (Admin) | Admin > Participants | Participants displayed with names/emails | Record during execution |
| Registrations | Approve registration (Admin) | Admin > Registrations > Approve | Status updates to Approved | Record during execution |

## Authentication Test Cases

| Test Case | Steps | Expected Result | Actual Result |
| --- | --- | --- | --- |
| Register | Open /register > Create account | User created and can log in | Record during execution |
| Login | Open /login > Enter credentials | Redirected to app with authenticated navigation | Record during execution |
| Role access | Access /admin/dashboard as User | Not authorized message | Record during execution |

## Registration Workflow Test Cases

| Test Case | Steps | Expected Result | Actual Result |
| --- | --- | --- | --- |
| Register for event | Login as User > Event Details > Register | Snackbar shows success and registration appears in My Registrations | Record during execution |
| Duplicate registration | Register same event twice | Error snackbar: already registered | Record during execution |
| Event capacity | Fill event to max, then register | Error snackbar: event is full | Record during execution |
| Cancel registration | My Registrations > Cancel | Status updated or removed, snackbar success | Record during execution |

## UI Test Cases

| Test Case | Steps | Expected Result | Actual Result |
| --- | --- | --- | --- |
| Responsive layout | Resize browser to mobile width | Layout adapts, navigation usable | Record during execution |
| Dark/light toggle | Click theme toggle | Theme changes without layout issues | Record during execution |
| Animations | Navigate between pages | Cards and sections animate smoothly | Record during execution |
| Toast notifications | Perform CRUD or registration action | Snackbar messages show success/error | Record during execution |
