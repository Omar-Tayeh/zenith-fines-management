## Task Overview

You will be working with a Fines Management system made up of a .NET API and a React frontend. Your goal is to add filtering across both layers. The backend uses an in-memory database with some test data included.

You may use AI tools such as Copilot, but you'll be expected to fully understand and explain your changes.

The task should take around 2 hours, but you can take as long as you like.

## Getting Started

### Prerequisites

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) (v26 or later)
- [Git](https://git-scm.com/)
- An IDE of your choice. We use [Visual Studio](https://visualstudio.microsoft.com/vs/) or [VS Code](https://code.visualstudio.com/) in house.

### Setup

1. Use this repository template to create a new public repository on your own GitHub account.
2. Clone it locally.
3. See the README files in `Fines.Api` and `Fines.Client` for how to run each application.

### Technologies

**Backend**

- [ASP.NET Core 10.0](https://learn.microsoft.com/en-us/aspnet/core/?view=aspnetcore-10.0) - Web API framework
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/) - ORM and data access
- [In-Memory Database](https://learn.microsoft.com/en-us/ef/core/providers/in-memory/) - For development/testing
- [Swashbuckle](https://learn.microsoft.com/en-us/aspnet/core/tutorials/web-api-help-pages-using-swagger) - API documentation (Swagger)
- [xUnit](https://xunit.net/) - Testing framework

**Frontend**

- [Mantine](https://mantine.dev/)
- [Vite](https://vitejs.dev/)
- [React](https://react.dev/)

## Your Task

Update the API and front end to include the following.

### Additional Column

Add a **Customer Name** column to the existing table of fines on the front end. It should contain the `CompanyName` of the customer who received the fine. You'll need to join the `Fines` and `Customers` data to get this, and the API should return it as an additional field.

Note that the in-memory database is seeded with dummy data for this task, and we do not want you to change this.

### Filters

Add filters to the front end for:

1. **Fine Date** - Date picker
2. **Fine Type** - Drop down / Select
3. **Vehicle Registration** - Free text

Users should be able to apply no filters, one filter, or several at once. The front end should fetch data from the API and update based on the selected filters, so the API needs to support filtering fines too.

### Other Considerations

- Return a sensible response structure and status codes from the API
- Consider performance and error handling where appropriate
- Make sure the tests pass
- If you have time left, make any additional improvements or refactoring you see fit

## Implementation Notes

### Assumptions

- **Fine Date** filters by a range. Selecting the same day twice filters by a single day.
- **Vehicle Registration** matches any part of the registration and ignores case and spaces.
- Fines are sorted newest first, 10 per page.

### Decisions

- Filtering, sorting and paging run in the database query, so only one page of fines is loaded at a time.
- Invalid filters return `400`. A search with no matches returns `200` with an empty list.
- The API limits `pageSize` to 100, so one request can't ask for everything.

## Submission

1. Commit all your changes and push them to your repository
2. Make sure the repository is public (or otherwise accessible to reviewers)
3. Share a link to your repository with your contact at Zenith

## Questions?

If you have any questions about the requirements or run into setup issues, please reach out to your contact at Zenith. There's no penalty for asking, so don't hesitate!
