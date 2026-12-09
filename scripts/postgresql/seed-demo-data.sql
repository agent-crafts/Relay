-- Synthetic demo data only. Run manually on a migrated development database.
-- No real Google identities, owner changes, or execution history.
BEGIN;

INSERT INTO users (id, google_subject, display_name, email, role, is_active, created_at_utc)
SELECT md5('relay-demo-user-' || n)::uuid, 'relay-demo-subject-' || n,
       names[n], 'demo.user' || n || '@example.com', CASE WHEN n IN (1, 6, 11) THEN 2 ELSE 1 END, true,
       now() - interval '5 months' + n * interval '2 days'
FROM generate_series(1,15) AS n
CROSS JOIN (SELECT ARRAY['Adam Morgan','Sarah Mitchell','Omar Hassan','Emma Wilson','Daniel Brooks','Lina Ahmed','James Carter','Sophia Clark','Youssef Ali','Olivia Parker','Noah Bennett','Maya Ibrahim','Lucas Reed','Nora Khaled','Ethan Cooper'] AS names) data
ON CONFLICT (id) DO UPDATE SET role = EXCLUDED.role WHERE users.google_subject = EXCLUDED.google_subject AND users.role <> 0;

INSERT INTO departments (id,name,is_active,created_at_utc)
SELECT md5('relay-demo-department-' || n)::uuid,name,true,
       now() - interval '5 months' + n * interval '1 day'
FROM (VALUES (1,'Demo - Software Engineering'),(2,'Demo - Quality Engineering'),(3,'Demo - Platform Engineering'),(4,'Demo - Architecture'),(5,'Demo - Product Engineering')) data(n,name)
ON CONFLICT DO NOTHING;

INSERT INTO projects (id,name,description,logo_url,is_active,created_at_utc,updated_at_utc)
SELECT md5('relay-demo-project-' || n)::uuid,name,description,NULL,true,
       now() - interval '5 months' + n * interval '15 days',now() - n * interval '2 days'
FROM (VALUES
(1,'Demo - AgentForge','AI agent orchestration and management platform.'),
(2,'Demo - Atlas','Distributed systems modernization.'),
(3,'Demo - Nexus','API gateway and integration platform.'),
(4,'Demo - Sentinel','Observability and security monitoring.'),
(5,'Demo - Pulse','Engineering productivity and analytics.'),
(6,'Demo - Horizon','AI-native software delivery platform.')
) data(n,name,description)
ON CONFLICT DO NOTHING;

INSERT INTO project_members (id,project_id,user_id,created_at_utc)
SELECT md5('relay-demo-membership-' || p.n || '-' || u.n)::uuid,p.id,u.id,
       greatest(p.created_at_utc,u.created_at_utc) + interval '1 day'
FROM (SELECT n,id,created_at_utc FROM generate_series(1,6) n JOIN projects ON id=md5('relay-demo-project-' || n)::uuid) p
CROSS JOIN (SELECT n,id,created_at_utc FROM generate_series(1,15) n JOIN users ON id=md5('relay-demo-user-' || n)::uuid AND google_subject='relay-demo-subject-' || n) u
WHERE mod(u.n+p.n,5) IN (0,1)
ON CONFLICT DO NOTHING;

-- AgentRole: Architect=0, Coder=1, Qa=2, Reviewer=3,
-- Researcher=4, Docs=5, DevOps=6, Planner=7. Active=0.
INSERT INTO agents (id,name,description,role,status,created_at_utc,updated_at_utc)
SELECT md5('relay-demo-agent-' || n)::uuid,'Demo - ' || name,description,role,0,
       now() - interval '5 months' + n * interval '3 days',now() - n * interval '1 day'
FROM (VALUES
(1,'Engineering Planner','Engineering planning and task decomposition.',7),
(2,'Backend Engineer','Backend implementation and API development.',1),
(3,'Code Reviewer','Code quality and maintainability reviews.',3),
(4,'Test Engineer','Automated testing and regression analysis.',2),
(5,'Solution Architect','Architecture design and technical decisions.',0),
(6,'DevOps Engineer','CI/CD and deployment workflows.',6),
(7,'Security Analyst','Security analysis and risk assessment.',3),
(8,'Technical Writer','Engineering documentation.',5),
(9,'Database Engineer','Database design and query optimization.',1),
(10,'API Engineer','API contracts and integration.',1),
(11,'Performance Analyst','Performance and scalability analysis.',4),
(12,'Integration Tester','Integration and contract testing.',2),
(13,'Cloud Architect','Cloud infrastructure architecture.',0),
(14,'Release Engineer','Release management and delivery.',6),
(15,'Dependency Auditor','Dependency and vulnerability reviews.',3),
(16,'Knowledge Assistant','Engineering knowledge management.',4),
(17,'Sprint Planner','Sprint planning and prioritization.',7),
(18,'Refactoring Engineer','Code modernization and refactoring.',1),
(19,'Quality Reviewer','Engineering quality assessment.',3),
(20,'Reliability Engineer','Reliability and operational readiness.',6)
) data(n,name,description,role)
ON CONFLICT DO NOTHING;

