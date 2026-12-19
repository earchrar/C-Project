-- ============================================================
-- Fitness Tracker Database  (Passwords stored as SHA-256 hash)
-- ============================================================

CREATE DATABASE fitness_tracker_db
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE fitness_tracker_db;

-- ------------------------------------------------------------
-- 1) users  (Login / Register)
--    password = SHA-256 hash (hex ၆၄ လုံး)
-- ------------------------------------------------------------
CREATE TABLE users
(
    userid    INT           NOT NULL AUTO_INCREMENT,
    username  VARCHAR(50)   NOT NULL,
    email     VARCHAR(100)  NOT NULL,
    password  CHAR(64)      NOT NULL,
    phone     VARCHAR(20)   NULL,
    address   TEXT          NULL,
    gender    VARCHAR(10)   NULL,
    PRIMARY KEY (userid),
    UNIQUE KEY uq_users_username (username)
) ENGINE = InnoDB;

-- ------------------------------------------------------------
-- 2) calorie_goals  (user တစ်ယောက်ကို goal တစ်ခုတည်း)
--    user_id က PRIMARY KEY မို့ ON DUPLICATE KEY UPDATE အလုပ်လုပ်မယ်
-- ------------------------------------------------------------
CREATE TABLE calorie_goals
(
    user_id          INT        NOT NULL,
    target_kcal      INT        NOT NULL,
    weekly_sessions  INT        NOT NULL DEFAULT 1,
    focus_index      INT        NOT NULL DEFAULT 0,
    updated_at       TIMESTAMP  NOT NULL DEFAULT CURRENT_TIMESTAMP
                                ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (user_id),
    CONSTRAINT fk_goal_user
        FOREIGN KEY (user_id) REFERENCES users (userid)
        ON DELETE CASCADE
) ENGINE = InnoDB;

-- ------------------------------------------------------------
-- 3) activities  (activity Save တိုင်း row တစ်ကြောင်း)
-- ------------------------------------------------------------
CREATE TABLE activities
(
    activity_id       INT           NOT NULL AUTO_INCREMENT,
    user_id           INT           NOT NULL,
    activity_type     VARCHAR(30)   NOT NULL,   -- Walking / Swimming / Cycling / Jumping / Yoga / Badminton
    duration_minutes  INT           NULL,
    calburned         DECIMAL(8,2)  NOT NULL DEFAULT 0,
    activity_date     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (activity_id),
    INDEX idx_activities_user_date (user_id, activity_date),
    CONSTRAINT fk_act_user
        FOREIGN KEY (user_id) REFERENCES users (userid)
        ON DELETE CASCADE
) ENGINE = InnoDB;

-- ------------------------------------------------------------
-- 4) Testing data
--    Login မှာ ရိုက်ရမယ့် password က မူလအတိုင်း (ဥပမာ Htethtet@#02)
--    DB ထဲမှာတော့ SHA-256 hash အဖြစ် သိမ်းမယ်
-- ------------------------------------------------------------
INSERT INTO users (username, email, password, phone, address, gender) VALUES
('HtetHtet001',   'htethtet001@gmail.com',   SHA2('Htethtet@#02', 256),  '09773458120', 'No. 12, Insein Road, Hlaing Township, Yangon', 'Male'),
('ThiriWin002',   'thiriwin002@gmail.com',   SHA2('Thiriwin@#03', 256),  '09421907356', 'No. 78, 26th Street, Chanayethazan Township, Mandalay', 'Female'),
('MinKhant003',   'minkhant003@gmail.com',   SHA2('Minkhant@#04', 256),  '09250483917', 'No. 5, Bogyoke Road, Bahan Township, Yangon', 'Male'),
('SuMyatNoe004',  'sumyatnoe004@gmail.com',  SHA2('Sumyatnoe@05', 256),  '09795612384', 'No. 233, Strand Road, Botahtaung Township, Yangon', 'Female'),
('ZawLinHtet005', 'zawlinhtet005@gmail.com', SHA2('Zawlin@#$006', 256),  '09964037251', 'No. 19, Mahar Bandula Road, Kyauktada Township, Yangon', 'Male'),
('NayChiLin006',  'naychilin006@gmail.com',  SHA2('Naychi@#$007', 256),  '09402687139', 'No. 61, Anawrahta Road, Sanchaung Township, Yangon', 'Female'),
('PhyoPhyo007',   'phyophyo007@gmail.com',   SHA2('Phyophyo@#08', 256),  '09785319402', 'No. 8, Yadanabon Street, Aungmyaythazan Township, Mandalay', 'Female'),
('KhinMyo008',    'khinmyo008@gmail.com',    SHA2('Khinmyo@#$09', 256),  '09259874163', 'No. 102, Lanmadaw Street, Latha Township, Yangon', 'Female'),
('WaiYanAung009', 'waiyanaung009@gmail.com', SHA2('Waiyan@#$010', 256),  '09768120945', 'No. 37, Thiri Mingalar Road, Zabuthiri Township, Naypyitaw', 'Male'),
('EiEiMon010',    'eieimon010@gmail.com',    SHA2('Eieimon@#$11', 256),  '09450736281', 'No. 90, Thanlyin-Kyauktan Road, Thanlyin Township, Yangon', 'Female');

-- HtetHtet001 အတွက် goal နဲ့ activity နမူနာ
INSERT INTO calorie_goals (user_id, target_kcal)
    SELECT userid, 500 FROM users WHERE username = 'HtetHtet001'
    ON DUPLICATE KEY UPDATE target_kcal = 500;

INSERT INTO activities (user_id, activity_type, duration_minutes, calburned)
    SELECT userid, 'Walking', 30, 120 FROM users WHERE username = 'HtetHtet001';

-- Dashboard ပြန်ဖွင့်ရင် Burned Today = 120 kcal၊ Progress = 24%

-- စစ်ကြည့်ရန် (password column က ၆၄ လုံး hash ဖြစ်ရမယ်)
SELECT userid, username, password, CHAR_LENGTH(password) AS pw_length FROM users;


-- Warning 
-- ပြန်ဆောက်မယ် (data အားလုံး ပျက်မယ်)
DROP DATABASE IF EXISTS fitness_tracker_db;

------------------------------------------------------------

