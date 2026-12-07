namespace MedRepTracking.Core.Resources;

public static class SharedResourcesKeys
{
    public const string Required = "Required";
    public const string NotFound = "NotFound";
    public const string Deleted = "Deleted";
    public const string Created = "Created";
    public const string Success = "Success";
    public const string NotEmpty = "NotEmpty";
    public const string Updated = "Updated";
    public const string UnAuthorized = "UnAuthorized";
    public const string BadRequest = "BadRequest";
    public const string UnprocessableEntity = "UnprocessableEntity";
    public const string MaxLengthis100 = "MaxLengthis100";
    public const string MaxLengthis500 = "MaxLengthis500";
    public const string GreaterThanZero = "GreaterThan0";
    public const string GreaterThanStartDate = "GreaterThanStartDate";
    public const string IsExist = "IsExist";
    public const string IsNotExist = "IsNotExist";
    public const string DepartmementId = "DepartmementId";
    public const string PasswordNotEqualConfirmPass = "PasswordNotEqualConfirmPass";
    public const string EmailIsExist = "EmailIsExist";
    public const string UserNameIsExist = "UserNameIsExist";
    public const string FaildToAddUser = "FaildToAddUser";
    public const string UpdateFailed = "UpdateFailed";
    public const string DeletedFailed = "DeletedFailed";
    public const string ChangePassFailed = "ChangePassFailed";
    public const string UserName = "UserName";
    public const string Password = "Password";
    public const string UserNameIsNotExist = "UserNameIsNotExist";
    public const string PasswordNotCorrect = "PasswordNotCorrect";

    public const string AlgorithmIsWrong = "AlgorithmIsWrong";
    public const string TokenIsNotExpired = "TokenIsNotExpired";
    public const string RefreshTokenIsNotFound = "RefreshTokenIsNotFound";
    public const string RefreshTokenIsExpired = "RefreshTokenIsExpired";
    public const string TokenIsExpired = "TokenIsExpired";
    public const string AddFailed = "AddFailed";
    public const string RoleNotExist = "RoleNotExist";
    public const string RoleIsUsed = "RoleIsUsed";
    public const string RoleAlreadyExists = "RoleAlreadyExists";
    public const string CannotModifySystemRole = "CannotModifySystemRole";
    public const string UserIsNotFound = "UserIsNotFound";
    public const string FailedToRemoveOldRoles = "FailedToRemoveOldRoles";
    public const string FailedToUpdateUserRoles = "FailedToUpdateUserRoles";
    public const string FailedToAddNewRoles = "FailedToAddNewRoles";

    public const string FailedToUpdateClaims = "FailedToUpdateClaims";
    public const string FailedToAddNewClaims = "FailedToAddNewClaims";
    public const string FailedToRemoveOldClaims = "FailedToRemoveOldClaims";
    public const string Email = "Email";
    public const string Message = "Message";
    public const string SendEmailFailed = "SendEmailFailed";
    public const string EmailNotConfirmed = "EmailNotConfirmed";
    public const string TryToRegisterAgain = "TryToRegisterAgain";
    public const string ErrorWhenConfirmEmail = "ErrorWhenConfirmEmail";
    public const string ConfirmEmailDone = "ConfirmEmailDone";
    public const string TryAgainInAnotherTime = "TryAgainInAnotherTime";
    public const string InvaildCode = "InvaildCode";
    public const string NoImage = "NoImage";
    public const string FailedToUploadImage = "FailedToUploadImage";


    public const string EncryptDataFailed = "EncryptDataFailed";
    public const string DecryptDataFailed = "DecryptDataFailed";

    public const string AlreadyExists = "AlreadyExists";
    public const string Added = "Added";
    public const string NationalIdInvalid = "NationalIdInvalid";
    public const string NationalIdFormatInvalid = "NationalIdFormatInvalid";

    public const string UserIsPending = "UserIsPending";
    public const string UserIsInactive = "UserIsInactive";

