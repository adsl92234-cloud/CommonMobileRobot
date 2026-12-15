# 站點取放情境範例 (STATION_ACQUIRE / STATION_DEPOSIT)

> 用途：供上游 AP（MCS/派工系統）與 Robot 開發方參考，示範以站點層級細動作 `STATION_ACQUIRE`（夾取）與 `STATION_DEPOSIT`（放下）完成取放任務的 MQTT 訊息時間序。
> 依據：`mqttSpec.md`（MQTT 5.0, QoS 1）。本範例使用 Job/Run API（見 `docs/design.md` A 部分）下發。
> 與 `docs/TRANSFER_example.md` 的差別：TRANSFER 用「一個 action 完成整段搬運」；本範例把取、放拆成綁在 `type: "station"` step 底下的站點動作，由 plan 明確指定在哪一站夾取、哪一站放下。
> 座標慣例：pixel、原點左上、theta 逆時針 [0,360)（mqttSpec 5.9.1）。

### MRMP 記錄

依既有 `Setting/Form1/Logfolder` 日期目錄及保留規則寫檔。`MRMP_RobotLoc Log.txt` 專記 `report/robot/loc`，`MRMP_RobotBattery Log.txt` 專記 `report/robot/battery`，其餘命令、回覆、事件、狀態及診斷記錄寫入 `MRMP Log.txt`。日誌沿用既有時間／模組前綴，後面的內容是單行 JSON，並非整個檔案為 JSON 文件。

MQTT 記錄包含 `direction`、`topic`、`payload`、`user_properties`；送出記錄另含 `success`，收到的請求若指定回覆 topic 則含 `response_topic`。無效 JSON payload 以字串保留；診斷記錄使用 `message` 欄位。`success` 僅表示 MQTT 發送結果，不代表任務成功。

---

## 1. 新增 Action 定義

兩個 action 綁在 `type: "station"` 的 step 的 `action_list` 底下，`parameters` 帶 `carrier_id`：

| Action | 語意 | 綁定 | 對應 event |
| :--- | :--- | :--- | :--- |
| `STATION_ACQUIRE` | 在站點夾取 carrier（取貨） | station step 的 action_list | CARRIER_ACQUIRED → CARRIER_INSTALLED |
| `STATION_DEPOSIT` | 在站點放下 carrier（放貨） | station step 的 action_list | CARRIER_UNINSTALLED → CARRIER_DEPOSITED |

Action 定義（加入 mqttSpec 4.7.1 action_list 回應）：
```json
{
  "id": "STATION_ACQUIRE",
  "name": "Station Acquire Carrier",
  "description": "At the current station, grip/pick a carrier and mount it onto the robot buffer.",
  "parameters": [
    {"name": "carrier_id", "type": "String", "required": true, "description": "ID of the carrier to acquire."}
  ]
}
```
```json
{
  "id": "STATION_DEPOSIT",
  "name": "Station Deposit Carrier",
  "description": "At the current station, dismount a carrier from the robot buffer and drop it off.",
  "parameters": [
    {"name": "carrier_id", "type": "String", "required": true, "description": "ID of the carrier to deposit."}
  ]
}
```

---

## 2. 情境設定

| 項目 | 值 |
| :--- | :--- |
| 任務 | Robot 到 Station A 夾取 carrier，搬到 Station B 放下 |
| robot_id | `06bd4748-c983-11ef-80f9-43210b617fb8` |
| mission_id | `m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d` |
| job_id | `JOB-0003` |
| carrier_id | `CARRIER-0001` |
| acquire station | `UUIDA`（Station A，取貨） |
| deposit station | `UUIDB`（Station B，放貨） |
| fleet | standalone（直達 robot，非 fleet 路由） |
| originator | `MCS` |

### User Properties 共通規則
所有訊息的 User Properties（UTF-8 字串）至少需帶 `timestamp`（Unix ms）、`uuid`（每則唯一）、`robot_id`、`mission_id`（無任務時空字串）。

