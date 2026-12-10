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

