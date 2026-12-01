CREATE TABLE [Metadata].[SystemPrompt] (
   [SystemPromptID] INT            IDENTITY (1, 1) NOT NULL,
   -- SHA-256 of the UTF-8 content. NVARCHAR(MAX) cannot be a unique key.
   [ContentHash]    BINARY (32)    NOT NULL,
   [Content]        NVARCHAR (MAX) NOT NULL,
   [CreatedAt]      DATETIME2      DEFAULT SYSUTCDATETIME() NOT NULL,
   CONSTRAINT PK_MetadataSystemPrompt PRIMARY KEY ([SystemPromptID]),
   CONSTRAINT AK_MetadataSystemPromptContentHash UNIQUE ([ContentHash])
);
