CREATE TABLE IF NOT EXISTS "Users" (
    "Id" SERIAL PRIMARY KEY,
    "Username" VARCHAR(100) NOT NULL UNIQUE,
    "PasswordHash" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "Foods" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INT NOT NULL,
    "Name" VARCHAR(200) NOT NULL,
    "Calories" NUMERIC(10,2) NOT NULL CHECK ("Calories" >= 0),
    "Protein" NUMERIC(10,2) NOT NULL CHECK ("Protein" >= 0),
    "Fat" NUMERIC(10,2) NOT NULL CHECK ("Fat" >= 0),
    "Carbs" NUMERIC(10,2) NOT NULL CHECK ("Carbs" >= 0),
    "IsFavourite" BOOLEAN NOT NULL DEFAULT FALSE,

    CONSTRAINT "FK_Foods_Users"
        FOREIGN KEY ("UserId")
        REFERENCES "Users"("Id")
        ON DELETE CASCADE,

    CONSTRAINT "UQ_Foods_UserId_Name"
        UNIQUE ("UserId", "Name")
);

CREATE TABLE IF NOT EXISTS "Meals" (
    "Id" SERIAL PRIMARY KEY,
    "UserId" INT NOT NULL,
    "Name" VARCHAR(255) NOT NULL DEFAULT ('Meal at ' || CURRENT_TIMESTAMP),
    "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT "FK_Meals_Users"
        FOREIGN KEY ("UserId")
        REFERENCES "Users"("Id")
        ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "MealItems" (
    "Id" SERIAL PRIMARY KEY,
    "MealId" INT NOT NULL,
    "FoodId" INT NOT NULL,
    "QuantityGrams" NUMERIC(10,2) NOT NULL CHECK ("QuantityGrams" > 0),

    CONSTRAINT "FK_MealItems_Meals"
        FOREIGN KEY ("MealId")
        REFERENCES "Meals"("Id")
        ON DELETE CASCADE,

    CONSTRAINT "FK_MealItems_Foods"
        FOREIGN KEY ("FoodId")
        REFERENCES "Foods"("Id")
        ON DELETE RESTRICT
);