    public const string CannotDeleteSystemRole = "CannotDeleteSystemRole";
    public const string PermissionNotExist = "PermissionNotExist";
    public const string DuplicatePermissions = "DuplicatePermissions";
    public const string DuplicateRoles = "DuplicateRoles";
    public const string ExactlyOneRole = "ExactlyOneRole";

    public const string AccountLocked = "AccountLocked";
    public const string EmailAlreadyConfirmed = "EmailAlreadyConfirmed";
    public const string ExternalLoginFailed = "ExternalLoginFailed";
    public const string InvalidCredentials = "InvalidCredentials";
    public const string InvalidEmail = "InvalidEmail";
    public const string PasswordMinLength = "PasswordMinLength";

    // Contacts
    public const string SpecialtyNotExist = "SpecialtyNotExist";
    public const string RegionNotExist = "RegionNotExist";
    public const string PhoneAlreadyExists = "PhoneAlreadyExists";
    public const string NameAccountAlreadyExists = "NameAccountAlreadyExists";
    public const string ContactNotExist = "ContactNotExist";
    public const string AlreadyAssigned = "AlreadyAssigned";
    public const string AssignFailed = "AssignFailed";
    public const string ContactApprovalForbidden = "ContactApprovalForbidden";
    public const string ContactApprovalInvalidStatus = "ContactApprovalInvalidStatus";
    public const string ContactApprovalConflict = "ContactApprovalConflict";

    // Doctor requests
    public const string DoctorNotExist = "DoctorNotExist";
    public const string ProductNotExist = "ProductNotExist";
    public const string RequestAlreadyExists = "RequestAlreadyExists";
    public const string RequestNotFound = "RequestNotFound";
    public const string DateCannotBeInThePast = "DateCannotBeInThePast";
    public const string ResponseDateBeforeRequestDate = "ResponseDateBeforeRequestDate";
    public const string RequestTypeInvalid = "RequestTypeInvalid";
    public const string RequestValueMustBePositive = "RequestValueMustBePositive";
    public const string RequestValueTooLarge = "RequestValueTooLarge";
    public const string ExpectedRevenueCannotBeNegative = "ExpectedRevenueCannotBeNegative";
    public const string ExpectedRevenueTooLarge = "ExpectedRevenueTooLarge";
    public const string RequestDescriptionTooLong = "RequestDescriptionTooLong";
    public const string MaxTwoDecimals = "MaxTwoDecimals";
    public const string StatusInvalid = "StatusInvalid";

    // Visits
    public const string VisitTypeInvalid = "VisitTypeInvalid";
    public const string CallTypeInvalid = "CallTypeInvalid";
    public const string DayPeriodInvalid = "DayPeriodInvalid";
    public const string LocationStatusInvalid = "LocationStatusInvalid";
    public const string VisitsPageNumberInvalid = "VisitsPageNumberInvalid";
    public const string VisitsPageSizeInvalid = "VisitsPageSizeInvalid";
    public const string VisitsSortByInvalid = "VisitsSortByInvalid";
    public const string VisitsSortDirInvalid = "VisitsSortDirInvalid";
    public const string VisitsDateRangeInvalid = "VisitsDateRangeInvalid";
    public const string VisitNotFound = "VisitNotFound";
    public const string VisitForbidden = "VisitForbidden";
    public const string DoubleRepNotAllowedForIndividual = "DoubleRepNotAllowedForIndividual";
    public const string DoubleRepRequired = "DoubleRepRequired";
    public const string DoubleRepSameAsCurrent = "DoubleRepSameAsCurrent";
    public const string DoubleMedRepNotFound = "DoubleMedRepNotFound";
    public const string MedRepNotExist = "MedRepNotExist";
    public const string DuplicateGift = "DuplicateGift";
    public const string GiftNotExist = "GiftNotExist";

