DELIMITER $$
CREATE PROCEDURE `role_Add`(
    IN p_Id int,
    IN p_Status tinyint,
    IN p_NickName varchar(50),
    IN p_JobId int,
    IN p_CreateTime datetime,
    IN p_UpdateTime datetime
)
BEGIN
    INSERT INTO `role` (
        `Id`,
        `Status`,
        `NickName`,
        `JobId`,
        `CreateTime`,
        `UpdateTime`
    )
    VALUES (
        p_Id,
        p_Status,
        p_NickName,
        p_JobId,
        p_CreateTime,
        p_UpdateTime
    );
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `role_Update`(
    IN p_Id int,
    IN p_Status tinyint,
    IN p_NickName varchar(50),
    IN p_JobId int,
    IN p_CreateTime datetime,
    IN p_UpdateTime datetime
)
BEGIN
    UPDATE `role`
    SET `Status` = p_Status,
        `NickName` = p_NickName,
        `JobId` = p_JobId,
        `CreateTime` = p_CreateTime,
        `UpdateTime` = p_UpdateTime
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `role_UpdateFields`(
    IN p_Id int,
    IN p_UpdateStatus BOOLEAN,
    IN p_Status tinyint,
    IN p_UpdateNickName BOOLEAN,
    IN p_NickName varchar(50),
    IN p_UpdateJobId BOOLEAN,
    IN p_JobId int,
    IN p_UpdateCreateTime BOOLEAN,
    IN p_CreateTime datetime,
    IN p_UpdateUpdateTime BOOLEAN,
    IN p_UpdateTime datetime
)
BEGIN
    UPDATE `role`
    SET `Status` = IF(p_UpdateStatus, p_Status, `Status`),
        `NickName` = IF(p_UpdateNickName, p_NickName, `NickName`),
        `JobId` = IF(p_UpdateJobId, p_JobId, `JobId`),
        `CreateTime` = IF(p_UpdateCreateTime, p_CreateTime, `CreateTime`),
        `UpdateTime` = IF(p_UpdateUpdateTime, p_UpdateTime, `UpdateTime`)
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `role_Delete`(
    IN p_Id int
)
BEGIN
    DELETE FROM `role`
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

DELIMITER $$
CREATE PROCEDURE `role_GetEntity`(
    IN p_Id int
)
BEGIN
    SELECT *
    FROM `role`
    WHERE `Id` = p_Id;
END$$
DELIMITER ;

