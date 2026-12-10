-- Test / staging stack only (the `seed` service of deploy/compose.coolify.yml, after the migrator): gives the bootstrap admin two companies to be
-- admin of, because SP3 has no company-creation route yet (the onboarding wizard is SP4) and bootstrap-admin creates a user with no membership.
-- Model: deploy/db/seed-ci.sql (runbook section 6). Runs as the Postgres SUPERUSER (bypasses RLS, so no tenant scope is needed).
-- Idempotent: it runs on every deploy; a company or a membership that already exists is left alone. Never run it against production.
--   psql -h postgres -U postgres -d teas -v ON_ERROR_STOP=1 -v email=<admin email> -f seed-staging.sql
\set ON_ERROR_STOP on
\encoding UTF8

BEGIN;
INSERT INTO teas.companies (id, name)
  SELECT gen_random_uuid(), v.name FROM (VALUES ('บริษัท ทดสอบ เอ จำกัด'), ('บริษัท ทดสอบ บี จำกัด')) AS v(name)
  WHERE NOT EXISTS (SELECT 1 FROM teas.companies c WHERE c.name = v.name);
INSERT INTO teas.company_members (company_id, user_id, email, name, role_id)
  SELECT c.id, u.id, u.email, u.display_name, 'admin' FROM teas.companies c CROSS JOIN teas.users u
  WHERE u.email = :'email' AND c.name IN ('บริษัท ทดสอบ เอ จำกัด', 'บริษัท ทดสอบ บี จำกัด')
    AND NOT EXISTS (SELECT 1 FROM teas.company_members m WHERE m.company_id = c.id AND m.user_id = u.id);
COMMIT;

-- a row count in the log, not an exit code: 2 once the admin exists
SELECT count(DISTINCT m.company_id) AS admin_companies FROM teas.company_members m JOIN teas.users u ON u.id = m.user_id WHERE u.email = :'email';