    // Contacts
    public const string ContactNotFound = "ContactNotFound";
    public const string Forbidden = "Forbidden";
    public const string DuplicateProduct = "DuplicateProduct";
    public const string ProductNotFound = "ProductNotFound";
    public const string GiftNotFound = "GiftNotFound";
    public const string GiftCountInvalid = "GiftCountInvalid";
    public const string SamplesInvalid = "SamplesInvalid";
    public const string VisitDateInFuture = "VisitDateInFuture";
    public const string VisitDateTooOld = "VisitDateTooOld";
    public const string VisitTooFar = "VISIT_TOO_FAR";
    public const string CommentTooLong = "CommentTooLong";
    public const string LatitudeOutOfRange = "LatitudeOutOfRange";
    public const string LongitudeOutOfRange = "LongitudeOutOfRange";
    public const string AccuracyInvalid = "AccuracyInvalid";
    public const string AccuracyTooLow = "AccuracyTooLow";

    // Visit <-> PlanItem linking
    public const string PlanItemNotFound = "PlanItemNotFound";
    public const string PlanItemNotOwned = "PlanItemNotOwned";
    public const string PlanNotApproved = "PlanNotApproved";
    public const string PlanItemAlreadyLinked = "PlanItemAlreadyLinked";
    public const string PlanItemDateMismatch = "PlanItemDateMismatch";
    public const string PlanItemShiftMismatch = "PlanItemShiftMismatch";
    public const string PlanItemLinkConflict = "PlanItemLinkConflict";
    public const string LinkedPlanItemCannotBeRemoved = "LinkedPlanItemCannotBeRemoved";
    public const string LinkedPlanItemDateCannotChange = "LinkedPlanItemDateCannotChange";
    public const string LinkedPlanItemShiftCannotChange = "LinkedPlanItemShiftCannotChange";

    // Plan approvals
    public const string PlanNotFound = "PlanNotFound";
    public const string PlanReviewNoteRequired = "PlanReviewNoteRequired";
    public const string PlanReviewNoteMinLength = "PlanReviewNoteMinLength";
    public const string PlanReviewNoteMaxLength = "PlanReviewNoteMaxLength";
    public const string PlanInvalidStatusTransition = "PlanInvalidStatusTransition";
    // Expenses
    public const string ExpenseNotFound = "ExpenseNotFound";
    public const string ExpenseForbidden = "ExpenseForbidden";
    public const string ExpenseInvalidStatus = "ExpenseInvalidStatus";
    public const string ExpenseInvalidTransition = "ExpenseInvalidTransition";
    public const string ExpenseAlreadyReviewed = "ExpenseAlreadyReviewed";
    public const string ExpenseNotEditable = "ExpenseNotEditable";
    public const string ExpenseNotSubmittable = "ExpenseNotSubmittable";
    public const string ExpenseNotWithdrawable = "ExpenseNotWithdrawable";
    public const string ExpenseNotApprovable = "ExpenseNotApprovable";
    public const string ExpenseNotRejectable = "ExpenseNotRejectable";
    public const string ExpenseNotDeletable = "ExpenseNotDeletable";
    public const string ExpenseCityNotFound = "ExpenseCityNotFound";
    public const string ExpenseProjectNotFound = "ExpenseProjectNotFound";
    public const string ExpenseRejectionReasonRequired = "ExpenseRejectionReasonRequired";
    public const string ExpenseRejectionReasonMinLength = "ExpenseRejectionReasonMinLength";
    public const string ExpenseRejectionReasonMaxLength = "ExpenseRejectionReasonMaxLength";
    public const string ExpenseAmountRequired = "ExpenseAmountRequired";
    public const string ExpenseAmountInvalid = "ExpenseAmountInvalid";
    public const string ExpenseAmountDecimalPlaces = "ExpenseAmountDecimalPlaces";
    public const string ExpenseDateRequired = "ExpenseDateRequired";
    public const string ExpenseTypeRequired = "ExpenseTypeRequired";
    public const string ExpenseTypeInvalid = "ExpenseTypeInvalid";
    public const string ExpenseCityRequired = "ExpenseCityRequired";
    public const string ExpenseProjectRequired = "ExpenseProjectRequired";
    public const string ExpenseDescriptionMaxLength = "ExpenseDescriptionMaxLength";
    public const string ExpenseBillReferenceMaxLength = "ExpenseBillReferenceMaxLength";
}

