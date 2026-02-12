-- Smart Chef & Shopper - Database Schema (MySQL)
-- Phase 1, Step 1.2 - Inventory, Recipes, RecipeIngredients tables

-- Create database if it doesn't exist
CREATE DATABASE IF NOT EXISTS SmartChefShopperDb CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

USE SmartChefShopperDb;

-- ------------------------------------------------------------
-- Inventory table
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Inventory
(
    Id              INT AUTO_INCREMENT PRIMARY KEY,
    ItemName        VARCHAR(200)     NOT NULL,
    Quantity        DECIMAL(18, 2)   NOT NULL,
    Unit            VARCHAR(50)      NULL,
    Category        VARCHAR(100)     NULL,
    ExpiryDate      DATE             NOT NULL,
    DateAdded       DATETIME         NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    INDEX IX_Inventory_ExpiryDate (ExpiryDate),
    INDEX IX_Inventory_ItemName (ItemName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ------------------------------------------------------------
-- Recipes table
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS Recipes
(
    Id               INT AUTO_INCREMENT PRIMARY KEY,
    RecipeName       VARCHAR(200)    NOT NULL,
    Description      VARCHAR(1000)   NULL,
    Instructions     TEXT             NULL,
    PrepTimeMinutes  INT              NULL,
    CookTimeMinutes  INT              NULL,
    Servings         INT              NULL,
    CreatedAt        DATETIME        NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    INDEX IX_Recipes_RecipeName (RecipeName)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ------------------------------------------------------------
-- RecipeIngredients table
-- ------------------------------------------------------------
CREATE TABLE IF NOT EXISTS RecipeIngredients
(
    Id              INT AUTO_INCREMENT PRIMARY KEY,
    RecipeId        INT              NOT NULL,
    IngredientName  VARCHAR(200)    NOT NULL,
    Quantity        DECIMAL(18, 2)   NOT NULL,
    Unit            VARCHAR(50)      NULL,
    Notes           VARCHAR(500)     NULL,
    SortOrder       INT              NULL,
    
    CONSTRAINT FK_RecipeIngredients_Recipes
        FOREIGN KEY (RecipeId)
        REFERENCES Recipes (Id)
        ON DELETE CASCADE,
    
    INDEX IX_RecipeIngredients_RecipeId (RecipeId)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