### location_id 慣例
- 站點事件（ROBOT_ARRIVED / DEPARTED / CARRIER_ACQUIRED / CARRIER_DEPOSITED）→ `location_id` = 站點 id。
- robot buffer 事件（CARRIER_INSTALLED / CARRIER_UNINSTALLED）→ `location_id` = `robot_buffer`。

---

## 3. 階段 0：Job 下發與受理

### 3.1 上游 AP → MRMP（Web API）
`POST /api/v1/mission/job/run`

```json
{
  "fab": "F18",
  "phase": "P6",
  "floor": "B2",
  "plan_name": "acquire_deposit_A_to_B",
  "originator": "MCS",
  "robot_id": "06bd4748-c983-11ef-80f9-43210b617fb8",
  "ai_dsp": "N",
  "priority": 0,
  "end_time": "2026-01-15T09:30:00Z",
  "report_url": "https://mcs-upstream/api/v1/report/job/JOB-0003",
  "report_pattern": [
    "mission/status",
    "robot/loc",
    "robot/battery",
    "mission/event"
  ],
  "plan_body": [
    {
      "type": "station",
      "station_id": "UUIDA",
      "action_list": [
        {
          "action_id": "STATION_ACQUIRE",
          "parameters": {
            "carrier_id": "CARRIER-0001"
          }
        }
      ]
    },
    {
      "type": "station",
      "station_id": "UUIDB",
      "action_list": [
        {
          "action_id": "STATION_DEPOSIT",
          "parameters": {
            "carrier_id": "CARRIER-0001"
          }
        }
      ]
    }
  ]
}
```

MRMP 回應（HTTP 201）：
```json
{
  "job_id": "JOB-0003",
  "robot_id": "06bd4748-c983-11ef-80f9-43210b617fb8",
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d"
}
```

### 3.2 MRMP → Robot（MQTT：MissionByPlan，mqttSpec 4.2.2）
- **Topic**：`mrmp/06bd4748-c983-11ef-80f9-43210b617fb8/remote_command/mission`
- **Response Topic（header）**：`mrmp/06bd4748-c983-11ef-80f9-43210b617fb8/resp/remote_command/mission/req-0003`
- **User Properties**：`timestamp="1789200000000"`, `uuid="msg-cmd-0003"`, `robot_id="06bd..."`, `mission_id="m-ad5c..."`

```json
{
  "command_type": "MissionByPlan",
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d",
  "mission_plan": [
    {
      "type": "station",
      "station_id": "UUIDA",
      "action_list": [
        {
          "action_id": "STATION_ACQUIRE",
          "parameters": {
            "carrier_id": "CARRIER-0001"
          }
        }
      ]
    },
    {
      "type": "station",
      "station_id": "UUIDB",
      "action_list": [
        {
          "action_id": "STATION_DEPOSIT",
          "parameters": {
            "carrier_id": "CARRIER-0001"
          }
        }
      ]
    }
  ]
}
```

### 3.3 Robot → MRMP（命令回應，mqttSpec 4.2.4）
- **Topic**：`mrmp/06bd.../resp/remote_command/mission/req-0003`
- **User Properties**：`timestamp="1789200000500"`, `uuid="msg-resp-0003"`

```json
{
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d",
  "command_type": "MissionByPlan",
  "return_code": 0,
  "description": "Mission accepted and queued for execution."
}
```

---

## 4. 時間序主線（Robot → MRMP 的 Report）

