-- =====================================================================
--  TreeDB.mdb  -  MS Access (Jet 4.0) schema
--  Tree Yield Database & Calculator System
--
--  NOTE: You do NOT need to run this script. The program creates
--  TreeDB.mdb automatically (with sample data) the first time it runs.
--  This file documents the design for the system manual / defense.
-- =====================================================================

-- 1. Trees (Master Species Directory)
CREATE TABLE Trees (
    tree_id            COUNTER CONSTRAINT PK_Trees PRIMARY KEY,   -- Primary Key (AutoNumber)
    common_name        TEXT(100) NOT NULL,                        -- e.g. Carabao Mango, Narra
    scientific_name    TEXT(120),
    category           TEXT(30)  NOT NULL,                        -- Fruit-Bearing / Non-Fruit-Bearing
    lifespan_years     INTEGER   NOT NULL,                        -- average life length
    max_height_meters  DOUBLE    NOT NULL,                        -- mature height
    harvest_season     TEXT(50),                                  -- Summer, Year-round, N/A
    primary_use        TEXT(50),                                  -- Fruit, Timber, Pulp/Wood, Ornamental
    yield_unit         TEXT(20),                                  -- kg, nuts (calculator reference)
    min_yield          DOUBLE,                                    -- per tree per year
    typical_yield      DOUBLE,
    max_yield          DOUBLE,
    unit_price         CURRENCY                                   -- PHP per unit
);
CREATE UNIQUE INDEX UX_Trees_Name ON Trees (common_name);

-- 2. Tree_Inventory (Individual Tree / Batch Records)
CREATE TABLE Tree_Inventory (
    record_id       COUNTER CONSTRAINT PK_Tree_Inventory PRIMARY KEY,
    tree_id         INTEGER   NOT NULL,                           -- Foreign Key -> Trees
    location_block  TEXT(60)  NOT NULL,                           -- e.g. North Field, Zone A
    date_planted    DATETIME  NOT NULL,
    tree_count      INTEGER   NOT NULL,                           -- 1 = individual tree, >1 = batch
    status          TEXT(20)  NOT NULL,                           -- Healthy, Needs Attention, Harvested, Removed
    remarks         TEXT(255),
    CONSTRAINT FK_Inventory_Trees FOREIGN KEY (tree_id) REFERENCES Trees (tree_id)
);

-- 3. Yield_And_Sales (Production Tracking)
CREATE TABLE Yield_And_Sales (
    log_id          COUNTER CONSTRAINT PK_Yield_And_Sales PRIMARY KEY,
    record_id       INTEGER   NOT NULL,                           -- Foreign Key -> Tree_Inventory
    harvest_year    INTEGER   NOT NULL,                           -- e.g. 2026
    yield_quantity  DOUBLE    NOT NULL,                           -- kg or count harvested from the record that year
    unit_price      CURRENCY  NOT NULL,                           -- PHP per kg / unit
    total_revenue   CURRENCY  NOT NULL,                           -- yield_quantity x unit_price (computed by the program)
    date_logged     DATETIME,
    CONSTRAINT FK_Yield_Inventory FOREIGN KEY (record_id) REFERENCES Tree_Inventory (record_id)
);

-- 4. Users (login - supporting table)
CREATE TABLE Users (
    user_id        COUNTER CONSTRAINT PK_Users PRIMARY KEY,
    username       TEXT(50)  NOT NULL,
    password_hash  TEXT(64)  NOT NULL,                            -- SHA-256, never plain text
    full_name      TEXT(100),
    role           TEXT(20)  NOT NULL                             -- Admin / Staff
);
CREATE UNIQUE INDEX UX_Users_Username ON Users (username);

-- ---------------------------------------------------------------------
-- Sample species (from the project brief "Sample Data Overview")
-- ---------------------------------------------------------------------
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Carabao Mango', 'Mangifera indica ''Carabao''', 'Fruit-Bearing', 100, 30, 'Summer', 'Fruit', 'kg', 200, 300, 500, 80);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Indian Mango', 'Mangifera indica (Indian type)', 'Fruit-Bearing', 65, 15, 'Summer', 'Fruit', 'kg', 150, 225, 300, 40);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Coconut', 'Cocos nucifera', 'Fruit-Bearing', 70, 30, 'Year-round', 'Fruit', 'nuts', 50, 65, 80, 15);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Santol', 'Sandoricum koetjape', 'Fruit-Bearing', 50, 20, 'Summer', 'Fruit', 'kg', 100, 175, 250, 50);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, yield_unit, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Banana', 'Musa spp. (herb)', 'Fruit-Bearing', 4, 7, 'Year-round', 'Fruit', 'kg', 20, 25, 30, 50);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Mahogany', 'Swietenia macrophylla', 'Non-Fruit-Bearing', 80, 40, 'N/A', 'Timber', 0, 0, 0, 0);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Narra', 'Pterocarpus indicus', 'Non-Fruit-Bearing', 100, 33, 'N/A', 'Timber', 0, 0, 0, 0);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Paper Tree (Gmelina)', 'Gmelina arborea', 'Non-Fruit-Bearing', 30, 25, 'N/A', 'Pulp/Wood', 0, 0, 0, 0);
INSERT INTO Trees (common_name, scientific_name, category, lifespan_years, max_height_meters, harvest_season, primary_use, min_yield, typical_yield, max_yield, unit_price)
VALUES ('Umbrella Tree', 'Maesopsis eminii', 'Non-Fruit-Bearing', 40, 15, 'N/A', 'Ornamental', 0, 0, 0, 0);

-- Inventory records and 4 years of harvest logs (2023-2026) are generated
-- by DatabaseSetup.vb (SeedData) so the totals are always consistent.

-- Default accounts (passwords stored as SHA-256):
--   admin / admin123  (Admin - full access)
--   staff / staff123  (Staff - cannot delete)
