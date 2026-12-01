-- One attempt to generate one record. A failed request has no row in Generated.*.
CREATE TABLE [Metadata].[GenerationRequest] (
   [GenerationRequestID] UNIQUEIDENTIFIER DEFAULT NEWSEQUENTIALID() NOT NULL,
   [GenerationBatchID]   UNIQUEIDENTIFIER NOT NULL,
   -- The first user message. NULL when the generator uses no prompt (--mocked).
   [UserPrompt]          NVARCHAR (MAX)   NULL,
   [ErrorMessage]        NVARCHAR (MAX)   NULL,
   [CreatedAt]           DATETIME2        DEFAULT SYSUTCDATETIME() NOT NULL,
   CONSTRAINT PK_MetadataGenerationRequest PRIMARY KEY ([GenerationRequestID]),
   CONSTRAINT FK_MetadataGenerationRequest_GenerationBatch FOREIGN KEY ([GenerationBatchID]) REFERENCES [Metadata].[GenerationBatch] ([GenerationBatchID])
);


GO
CREATE INDEX IX_MetadataGenerationRequest_GenerationBatchID
   ON [Metadata].[GenerationRequest]([GenerationBatchID]);
