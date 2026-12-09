USE game_asm1_demo;

-- 1. Danh sach bang
SHOW TABLES;

-- 2. Cau truc bang
DESCRIBE Accounts;
DESCRIBE Characters;

-- 3. Tai khoan
SELECT Id, Username, CreatedAt
FROM Accounts
ORDER BY Id;

-- 4. Nhan vat
SELECT Id, Name, Class, Level, Hp, AccountId
FROM Characters
ORDER BY Id;

-- 5. Nhan vat theo chu so huu
SELECT a.Id AS AccountId, a.Username, c.Id AS CharacterId, c.Name, c.Class, c.Level, c.Hp
FROM Characters c
INNER JOIN Accounts a ON a.Id = c.AccountId
ORDER BY a.Username, c.Id;

-- 6. So luong
SELECT (SELECT COUNT(*) FROM Accounts) AS Accounts,
       (SELECT COUNT(*) FROM Characters) AS Characters;

-- 7. Kiem tra mat khau da bam (phai bat dau bang AQAAAA)
SELECT Id, Username, LEFT(PasswordHash, 12) AS HashPrefix
FROM Accounts
ORDER BY Id;

-- 8. Kiem tra mot tai khoan cu the (thay ten vao day)
-- SELECT c.Id, c.Name, c.Class, c.Level, c.Hp, a.Username
-- FROM Characters c INNER JOIN Accounts a ON a.Id = c.AccountId
-- WHERE a.Username = 'sinhvien01';

-- 9. XOA DU LIEU TEST (bo comment de chay - KHONG PHUC HOI)
-- DELETE FROM Characters WHERE Name IN ('a111','a112','a113','Hiep Si Rong','Other Player','A Sword','A Gun','B Wisp','Lab Excalibur','Lab Mesa','Lab Wisp','Shot Excalibur','Shot Mesa','Shot Wisp');
-- DELETE FROM Accounts WHERE Username LIKE 'sv01_%' OR Username LIKE 'sv02_%' OR Username LIKE 'smoke_%' OR Username LIKE 'lab_%' OR Username LIKE 'labshot_%' OR Username LIKE 'swA%' OR Username LIKE 'swB%' OR Username IN ('a111','a112','a113','a123','a113');
