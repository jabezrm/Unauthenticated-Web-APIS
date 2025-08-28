# Bob Doran Museum of Computing – Unauthenticated Web APIs
This project implements a set of unauthenticated web APIs for the operations of the Bob Doran Museum of Computing. It demonstrates my ability to design and develop RESTful APIs using .NET 8, interact with a database, and structure a backend system in a professional manner.

## Key Features

- Developed RESTful APIs to retrieve and manage museum artefacts and visitor comments.
- Integrated a database backend with tables for Artefacts and Comments.
- Implemented endpoints following proper HTTP conventions (GET, POST).
- Ensured API responses match the provided Swagger documentation.
- Organized project assets, including museum logos and artefact images.
  
## Technical Skills Demonstrated

- Backend Development: .NET 8, C#
- API Design: RESTful endpoints, JSON response formatting
- Database Management: CRUD operations, relational tables
- Version Control & Project Organization: Git, structured folder setup

## API Highlights

- GET /artefacts – Retrieve a list of all artefacts.
- GET /artefacts/{id} – Retrieve details of a single artefact by ID.
- GET /comments – Retrieve visitor comments.
- POST /comments – Submit a new comment to the museum database.

## How to Run
1. Install .NET 8
2. Clone the repository:

```bash
git clone https://github.com/username/repo.git
```
3. Restore dependencies and run the project:

```bash
dotnet restore
dotnet run
```
4. Access the APIs using a browser (recommended: Firefox) or a tool like Postman.
