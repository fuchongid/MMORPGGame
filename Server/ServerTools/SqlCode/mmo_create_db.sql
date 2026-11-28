-- 1. 创建数据库（如果不存在）
CREATE DATABASE IF NOT EXISTS mmo_db_account_test1
  DEFAULT CHARACTER SET utf8mb4
  DEFAULT COLLATE utf8mb4_general_ci;

-- 2. 使用该数据库
USE mmo_db_account_test1;

-- 3. 创建 account 表
CREATE TABLE IF NOT EXISTS account (
    Id           INT           NOT NULL AUTO_INCREMENT COMMENT '主键ID',
    UserName     VARCHAR(64)   NOT NULL                COMMENT '用户名',
    Pwd          VARCHAR(128)  NOT NULL                COMMENT '密码',
    YuanBao      INT           NOT NULL DEFAULT 0      COMMENT '元宝数量',
    LastServerId INT           NOT NULL DEFAULT 0      COMMENT '最后登录服务器ID',
    CreateTime   TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP COMMENT '创建时间，自动填充',
    UpdateTime   TIMESTAMP     NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP COMMENT '更新时间，插入/更新时自动填充',
    PRIMARY KEY (Id),
    UNIQUE KEY uk_UserName (UserName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='账号表';

-- 4. 插入一条数据
-- CreateTime 和 UpdateTime 均有默认值，无需在 INSERT 中写，MySQL 自动填当前时间
INSERT INTO account (Id, UserName, Pwd, YuanBao, LastServerId)
VALUES (1, 'Jacky', '123456', 100, 1);

-- 5. 查看创建的第一个账号表
select * from mmo_db_account_test1.account