-- 002_seed_data.sql
-- Insere dados iniciais

INSERT INTO Roles (Id, Name)
VALUES
  (gen_random_uuid(), 'Admin')
ON CONFLICT (Id) DO NOTHING;

-- Cria um usuário de exemplo (senha deve ser armazenada com hash na prática)
INSERT INTO Users (Id, Name, Email, PasswordHash, RoleId, IsActive)
SELECT gen_random_uuid(), 'admin', 'admin@example.com', '$2a$11$5hBNCNwPc0hi0wFzj4WNNebVRhowAqqXYhv.b8mlMfFCumIwNDZ5G', r.Id, true
FROM Roles r
WHERE r.Name = 'Admin'
ON CONFLICT (Email) DO NOTHING;