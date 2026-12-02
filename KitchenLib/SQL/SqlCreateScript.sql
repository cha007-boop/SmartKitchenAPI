DROP TABLE IF EXISTS Grocery;
DROP TABLE IF EXISTS Ingredient;
DROP TABLE IF EXISTS Recipe;
DROP TABLE IF EXISTS [User];

CREATE TABLE Groceries (
	Id INT PRIMARY KEY IDENTITY(1,1),
	Barcode NVARCHAR(20),
	[Name] NVARCHAR(200) NOT NULL,
	Quantity INT,
	Ingredient NVARCHAR(60),
	Category NVARCHAR(1000) NULL,
	UserId INT,
	CONSTRAINT fk_userGrocery
	FOREIGN KEY (UserId)
	REFERENCES [User](Id)
);

CREATE TABLE Ingredients (
	Id INT PRIMARY KEY,
	[Name] NVARCHAR(60) NOT NULL,
	[Description] NVARCHAR(MAX),
	ThumbUrl NVARCHAR(200),
	[Type] NVARCHAR(50)
);

CREATE TABLE Recipes (
	Id INT PRIMARY KEY,
	[Name] NVARCHAR(500) NOT NULL,
	AlternateName NVARCHAR(500),
	Category NVARCHAR(100),
	Area NVARCHAR(100),
	Country NVARCHAR(50),
	Instructions NVARCHAR(MAX),
	ThumbUrl NVARCHAR(200),
	Tags NVARCHAR(100),
	YoutubeUrl NVARCHAR(300),
	strIngredient1 NVARCHAR(60),
	strIngredient2 NVARCHAR(60),
	strIngredient3 NVARCHAR(60),
	strIngredient4 NVARCHAR(60),
	strIngredient5 NVARCHAR(60),
	strIngredient6 NVARCHAR(60),
	strIngredient7 NVARCHAR(60),
	strIngredient8 NVARCHAR(60),
	strIngredient9 NVARCHAR(60),
	strIngredient10 NVARCHAR(60),
	strIngredient11 NVARCHAR(60),
	strIngredient12 NVARCHAR(60),
	strIngredient13 NVARCHAR(60),
	strIngredient14 NVARCHAR(60),
	strIngredient15 NVARCHAR(60),
	strIngredient16 NVARCHAR(60),
	strIngredient17 NVARCHAR(60),
	strIngredient18 NVARCHAR(60),
	strIngredient19 NVARCHAR(60),
	strIngredient20 NVARCHAR(60),
	strMeasure1 NVARCHAR(60),
	strMeasure2 NVARCHAR(60),
	strMeasure3 NVARCHAR(60),
	strMeasure4 NVARCHAR(60),
	strMeasure5 NVARCHAR(60),
	strMeasure6 NVARCHAR(60),
	strMeasure7 NVARCHAR(60),
	strMeasure8 NVARCHAR(60),
	strMeasure9 NVARCHAR(60),
	strMeasure10 NVARCHAR(60),
	strMeasure11 NVARCHAR(60),
	strMeasure12 NVARCHAR(60),
	strMeasure13 NVARCHAR(60),
	strMeasure14 NVARCHAR(60),
	strMeasure15 NVARCHAR(60),
	strMeasure16 NVARCHAR(60),
	strMeasure17 NVARCHAR(60),
	strMeasure18 NVARCHAR(60),
	strMeasure19 NVARCHAR(60),
	strMeasure20 NVARCHAR(60),
	strSource NVARCHAR(200),
	strImageSource NVARCHAR(80),
	strCreativeCommonsConfirmed NVARCHAR(20),
	dateModified NVARCHAR(20),
	UserId INT,
	CONSTRAINT fk_userRecipe
	FOREIGN KEY (UserId)
	REFERENCES [User](Id)

);

CREATE TABLE Users (
	Id INT PRIMARY KEY IDENTITY(1,1),
	Username NVARCHAR(100) NOT NULL,
	Email NVARCHAR(250) NULL,
	PasswordHash NVARCHAR(200) NOT NULL
);

create table PreviouslyMade (
	userID int,
	recipeID int,
	timeMade date,

	primary key (userID,recipeID),
	foreign key (recipeID) references [Recipes](Id),
);