# CodingTracker
This is a console CRUD application to track coding sessions. User can Create, Read, Update and Delete each session. Also, user can start a session, exit it, and the session will be autom,atically saved to database.

# Requirements
- [x] Users need to be able to input dates of start and end of the coding session
- [x] The application should store and retrieve data from a real database
- [x] When the application starts, it should create a sqlite database, if one isn’t present.
- [x] It should also create a table in the database, where the session will be logged.
- [x] The users should be able to insert, delete, update and view their logged session.
- [x] You should handle all possible errors so that the application never crashes.
- [x] You can only interact with the database using Dapper. You can’t use mappers such as Entity Framework.
- [x] Follow the DRY Principle, and avoid code repetition.
- [x] Include a README.
- [ ] Write unit tests.
- [x] Use parameterized queries.
- [x] To show the data on the console, you should use the Spectre.Console library.
- [x] You're required to have separate classes in different files.
- [x] You should tell the user the specific format you want the date and time to be logged and not allow any other format.
- [x] You'll need to create a configuration file called appsettings.json, which will contain your database path and connection strings.
- [x] You'll need to create a CodingSession class in a separate file.
- [x] The user shouldn't input the duration of the session. It should be calculated based on the Start and End times.

# How to run
1. Clone the project
2. Navigate to directory
3. `dotnet restore`
4. `dotnet run`

# Features
Select operation

<img width="239" height="178" alt="image" src="https://github.com/user-attachments/assets/755100f7-378d-41e9-ad15-80bbf754c27b" />

## Create
<img width="718" height="75" alt="image" src="https://github.com/user-attachments/assets/1868003c-e49f-4e57-ba06-cb48984c7830" />

## Read
User can filter fetched data

<img width="312" height="125" alt="image" src="https://github.com/user-attachments/assets/89f16a6e-7930-4bc8-90c1-b56086fd4a54" />

### ByDays filter
<img width="519" height="245" alt="image" src="https://github.com/user-attachments/assets/5c01e42f-2e80-4744-a1e3-93644e87c73b" />

### ByWeeks filter
<img width="515" height="290" alt="image" src="https://github.com/user-attachments/assets/d2fac590-19f2-4f7e-bece-dc125bd03985" />

## Update
<img width="709" height="97" alt="image" src="https://github.com/user-attachments/assets/f59099c4-2fbd-4d55-9ace-cc92f910c61c" />

## Delete
<img width="555" height="86" alt="image" src="https://github.com/user-attachments/assets/d221ba42-0777-4dee-8817-a88b98d0e1c2" />

## StartSession
<img width="418" height="66" alt="image" src="https://github.com/user-attachments/assets/e19ffa0d-0146-4222-88e9-191d00229dd4" />

# Architecture
This project was written based on separation of concerns principle. It is divided into modules - Controllers, UI, Database, Validation etc. Spectre.Console library is used for UI. Dapper is used to manipulate database.






