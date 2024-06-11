# WordCraft

## Database
### Local install
Run docker command in console:
```bash
docker run --name localpg -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=mydb -v /path/on/host:/var/lib/postgresql/data -p 5432:5432 -d postgres:latest
```
jdbc for connection via datagrip:
```
jdbc:postgresql://localhost:5432/mydb
```
migration commands
```
dotnet ef migrations add --project WordCraft.Data\WordCraft.Data.csproj --startup-project WordCraft.Web\WordCraft.Web.csproj --context WordCraft.Data.DbContexts.WordCraftDbContext --configuration Debug Initial --output-dir Migrations

dotnet ef database update --project WordCraft.Data\WordCraft.Data.csproj --startup-project WordCraft.Web\WordCraft.Web.csproj --context WordCraft.Data.DbContexts.WordCraftDbContext --configuration Debug


create schema "WordCraft";

alter schema "WordCraft" owner to postgres;
ALTER DATABASE mydb SET search_path TO "WordCraft";
```
insert test data

```
INSERT INTO "Users" ("FirstName", "LastName", "Email", "Password")
VALUES ('John', 'Wick', 'kianu.r@gmail.com',  null ),
       ('James', 'Bond', 'i.like.number.7@gmail.com',  null );


INSERT INTO "UserRoles" ("UserId", "RoleId")
VALUES ('44c22439-adfc-4aea-aadf-24fb1804d6eb', 2 ),
       ('44c22439-adfc-4aea-aadf-24fb1804d6eb', 1 ),
       ('caab54f4-2cd2-4761-acc5-a169ea4ec0a6', 3 );
```

## User secrets
### UserSecret example:
```json
{
  "MailSettings": {
    "Host": "STORED_IN_USER_SECRETS",
    "Port": 465,
    "Mail": "STORED_IN_USER_SECRETS",
    "Password": "STORED_IN_USER_SECRETS"
  },
  "GoogleAuthOptions": {
    "ClientId": "STORED_IN_USER_SECRETS"
  }
}
```
- Replace ```STORED_IN_USER_SECRETS``` with correct data.
- Ensure that you have right dependency installed. "Microsoft.Extensions.Configuration.UserSecrets"
- This user secret data will replace data in ````appsettings.json```` which has same section name.

