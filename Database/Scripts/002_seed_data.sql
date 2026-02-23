-- 002_seed_data.sql
-- Insere dados iniciais

INSERT INTO Role (Id, Name)
VALUES
  (gen_random_uuid(), 'Admin')
ON CONFLICT (Id) DO NOTHING;

-- Cria um usuário de exemplo (senha deve ser armazenada com hash na prática)
INSERT INTO Users (Id, Username, PasswordHash, RoleId)
SELECT gen_random_uuid(), 'admin', 'changeme', r.Id
FROM Role r
WHERE r.Name = 'Admin'
ON CONFLICT (Username) DO NOTHING;
