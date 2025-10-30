USE [SodaMonotoring]
GO

/****** Object:  Table [dbo].[Monitoring]    Script Date: 29.10.2025 13:17:57 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Monitoring](
	[DataSource] [nvarchar](50) NULL,
	[DataTimestamp] [datetime] NULL,
	[ScanStartTimestamp] [datetime] NULL,
	[ScanEndTimestamp] [datetime] NULL,
	[HasErrors] [bit] NULL,
	[HasWarnings] [bit] NULL,
	[HasFailure] [bit] NULL,
	[MetricName] [nvarchar](50) NULL,
	[TableName] [nvarchar](50) NULL,
	[ColumnName] [nvarchar](50) NULL,
	[Value] [int] NULL,
	[Outcome] [nvarchar](50) NULL
) ON [PRIMARY]
GO