| # | T(s) | 類型 | 內容 | mqttSpec |
| :--: | :--: | :--- | :--- | :--- |
| 1 | 0 | Mission Status | PENDING | 4.5.4 |
| 2 | 1 | Battery | 88% DISCHARGING | 4.5.3 |
| 3 | 1 | Location | 出發點附近 | 4.5.2 |
| 4 | 2 | Mission Status | STARTED | 4.5.4 |
| 5 | 3 | Mission Status | EXECUTING（前往 Station A） | 4.5.4 |
| 6 | 3~20 | Location | 移動中，每 10s 回報 | 4.5.2 |
| 7 | 20 | Event | ROBOT_ARRIVED @ A (UUIDA) | 4.5.7 |
| 8 | 22 | Event | CARRIER_ACQUIRED（STATION_ACQUIRE 夾取） | 4.5.7 |
| 9 | 24 | Event | CARRIER_INSTALLED（放上 robot buffer） | 4.5.7 |
| 10 | 26 | Event | ROBOT_DEPARTED @ A | 4.5.7 |
| 11 | 26~55 | Location | 移動中，每 10s 回報 | 4.5.2 |
| 12 | 40 | Battery | 86% DISCHARGING | 4.5.3 |
| 13 | 55 | Event | ROBOT_ARRIVED @ B (UUIDB) | 4.5.7 |
| 14 | 57 | Event | CARRIER_UNINSTALLED（從 robot buffer 移除） | 4.5.7 |
| 15 | 59 | Event | CARRIER_DEPOSITED（STATION_DEPOSIT 放下） | 4.5.7 |
| 16 | 60 | Mission Status | COMPLETED | 4.5.4 |

> STATION_ACQUIRE 展開為 CARRIER_ACQUIRED（站點）→ CARRIER_INSTALLED（robot buffer）。
> STATION_DEPOSIT 展開為 CARRIER_UNINSTALLED（robot buffer）→ CARRIER_DEPOSITED（站點）。

---

## 5. 各訊息完整 Payload 範例

> 所有 Topic 的 `{robot_id}` = `06bd4748-c983-11ef-80f9-43210b617fb8`。
> User Properties 皆帶 `timestamp` / `uuid` / `robot_id` / `mission_id`。

### 5.1 Mission Status：PENDING（#1, T=0）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
- **User Properties**：`timestamp="1789200001000"`, `uuid="evt-0001"`
```json
{
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d",
  "mission_status_code": 1,
  "mission_status_message": "PENDING",
  "current_target": "UUIDA"
}
```

### 5.2 Battery：88%（#2, T=1）
- **Topic**：`mrmp/{robot_id}/report/robot/battery`
- **User Properties**：`timestamp="1789200001200"`, `uuid="evt-0002"`
```json
{
  "battery_percentage": 88,
  "charging_status": "DISCHARGING",
  "time_to_empty_min": 152
}
```

### 5.3 Location：出發點（#3, T=1）
- **Topic**：`mrmp/{robot_id}/report/robot/loc`
- **User Properties**：`timestamp="1789200001300"`, `uuid="evt-0003"`
```json
{
  "robot_pos_x": 100.0,
  "robot_pos_y": 500.0,
  "robot_theta": 0.0,
  "map_id": "MAP_F18P6B2"
}
```

### 5.4 Mission Status：STARTED（#4, T=2）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
- **User Properties**：`timestamp="1789200002000"`, `uuid="evt-0004"`
```json
{
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d",
  "mission_status_code": 2,
  "mission_status_message": "STARTED",
  "current_target": "UUIDA"
}
```

### 5.5 Mission Status：EXECUTING（#5, T=3）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
- **User Properties**：`timestamp="1789200003000"`, `uuid="evt-0005"`
```json
{
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d",
  "mission_status_code": 3,
  "mission_status_message": "EXECUTING",
  "current_target": "UUIDA",
  "remaining_time": 1
}
```

### 5.6 Location：移動中（#6, T=10，週期性）
- **Topic**：`mrmp/{robot_id}/report/robot/loc`
- **User Properties**：`timestamp="1789200010000"`, `uuid="evt-0006"`
```json
{
  "robot_pos_x": 180.5,
  "robot_pos_y": 420.0,
  "robot_theta": 45.0,
  "map_id": "MAP_F18P6B2"
}
```

### 5.7 Event：ROBOT_ARRIVED @ A（#7, T=20）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200020000"`, `uuid="evt-0007"`
```json
{
  "event_type": "ROBOT_ARRIVED",
  "location_id": "UUIDA",
  "message": "Robot arrived at acquire station A.",
  "details": {
    "action_id": "STATION_ACQUIRE",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDA",
    "robot_pos_x": 250.0,
    "robot_pos_y": 300.0,
    "robot_theta": 90.0
  }
}
```

