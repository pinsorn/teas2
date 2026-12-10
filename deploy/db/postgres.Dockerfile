# Postgres for the Coolify test stack (deploy/compose.coolify.yml). Build context = the repo root.
# On the FIRST start of an empty volume the image's entrypoint runs /docker-entrypoint-initdb.d in name order, as the superuser:
#   10-roles.sql = deploy/db/bootstrap-roles.sql (teas_migrator / teas_app, passwords from TEAS_MIGRATOR_PW / TEAS_APP_PW in the environment),
#   20-db.sql    = the database, owned by teas_migrator (deploy/README.md section 2).
# The `seed` service of the same stack runs /seed/seed-staging.sql after the migrator.
FROM postgres:18
COPY deploy/db/bootstrap-roles.sql /docker-entrypoint-initdb.d/10-roles.sql
RUN echo 'CREATE DATABASE teas OWNER teas_migrator;' > /docker-entrypoint-initdb.d/20-db.sql
COPY deploy/db/seed-staging.sql /seed/seed-staging.sql
