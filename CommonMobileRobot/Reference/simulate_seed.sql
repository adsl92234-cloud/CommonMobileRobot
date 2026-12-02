-- 本地模擬用：先確認程式已啟動過一次 (MrmpDb.EnsureTables 會建表)
CREATE DATABASE IF NOT EXISTS amldb_amrcart;
USE amldb_amrcart;

REPLACE INTO mr_station (station_id,name,type,map_name,e84_1_id,e84_1_ch,e84_2_id,e84_2_ch,e84_enable,ur_stage,`enable`) VALUES
('ST_A','Station A','WORK_STATION','ST_A','111111',128,'222222',134,1,'TOOL',1),
('ST_B','Station B','WORK_STATION','ST_B','111111',128,'222222',134,1,'TOOL',1);

state,plan_json,create_time)
VALUES ('SIM_M001','SIM_J001','TRANSFER','Pending',NULL,NOW());

INSERT INTO mr_step (mission_id,seq,station_id,action_id,carrier_id,mrmp_action,action_param,state) VALUES
('SIM_M001',1,'ST_A','STATION_ACQUIRE','CARRIER01',NULL,NULL,'Wait'),
('SIM_M001',2,'ST_B','STATION_DEPOSIT','CARRIER01',NULL,NULL,'Wait');

-- 查看結果
SELECT mission_id,state,error FROM mr_mission;
SELECT seq,station_id,action_id,state FROM mr_step WHERE mission_id='SIM_M001';
