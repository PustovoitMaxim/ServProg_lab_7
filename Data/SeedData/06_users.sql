-- 06_users.sql
DROP TABLE IF EXISTS video_games.users CASCADE;

CREATE TABLE video_games.users (
  id SERIAL PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  password VARCHAR(255) NOT NULL,
  role VARCHAR(20) NOT NULL DEFAULT 'User'
);

-- Добавляем admin пользователя (пароль: admin123)
INSERT INTO video_games.users (username, password, role) VALUES
('admin', 'admin123', 'Admin');