### 5.8 Event：CARRIER_ACQUIRED（STATION_ACQUIRE 夾取）（#8, T=22）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200022000"`, `uuid="evt-0008"`
```json
{
  "event_type": "CARRIER_ACQUIRED",
  "carrier_id": "CARRIER-0001",
  "location_id": "UUIDA",
  "message": "STATION_ACQUIRE: gripped CARRIER-0001 at station A.",
  "details": {
    "action_id": "STATION_ACQUIRE",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDA",
    "robot_pos_x": 250.0,
    "robot_pos_y": 300.0,
    "robot_theta": 90.0
  }
}
```

### 5.9 Event：CARRIER_INSTALLED（放上 robot buffer）（#9, T=24）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200024000"`, `uuid="evt-0009"`
```json
{
  "event_type": "CARRIER_INSTALLED",
  "carrier_id": "CARRIER-0001",
  "location_id": "robot_buffer",
  "message": "CARRIER-0001 mounted onto robot buffer.",
  "details": {
    "action_id": "STATION_ACQUIRE",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDB",
    "robot_pos_x": 250.0,
    "robot_pos_y": 300.0,
    "robot_theta": 90.0
  }
}
```

### 5.10 Event：ROBOT_DEPARTED @ A（#10, T=26）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200026000"`, `uuid="evt-0010"`
```json
{
  "event_type": "ROBOT_DEPARTED",
  "location_id": "UUIDA",
  "message": "Robot departed from station A toward station B.",
  "details": {
    "action_id": "STATION_ACQUIRE",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDB",
    "robot_pos_x": 255.0,
    "robot_pos_y": 305.0,
    "robot_theta": 135.0
  }
}
```

### 5.11 Location：移動中（#11, T=30，週期性）
- **Topic**：`mrmp/{robot_id}/report/robot/loc`
- **User Properties**：`timestamp="1789200030000"`, `uuid="evt-0011"`
```json
{
  "robot_pos_x": 400.0,
  "robot_pos_y": 310.0,
  "robot_theta": 180.0,
  "map_id": "MAP_F18P6B2"
}
```

### 5.12 Battery：86%（#12, T=40）
- **Topic**：`mrmp/{robot_id}/report/robot/battery`
- **User Properties**：`timestamp="1789200040000"`, `uuid="evt-0012"`
```json
{
  "battery_percentage": 86,
  "charging_status": "DISCHARGING",
  "time_to_empty_min": 146
}
```

### 5.13 Event：ROBOT_ARRIVED @ B（#13, T=55）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200055000"`, `uuid="evt-0013"`
```json
{
  "event_type": "ROBOT_ARRIVED",
  "location_id": "UUIDB",
  "message": "Robot arrived at deposit station B.",
  "details": {
    "action_id": "STATION_DEPOSIT",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDB",
    "robot_pos_x": 700.0,
    "robot_pos_y": 300.0,
    "robot_theta": 270.0
  }
}
```

### 5.14 Event：CARRIER_UNINSTALLED（從 robot buffer 移除）（#14, T=57）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200057000"`, `uuid="evt-0014"`
```json
{
  "event_type": "CARRIER_UNINSTALLED",
  "carrier_id": "CARRIER-0001",
  "location_id": "robot_buffer",
  "message": "CARRIER-0001 dismounted from robot buffer.",
  "details": {
    "action_id": "STATION_DEPOSIT",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDB",
    "robot_pos_x": 700.0,
    "robot_pos_y": 300.0,
    "robot_theta": 270.0
  }
}
```

### 5.15 Event：CARRIER_DEPOSITED（STATION_DEPOSIT 放下）（#15, T=59）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
- **User Properties**：`timestamp="1789200059000"`, `uuid="evt-0015"`
```json
{
  "event_type": "CARRIER_DEPOSITED",
  "carrier_id": "CARRIER-0001",
  "location_id": "UUIDB",
  "message": "STATION_DEPOSIT: dropped off CARRIER-0001 at station B.",
  "details": {
    "action_id": "STATION_DEPOSIT",
    "action_param": {
      "carrier_id": "CARRIER-0001"
    },
    "current_target": "UUIDB",
    "robot_pos_x": 700.0,
    "robot_pos_y": 300.0,
    "robot_theta": 270.0
  }
}
```

