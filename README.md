# Sønderborg Library – Digital Media Platform

Design sprint: requirements, verb–noun analysis, CRC cards and UML class diagram for a console application that manages and shares the digital media collection of Sønderborg's library.

---

## 1. Requirements

### 1.1 Functional requirements

| ID | Requirement |
|----|-------------|
| **Media** | |
| FR-01 | The system shall manage **E-books** (title, author, language, number of pages, year of publication, ISBN). Users can view, download and read them. |
| FR-02 | The system shall manage **Movies** (title, director, genres, release year, language, duration). Users can watch and download them. |
| FR-03 | The system shall manage **Songs** (title, composer, singer, genre, file type, duration, language). Users can play and download them. |
| FR-04 | The system shall manage **Video games** (title, genre, publisher, release year, supported platforms). Users can download, play and complete them. |
| FR-05 | The system shall manage **Apps** (title, version, publisher, supported platforms, file size). Users can download and execute them. |
| FR-06 | The system shall manage **Podcasts** (title, release year, host(s), guest(s), episode number, language). Users can download, listen to and complete an episode. |
| FR-07 | The system shall manage **Images** (title, resolution, file format, file size, date taken). Users can download and display them. |
| FR-08 | Borrowers shall be able to **borrow** any media item. |
| FR-09 | Borrowers shall be able to **rate** a media item **only if they have borrowed it**. |
| **Users** | |
| FR-10 | The system shall support three user roles: **Admin**, **Employee** and **Borrower**. |
| FR-11 | For every user the system shall store **name, age and social security number**. |
| FR-12 | On startup the program shall ask the user to **identify their role** (no authentication required). |
| **Borrower** | |
| FR-13 | A Borrower shall be able to **list items by media type**. |
| FR-14 | A Borrower shall be able to **select an item and preview its details**. |
| FR-15 | A Borrower shall be able to **perform the actions specific to the media type** (read, watch, play, listen, execute, display, download, complete). |
| **Employee** | |
| FR-16 | An Employee shall be able to **add** media items to the collection. |
| FR-17 | An Employee shall be able to **remove** media items from the collection. |
| **Admin** | |
| FR-18 | An Admin shall have **all Employee rights**. |
| FR-19 | An Admin shall be able to **view, create, update and delete Borrowers**. |
| FR-20 | An Admin shall be able to **view, create, update and delete Employees**. |

### 1.2 Non-functional requirements

| ID | Category | Requirement |
|----|----------|-------------|
| NFR-01 | Usability | The application is a **console** application that guides the user with clear instructions. |
| NFR-02 | Usability | Available actions are shown per role in a **clear, structured menu**. |
| NFR-03 | Robustness | **All input is validated**; invalid input or invalid actions never reach the domain logic, and the program never crashes on bad input. |
| NFR-04 | Extensibility | New **media types** can be added without changing existing media classes or menus (Open/Closed principle). |
| NFR-05 | Extensibility | New **user roles** can be added without changing existing roles. |
| NFR-06 | Maintainability | Clear separation between UI (console), domain logic and data storage. |
| NFR-07 | Security / Privacy | Social security numbers are stored only for identification and are not shown to Borrowers. |
| NFR-08 | Process | Code is pushed clean and error-free to a feature branch, not directly to `main`. |

---

## 2. Verb–Noun Analysis

### 2.1 Nouns → candidate classes and attributes

| Noun (from spec) | Decision | Becomes |
|---|---|---|
| library, digital platform, collection | Class | `Library` (holds the collection) |
| media, media item | Abstract class | `MediaItem` |
| E-book | Class | `EBook` |
| Movie | Class | `Movie` |
| Song | Class | `Song` |
| Video game | Class | `VideoGame` |
| App | Class | `App` |
| Podcast (episode) | Class | `Podcast` |
| Image | Class | `Image` |
| user | Abstract class | `User` |
| Admin | Class | `Admin` |
| Employee | Class | `Employee` |
| Borrower | Class | `Borrower` |
| rating | Class | `Rating` |
| borrowing / loan (implied by "borrow") | Class | `Loan` |
| console interface, instructions | Class | `ConsoleUI`, `Menu` |
| input validation, filter | Class | `InputValidator` |
| role | Enum / factory | `Role`, `MenuFactory` |
| title, author, language, pages, year, ISBN | Attributes | `EBook` / `MediaItem` |
| director, genres, duration | Attributes | `Movie` |
| composer, singer, genre, file type | Attributes | `Song` |
| publisher, supported platforms | Attributes | `VideoGame`, `App` |
| version, file size | Attributes | `App`, `Image` |
| host(s), guest(s), episode number | Attributes | `Podcast` |
| resolution, file format, date taken | Attributes | `Image` |
| name, age, social security number | Attributes | `User` |
| error, invalid action | Not a class | Handled by `InputValidator` / exceptions |
| system, program, design, growth | Not a class | Too general |

