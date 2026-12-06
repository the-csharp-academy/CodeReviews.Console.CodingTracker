# CodingTracker

Tracker App to gather information about coding activities. The info will be stored local in SQLite-database, all usual CRUD-operations arre available.
This solution was made as a study project for ['C# Academy'](https://www.thecsharpacademy.com/project/13/coding-tracker)

# Requirements to fulfill:

* This application should keep and manage daily login time.
* To show the data on the console, should be used the Spectre.Console library.
* Separate classes must be placed in different files.
* The specific format for logging the date and time must be transparanet for user, any other format is not allowed.
* Path to database and connection string must be placed in configuration file 'appsettings.json'.
* The class CodingSession must be placed in a separate file. It will contain the properties of coding session: Id, StartTime, EndTime, Duration. 
  When reading from the database, using of an anonymous object is not allowed - the table mmust be read into a list of CodingSession.
* The user shouldn't input the duration of the session. It should be calculated based on the Start and End times.
* The user should be able to input the start and end times manually.
* The library 'Dapper ORM' must be used for the data access.
* Follow the DRY Principle, and avoid code repetition.
* A README with instructions on how to run the project, what the app does, how it works, and architectural choices must be included. 
  Most importantly, it must contain clear setup and run instructions and a reflection on development experience, written in own words.

# Additional requirements and challenges:

* Add the possibility of tracking the coding time via a stopwatch so the user can track the session as it happens.
* Let the users filter their coding records per period (weeks, days, years) and/or order ascending or descending.
* Add Unit-test.
* Using Azure's Language Services to append AI functionality.

The last additional challenge was not fulfilled: as not a big fan of AI-stuff and in absence of Azure's subscription i have skipped this part.

# Features

* A console based application with pseudo grafic (based internally on Spectre-library) to display menus and provide way to navigate through it:  
![Main menu](img/MainMenu.jpg)

* By the first run the program checks if there is an empty database to track records. If there is no such database, then in a folder with exe-file will be created log.db-file to store all user's data.
The user will be asked, if the newly created database should be populated with some random datas.

* The data will be stored in two tables - 'projects' (all projects to work on) and 'logs' (all logs of all projects).

* Application supports all CRUD operations for managing logs or projects. The table with all logs of some project looks like: 
![Table with logs](img/Table.jpg).

* Some interesting operations here:
   * Key 'Space' sorts data in column with a cursor in descending order. By pressing 'Space' again the data will be sorted in ascending order;
   * Key 'C' allows to configure a filter for active column. To create a filter one should use a simple sub-language, which is described in file 'LanguageModel.md' 
     ![Filter configuration](img/FilterConfig.jpg);
   * As soon as a filter is provided for active column, one can switch it on / of by pressing on key 'F'. If a sorting oor filtering is active in some column,
     it will be reflected in titel this column:
     ![Column with sorting / filtering](img/ColumnSortFilter.jpg);

* User can any time go back to main menu and exit the application.

* Each change in data will be immediately saved in database.

# Setup and run

No specific setup steps needed - just run and have fun :) After run the program will be looking for appsettings.json in the same folder with 'CodingTracker.exe'. If there is no such file,
it will be created with default settings. The data will be stored in the file 'log.db', which is also placed in folder with exe-file. If the file log.db has no records, 
then it will be populated with some random data (user will be asked, if this is needed). One can configure the name and the place of database file
in appsettins.json (see parameter 'ConnectionString'). I haven't added a functionality to change configuration in program's GUI, because the program is rather complex and i don't want 
to make it bigger. After all, it's not a commercial product.

# Architectural decisions

There is no special or interesting in architectur of program. For each task i use corresponding class with (i hope) simple and clear interface. One exception is a filtering functionality -
here i could provide a some possibility to configure filtering expression in GUI (pseudo checkboxes / comboboxes and so on) or to allow a user to write each own expression in some kind
of internal language. The first way leads to cumbersome configuration functionality for end user and is not flexible. The second way is much better, because the user has practically
no limits and just need to know simple principles to build a query expression (this internnal language is really much simplier as SQL-queries). And a configuration is very simple - just
one line of text.


# Conslusion

The most challenging part was to implement query-language for filtering. For this purpose i need to study approaches for creating its own compilers and a theory around it. 
It was new but also a very interesting journey for me. How it was asked in requirements of task, i have added some unit-test. Yes, they are very usefull, but writing of them is very boring.
My solutions can contain much more of them, but i had no interest in creating them. The existing tests are just a demonstration, that i can write them. 

# Resources Used

Lesson from ['C# Academy'](https://www.thecsharpacademy.com/project/13/coding-tracker), advises from StackOverflow and from other internet sites. 
The info about programing of its own compiler was taken from here: [craftinginterpreters.com](https://www.craftinginterpreters.com/contents.html).
The solution was created without helping of AI at all.
