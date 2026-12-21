DELIMITER $$
CREATE PROCEDURE `account_Add`(
    IN p_Status int,
    IN p_UserName varchar(50),
    IN p_Pwd varchar(32),
    IN p_Mobile varchar(11),
    IN p_Mail varchar(200),
    IN p_Money int,
    IN p_ChannelId int,
    IN p_LastServerId int,
    IN p_LastServerName varchar(20),
    IN p_LastLoginTime datetime,
    IN p_LastLoginRoleId int,
    IN p_LastLoginRoleNickName varchar(20),
    IN p_LastLoginRoleJobId int,
    IN p_CreateTime datetime,
    IN p_UpdateTime datetime,
    OUT p_Id int
)
BEGIN
    INSERT INTO `account` (
        `Status`,
        `UserName`,
        `Pwd`,
        `Mobile`,
        `Mail`,
        `Money`,
        `ChannelId`,
        `LastServerId`,
        `LastServerName`,
        `LastLoginTime`,
        `LastLoginRoleId`,
        `LastLoginRoleNickName`,
        `LastLoginRoleJobId`,
        `CreateTime`,
        `UpdateTime`
    )
    VALUES (
        p_Status,
        p_UserName,
        p_Pwd,
        p_Mobile,
        p_Mail,
        p_Money,
        p_ChannelId,
        p_LastServerId,
        p_LastServerName,
        p_LastLoginTime,
        p_LastLoginRoleId,
        p_LastLoginRoleNickName,
        p_LastLoginRoleJobId,
        p_CreateTime,
        p_UpdateTime
    );
    SET p_Id = LAST_INSERT_ID();
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `account_Update`(
    IN p_Id int,
    IN p_Status int,
    IN p_UserName varchar(50),
    IN p_Pwd varchar(32),
    IN p_Mobile varchar(11),
    IN p_Mail varchar(200),
    IN p_Money int,
    IN p_ChannelId int,
    IN p_LastServerId int,
    IN p_LastServerName varchar(20),
    IN p_LastLoginTime datetime,
    IN p_LastLoginRoleId int,
    IN p_LastLoginRoleNickName varchar(20),
    IN p_LastLoginRoleJobId int,
    IN p_CreateTime datetime,
    IN p_UpdateTime datetime
)
BEGIN
    UPDATE `account`
    SET `Status` = p_Status,
        `UserName` = p_UserName,
        `Pwd` = p_Pwd,
        `Mobile` = p_Mobile,
        `Mail` = p_Mail,
        `Money` = p_Money,
        `ChannelId` = p_ChannelId,
        `LastServerId` = p_LastServerId,
        `LastServerName` = p_LastServerName,
        `LastLoginTime` = p_LastLoginTime,
        `LastLoginRoleId` = p_LastLoginRoleId,
        `LastLoginRoleNickName` = p_LastLoginRoleNickName,
        `LastLoginRoleJobId` = p_LastLoginRoleJobId,
        `CreateTime` = p_CreateTime,
        `UpdateTime` = p_UpdateTime
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `account_UpdateFields`(
    IN p_Id int,
    IN p_UpdateStatus BOOLEAN,
    IN p_Status int,
    IN p_UpdateUserName BOOLEAN,
    IN p_UserName varchar(50),
    IN p_UpdatePwd BOOLEAN,
    IN p_Pwd varchar(32),
    IN p_UpdateMobile BOOLEAN,
    IN p_Mobile varchar(11),
    IN p_UpdateMail BOOLEAN,
    IN p_Mail varchar(200),
    IN p_UpdateMoney BOOLEAN,
    IN p_Money int,
    IN p_UpdateChannelId BOOLEAN,
    IN p_ChannelId int,
    IN p_UpdateLastServerId BOOLEAN,
    IN p_LastServerId int,
    IN p_UpdateLastServerName BOOLEAN,
    IN p_LastServerName varchar(20),
    IN p_UpdateLastLoginTime BOOLEAN,
    IN p_LastLoginTime datetime,
    IN p_UpdateLastLoginRoleId BOOLEAN,
    IN p_LastLoginRoleId int,
    IN p_UpdateLastLoginRoleNickName BOOLEAN,
    IN p_LastLoginRoleNickName varchar(20),
    IN p_UpdateLastLoginRoleJobId BOOLEAN,
    IN p_LastLoginRoleJobId int,
    IN p_UpdateCreateTime BOOLEAN,
    IN p_CreateTime datetime,
    IN p_UpdateUpdateTime BOOLEAN,
    IN p_UpdateTime datetime
)
BEGIN
    UPDATE `account`
    SET `Status` = IF(p_UpdateStatus, p_Status, `Status`),
        `UserName` = IF(p_UpdateUserName, p_UserName, `UserName`),
        `Pwd` = IF(p_UpdatePwd, p_Pwd, `Pwd`),
        `Mobile` = IF(p_UpdateMobile, p_Mobile, `Mobile`),
        `Mail` = IF(p_UpdateMail, p_Mail, `Mail`),
        `Money` = IF(p_UpdateMoney, p_Money, `Money`),
        `ChannelId` = IF(p_UpdateChannelId, p_ChannelId, `ChannelId`),
        `LastServerId` = IF(p_UpdateLastServerId, p_LastServerId, `LastServerId`),
        `LastServerName` = IF(p_UpdateLastServerName, p_LastServerName, `LastServerName`),
        `LastLoginTime` = IF(p_UpdateLastLoginTime, p_LastLoginTime, `LastLoginTime`),
        `LastLoginRoleId` = IF(p_UpdateLastLoginRoleId, p_LastLoginRoleId, `LastLoginRoleId`),
        `LastLoginRoleNickName` = IF(p_UpdateLastLoginRoleNickName, p_LastLoginRoleNickName, `LastLoginRoleNickName`),
        `LastLoginRoleJobId` = IF(p_UpdateLastLoginRoleJobId, p_LastLoginRoleJobId, `LastLoginRoleJobId`),
        `CreateTime` = IF(p_UpdateCreateTime, p_CreateTime, `CreateTime`),
        `UpdateTime` = IF(p_UpdateUpdateTime, p_UpdateTime, `UpdateTime`)
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `account_Delete`(
    IN p_Id int
)
BEGIN
    DELETE FROM `account`
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `account_GetEntity`(
    IN p_Id int
)
BEGIN
    SELECT *
    FROM `account`
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

