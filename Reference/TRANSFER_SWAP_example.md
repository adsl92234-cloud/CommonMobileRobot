# 搬運 Robot 交換情境範例 (TRANSFER_SWAP)

> **取放順序限制：** 同一 mission 中，不可在尚未 DEPOSIT 前於不同站點連續 ACQUIRE；同站可連續取多個。允許 A 取、B 放、B 取、A 放。交換時先放入 B 的空目的格，再取 B 的載具；若所有目的格都被必須先取的載具占用，任務會遭拒，請調整目的格或拆分任務。以下歷史事件範例的「先取再放」順序不適用此限制。
>
> `mr_step` 的 `source_station` / `target_station` 為該載具來源及目的站，`create_time` 為建立時間，`start_time` 為步驟開始時間，`end_time` 為步驟完成／失敗／跳過時間；既有資料無法可靠還原時保留 NULL。MR Buffer Command 設為有料須輸入 carrier_id、feeder_id；帳籍僅保存在執行時記憶體，重啟後須重新確認。

> **新版格式提示：** 以下既有時間序範例保留作事件參考，其未附 port、`carrier_info` 的舊請求不可直接下發。新版 `transfer_info` 使用 `carrier_id`、`source`、`dest` 和 `carrier_info`；工作站位置須包含 port，例如：
>
> ```json
> {
>   "carrier_id": "CARRIER-0001",
>   "source": "LWDA77_1",
>   "dest": "LOHBM1_2",
>   "carrier_info": { "feeder_id": "T26095010", "material_type": "glue" }
> }
> ```
>
> 舊的 `material_id` 或頂層 `feeder_id` 不適用於新版 TRANSFER_SWAP。

> 用途：供上游 AP（MCS/派工系統）與 Robot 開發方參考，示範一個「交換 (SWAP)」搬運任務從下發到結束的 MQTT 訊息時間序。
> 依據：`mqttSpec.md`（MQTT 5.0, QoS 1）。本範例使用 Job/Run API（見 `docs/design.md` A 部分）下發。
> 單筆搬運範例見 `docs/TRANSFER_example.md`；本文件著重多筆、交換中間點的事件順序。
> 座標慣例：pixel、原點左上、theta 逆時針 [0,360)（mqttSpec 5.9.1）。

---

## 1. 情境設定

一次任務要搬兩個 carrier，且在同一個（或鄰近的）中間點發生「交換」：
- CARRIER-0001：從 Station A → 中間點 B
- CARRIER-0002：從 中間點 B → Station C

因為中間點重複（B），Robot 必須在 B 處理交換：**先取 CARRIER-0002，再放下 CARRIER-0001**（手上先接新的，再卸下舊的），然後把 0002 載到 C 放下。

| 項目 | 值 |
| :--- | :--- |
| 任務 | A 取 0001 → B 交換（取 0002、放 0001）→ C 放 0002 |
| robot_id | `06bd4748-c983-11ef-80f9-43210b617fb8` |
| mission_id | `m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c` |
| job_id | `JOB-0002` |
| carrier #1 | `CARRIER-0001`（A → B） |
| carrier #2 | `CARRIER-0002`（B → C） |
| fleet | standalone（直達 robot，非 fleet 路由） |
| originator | `MCS` |

### 中間點 B 的兩種寫法
`transfer_info` 的 `dest`（第 1 筆）與 `source`（第 2 筆）可為：
- **同一站**：`UUIDB` / `UUIDB`（真正在同一站點 swap）
- **鄰近兩站**：`UUIDB1` / `UUIDB2`（兩站很近，Robot 先到 B1 放、再到 B2 取；或規劃為先取再放的交換動線）

本範例主線用 **同一站 `UUIDB`**；第 7 節補充鄰近兩站 `UUIDB1 / UUIDB2` 的變體。

### User Properties 共通規則
所有訊息的 User Properties（UTF-8 字串）至少需帶 `timestamp`（Unix ms）、`uuid`（每則唯一）、`robot_id`、`mission_id`（無任務時空字串）。

---

## 2. 階段 0：Job 下發與受理

### 2.1 上游 AP → MRMP（Web API）
`POST /api/v1/mission/job/run`