### 2.2 Verbs → candidate methods / responsibilities

| Verb (from spec) | Who performs it | Becomes |
|---|---|---|
| manage, share | Library | `Library` responsibilities |
| view (details), preview | Borrower | `MediaItem.GetDetails()` |
| download | all media | `IDownloadable.Download()` |
| read | E-book | `IReadable.Read()` |
| watch | Movie | `IWatchable.Watch()` |
| play | Song, Video game | `IPlayable.Play()` |
| listen | Podcast | `IListenable.Listen()` |
| execute | App | `IExecutable.Execute()` |
| display | Image | `IDisplayable.Display()` |
| complete | Video game, Podcast | `ICompletable.Complete()` |
| borrow | Borrower | `Borrower.Borrow(item)` → creates `Loan` |
| rate | Borrower | `Borrower.Rate(item, score)` → creates `Rating` |
| list (items by type) | Borrower | `Library.GetItemsByType(type)` |
| select | Borrower | `ConsoleUI` / `Library.FindById(id)` |
| add, remove (media) | Employee | `Employee.AddMedia()`, `Employee.RemoveMedia()` |
| view, create, update, delete (users) | Admin | `Admin.CreateUser()`, `Admin.UpdateUser()` … |
| identify (role) | User at startup | `ConsoleUI.SelectRole()` |
| guide, validate | Console | `Menu.Show()`, `InputValidator.Read…()` |

**Design decision:** the media-specific verbs (read, watch, play, …) are modelled as **interfaces** rather than methods on `MediaItem`. Each media type implements only what it supports, and the UI discovers the available actions at runtime. A new media type is added by writing one class that implements the right interfaces; no existing menu code changes (NFR-04).

---

## 3. CRC Cards

> **C**lass – **R**esponsibilities – **C**ollaborators

#### `MediaItem` (abstract)
| Responsibilities | Collaborators |
|---|---|
| Know its id and title | `Rating` |
| Hold its list of ratings | `Loan` |
| Compute its average rating | |
| Provide its details for preview | |
| Report which actions it supports | |

#### `EBook` / `Movie` / `Song` / `VideoGame` / `App` / `Podcast` / `Image`
| Responsibilities | Collaborators |
|---|---|
| Know its type-specific attributes (see FR-01 to FR-07) | `MediaItem` (superclass) |
| Perform its type-specific actions (read, watch, play, listen, execute, display, complete) | Action interfaces |
| Be downloadable | `IDownloadable` |

#### `Library`
| Responsibilities | Collaborators |
|---|---|
| Store the media collection | `MediaItem` |
| Store all users | `User` |
| Store all loans | `Loan` |
| Add / remove media items | `Employee` |
| List items by media type | `Borrower` |
| Find an item or user by id | |
| Add / update / remove users | `Admin` |
| Check whether a borrower has borrowed an item | `Loan` |

#### `User` (abstract)
| Responsibilities | Collaborators |
|---|---|
| Know name, age and social security number | |
| Know its role | `Role` |
| Provide its available menu actions | `Menu` |

#### `Borrower`
| Responsibilities | Collaborators |
|---|---|
| Browse items by type and preview details | `Library`, `MediaItem` |
| Borrow an item | `Loan`, `Library` |
| Rate an item it has borrowed | `Rating`, `Loan` |
| Perform media-specific actions | Action interfaces |

#### `Employee`
| Responsibilities | Collaborators |
|---|---|
| Add a media item to the collection | `Library`, `MediaItem` |
| Remove a media item from the collection | `Library` |

#### `Admin`
| Responsibilities | Collaborators |
|---|---|
| Everything an Employee can do (inherits) | `Employee` |
| View, create, update, delete Borrowers | `Library`, `Borrower` |
| View, create, update, delete Employees | `Library`, `Employee` |

#### `Loan`
| Responsibilities | Collaborators |
|---|---|
| Record which borrower borrowed which item and when | `Borrower`, `MediaItem` |

