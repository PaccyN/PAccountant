# TODO: Store All Entities in FinancialTracker Database

## Steps
- [x] 1. Create LoanRepayment entity
- [x] 2. Update Loan entity to use string Id (GUID)
- [x] 3. Update ApplicationDbContext to add Loan and LoanRepayment DbSets
- [x] 4. Add ILoanRepository and ILoanRepaymentRepository interfaces
- [x] 5. Create LoanRepository using database (ApplicationDbContext)
- [x] 6. Create LoanRepaymentRepository using database (ApplicationDbContext)
- [x] 7. Update UnitOfWork to include Loan and LoanRepayment repositories
- [x] 8. Update LoanService to use IUnitOfWork instead of IStore
- [x] 9. Build succeeded
- [x] 10. Create migration for Loan tables
- [x] 11. Apply migration to FinancialTracker database

