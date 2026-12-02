-- phpMyAdmin SQL Dump
-- version 2.10.3
-- http://www.phpmyadmin.net
-- 
-- 主機: localhost
-- 建立日期: Nov 29, 2026, 07:32 AM
-- 伺服器版本: 5.0.51
-- PHP 版本: 5.2.6

SET SQL_MODE="NO_AUTO_VALUE_ON_ZERO";

-- 
-- 資料庫: `amldb_amrcart`
-- 

-- --------------------------------------------------------

-- 
-- 資料表格式： `mr_station`
-- 只存放 WORK_STATION / CHARGE_STATION；INTERACTION_POINT、PASSNODE 由地圖 (station_info) 提供，不寫入此表
-- 舊版欄位 (e84_index / e84_station_no / ur_target / ur_slot / e84_stn) 會在程式啟動時由 MrmpDb.EnsureTables 自動轉換
-- 
--   station_id  : 地圖站點 ID (= MRMP station_id)
--   name        : 自訂名稱 (預設沿用地圖名稱，之後新增點位以此為主要命名)
--   type        : WORK_STATION (取放站，執行 UR 取放；e84_enable=1 時另做 E84 交握) / CHARGE_STATION (充電站，到站會 Dock，不做 E84 / UR)
--   map_name    : 地圖站點名稱 (AGVMap 尋點用，空白沿用 station_id)
--   e84_1_id    : 站點 E84 #1 的 RS232 ID (E84RS232Config.ID)，須與 Setting.xml E84_1 一致；CHARGE_STATION 為 NULL
--   e84_1_ch    : 站點 E84 #1 的 RS232 CH (E84RS232Config.CH)，須與 Setting.xml E84_1 一致；CHARGE_STATION 為 NULL
--   e84_2_id    : 站點 E84 #2 的 RS232 ID，須與 Setting.xml E84_2 一致；CHARGE_STATION 為 NULL
--   e84_2_ch    : 站點 E84 #2 的 RS232 CH，須與 Setting.xml E84_2 一致；CHARGE_STATION 為 NULL
--                 (一個站點有兩顆 E84，取放時兩顆同時交握；id / ch 為 NULL 則沿用 Setting 目前值)
--   e84_enable  : 1 = 此站點需要 E84 交握 (兩顆同進同出，E84 #1 依 station_slot 以二進位輸出 STN_1~7)，0 = 不做 E84 只做 UR；CHARGE_STATION 固定為 0
--   ur_stage    : UR 取放對象 (UR_Robot.RobotStageType：STATION / TOOL / Tool1 / Buffer1)；CHARGE_STATION 為 NULL
--   enable      : 1 = 啟用，0 = 停用 (停用的站點不接受 MRMP 任務，也不會被選為充電站)
--   update_time : 資料異動時間，由資料庫自動更新
-- 

-- 注意：會先刪除舊的 mr_station 再重建 (舊結構的表無法直接寫入新欄位)，表內原有站點資料會被清除
DROP TABLE IF EXISTS `mr_station`;
CREATE TABLE `mr_station` (
  `station_id` varchar(64) NOT NULL,
  `name` varchar(64) default NULL,
  `type` varchar(32) NOT NULL default 'WORK_STATION',
  `map_name` varchar(64) default NULL,
  `e84_1_id` varchar(16) default NULL,
  `e84_1_ch` int(11) default NULL,
  `e84_2_id` varchar(16) default NULL,
  `e84_2_ch` int(11) default NULL,
  `e84_enable` tinyint(1) NOT NULL default '1',
  `ur_stage` varchar(16) default NULL,
  `enable` tinyint(4) NOT NULL default '1',
  `update_time` timestamp NOT NULL default CURRENT_TIMESTAMP on update CURRENT_TIMESTAMP,
  PRIMARY KEY  (`station_id`)
) ENGINE=MyISAM DEFAULT CHARSET=utf8;

-- 
-- 列出以下資料庫的數據： `mr_station` (e84_1 / e84_2 的 ID / CH 為 Setting.xml E84_1 / E84_2 的值)
-- 

-- 地圖 Building_B (GT MAP Cycle 1125)
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('LWDA77', 'LWDA77', 'WORK_STATION', 'LWDA77', '111111', 128, '222222', 134, 1, 'TOOL', 1);
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('LOHBM1', 'LOHBM1', 'WORK_STATION', 'LOHBM1', '111111', 128, '222222', 134, 1, 'STATION', 1);
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('dock_3', 'dock_3', 'CHARGE_STATION', 'dock_3', NULL, NULL, NULL, NULL, 0, NULL, 1);

-- 模擬用 (CoreControl.SimulateMission / simulate_seed.sql)
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('UUIDA', 'Station A', 'WORK_STATION', 'UUIDA', '111111', 128, '222222', 134, 1, 'TOOL', 1);
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('UUIDB', 'Station B', 'WORK_STATION', 'UUIDB', '111111', 128, '222222', 134, 1, 'TOOL', 1);
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('UUIDC', 'Station C', 'WORK_STATION', 'UUIDC', '111111', 128, '222222', 134, 1, 'TOOL', 1);
REPLACE INTO `mr_station` (`station_id`,`name`,`type`,`map_name`,`e84_1_id`,`e84_1_ch`,`e84_2_id`,`e84_2_ch`,`e84_enable`,`ur_stage`,`enable`) VALUES ('ST_B', 'Station B', 'WORK_STATION', 'ST_B', '111111', 128, '222222', 134, 1, 'TOOL', 1);
