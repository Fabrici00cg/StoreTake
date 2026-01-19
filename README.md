# Store Intake – Lite (Interview Exercise)

Small WinForms app used for a 15-minute debugging exercise. The project intentionally contains a few bugs and missing validations.

## Requirements Covered
- Form fields: customer name, phone, product, category, quantity, order date, duration
- Buttons: save, clear, delete, exit
- Search + list area
- Basic login flow
- File persistence (JSON)

## How to Run
1. Open `StoreIntakeApp.sln` in Visual Studio.
2. Set `StoreIntakeApp` as startup project.
3. Press **F5**.

## Login
- Username: `admin`
- Password: `password`

## Candidate Tasks (Fix These)
1. Add missing validation rules:
   - Phone is required and must be valid.
   - Duration must be within an acceptable range (e.g., 5–240 minutes).
2. Ensure **Save** updates the grid immediately.
3. Ensure **Delete** removes the correct record even after search/filtering.
4. Make search case-insensitive.
5. Ensure **Clear** resets all fields (including date and duration).
6. Fix persistence location (use a stable path, not `Environment.CurrentDirectory`).
7. Fix login validation so both username and password are required.
8. Show a user-friendly error message when an exception occurs.
9. Fix the Save button event handler (wired to multiple actions; clears before save).
10. Fix a UI threading issue in Save (background task updates UI via continuation).

