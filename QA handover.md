# QA Handover

The fines page now shows the customer name, has filters (date, fine type and vehicle registration) and also shows 10 fines per page.

## Acceptance criteria

- Each fine shows the customer's company name.
- The filters work on their own and together.
- The date filter includes the first and last day.
- The registration filter matches part of the registration and ignores case and spaces.
- Changing a filter goes back to page 1.
- If nothing matches, the page shows a message, not an error.
- Invalid values sent to the API return a 400 error.

## Minimum tests to run
based on the seeded data

1. Open the page. It should say 25 fines found, with F006 first and a customer name on every row.
2. Choose Parking. You should see 5 fines.
3. Clear the filters and pick 1 to 9 December 2026. You should see 6 fines.
4. Keep those dates and choose Speeding. You should see F001 and F005.
5. Clear the filters and type "ab c" in the registration. You should see F001 only.
6. Type "zzz" in the registration. You should see "No fines match these filters."
7. Clear the filters, go to page 3 and choose Speeding. You should see 5 fines, starting again from the first one.

## Not covered

There are no automated tests for the page, and it has only been tested with the in-memory database.
