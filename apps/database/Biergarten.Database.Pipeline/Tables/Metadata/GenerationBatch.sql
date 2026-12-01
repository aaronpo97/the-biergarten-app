CREATE TABLE [Metadata].[GenerationBatch] (
   [GenerationBatchID]       UNIQUEIDENTIFIER DEFAULT NEWSEQUENTIALID() NOT NULL,
   [EntityType]              NVARCHAR (100)   NOT NULL,
   [GenerationModel]         NVARCHAR (100)   NOT NULL,
   -- NULL when the generator uses no prompt (--mocked).
   [SystemPromptID]          INT              NULL,
   [GenerationBatchStatusID] INT              DEFAULT 1000 NOT NULL,
   [RecordsRequested]        INT              DEFAULT 0 NOT NULL,
   [RecordsGenerated]        INT              DEFAULT 0 NOT NULL,
   [RecordsAccepted]         INT              DEFAULT 0 NOT NULL,
   [RecordsRejected]         INT              DEFAULT 0 NOT NULL,
   [StartedAt]               DATETIME2        NULL,
   [CompletedAt]             DATETIME2        NULL,
   [CreatedAt]               DATETIME2        DEFAULT SYSUTCDATETIME() NOT NULL,
   [ErrorMessage]            NVARCHAR (MAX)   NULL,
   CONSTRAINT PK_GeneratedGenerationBatch PRIMARY KEY ([GenerationBatchID]),
   CONSTRAINT FK_GeneratedGenerationBatch_Status FOREIGN KEY ([GenerationBatchStatusID]) REFERENCES [Metadata].[GenerationBatchStatus] ([GenerationBatchStatusID]),
   CONSTRAINT FK_GeneratedGenerationBatch_SystemPrompt FOREIGN KEY ([SystemPromptID]) REFERENCES [Metadata].[SystemPrompt] ([SystemPromptID]),
   CONSTRAINT CK_GeneratedGenerationBatchCounts CHECK ([RecordsRequested] >= 0
                                                       AND [RecordsGenerated] >= 0
                                                       AND [RecordsAccepted] >= 0
                                                       AND [RecordsRejected] >= 0)
);


GO
CREATE INDEX IX_GeneratedGenerationBatch_StatusID
   ON [Metadata].[GenerationBatch]([GenerationBatchStatusID]);


GO
CREATE INDEX IX_GeneratedGenerationBatch_SystemPromptID
   ON [Metadata].[GenerationBatch]([SystemPromptID]);
