

CREATE PROCEDURE [LNG].[usp_UC_X_ReasonCode_Get]
	@ID BIGINT = NULL
AS
BEGIN

	SET NOCOUNT ON;

	SELECT
		r.ID,
		r.Code,
		r.Description,
		r.Active,
		r.AccountID,
		a.AccountNumber,
		a.AccountName
	FROM LNG.UC_X_ReasonCode r (NOLOCK)
	LEFT JOIN LNG.UC_X_ReasonAccount a (NOLOCK) ON (r.AccountID = a.ID)
	WHERE r.ID = ISNULL(@ID, r.ID)

END