```json
{
  "fab": "F18",
  "phase": "P6",
  "floor": "B2",
  "plan_name": "carrier_swap_A_B_C",
  "originator": "MCS",
  "robot_id": "06bd4748-c983-11ef-80f9-43210b617fb8",
  "ai_dsp": "N",
  "priority": 0,
  "end_time": "2026-01-15T10:00:00Z",
  "report_url": "https://mcs-upstream/api/v1/report/job/JOB-0002",
  "report_pattern": [
    "mission/status",
    "robot/loc",
    "robot/battery",
    "mission/event"
  ],
  "plan_body": [
    {
      "type": "action",
      "value": "TRANSFER_SWAP",
      "parameters": {
        "transfer_info": [
          {
            "carrier_id": "CARRIER-0001",
            "source": "UUIDA",
            "dest": "UUIDB"
          },
          {
            "carrier_id": "CARRIER-0002",
            "source": "UUIDB",
            "dest": "UUIDC"
          }
        ]
      }
    }
  ]
}
```

MRMP 回應（HTTP 201）：
```json
{
  "job_id": "JOB-0002",
  "robot_id": "06bd4748-c983-11ef-80f9-43210b617fb8",
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c"
}
```

### 2.2 MRMP → Robot（MQTT：MissionByPlan，mqttSpec 4.2.2）
- **Topic**：`mrmp/06bd4748-c983-11ef-80f9-43210b617fb8/remote_command/mission`
- **Response Topic（header）**：`mrmp/06bd4748-c983-11ef-80f9-43210b617fb8/resp/remote_command/mission/req-0002`
- **User Properties**：`timestamp="1789203600000"`, `uuid="msg-cmd-0002"`, `robot_id="06bd..."`, `mission_id="m-9c4b..."`

```json
{
  "command_type": "MissionByPlan",
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c",
  "mission_plan": [
    {
      "type": "action",
      "value": "TRANSFER_SWAP",
      "parameters": {
        "transfer_info": [
          {
            "carrier_id": "CARRIER-0001",
            "source": "UUIDA",
            "dest": "UUIDB"
          },
          {
            "carrier_id": "CARRIER-0002",
            "source": "UUIDB",
            "dest": "UUIDC"
          }
        ]
      }
    }
  ]
}
```

### 2.3 Robot → MRMP（命令回應，mqttSpec 4.2.4）
- **Topic**：`mrmp/06bd.../resp/remote_command/mission/req-0002`
- **User Properties**：`timestamp="1789203600500"`, `uuid="msg-resp-0002"`

```json
{
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c",
  "command_type": "TRANSFER_SWAP",
  "return_code": 0,
  "description": "Swap mission accepted and queued for execution."
}
```

---

## 3. 時間序主線（Robot → MRMP 的 Report）

交換關鍵在 **#9~#12（抵達 B 後：先取 0002、再放 0001）**。

| # | T(s) | 類型 | 內容 | mqttSpec |
| :--: | :--: | :--- | :--- | :--- |
| 1 | 0 | Mission Status | PENDING | 4.5.4 |
| 2 | 1 | Battery | 90% DISCHARGING | 4.5.3 |
| 3 | 1 | Location | 出發點附近 | 4.5.2 |
| 4 | 2 | Mission Status | STARTED | 4.5.4 |
| 5 | 3 | Mission Status | EXECUTING（前往 A） | 4.5.4 |
| 6 | 20 | Event | ROBOT_ARRIVED @ A (UUIDA) | 4.5.7 |
| 7 | 22 | Event | CARRIER_ACQUIRED (0001) 拿起 | 4.5.7 |
| 8 | 24 | Event | CARRIER_INSTALLED (0001) 放上 robot | 4.5.7 |
| 9 | 26 | Event | ROBOT_DEPARTED @ A | 4.5.7 |
| 10 | 26~45 | Location | 移動中，每 10s | 4.5.2 |
| 11 | 45 | Event | **ROBOT_ARRIVED @ B (UUIDB)** | 4.5.7 |
| 12 | 47 | Event | **CARRIER_ACQUIRED (0002) 先取 0002** | 4.5.7 |
| 13 | 49 | Event | **CARRIER_INSTALLED (0002) 0002 上車** | 4.5.7 |
| 14 | 51 | Event | **CARRIER_UNINSTALLED (0001) 0001 下車** | 4.5.7 |
| 15 | 53 | Event | **CARRIER_DEPOSITED (0001) 放下 0001 於 B** | 4.5.7 |
| 16 | 55 | Event | ROBOT_DEPARTED @ B | 4.5.7 |
| 17 | 60 | Battery | 88% DISCHARGING | 4.5.3 |
| 18 | 55~80 | Location | 移動中，每 10s | 4.5.2 |
| 19 | 80 | Event | ROBOT_ARRIVED @ C (UUIDC) | 4.5.7 |
| 20 | 82 | Event | CARRIER_UNINSTALLED (0002) 0002 下車 | 4.5.7 |
| 21 | 84 | Event | CARRIER_DEPOSITED (0002) 放下 0002 於 C | 4.5.7 |
| 22 | 85 | Mission Status | COMPLETED | 4.5.4 |

