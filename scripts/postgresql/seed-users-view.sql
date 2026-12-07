-- Development only. Run against the migrated Relay database in pgAdmin or psql.
-- Synthetic Google subjects: these rows cannot be used to sign in.
-- Relay.Domain.Enums.UserRole: Owner = 0, User = 1, ProjectManager = 2.
BEGIN;

WITH names AS (
    SELECT first_name, last_name,
           ((f.ord - 1) * 5 + l.ord)::integer AS n
    FROM unnest(ARRAY['mira', 'Theo', 'Imani', 'Leo'])
         WITH ORDINALITY AS f(first_name, ord)
    CROSS JOIN unnest(ARRAY['Chen', 'Park', 'Cole', 'Silva', 'deVries'])
         WITH ORDINALITY AS l(last_name, ord)
)
INSERT INTO public.users
    (id, google_subject, email, display_name, role, is_active, created_at_utc)
SELECT gen_random_uuid(), 'relay-view-test:v1:' || n,
       lower(first_name || '.' || last_name) || '@example.test',
       first_name || ' ' || last_name,
       CASE WHEN n IN (1, 6) THEN 0 WHEN n IN (2, 7, 12) THEN 2 ELSE 1 END,
       n % 5 <> 0, CURRENT_TIMESTAMP
FROM names
ON CONFLICT (google_subject) DO NOTHING;

COMMIT;

-- Expected: 20 total, 2 active owners, 11 active users, 3 active project managers, 4 inactive users.
SELECT count(*) AS test_accounts,
       count(*) FILTER (WHERE role = 0 AND is_active) AS active_owners,
       count(*) FILTER (WHERE role = 1 AND is_active) AS active_users,
       count(*) FILTER (WHERE role = 2 AND is_active) AS active_project_managers,
       count(*) FILTER (WHERE role = 1 AND NOT is_active) AS inactive_users
FROM public.users
WHERE google_subject IN (SELECT 'relay-view-test:v1:' || n FROM generate_series(1, 20) AS n);

-- Optional cleanup: uncomment and run only when finished testing.
-- DELETE FROM public.users
-- WHERE google_subject IN (SELECT 'relay-view-test:v1:' || n FROM generate_series(1, 20) AS n);