-- Version history: archived, active, draft. Model is a demo placeholder;
-- configure a supported runtime model before executing these agents.
INSERT INTO agent_versions (id,agent_id,version_number,instructions,model,temperature,status,created_at_utc,updated_at_utc,activated_at_utc)
SELECT md5('relay-demo-version-' || a.n || '-' || v.n)::uuid,a.id,v.n,
       concat('You are ',a.name,'. ',a.description,' Provide clear, actionable and verifiable results.'),
       'gpt-4.1-mini',0.20,CASE v.n WHEN 1 THEN 2 WHEN 2 THEN 1 ELSE 0 END,
       a.created_at_utc + (v.n-1)*interval '20 days',
       a.created_at_utc + v.n*interval '20 days',
       CASE WHEN v.n IN (1,2) THEN a.created_at_utc+(v.n-1)*interval '20 days'+interval '2 days' END
FROM (SELECT n,id,name,description,created_at_utc FROM generate_series(1,20) n JOIN agents ON id=md5('relay-demo-agent-' || n)::uuid) a
CROSS JOIN generate_series(1,3) v(n)
ON CONFLICT DO NOTHING;

-- Offline status: no simulated live activity.
INSERT INTO team_members (id,name,icon,job_title,description,additional_instructions,project_id,agent_id,department_id,reports_to_id,status,is_active,created_at_utc)
SELECT md5('relay-demo-team-member-' || n)::uuid,replace(a.name,'Demo - ',''),'avatar-' || lpad((mod(n-1,24)+1)::text,2,'0'),
       replace(a.name,'Demo - ',''),a.description,'Follow the assigned engineering responsibilities.',
       p.id,a.id,d.id,NULL,0,true,greatest(a.created_at_utc,d.created_at_utc)+interval '1 day'
FROM generate_series(1,20) n
JOIN projects p ON p.id=md5('relay-demo-project-' || (mod(n-1,6)+1))::uuid
JOIN agents a ON a.id=md5('relay-demo-agent-' || n)::uuid
JOIN departments d ON d.id=md5('relay-demo-department-' || (mod(n-1,5)+1))::uuid
ON CONFLICT (id) DO UPDATE SET project_id = COALESCE(team_members.project_id, EXCLUDED.project_id),
    icon = CASE WHEN team_members.icon = 'agent-coder' THEN EXCLUDED.icon ELSE team_members.icon END
WHERE team_members.project_id IS NULL OR team_members.icon = 'agent-coder';

-- Native tool catalog: Active=0, Native=0. Preserve existing catalog settings.
INSERT INTO tools (id, name, display_name, description, type, status, created_at_utc, input_schema)
VALUES ('e5c726a3-83df-49f0-82c1-fd2f97a1b501', 'list_engineering_agents',
        'List Engineering Agents',
        'Lists configured Relay agents with their IDs, names, roles, descriptions and configuration status. Does not indicate duty or workload availability.',
        0, 0, CURRENT_TIMESTAMP, '{"type":"object","properties":{}}'::jsonb)
ON CONFLICT DO NOTHING;

-- Populate the known parameterless native tool snapshot without changing permissions or status.
UPDATE tools SET input_schema = '{"type":"object","properties":{}}'::jsonb
WHERE name = 'list_engineering_agents' AND type = 0 AND deleted_at_utc IS NULL AND input_schema IS NULL;

-- Assign only synthetic demo architects; never grant access to real agents.
INSERT INTO agent_tools (id, agent_id, tool_id, created_at_utc)
SELECT md5('relay-demo-agent-tool-' || a.id::text || '-' || t.id::text)::uuid,
       a.id, t.id, CURRENT_TIMESTAMP
FROM (VALUES (5), (13)) demo(n)
JOIN agents a ON a.id = md5('relay-demo-agent-' || demo.n)::uuid
JOIN tools t ON t.name = 'list_engineering_agents' AND t.type = 0
WHERE a.role = 0 AND a.deleted_at_utc IS NULL AND t.deleted_at_utc IS NULL
ON CONFLICT DO NOTHING;

-- User-role permissions remain explicit; no automatic grants.

COMMIT;