> 交換語意（#11~#15）：抵達 B → **先取 0002（CARRIER_ACQUIRED + CARRIER_INSTALLED）** → **再放 0001（CARRIER_UNINSTALLED + CARRIER_DEPOSITED）**。上游以 `carrier_id` 分辨是哪一筆 transfer。

---

## 4. 各訊息完整 Payload 範例

> 所有 Topic 的 `{robot_id}` = `06bd4748-c983-11ef-80f9-43210b617fb8`。
> User Properties 皆帶 `timestamp` / `uuid` / `robot_id` / `mission_id`。
> event 的 `details.action_param` 依 4.5.7 必填，帶上完整 `TRANSFER_SWAP` 的 `transfer_info`（兩筆）。

### 4.1 Mission Status：PENDING（#1）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
```json
{
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c",
  "mission_status_code": 1,
  "mission_status_message": "PENDING",
  "current_target": "UUIDA"
}
```

### 4.2 Battery：90%（#2）
- **Topic**：`mrmp/{robot_id}/report/robot/battery`
```json
{
  "battery_percentage": 90,
  "charging_status": "DISCHARGING",
  "time_to_empty_min": 160
}
```

### 4.3 Location：出發點（#3）
- **Topic**：`mrmp/{robot_id}/report/robot/loc`
```json
{
  "robot_pos_x": 100.0,
  "robot_pos_y": 500.0,
  "robot_theta": 0.0,
  "map_id": "MAP_F18P6B2"
}
```

### 4.4 Mission Status：STARTED（#4）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
```json
{
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c",
  "mission_status_code": 2,
  "mission_status_message": "STARTED",
  "current_target": "UUIDA"
}
```

### 4.5 Mission Status：EXECUTING（#5）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
```json
{
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c",
  "mission_status_code": 3,
  "mission_status_message": "EXECUTING",
  "current_target": "UUIDA",
  "remaining_time": 2
}
```

### 4.6 Event：ROBOT_ARRIVED @ A（#6）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "ROBOT_ARRIVED",
  "location_id": "UUIDA",
  "message": "Robot arrived at station A to pick up CARRIER-0001.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDA",
    "robot_pos_x": 250.0,
    "robot_pos_y": 300.0,
    "robot_theta": 90.0
  }
}
```

### 4.7 Event：CARRIER_ACQUIRED (0001)（#7）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_ACQUIRED",
  "carrier_id": "CARRIER-0001",
  "location_id": "UUIDA",
  "message": "Picked up CARRIER-0001 at station A.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDA",
    "robot_pos_x": 250.0,
    "robot_pos_y": 300.0,
    "robot_theta": 90.0
  }
}
```

### 4.8 Event：CARRIER_INSTALLED (0001)（#8）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_INSTALLED",
  "carrier_id": "CARRIER-0001",
  "location_id": "robot_buffer",
  "message": "CARRIER-0001 mounted onto robot chassis.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDB",
    "robot_pos_x": 250.0,
    "robot_pos_y": 300.0,
    "robot_theta": 90.0
  }
}
```

### 4.9 Event：ROBOT_DEPARTED @ A（#9）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "ROBOT_DEPARTED",
  "location_id": "UUIDA",
  "message": "Robot departed from station A toward swap point B.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDB",
    "robot_pos_x": 255.0,
    "robot_pos_y": 305.0,
    "robot_theta": 135.0
  }
}
```

### 4.10 Location：移動中（#10）
- **Topic**：`mrmp/{robot_id}/report/robot/loc`
```json
{
  "robot_pos_x": 400.0,
  "robot_pos_y": 310.0,
  "robot_theta": 180.0,
  "map_id": "MAP_F18P6B2"
}
```

### 4.11 Event：ROBOT_ARRIVED @ B（交換點）（#11）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "ROBOT_ARRIVED",
  "location_id": "UUIDB",
  "message": "Robot arrived at swap point B.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDB",
    "robot_pos_x": 500.0,
    "robot_pos_y": 300.0,
    "robot_theta": 180.0
  }
}
```

### 4.12 Event：CARRIER_ACQUIRED (0002)　先取 0002（#12）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_ACQUIRED",
  "carrier_id": "CARRIER-0002",
  "location_id": "UUIDB",
  "message": "Swap step 1 of 2: picked up CARRIER-0002 at B before releasing CARRIER-0001.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDB",
    "robot_pos_x": 500.0,
    "robot_pos_y": 300.0,
    "robot_theta": 180.0
  }
}
```

