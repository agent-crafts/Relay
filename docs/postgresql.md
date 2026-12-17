# YuMes PostgreSQL migrations

Run these PowerShell commands from the solution root. In Development, YuMes.Web uses the password-free `ConnectionStrings:YuMes` entry in `appsettings.Development.json`. Supply the password through a PostgreSQL password file, or override the full connection string with .NET user secrets. In other environments configure `ConnectionStrings__YuMes` through deployment configuration. The MVC homepage does not require a database; database operations do. The app never migrates a database automatically.

```powershell
dotnet tool restore
$env:ASPNETCORE_ENVIRONMENT = 'Development'
# The local login role must exist and have migration privileges on the yumes database.
# An existing ConnectionStrings__YuMes environment variable overrides appsettings and user secrets.

# Review SQL without changing the database.
dotnet ef migrations script --idempotent --project src/YuMes.Infrastructure --startup-project src/YuMes.Web

# Only after verifying the target database and credentials:
dotnet ef database update --project src/YuMes.Infrastructure --startup-project src/YuMes.Web
```

The fresh-database migration sequence is grouped by area: `Users` creates the user schema and its related role/profile/audit changes; `McpServers` creates the shared tool catalog foundation and MCP server/tool schema; `RestOfApplication` creates agents, teams, projects, departments, and the remaining application schema. The shared `tools` catalog is created with the MCP group because MCP server tools depend on it; agent-to-tool links remain in the final group because they depend on agents.

`Users` creates `users` with an application-generated UUID, a case-sensitive unique Google subject, profile fields, role, duty-independent account activation, and UTC timestamps. Email is not the identity key. This migration does not seed users, configure Google login, or create PostgreSQL credentials.

The Users migration creates `role` as a PostgreSQL `integer` constrained to `0` or `1`. The current application enum uses `Owner = 0` and `Member = 1`, and the migration includes the optional profile photo URL.

The RestOfApplication migration creates the `agents` table for **Agent Studio → Agents**. It does not seed agents. Deleting an agent sets `deleted_at_utc`, retaining its record while hiding it from the management list and edit pages.

The RestOfApplication migration moves agent instructions into version 1 drafts. Those drafts require a model identifier before activation. Recognized legacy roles are normalized; unmapped roles are recorded in the description and the agent is disabled until an Owner selects the correct role. Downgrading flattens each agent to its active version's instructions (or its latest version if none is active) and discards version history and settings; back up first.

The RestOfApplication migration stores agent roles and statuses as PostgreSQL `integer` columns. Current department-aligned role IDs are described below. Agent statuses are Active = 0 and Disabled = 1; version statuses are Draft = 0, Active = 1, and Archived = 2.

For local Users page fixtures, run `scripts/postgresql/seed-users-view.sql` in pgAdmin or psql. It seeds 20 synthetic accounts: 2 active Owners, 14 active Members, and 4 inactive Members. Reruns skip existing subjects. Sign in as an existing real Owner to view them; the fixtures are not Google credentials.

For local **Agent Studio → Agents** fixtures, run `scripts/postgresql/seed-agents-view.sql` in pgAdmin or psql after applying the three grouped migrations. It adds nine demo agents across all six roles, including one visible disabled agent, one soft-deleted agent, and draft, active, and archived versions spanning the preceding year. It uses synthetic model identifiers and does not edit existing agents or versions on reruns.

These migrations are the fresh-database baseline. No prior database migration history is being preserved or reconciled.
The RestOfApplication migration adds a nullable `departments.description` column limited to 1000 characters. Downgrading removes stored department descriptions.

The RestOfApplication migration omits the retired `team_members.job_title` column. The directory displays the linked agent name instead.



`RestOfApplication` includes the department-aligned role conversion. It retires the eight historical agent role IDs and assigns Product Manager = 8, UX/UI Designer = 9, Software Engineer = 10, QA Engineer = 11, DevOps Engineer = 12, and Security Analyst = 13. Existing Architect/Coder agents become Software Engineer; QA becomes QA Engineer; Reviewer becomes Security Analyst; Researcher/Docs/Planner become Product Manager; DevOps becomes DevOps Engineer. Agent identities, assignments and version history are retained. Review the mapping before running the migration against existing data. Consolidation is irreversible; back up before applying and restore the backup if rollback is required.

The role conversion also removes the database role-ID check constraint. Role values remain validated by the domain on application writes.

The McpServers migration includes `mcp_servers.icon` with the default `tool-mcp`. Server registration stores configuration without discovering tools or saving credentials; profile actions manage credentials, connection testing and tool import separately.
