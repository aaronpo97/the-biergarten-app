CREATE TABLE [Metadata].[GenerationBatchStatus] (
   [GenerationBatchStatusID] INT            NOT NULL,
   [Name]                    NVARCHAR (50)  NOT NULL,
   [Description]             NVARCHAR (200) NOT NULL,
   CONSTRAINT PK_GeneratedGenerationBatchStatus PRIMARY KEY ([GenerationBatchStatusID]),
   CONSTRAINT AK_GeneratedGenerationBatchStatusName UNIQUE ([Name])
);





