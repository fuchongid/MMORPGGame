DELIMITER $$
CREATE PROCEDURE `game_server_Add`(
    IN p_Id int,
    IN p_Status int,
    IN p_RunStatus tinyint,
    IN p_IsCommand tinyint,
    IN p_IsNew tinyint,
    IN p_Name varchar(10),
    IN p_Ip varchar(20),
    IN p_Port int,
    IN p_CreateTime datetime,
    IN p_UpdateTime datetime
)
BEGIN
    INSERT INTO `game_server` (
        `Id`,
        `Status`,
        `RunStatus`,
        `IsCommand`,
        `IsNew`,
        `Name`,
        `Ip`,
        `Port`,
        `CreateTime`,
        `UpdateTime`
    )
    VALUES (
        p_Id,
        p_Status,
        p_RunStatus,
        p_IsCommand,
        p_IsNew,
        p_Name,
        p_Ip,
        p_Port,
        p_CreateTime,
        p_UpdateTime
    );
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `game_server_Update`(
    IN p_Id int,
    IN p_Status int,
    IN p_RunStatus tinyint,
    IN p_IsCommand tinyint,
    IN p_IsNew tinyint,
    IN p_Name varchar(10),
    IN p_Ip varchar(20),
    IN p_Port int,
    IN p_CreateTime datetime,
    IN p_UpdateTime datetime
)
BEGIN
    UPDATE `game_server`
    SET `Status` = p_Status,
        `RunStatus` = p_RunStatus,
        `IsCommand` = p_IsCommand,
        `IsNew` = p_IsNew,
        `Name` = p_Name,
        `Ip` = p_Ip,
        `Port` = p_Port,
        `CreateTime` = p_CreateTime,
        `UpdateTime` = p_UpdateTime
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `game_server_UpdateFields`(
    IN p_Id int,
    IN p_UpdateStatus BOOLEAN,
    IN p_Status int,
    IN p_UpdateRunStatus BOOLEAN,
    IN p_RunStatus tinyint,
    IN p_UpdateIsCommand BOOLEAN,
    IN p_IsCommand tinyint,
    IN p_UpdateIsNew BOOLEAN,
    IN p_IsNew tinyint,
    IN p_UpdateName BOOLEAN,
    IN p_Name varchar(10),
    IN p_UpdateIp BOOLEAN,
    IN p_Ip varchar(20),
    IN p_UpdatePort BOOLEAN,
    IN p_Port int,
    IN p_UpdateCreateTime BOOLEAN,
    IN p_CreateTime datetime,
    IN p_UpdateUpdateTime BOOLEAN,
    IN p_UpdateTime datetime
)
BEGIN
    UPDATE `game_server`
    SET `Status` = IF(p_UpdateStatus, p_Status, `Status`),
        `RunStatus` = IF(p_UpdateRunStatus, p_RunStatus, `RunStatus`),
        `IsCommand` = IF(p_UpdateIsCommand, p_IsCommand, `IsCommand`),
        `IsNew` = IF(p_UpdateIsNew, p_IsNew, `IsNew`),
        `Name` = IF(p_UpdateName, p_Name, `Name`),
        `Ip` = IF(p_UpdateIp, p_Ip, `Ip`),
        `Port` = IF(p_UpdatePort, p_Port, `Port`),
        `CreateTime` = IF(p_UpdateCreateTime, p_CreateTime, `CreateTime`),
        `UpdateTime` = IF(p_UpdateUpdateTime, p_UpdateTime, `UpdateTime`)
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `game_server_Delete`(
    IN p_Id int
)
BEGIN
    DELETE FROM `game_server`
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `game_server_GetEntity`(
    IN p_Id int
)
BEGIN
    SELECT *
    FROM `game_server`
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

