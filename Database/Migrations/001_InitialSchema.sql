CREATE TABLE Books (
  Id INTEGER PRIMARY KEY,
  Title TEXT NOT NULL,
  OriginalTitle TEXT,
  YearWritten INTEGER,
  YearTranslated INTEGER,
  YearPrinted INTEGER,
  ISBN TEXT,
  DateRegistered TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
  DateUpdated TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Authors (
  Id INTEGER PRIMARY KEY,
  FirstName TEXT NOT NULL,
  LastName TEXT,
  ParentId INTEGER,

  CHECK (ParentId != Id),

  FOREIGN KEY (ParentId)
    REFERENCES Authors(Id)
    ON DELETE SET NULL
);

CREATE TABLE BookAuthors (
  BookId INTEGER NOT NULL,
  AuthorId INTEGER NOT NULL,
  AuthorOrder INTEGER NOT NULL DEFAULT 0,

  PRIMARY KEY (BookId, AuthorId),

  FOREIGN KEY (BookId)
    REFERENCES Books(Id)
    ON DELETE CASCADE,

  FOREIGN KEY (AuthorId)
    REFERENCES Authors(Id)
    ON DELETE CASCADE
);

CREATE INDEX IX_Authors_ParentId
  ON Authors(ParentId);

CREATE INDEX IX_BookAuthors_AuthorId
  ON BookAuthors(AuthorId);