### 5.16 Mission Status：COMPLETED（#16, T=60）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
- **User Properties**：`timestamp="1789200060000"`, `uuid="evt-0016"`
```json
{
  "mission_id": "m-ad5c4e30-cc03-7d44-bf77-2e3f4a5b6c7d",
  "mission_status_code": 5,
  "mission_status_message": "COMPLETED",
  "current_target": "UUIDB",
  "remaining_time": 0
}
```

---

## 6. Report 轉拋（MRMP → 上游 report_url）

Job 設定 `report_url` 與 `report_pattern = [mission/status, robot/loc, robot/battery, mission/event]`（topic 後綴比對），故 MRMP 收到 topic 後綴符合清單的 report 後，把原始 payload 轉拋到 `https://mcs-upstream/api/v1/report/job/JOB-0003`。

- **Method**：`POST`
- **Header**（與遠端 webhook 一致）：`Content-Type`、`X-Topic`（完整 topic）、`X-Mission-ID`、`X-Job-ID`、`X-Correlation-ID`，以及各 MQTT user property 以 `X-USER-RPOPERTY-<key>` 轉拋
- **Body**：Robot 原始 report payload 原封轉拋
- **行為**：盡力而為；失敗只記 log，不影響 MRMP 本身的狀態更新與任務流程。

---

## 7. 參考對照表

### 7.1 Action 與 Event 對應
| Action | 綁定 station | 展開的 event（依序） | location_id |
| :--- | :--- | :--- | :--- |
| STATION_ACQUIRE | UUIDA | CARRIER_ACQUIRED | 站點（UUIDA） |
|  |  | CARRIER_INSTALLED | `robot_buffer` |
| STATION_DEPOSIT | UUIDB | CARRIER_UNINSTALLED | `robot_buffer` |
|  |  | CARRIER_DEPOSITED | 站點（UUIDB） |

### 7.2 Mission Status Code（mqttSpec 5.5）
| Code | Message | 本範例使用 |
| :--: | :--- | :--: |
| 1 | PENDING | #1 |
| 2 | STARTED | #4 |
| 3 | EXECUTING | #5 |
| 5 | COMPLETED | #16 |

### 7.3 Event Type（mqttSpec 5.11）
| Event | 本範例語意 | location_id |
| :--- | :--- | :--- |
| ROBOT_ARRIVED | 抵達站點（A / B） | 站點 id |
| CARRIER_ACQUIRED | STATION_ACQUIRE 夾取 carrier | 站點 id（取貨站） |
| CARRIER_INSTALLED | carrier 放上 robot buffer | `robot_buffer` |
| ROBOT_DEPARTED | 離開站點 | 站點 id |
| CARRIER_UNINSTALLED | carrier 從 robot buffer 移除 | `robot_buffer` |
| CARRIER_DEPOSITED | STATION_DEPOSIT 放下 carrier | 站點 id（放貨站） |

> 註：`CARRIER_INSTALLED` / `CARRIER_UNINSTALLED` 動作發生在 robot 自身的 buffer 上（非地面站點），故 `location_id` 用 `robot_buffer`。若 robot 有多格 buffer，可用具體 buffer 槽位 id（例如 `robot_buffer_1`）取代。

### 7.4 Topic 一覽（{robot_id} = 06bd4748-c983-11ef-80f9-43210b617fb8）
| 用途 | Topic | 方向 |
| :--- | :--- | :--- |
| 下發 mission | `mrmp/{robot_id}/remote_command/mission` | MRMP → Robot |
| 命令回應 | `mrmp/{robot_id}/resp/remote_command/mission/req-0003` | Robot → MRMP |
| mission status | `mrmp/{robot_id}/report/mission/status` | Robot → MRMP |
| mission event | `mrmp/{robot_id}/report/mission/event` | Robot → MRMP |
| battery | `mrmp/{robot_id}/report/robot/battery` | Robot → MRMP |
| location | `mrmp/{robot_id}/report/robot/loc` | Robot → MRMP |
