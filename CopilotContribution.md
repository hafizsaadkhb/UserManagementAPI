# How Microsoft Copilot assisted

-- Scaffolding: Copilot helped generate the initial `Program.cs` minimal API structure and suggested adding Swagger.
-- Endpoints: Copilot suggested concise lambda-based endpoint mappings for `GET`, `POST`, `PUT`, and `DELETE`.
-- Models & DTOs: Copilot proposed `User`, `UserCreateDto`, and `UserUpdateDto` types to separate concerns.
-- Repository pattern: Copilot recommended an in-memory `IUserRepository` and a thread-safe `ConcurrentDictionary` implementation.
-- Testing hints: Copilot suggested curl/Postman examples and response status codes (200, 201, 204, 404).
-- Debugging suggestions: Copilot helped identify missing input validation and suggested using `DataAnnotations` and validation logic. It also suggested adding exception handling and logging to improve reliability.

Notes: I reviewed and adapted all suggestions to keep the code minimal and explicit. The fixes include DTO validation, whitespace checks, duplicate-email checks, returning snapshots from the repository, and a global exception handler.