#### `Rating`
| Responsibilities | Collaborators |
|---|---|
| Hold a score (1–5) and who gave it | `Borrower`, `MediaItem` |
| Reject scores outside the allowed range | |

#### `ConsoleUI`
| Responsibilities | Collaborators |
|---|---|
| Start the program and ask the user to identify their role | `Role`, `MenuFactory` |
| Run the main menu loop | `Menu` |
| Display messages and errors clearly | |

#### `Menu` (abstract) / `BorrowerMenu` / `EmployeeMenu` / `AdminMenu`
| Responsibilities | Collaborators |
|---|---|
| Show the actions available for a role | `User` |
| Execute the chosen action | `Library`, `InputValidator` |

#### `MenuFactory`
| Responsibilities | Collaborators |
|---|---|
| Create the correct menu for a role (single place to extend for new roles) | `Menu`, `Role` |

#### `InputValidator`
| Responsibilities | Collaborators |
|---|---|
| Read and validate integers, text, dates, menu choices and SSNs | `ConsoleUI`, `Menu` |
| Re-prompt until input is valid | |

---

## 4. UML Class Diagram

### 4.1 Complete class diagram

```mermaid
classDiagram
    direction TB

    %% ===== Console UI =====
    class Program {
        +Main(string[] args)$ void
    }

    class ConsoleUI {
        -Library library
        +Run() void
        -SelectRole() Role
        -SelectUser(Role role) User
    }

    class MenuFactory {
        +Create(User user, Library library)$ Menu
    }

    class Menu {
        <<abstract>>
        #Library library
        #User user
        +Show() void
        #GetOptions() List~string~*
        #HandleChoice(int choice) bool*
    }

    class BorrowerMenu {
        -ListItemsByType() void
        -PreviewItem() void
        -BorrowItem() void
        -RateItem() void
        -PerformMediaAction(MediaItem item) void
    }

    class EmployeeMenu {
        #AddMediaItem() void
        #RemoveMediaItem() void
    }

    class AdminMenu {
        -ManageBorrowers() void
        -ManageEmployees() void
    }

    class InputValidator {
        +ReadInt(string prompt, int min, int max)$ int
        +ReadText(string prompt)$ string
        +ReadDate(string prompt)$ DateTime
        +ReadSsn(string prompt)$ string
        +ReadMenuChoice(int optionCount)$ int
    }

    %% ===== Library, loans, ratings =====
    class Library {
        -List~MediaItem~ items
        -List~User~ users
        -List~Loan~ loans
        +AddItem(MediaItem item) void
        +RemoveItem(int id) bool
        +FindItem(int id) MediaItem
        +GetItemsByType(Type mediaType) List~MediaItem~
        +AddUser(User user) void
        +UpdateUser(User user) void
        +RemoveUser(int id) bool
        +GetUsersByRole(Role role) List~User~
        +RegisterLoan(Loan loan) void
        +HasBorrowed(Borrower b, MediaItem item) bool
    }

    class Loan {
        -Borrower borrower
        -MediaItem item
        -DateTime loanDate
    }

    class Rating {
        -Borrower borrower
        -int score
        -DateTime date
        +Rating(Borrower borrower, int score)
    }

    %% ===== Users =====
    class Role {
        <<enumeration>>
        Admin
        Employee
        Borrower
    }

    class User {
        <<abstract>>
        -int id
        -string name
        -int age
        -string socialSecurityNumber
        +int Id
        +string Name
        +int Age
        +Role Role*
    }

    class Borrower {
        +Borrow(MediaItem item) Loan
        +Rate(MediaItem item, int score) void
        +HasBorrowed(MediaItem item) bool
    }

    class Employee {
        +AddMedia(MediaItem item) void
        +RemoveMedia(int mediaId) void
    }

    class Admin {
        +CreateUser(User user) void
        +UpdateUser(User user) void
        +DeleteUser(int userId) void
        +GetUsers(Role role) List~User~
    }

    %% ===== Media =====
    class MediaItem {
        <<abstract>>
        -int id
        -string title
        -List~Rating~ ratings
        +int Id
        +string Title
        +AddRating(Rating rating) void
        +GetAverageRating() double
        +GetDetails() string*
    }

    class IDownloadable {
        <<interface>>
        +Download() void
    }
    class IReadable {
        <<interface>>
        +Read() void
    }
    class IWatchable {
        <<interface>>
        +Watch() void
    }
    class IPlayable {
        <<interface>>
        +Play() void
    }
    class IListenable {
        <<interface>>
        +Listen() void
    }
    class IExecutable {
        <<interface>>
        +Execute() void
    }
    class IDisplayable {
        <<interface>>
        +Display() void
    }
    class ICompletable {
        <<interface>>
        +bool IsCompleted
        +Complete() void
    }

    class EBook {
        -string author
        -string language
        -int numberOfPages
        -int yearOfPublication
        -string isbn
    }

    class Movie {
        -string director
        -List~string~ genres
        -int releaseYear
        -string language
        -TimeSpan duration
    }

    class Song {
        -string composer
        -string singer
        -string genre
        -string fileType
        -TimeSpan duration
        -string language
    }

    class VideoGame {
        -string genre
        -string publisher
        -int releaseYear
        -List~string~ supportedPlatforms
        +bool IsCompleted
    }

    class App {
        -string version
        -string publisher
        -List~string~ supportedPlatforms
        -double fileSizeMB
    }

    class Podcast {
        -int releaseYear
        -List~string~ hosts
        -List~string~ guests
        -int episodeNumber
        -string language
        +bool IsCompleted
    }

    class Image {
        -string resolution
        -string fileFormat
        -double fileSizeMB
        -DateTime dateTaken
    }

    %% ===== UI relationships =====
    Program --> ConsoleUI
    ConsoleUI --> Library
    ConsoleUI ..> MenuFactory
    ConsoleUI ..> Role
    MenuFactory ..> Menu : creates
    Menu <|-- BorrowerMenu
    Menu <|-- EmployeeMenu
    EmployeeMenu <|-- AdminMenu
    Menu ..> InputValidator
    Menu --> Library
    Menu --> User

    %% ===== Library relationships =====
    Library "1" o-- "*" MediaItem : collection
    Library "1" o-- "*" User : users
    Library "1" *-- "*" Loan : loans
    Loan "*" --> "1" Borrower
    Loan "*" --> "1" MediaItem
    MediaItem "1" *-- "*" Rating
    Rating "*" --> "1" Borrower : given by

    %% ===== User relationships =====
    User <|-- Borrower
    User <|-- Employee
    Employee <|-- Admin
    User --> Role
    Borrower ..> Library : uses
    Employee ..> Library : uses

    %% ===== Media relationships =====
    MediaItem <|-- EBook
    MediaItem <|-- Movie
    MediaItem <|-- Song
    MediaItem <|-- VideoGame
    MediaItem <|-- App
    MediaItem <|-- Podcast
    MediaItem <|-- Image

    MediaItem ..|> IDownloadable
    EBook ..|> IReadable
    Movie ..|> IWatchable
    Song ..|> IPlayable
    VideoGame ..|> IPlayable
    VideoGame ..|> ICompletable
    App ..|> IExecutable
    Podcast ..|> IListenable
    Podcast ..|> ICompletable
    Image ..|> IDisplayable
```

