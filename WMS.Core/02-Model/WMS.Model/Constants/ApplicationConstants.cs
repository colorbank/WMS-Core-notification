namespace WMS.Model.Constants;

/// <summary>
/// Application-wide constants
/// Centralized location for all constant values used across the application
/// </summary>
public static class ApplicationConstants
{
    #region Application Info
    public const string ApplicationName = "WMS Enterprise";
    public const string ApplicationVersion = "1.0.0";
    public const string ApplicationDescription = "Warehouse Management System";
    public const string CompanyName = "WMS Team";
    #endregion

    #region Database
    public static class Database
    {
        public const string DefaultConnectionName = "SqlConnection";
        public const string MongoConnectionName = "MongoConnection";
        public const string DefaultDatabaseName = "WMSDB";
        public const int CommandTimeout = 30; // seconds
        public const int MaxRetryCount = 3;
    }
    #endregion

    #region Pagination
    public static class Pagination
    {
        public const int DefaultPageSize = 10;
        public const int MaxPageSize = 100;
        public const int DefaultPageIndex = 1;
    }
    #endregion

    #region Cache
    public static class Cache
    {
        public const int DefaultSlidingExpirationMinutes = 5;
        public const int DefaultAbsoluteExpirationMinutes = 60;
        public const string ProductCacheKeyPrefix = "product_";
        public const string CategoryCacheKeyPrefix = "category_";
    }
    #endregion

    #region Validation
    public static class Validation
    {
        public const int MaxNameLength = 200;
        public const int MaxDescriptionLength = 1000;
        public const int MaxSKULength = 50;
        public const int MinPasswordLength = 8;
        public const decimal MinPrice = 0.01m;
        public const int MinStockQuantity = 0;
    }
    #endregion

    #region Messages
    public static class Messages
    {
        // Success messages
        public const string CreateSuccess = "{0} created successfully";
        public const string UpdateSuccess = "{0} updated successfully";
        public const string DeleteSuccess = "{0} deleted successfully";
        
        // Error messages
        public const string CreateError = "Failed to create {0}";
        public const string UpdateError = "Failed to update {0}";
        public const string DeleteError = "Failed to delete {0}";
        public const string NotFoundError = "{0} not found";
        public const string DuplicateError = "{0} already exists";
        public const string ValidationError = "Validation failed";
        public const string UnexpectedError = "An unexpected error occurred";
        
        // Warning messages
        public const string DeleteWarning = "Are you sure you want to delete this {0}?";
        public const string UnsavedChangesWarning = "You have unsaved changes";
    }
    #endregion

    #region Roles
    public static class Roles
    {
        public const string Administrator = "Administrator";
        public const string Manager = "Manager";
        public const string User = "User";
        public const string Viewer = "Viewer";
    }
    #endregion

    #region API
    public static class Api
    {
        public const string BaseRoute = "api";
        public const string DefaultVersion = "v1";
        public const int DefaultTimeout = 30; // seconds
        public const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss";
    }
    #endregion

    #region File Upload
    public static class FileUpload
    {
        public const int MaxFileSizeInMB = 5;
        public const long MaxFileSizeInBytes = MaxFileSizeInMB * 1024 * 1024;
        public static readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png", ".gif" };
        public static readonly string[] AllowedDocumentExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx" };
    }
    #endregion

    #region Regular Expressions
    public static class RegularExpressions
    {
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string PhoneNumber = @"^\+?[1-9]\d{1,14}$";
        public const string SKU = @"^[A-Z0-9\-]+$";
        public const string Alphanumeric = @"^[a-zA-Z0-9]+$";
    }
    #endregion

    #region Product Status
    public static class ProductStatuses
    {
        public const string Active = "Active";
        public const string Inactive = "Inactive";
        public const string Discontinued = "Discontinued";
    }
    #endregion

    #region Order Status
    public static class OrderStatuses
    {
        public const string Pending = "Pending";
        public const string Processing = "Processing";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
        public const string Shipped = "Shipped";
        public const string Delivered = "Delivered";
    }
    #endregion
}
