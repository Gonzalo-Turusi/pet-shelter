# Bruno – Pet Shelter API

## How to use the collection

1. In Bruno: **Open Collection** and select the **Pet Shelter** folder (path: `.bruno/Pet Shelter/`).
2. Select the **local** environment so that `{{baseUrl}}` is `http://localhost:30880` (K8s gateway).
3. Run requests from **Animals**, **ShelterAdoption**, **EventEcho**, or **Health**.

## Running the adoption E2E flow

1. Select the **Flow** folder.
2. Use **Run Collection** (or run the folder) so that requests run in order: **1 - Create Dog** → **2 - Get Adoptables** → **3 - Complete Adoption** → **4 - Get Animal (verify Adopted)**.
3. The first request sets the runtime variable `animalId` via `bru.setVar()` (so it is available to steps 3 and 4 in the same run). Step 3 uses `animalId` and `personId`; `personId` comes from the **local** environment (default: `11111111-1111-1111-1111-111111111111`).

## Structure

```
.bruno/
├── README.md
└── Pet Shelter/
    ├── opencollection.yml
    ├── environments/
    │   └── local.yml       (baseUrl: http://localhost:30880, animalId, personId)
    ├── Animals/            (PetsRegistry: create, list, get, update, status, sponsors, simulate failure)
    ├── ShelterAdoption/    (Get Adoptables, Complete Adoption)
    ├── EventEcho/          (Get Events)
    ├── Health/             (PetsRegistry Ready, ShelterAdoption Ready, EventEcho Health)
    └── Flow/               (E2E: Create Dog → Get Adoptables → Complete Adoption → Verify Adopted)
```

Format: **OpenCollection YAML** (`.yml`). Compatible with Bruno 3.1+.
