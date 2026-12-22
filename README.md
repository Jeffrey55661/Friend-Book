# FriendBook

A social messaging web app built with ASP.NET Web Forms (C#) and SQL Server LocalDB. Members can sign up, search for other members by profile details, and send each other private messages.

## Features

- **Register**: create an account with name, email, password, birthdate, gender, race, city and language. Each email can only be registered once.
- **Login**: sign in with email and password.
- **Home (inbox)**: see the messages sent to you, with new messages marked. Open or delete each one.
- **Search**: find members by gender, race, city and language.
- **Compose**: send a message with a title and body to another member.
- **Read**: open a message. Opening it marks it as read.
- **Delete**: remove a message from your inbox.

## Pages

| Page | Purpose |
|---|---|
| `Login.aspx` | Sign in, or go to registration |
| `Register.aspx` | Create a new member account |
| `Home.aspx` | Inbox of received messages |
| `Search.aspx` | Search members by profile filters |
| `composemessage.aspx` | Write and send a message |
| `readmessage.aspx` | View a message and mark it as read |
| `deletemessage.aspx` | Delete a message, then return to the inbox |

## Database

The app uses a LocalDB database file, `App_Data/FriendBookDB.mdf`, with two tables:

- **Members**: `Id`, `Name`, `Email`, `Password`, `Birthdate`, `Gender`, `Race`, `City`, `Language`
- **Messages**: `MessageID`, `Title`, `Body`, `Date`, `New`, `Sender`, `Receiver`

`Sender` and `Receiver` refer to `Members.Id`.

## Tech stack

- ASP.NET Web Forms, .NET Framework 4.7.2
- C#
- SQL Server Express LocalDB (`(LocalDB)\MSSQLLocalDB`)
- ADO.NET (`SqlConnection`, `SqlCommand`)

## Running it

1. Open the solution in Visual Studio with the **ASP.NET and web development** workload installed.
2. Restore NuGet packages if Visual Studio asks.
3. The repository includes an empty copy of the database (`App_Data/FriendBookDB.mdf` and `FriendBookDB_log.ldf`) with both tables and no data. Register an account to get started.
4. The connection string is written directly in each page's code-behind with an absolute path to the `.mdf` file. If the project is somewhere else on your machine, update that path in every `.aspx.cs` file.
5. Set `Login.aspx` as the start page and press **F5**.
