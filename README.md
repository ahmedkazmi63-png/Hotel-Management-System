# Hotel Management Studio

This Windows Forms application stores room and booking data in PostgreSQL.
It does not use SQL Server. On first launch, it creates the required tables
and inserts the default rooms. Booking records start empty; existing local XML
records are not imported.

## Configure PostgreSQL

1. Install and start PostgreSQL, then create a database such as `hotel_management`.
2. Set `HOTEL_DATABASE_CONNECTION_STRING` in the environment used to launch the
   application. For local development, a connection string looks like:

   ```text
   Host=localhost;Port=5432;Database=hotel_management;Username=postgres;Password=YOUR_PASSWORD
   ```

3. Build and run the application. The PostgreSQL user needs permission to
   create tables and insert, update, and select rows in the selected database.

Keep the connection string and password out of source control. The application
will show a connection error and close if the variable is missing or PostgreSQL
cannot be reached.