### 4.13 Event：CARRIER_INSTALLED (0002)（#13）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_INSTALLED",
  "carrier_id": "CARRIER-0002",
  "location_id": "robot_buffer",
  "message": "CARRIER-0002 mounted onto robot chassis.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDC",
    "robot_pos_x": 500.0,
    "robot_pos_y": 300.0,
    "robot_theta": 180.0
  }
}
```

### 4.14 Event：CARRIER_UNINSTALLED (0001)　再放 0001（#14）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_UNINSTALLED",
  "carrier_id": "CARRIER-0001",
  "location_id": "robot_buffer",
  "message": "Swap step 2 of 2: CARRIER-0001 dismounted from robot chassis.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDB",
    "robot_pos_x": 500.0,
    "robot_pos_y": 300.0,
    "robot_theta": 180.0
  }
}
```

### 4.15 Event：CARRIER_DEPOSITED (0001)　放下 0001 於 B（#15）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_DEPOSITED",
  "carrier_id": "CARRIER-0001",
  "location_id": "UUIDB",
  "message": "CARRIER-0001 dropped off at swap point B.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDC",
    "robot_pos_x": 500.0,
    "robot_pos_y": 300.0,
    "robot_theta": 180.0
  }
}
```

### 4.16 Event：ROBOT_DEPARTED @ B（#16）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "ROBOT_DEPARTED",
  "location_id": "UUIDB",
  "message": "Robot departed from swap point B toward station C.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDC",
    "robot_pos_x": 505.0,
    "robot_pos_y": 305.0,
    "robot_theta": 225.0
  }
}
```

### 4.17 Battery：88%（#17）
- **Topic**：`mrmp/{robot_id}/report/robot/battery`
```json
{
  "battery_percentage": 88,
  "charging_status": "DISCHARGING",
  "time_to_empty_min": 152
}
```

### 4.18 Location：移動中（#18）
- **Topic**：`mrmp/{robot_id}/report/robot/loc`
```json
{
  "robot_pos_x": 620.0,
  "robot_pos_y": 305.0,
  "robot_theta": 250.0,
  "map_id": "MAP_F18P6B2"
}
```

### 4.19 Event：ROBOT_ARRIVED @ C（#19）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "ROBOT_ARRIVED",
  "location_id": "UUIDC",
  "message": "Robot arrived at destination station C.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDC",
    "robot_pos_x": 750.0,
    "robot_pos_y": 300.0,
    "robot_theta": 270.0
  }
}
```

### 4.20 Event：CARRIER_UNINSTALLED (0002)（#20）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_UNINSTALLED",
  "carrier_id": "CARRIER-0002",
  "location_id": "robot_buffer",
  "message": "CARRIER-0002 dismounted from robot chassis.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDC",
    "robot_pos_x": 750.0,
    "robot_pos_y": 300.0,
    "robot_theta": 270.0
  }
}
```

### 4.21 Event：CARRIER_DEPOSITED (0002)（#21）
- **Topic**：`mrmp/{robot_id}/report/mission/event`
```json
{
  "event_type": "CARRIER_DEPOSITED",
  "carrier_id": "CARRIER-0002",
  "location_id": "UUIDC",
  "message": "CARRIER-0002 dropped off at station C.",
  "details": {
    "action_id": "TRANSFER_SWAP",
    "action_param": {
      "transfer_info": [
        { "carrier_id": "CARRIER-0001", "source": "UUIDA", "dest": "UUIDB" },
        { "carrier_id": "CARRIER-0002", "source": "UUIDB", "dest": "UUIDC" }
      ]
    },
    "current_target": "UUIDC",
    "robot_pos_x": 750.0,
    "robot_pos_y": 300.0,
    "robot_theta": 270.0
  }
}
```

### 4.22 Mission Status：COMPLETED（#22）
- **Topic**：`mrmp/{robot_id}/report/mission/status`
```json
{
  "mission_id": "m-9c4b3d20-bb02-7c33-af66-1d2e3f4a5b6c",
  "mission_status_code": 5,
  "mission_status_message": "COMPLETED",
  "current_target": "UUIDC",
  "remaining_time": 0
}
```

---

## 5. Report 轉拋（MRMP → 上游 report_url）

