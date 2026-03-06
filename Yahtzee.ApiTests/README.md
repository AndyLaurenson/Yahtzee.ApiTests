# Yahtzee API Tests

## Overview

This project contains API tests for the Yahtzee service running in Docker.
The tests are written using xUnit, using HttpClient to interact with the API, and FluentAssertions for expressive assertions.

The tests validate:

- Core game behaviour (rolling dice, checking Yahtzee)
- API contract (status codes and response bodies)
- Authorization requirements for protected endpoints

The tests are written in **C# using xUnit**.

---

## What Is Covered

- `GET /dice`
- `GET /die/{id}`
- `POST /rollDie/{id}`
- `POST /rollDice`
- `GET /isYahtzee`
- `PUT /die` (requires Basic Auth)
- `PUT /playerName` (requires Basic Auth)

Both happy path and negative scenarios are tested where appropriate (e.g. invalid die IDs, missing/incorrect authorization).

---

## Authentication

Protected endpoints use **HTTP Basic Authentication**:

- **Username:** `admin`
- **Password:** `snakeeyes`

The test client applies valid credentials by default.  
Negative authorization scenarios are tested separately.

---

## Running the Tests

1. Ensure the Yahtzee Docker container is running.
2. Update the base URL in the test configuration if required.
3. Run the tests via:

```bash
dotnet test --filter "Category=ApiTests"
```