# TODO: Budget Warning Feature

## Task
Implement warning message when adding a transaction that would exceed the monthly budget

## Plan
1. Modify AddTransactionDialog.razor to:
   - Inject IBudgetService
   - Add budget check logic when category and amount are selected
   - Show warning message when about to exceed budget

## Steps
- [x] 1. Read AddTransactionDialog.razor to understand current structure
- [x] 2. Inject IBudgetService into AddTransactionDialog.razor
- [x] 3. Add budget warning logic to check if transaction would exceed budget
- [x] 4. Display warning message with remaining budget info
- [x] 5. Test the implementation (build succeeded)

