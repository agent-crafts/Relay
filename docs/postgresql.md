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

`InitialUsers` creates `users` with an application-generated UUID, a case-sensitive unique Google subject, profile fields, role, duty-independent account activation, and UTC timestamps. Email is not the identity key. This migration does not seed users, configure Google login, or create PostgreSQL credentials.

`InitialUsers` creates `role` as a PostgreSQL `integer` constrained to `0` or `1`. The current application enum uses `Owner = 0` and `Member = 1`. `AddUserPictureUrl` adds the optional profile photo URL.

`AddAgents` creates the `agents` table for **Agent Studio → Agents**. It does not seed agents. Deleting an agent sets `deleted_at_utc`, retaining its record while hiding it from the management list and edit pages.

`AddAgentVersions` moves existing instructions into version 1 drafts (including for soft-deleted agents). Those drafts require a model identifier before activation. Recognized legacy roles are normalized; unmapped roles are recorded in the description and the agent is disabled until an Owner selects the correct role. Before applying the migration, rename any non-deleted agents whose names differ only by case. Downgrading flattens each agent to its active version's instructions (or its latest version if none is active) and discards version history and settings; back up first.

`StoreAgentEnumsAsIntegers` converts `agents.role`, `agents.status`, and `agent_versions.status` to PostgreSQL `integer` columns. Agent roles are Architect = 0, Coder = 1, QA = 2, Reviewer = 3, Researcher = 4, Docs = 5, DevOps = 6, and Planner = 7. Agent statuses are Active = 0 and Disabled = 1; version statuses are Draft = 0, Active = 1, and Archived = 2. The migration preserves existing values and restores their original labels on rollback. Run it before starting the updated app; older binaries expect text columns.

For local Users page fixtures, run `scripts/postgresql/seed-users-view.sql` in pgAdmin or psql. It seeds 20 synthetic accounts: 2 active Owners, 14 active Members, and 4 inactive Members. Reruns skip existing subjects. Sign in as an existing real Owner to view them; the fixtures are not Google credentials.

For local **Agent Studio → Agents** fixtures, run `scripts/postgresql/seed-agents-view.sql` in pgAdmin or psql after applying `ReplaceAgentRolesWithDepartmentRoles`. It adds nine demo agents across all six roles, including one visible disabled agent, one soft-deleted agent, and draft, active, and archived versions spanning the preceding year. It uses synthetic model identifiers and does not edit existing agents or versions on reruns.

This baseline is for fresh databases. If a database already applied the previous migrations, EF will not rerun `InitialUsers` under the same ID. Verify its schema and migration history before deploying; use a fresh database for disposable development data and plan reconciliation separately for data you need to keep.
`AddDepartmentDescription` adds a nullable `departments.description` column limited to 1000 characters. Existing departments retain their names and have no description until edited. Downgrading removes stored department descriptions.

`RemoveTeamMemberJobTitle` drops `team_members.job_title`. The directory displays the linked agent name instead. Downgrading restores the column with empty values; previously stored titles cannot be recovered without a backup.



`ReplaceAgentRolesWithDepartmentRoles` retires the eight historical agent role IDs and assigns Product Manager = 8, UX/UI Designer = 9, Software Engineer = 10, QA Engineer = 11, DevOps Engineer = 12, and Security Analyst = 13. Existing Architect/Coder agents become Software Engineer; QA becomes QA Engineer; Reviewer becomes Security Analyst; Researcher/Docs/Planner become Product Manager; DevOps becomes DevOps Engineer. Agent identities, assignments and version history are retained. Review the mapping before running the migration against existing data. Consolidation is irreversible; back up before applying and restore the backup if rollback is required.

`RemoveAgentRoleCheckConstraint` removes the role-ID check constraint from the agents table. Role values remain validated by the domain on application writes. The migration does not modify existing agents; downgrading reinstates the six-role constraint and requires all stored roles to satisfy it.

`AddMcpServerIcon` adds `mcp_servers.icon` with the default `tool-mcp` for existing rows and inserts that omit it. Server registration stores configuration without discovering tools or saving credentials; profile actions manage credentials, connection testing and tool import separately.
