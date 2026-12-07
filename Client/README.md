# Governorates & Cities Management - Frontend

## Overview
This is the React + TypeScript frontend for the Governorates & Cities management page, part of the MedRepTracking application. It provides a complete admin interface for managing geographic locations with TanStack Query for data fetching and mutations.

## Features

- **Admin-protected route** at `/admin/locations` with role-based access control
- **Two tabs**: Governorates and Cities, with count pills
- **Debounced search** (300ms) with case-insensitive matching
- **Governorate filter** on the Cities tab (All governorates + lookup list)
- **Pagination** with "Showing X of Y ..." footer
- **Add/Edit dialogs** with inline validation and server error handling
- **Delete confirmation dialogs** with blocking rules
- **Accessibility**: real buttons, labelled inputs, aria-selected on tabs, aria-labels on icon buttons
- **English, LTR** direction consistent with the Specialities page design

## Setup

### Prerequisites
- Node.js 18+ and npm/yarn
- Backend API running at `http://localhost:port/api/admin/...`

### Installation

1. Install dependencies:
   ```bash
   npm install
   # or
   yarn install
   ```

2. Start the development server:
   ```bash
   npm run dev
   # or
   yarn dev
   ```

3. The application will be available at `http://localhost:5173/admin/locations`

### API Configuration
The API clients are configured to call `/api/admin/governorates` and `/api/admin/cities`. 
Ensure the backend server is running and accessible. The base URL can be configured in the axios client.

## Endpoints

### Governorates

| Endpoint | Method | Description |
|----------|--------|-------------|
| `GET /api/admin/governorates?search=&page=1&pageSize=10` | GET | Get paginated governorates with optional search. Returns `{ items: [{ id, name, citiesCount }], totalCount, page, pageSize }` |
| `GET /api/admin/governorates/lookup` | GET | Get all governorates for dropdowns. Returns `[{ id, name }]` |
| `GET /api/admin/governorates/{id}` | GET | Get governorate by ID |
| `POST /api/admin/governorates` | POST | Create governorate. Body: `{ name }`. Returns 409 on duplicate name |
| `PUT /api/admin/governorates/{id}` | PUT | Update governorate. Body: `{ name }`. Returns 404 when not found, 409 on duplicate |
| `DELETE /api/admin/governorates/{id}` | DELETE | Delete governorate. Returns 409 if governorate still has cities |

### Cities

| Endpoint | Method | Description |
|----------|--------|-------------|
| `GET /api/admin/cities?search=&governorateId=&page=1&pageSize=10` | GET | Get paginated cities with optional search and governorate filter. Search matches city name or governorate name, case-insensitive. Returns `{ items: [{ id, name, governorateId, governorateName }], totalCount, page, pageSize }` |
| `GET /api/admin/cities/{id}` | GET | Get city by ID |
| `POST /api/admin/cities` | POST | Create city. Body: `{ name, governorateId }`. Returns 409 on duplicate name in same governorate |
| `PUT /api/admin/cities/{id}` | PUT | Update city. Body: `{ name, governorateId }`. Returns 404 when not found, 409 on duplicate |
| `DELETE /api/admin/cities/{id}` | DELETE | Delete city. Returns 409 if city is referenced by DoctorCenters or Expenses |

## Components

- `GovernoratesTable` - Table component for displaying governorates with cities count and actions
- `CitiesTable` - Table component for displaying cities with governorate name and actions
- `GovernorateDialog` - Add/edit governorate dialog with validation
- `CityDialog` - Add/edit city dialog with governorate selector
- `ConfirmDeleteDialog` - Delete confirmation dialog with blocking rules

## Hooks

- `useGovernorates` - TanStack Query hook for governorate operations
- `useCities` - TanStack Query hook for city operations
- `useCreateGovernorate` - Mutation for creating governorates
- `useUpdateGovernorate` - Mutation for updating governorates
- `useDeleteGovernorate` - Mutation for deleting governorates
- `useCreateCity` - Mutation for creating cities
- `useUpdateCity` - Mutation for updating cities
- `useDeleteCity` - Mutation for deleting cities

## Query Keys

- `governorateKeys.all` - `["governorates"]`
- `governorateKeys.list(params)` - `["governorates", "list", params]`
- `governorateKeys.lookup()` - `["governorates", "lookup"]`
- `cityKeys.all` - `["cities"]`
- `cityKeys.list(params)` - `["cities", "list", params]`