Job 設定 `report_url` 與 `report_pattern = [mission/status, robot/loc, robot/battery, mission/event]`（topic 後綴比對），故 MRMP 收到 topic 後綴符合清單的 report 後，把原始 payload 轉拋到 `https://mcs-upstream/api/v1/report/job/JOB-0002`。

- **Method**：`POST`
- **Header**（與遠端 webhook 一致）：`Content-Type`、`X-Topic`（完整 topic）、`X-Mission-ID`、`X-Job-ID`、`X-Correlation-ID`，以及各 MQTT user property 以 `X-USER-RPOPERTY-<key>` 轉拋
- **Body**：Robot 原始 report payload 原封轉拋
- **行為**：盡力而為；失敗只記 log，不影響 MRMP 本身的狀態更新與任務流程。

---

## 6. 參考對照表

### 6.1 交換事件順序（中間點 B）
| 順序 | 事件 | carrier | location_id | 說明 |
| :--: | :--- | :--- | :--- | :--- |
| 1 | ROBOT_ARRIVED @ B | — | 站點（UUIDB） | 抵達交換點 |
| 2 | CARRIER_ACQUIRED | 0002 | 站點（UUIDB） | **先取** 第 2 筆 carrier |
| 3 | CARRIER_INSTALLED | 0002 | `robot_buffer` | 0002 上車 |
| 4 | CARRIER_UNINSTALLED | 0001 | `robot_buffer` | **再卸** 第 1 筆 carrier |
| 5 | CARRIER_DEPOSITED | 0001 | 站點（UUIDB） | 放下 0001 於 B |
| 6 | ROBOT_DEPARTED @ B | — | 站點（UUIDB） | 載 0002 離開前往 C |

### 6.2 Mission Status Code（mqttSpec 5.5）
| Code | Message | 本範例使用 |
| :--: | :--- | :--: |
| 1 | PENDING | #1 |
| 2 | STARTED | #4 |
| 3 | EXECUTING | #5 |
| 5 | COMPLETED | #22 |

### 6.3 Event Type（mqttSpec 5.11）
| Event | 語意 | location_id |
| :--- | :--- | :--- |
| ROBOT_ARRIVED | 抵達站點 | 站點 id |
| CARRIER_ACQUIRED | 拿起 carrier | 站點 id（取貨站） |
| CARRIER_INSTALLED | carrier 放上 robot | `robot_buffer`（robot 自身 buffer） |
| CARRIER_UNINSTALLED | carrier 從 robot 移除 | `robot_buffer`（robot 自身 buffer） |
| CARRIER_DEPOSITED | 放下 carrier | 站點 id（放貨站） |
| ROBOT_DEPARTED | 離開站點 | 站點 id |

> 註：`CARRIER_INSTALLED` / `CARRIER_UNINSTALLED` 動作發生在 robot 自身的 buffer 上（非地面站點），故 `location_id` 用 `robot_buffer`。若 robot 有多格 buffer，可用具體 buffer 槽位 id（例如 `robot_buffer_1`）取代。

---

## 7. 變體：中間點為鄰近兩站 (UUIDB1 / UUIDB2)

當中間點不是同一站、而是兩個很近的站時，`transfer_info` 寫法：

```json
"parameters": {
  "transfer_info": [
    { "carrier_id": "CARRIER-0001", "source": "UUIDA",  "dest": "UUIDB1" },
    { "carrier_id": "CARRIER-0002", "source": "UUIDB2", "dest": "UUIDC"  }
  ]
}
```

因 B1、B2 很近，仍規劃為「先取 0001 的目的動線到 B 區，於 B 區先取 0002 再放 0001」。事件時間序與主線相同，差別在 `location_id`：
- 放下 0001（原 #15，`CARRIER_DEPOSITED`）的 `location_id` 用 **`UUIDB1`**（0001 的 dest）。
- 取 0002（原 #12，`CARRIER_ACQUIRED`）的 `location_id` 用 **`UUIDB2`**（0002 的 source）。
- `CARRIER_INSTALLED` / `CARRIER_UNINSTALLED` 的 `location_id` 一律為 **`robot_buffer`**（carrier 在 robot 自身 buffer 上），不受站點是同站或鄰近兩站影響。
- 抵達/離開 B 區的 `ROBOT_ARRIVED` / `ROBOT_DEPARTED` 可分別落在 B2（先到取 0002）與 B1（放 0001）或依實際動線回報；上游以 `carrier_id` 判斷對應哪一筆 transfer。

> 其餘 payload 結構（User Properties、details.action_param 帶完整兩筆 transfer_info）與主線一致，僅 `location_id` 與座標依實際站點調整。