> Every media class also implements `GetDetails()` (from `MediaItem`) and `Download()` (from `IDownloadable`), plus the methods of the action interfaces it realises. These are left out of the media boxes to keep the diagram readable.

### 4.2 Design notes

- **Inheritance for "is-a", interfaces for "can-do".** All media share `MediaItem` (title, id, ratings). What a user *can do* with an item is expressed by small interfaces (`IReadable`, `IPlayable`, …). `BorrowerMenu.PerformMediaAction` checks `item is IPlayable p` etc. and shows only the supported actions, so the menu never needs a `switch` on concrete media types.
- **Adding a new media type** (e.g. `AudioBook`): create one class that extends `MediaItem` and implements the matching interfaces. Nothing else changes.
- **Adding a new user role**: add a value to `Role`, a `User` subclass and a `Menu` subclass, and register it in `MenuFactory`. Existing roles are untouched.
- **Admin extends Employee** (and `AdminMenu` extends `EmployeeMenu`), so the Admin automatically gets every Employee right (FR-18).
- **Rating rule (FR-09)** is enforced in `Borrower.Rate`, which asks `Library.HasBorrowed` first and refuses the rating otherwise. `Rating` itself rejects scores outside 1–5.
- **Validation (NFR-03)** is centralised in `InputValidator`, which re-prompts until the input is valid, so invalid data never reaches the domain classes.
