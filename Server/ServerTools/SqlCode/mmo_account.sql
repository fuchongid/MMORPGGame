use mmo_db_account;

select * from mmo_db_account.account;

select * from mmo_db_account.account where Id > 0 and UserName = 'fc4';

delete from mmo_db_account.account where Id > 10;

truncate table mmo_db_account.account;

select * from mmo_db_account.game_server;

delete from mmo_db_account.account;





select * from mmo_db_account.game_server;
truncate table mmo_db_account.game_server;
delete from mmo_db_account.game_server where Id > 0;