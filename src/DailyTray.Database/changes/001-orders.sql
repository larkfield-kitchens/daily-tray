-- One row for every order.
CREATE TABLE Orders (
  Number  INT          NOT NULL PRIMARY KEY,
  School  INT          NOT NULL,
  Lunches INT          NULL,
  Day     NVARCHAR(10) NOT NULL
);
