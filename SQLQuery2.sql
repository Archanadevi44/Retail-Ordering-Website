INSERT INTO Users (Name, Email, PasswordHash, Role, CreatedAt)
VALUES (
    'Deepika',
    'deepika@test.com',
    'hash123',
    'User',
    GETDATE()
);