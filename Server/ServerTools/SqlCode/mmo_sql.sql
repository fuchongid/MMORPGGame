-- 查看数据路径
SELECT @@datadir;

use mmo_db_account;
select * from mmo_db_account.account;


-- 插入一条数据
INSERT INTO account (Id, UserName, Pwd, YuanBao, LastServerId)
VALUES (3, 'HanMeimei', '123456', 10000, 3);

SELECT * FROM account where Id=2;

CALL Account_Register('test_player_01', '123456', @NewAccountId);
delete from account where Id > 5;
-- 删除最后一条
DELETE FROM account WHERE Id = (
    SELECT MAX(Id) FROM (
        SELECT Id FROM account
    ) AS temprole
);