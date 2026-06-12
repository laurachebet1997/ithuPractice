namespace Library.Console;

[Flags]
public enum CommonActions
{
    // I need to add a new SearchBooks action to CommonActions.
    Repeat = 0,
    Select = 1,
    Quit = 2,
    SearchPatrons = 4,
    SearchBooks = 64,
    RenewPatronMembership = 8,
    ReturnLoanedBook = 16,
    ExtendLoanedBook = 32
}
