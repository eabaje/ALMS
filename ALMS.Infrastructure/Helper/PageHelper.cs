using ALMS.Core;
using ALMS.Core.Interfaces.IUnitOfWork;
using ALMS.Core.Models;
using ALMS.Infrastructure.Helper;
using ALMS.Infrastructure.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using ALMS.Infrastructure.DbContexts;
using ALMS.Core.Models;


namespace ALMS.Infrastructure.Helper
{
    public static class PageHelper
    {


        private static IServiceProvider? _serviceProvider;
        private static ILogger? _logger;
        private static IWebHostEnvironment? _env;

        // Configure dependencies once in Program.cs
        public static void Configure(IServiceProvider serviceProvider, ILogger? logger = null, IWebHostEnvironment? env = null)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _env = env;
        }

        //public static SelectList ToSelectList<TEnum>(TEnum? selectedValue = null)
        //    where TEnum : struct, Enum
        //{
        //    var items = Enum.GetValues(typeof(TEnum))
        //        .Cast<TEnum>()
        //        .Select(e => new SelectListItem
        //        {
        //            Text = GetDescription(e),
        //            Value = Convert.ToInt32(e).ToString(),
        //            Selected = selectedValue != null && e.Equals(selectedValue)
        //        })
        //        .ToList();

        //    return new SelectList(items, "Value", "Text", selectedValue);
        //}


        public static SelectList ToSelectList<T>(
       IEnumerable<T>? items = null,
       string? valueField = null,
       string? textField = null,
       object? selectedValue = null)
        {
            var type = typeof(T);

            // ✅ CASE 1: Enum Type
            if (type.IsEnum)
            {
                var enumItems = Enum.GetValues(type)
                    .Cast<T>()
                    .Select(e => new SelectListItem
                    {
                        Text = GetEnumDescription(e),
                        Value = Convert.ToInt32(e).ToString(),
                        Selected = selectedValue != null && e.Equals(selectedValue)
                    })
                    .ToList();

                return new SelectList(enumItems, "Value", "Text", selectedValue);
            }

            // ✅ CASE 2: Model Collection
            if (items == null)
                throw new ArgumentNullException(nameof(items), "Items cannot be null for non-enum types.");

            if (string.IsNullOrEmpty(valueField) || string.IsNullOrEmpty(textField))
                throw new ArgumentException("For model types, both valueField and textField must be provided.");

            var valueProp = type.GetProperty(valueField, BindingFlags.Public | BindingFlags.Instance);
            var textProp = type.GetProperty(textField, BindingFlags.Public | BindingFlags.Instance);

            if (valueProp == null || textProp == null)
                throw new ArgumentException($"Invalid property names: '{valueField}' or '{textField}'");

            var modelItems = items
                .Select(item => new SelectListItem
                {
                    Value = valueProp.GetValue(item, null)?.ToString(),
                    Text = textProp.GetValue(item, null)?.ToString(),
                    Selected = selectedValue != null &&
                               valueProp.GetValue(item, null)?.ToString() == selectedValue.ToString()
                })
                .ToList();

            return new SelectList(modelItems, "Value", "Text", selectedValue);
        }
        private static string GetEnumDescription<T>(T enumValue)
        {
            var field = enumValue!.GetType().GetField(enumValue.ToString()!);
            var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
            return attribute?.Description ?? enumValue.ToString()!;
        }

        public static SelectList ToSelectList<TEnum>(TEnum? selectedValue = null)
             where TEnum : struct, Enum
        {
            if (!typeof(TEnum).IsEnum)
                throw new ArgumentException("TEnum must be an Enum type");

            var items = Enum.GetValues(typeof(TEnum))
                .Cast<TEnum>()
                .Select(e => new SelectListItem
                {
                    Text = GetDescription(e),
                    Value = Convert.ToInt32(e).ToString(),
                    Selected = selectedValue != null && e.Equals(selectedValue)
                })
                .ToList();

            return new SelectList(items, "Value", "Text", selectedValue);
        }



        /// <summary>
        /// Safely gets the Description attribute for an enum value, or the name if missing.
        /// </summary>
        public static string GetDescription(Enum value)
        {
            if (value == null) return string.Empty;

            var field = value.GetType().GetField(value.ToString());
            if (field == null) return value.ToString();

            var attribute = (DescriptionAttribute?)Attribute.GetCustomAttribute(field, typeof(DescriptionAttribute));
            return attribute?.Description ?? value.ToString();
        }


        /// ✅ Check if an employee exists
        public static Task<bool> CheckEmployeeAsync(string employeeId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrEmpty(employeeId)) return false;

                return await db.Users
                    .AsNoTracking()
                    .AnyAsync(c => c.Id == employeeId && c.IsEmployee);
            });

        // ✅ Get Employee Full Name
        public static Task<string> GetEmployeeNameAsync(string employeeId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(employeeId))
                    return string.Empty;

                var employee = await db.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == employeeId);

                return employee?.FullName ?? string.Empty;
            });

        // ✅ Get Client Contact Name by Client ID
        public static Task<string> GetClientNameAsync(string clientId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(clientId))
                    return string.Empty;

                var client = await db.Users
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.Id == clientId);

                return client?.ContactName ?? string.Empty;
            });

        // ✅ Get Project Title by Project Reference ID
        public static Task<string> GetProjectTitleAsync(string projectRefId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectRefId))
                    return string.Empty;

                var project = await db.CoCs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.RefID == projectRefId);

                return project?.ProjectTitle ?? string.Empty;
            });

        // ✅ Get Parameter Constant Value
        public static Task<string> GetParameterConstantAsync(string fieldName) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(fieldName))
                    return string.Empty;

                var parameter = await db.CoCParameters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.FieldName == fieldName);

                return parameter?.FieldValue ?? string.Empty;
            });

        // ✅ Get Parameter Name by Project RefID
        public static Task<string> GetParameterNameAsync(string projectRefId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectRefId))
                    return string.Empty;

                var parameter = await db.CoCParameters
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.RefID == projectRefId);

                return parameter?.FieldName ?? string.Empty;
            });

        // ✅ Get Parameter Result by Lab Sample ID + Field Name
        public static Task<string> GetParameterResultAsync(string labSampleId, string fieldName) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(labSampleId) || string.IsNullOrWhiteSpace(fieldName))
                    return string.Empty;

                var result = await db.JobResults
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.SampleId == labSampleId && c.Parameter == fieldName);

                return result?.Result ?? string.Empty;
            });

      
        // ✅ Get SampleId
        public static Task<string> GetSampleIdAsync(string projectId, string fieldName) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectId)) return string.Empty;

                var result = await db.JobResults
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.ProjectId == projectId && c.Parameter == fieldName);

                return result?.SampleId ?? string.Empty;
            });

        // ✅ Get Sample Name
        public static Task<string> GetSampleNameAsync(string projectId, string labSampleId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectId)) return string.Empty;

                var sample = await db.CoCSamples
                    .AsNoTracking()
                    .FirstOrDefaultAsync(c => c.RefID == projectId && c.LabSampleID == labSampleId);

                return sample?.LabSampleName ?? string.Empty;
            });

        // ✅ Get Job Assignee (ID or Name)
        public static Task<string> GetJobAssigneeAsync(string projectRefId, bool returnName = true) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectRefId)) return string.Empty;

                var job = await db.Jobs.AsNoTracking().FirstOrDefaultAsync(j => j.ProjectId == projectRefId);
                if (job == null || string.IsNullOrWhiteSpace(job.AssignedTo))
                    return string.Empty;

                if (!returnName)
                    return job.AssignedTo;

                var employee = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == job.AssignedTo);
                return employee?.FullName ?? string.Empty;
            });

        // ✅ Get Job Approver (ID or Name)
        public static Task<string> GetJobApproverAsync(string projectRefId, bool returnName = true) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectRefId)) return string.Empty;

                var job = await db.Jobs.AsNoTracking().FirstOrDefaultAsync(j => j.ProjectId == projectRefId);
                if (job == null || string.IsNullOrWhiteSpace(job.ApprovedBy))
                    return string.Empty;

                if (!returnName)
                    return job.ApprovedBy;

                var approver = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == job.ApprovedBy);
                return approver?.FullName ?? string.Empty;
            });

        // ✅ Get Latest Approval Status
        public static Task<string> GetLatestApprovalStatusAsync(string projectRefId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectRefId)) return string.Empty;

                var approval = await db.Approvals
                    .AsNoTracking()
                    .Where(a => a.ProjectId == projectRefId)
                    .OrderByDescending(a => a.ApprovalId)
                    .FirstOrDefaultAsync();

                return approval?.ApprovalStatus.ToString() ?? "No Approval Found";
            });

        // ✅ Get Job Status
        public static Task<string> GetJobStatusAsync(string projectRefId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(projectRefId)) return string.Empty;

                var job = await db.Jobs.AsNoTracking().FirstOrDefaultAsync(j => j.ProjectId == projectRefId);
                return job?.JobStatus.ToString() ?? "No Job Found";
            });

        // ✅ Get Employee Email
        public static Task<string> GetEmployeeEmailAsync(string employeeId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(employeeId)) return string.Empty;

                var employee = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == employeeId);
                return employee?.Email ?? string.Empty;
            });

        // ✅ Get Customer Email
        public static Task<string> GetCustomerEmailAsync(string clientId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrWhiteSpace(clientId)) return string.Empty;

                var client = await db.Users.AsNoTracking()
                    .FirstOrDefaultAsync(u => u.Id == clientId && u.IsEmployee == false);

                return client?.Email ?? string.Empty;
            });

        // ✅ Get Total Jobs Done
        public static Task<string> GetTotalJobsDoneAsync(string? userId = null) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                var query = db.CoCs.AsNoTracking();
                if (!string.IsNullOrEmpty(userId))
                    query = query.Where(c => c.CreatedBy == userId);

                var count = await query.CountAsync();
                return count.ToString();
            });

        // ✅ Get Total Incidents
        public static Task<string> GetTotalIncidentsAsync(string? userId = null) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                var query = db.Incidents.AsNoTracking();
                if (!string.IsNullOrEmpty(userId))
                    query = query.Where(i => i.CreatedBy == userId);

                var count = await query.CountAsync();
                return count.ToString();
            });

        // ✅ Get Total Customers
        public static Task<string> GetTotalCustomersAsync(string? userId = null) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                var query = db.Users.AsNoTracking().Where(u => !u.IsEmployee);
                if (!string.IsNullOrEmpty(userId))
                    query = query.Where(u => u.Id == userId);

                var count = await query.CountAsync();
                return count.ToString();
            });

        // ✅ Get Total Assets (sum of quantities)
        public static Task<string> GetTotalAssetsAsync(string? userId = null) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                var query = db.Assets.AsNoTracking();
                if (!string.IsNullOrEmpty(userId))
                    query = query.Where(a => a.CreatedBy == userId);

                var totalQty = await query.SumAsync(a => a.Qty);
                return totalQty.ToString();
            });

        // ✅ Check if Job Accepted by Client
        public static Task<bool> CheckJobAcceptedByClientAsync(string projectId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrEmpty(projectId)) return false;

                var jobFinished = await db.Jobs
                    .AsNoTracking()
                    .AnyAsync(j => j.ProjectId == projectId && j.JobStatus == JobStatus.ResultDocumented);

                var jobAccepted = await db.JobReviews
                    .AsNoTracking()
                    .AnyAsync(r => r.Job.ProjectId == projectId && r.Accepted);

                return jobFinished && jobAccepted;
            });
        /// <summary>
        /// Calculates job completion percentages based on user role (Guest, LabWorker, Admin).
        /// Returns a string summary like "ProjectA-80,ProjectB-60".
        /// </summary>
        // ✅ Get percentage of jobs done per user (based on role)
        public static Task<string> GetPercentageJobDoneAsync(string userId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrEmpty(userId))
                    return "0";

                string resultSummary = string.Empty;

                try
                {
                    // CUSTOMER
                    if (UserHelper.IsInRole("CUSTOMER"))
                    {
                        var customer = await db.Users
                            .AsNoTracking()
                            .FirstOrDefaultAsync(c => c.Id == userId);

                        if (customer == null) return "0";

                        var projects = await db.CoCs
                            .AsNoTracking()
                            .Where(p => p.ClientId == customer.Id)
                            .ToListAsync();

                        if (!projects.Any()) return "0";

                        foreach (var (prj, i) in projects.Select((p, i) => (p, i)))
                        {
                            var percentage = await GetApprovalPercentageAsync(prj.RefID) ?? "0";
                            resultSummary += $"{prj.ProjectTitle}-{percentage}" + (i < projects.Count - 1 ? "," : "");
                        }
                    }

                    // LABTECH
                    else if (UserHelper.IsInRole("LABTECH"))
                    {
                        var jobs = await db.Jobs
                            .AsNoTracking()
                            .Where(j => j.AssignedTo == userId)
                            .OrderByDescending(j => j.JobId)
                            .Take(5)
                            .ToListAsync();

                        if (!jobs.Any()) return "0";

                        foreach (var (job, i) in jobs.Select((j, i) => (j, i)))
                        {
                            var percentage = await GetApprovalPercentageAsync(job.ProjectId) ?? "0";

                            var project = await db.CoCs
                                .AsNoTracking()
                                .FirstOrDefaultAsync(c => c.RefID == job.ProjectId);

                            resultSummary += $"{project?.ProjectTitle ?? "Unknown"}-{percentage}" +
                                             (i < jobs.Count - 1 ? "," : "");
                        }
                    }

                    // ADMIN or OTHER
                    else
                    {
                        var jobsList = await db.Jobs
                            .AsNoTracking()
                            .ToListAsync();

                        if (!jobsList.Any()) return "0";

                        foreach (var (job, i) in jobsList.Select((j, i) => (j, i)))
                        {
                            var percentage = await GetApprovalPercentageAsync(job.ProjectId) ?? "0";

                            var project = await db.CoCs
                                .AsNoTracking()
                                .FirstOrDefaultAsync(c => c.RefID == job.ProjectId);

                            resultSummary += $"{project?.ProjectTitle ?? "Unknown"}-{percentage}" +
                                             (i < jobsList.Count - 1 ? "," : "");
                        }
                    }

                    return resultSummary;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error in GetPercentageJobDoneAsync for user {UserId}", userId);
                    return "0";
                }
            });

        // ✅ Get project approval percentage
        public static Task<string> GetApprovalPercentageAsync(string projectId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrEmpty(projectId)) return "0";

                try
                {
                    var approval = await db.Approvals
                        .AsNoTracking()
                        .Where(p => p.ProjectId == projectId)
                        .OrderByDescending(p => p.ApprovalId)
                        .FirstOrDefaultAsync();

                    return approval?.PercentageComplete ?? "0";
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error retrieving approval percentage for project {ProjectId}", projectId);
                    return "0";
                }
            });

        // ✅ Save Notification (checks if job is completed and accepted)
        public static Task<bool> SaveNotificationAsync(string projectId) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                if (string.IsNullOrEmpty(projectId)) return false;

                try
                {
                    var jobFinished = await db.Jobs
                        .AsNoTracking()
                        .AnyAsync(j => j.ProjectId == projectId && j.JobStatus == JobStatus.ResultDocumented);

                    var jobAccepted = await db.JobReviews
                        .AsNoTracking()
                        .AnyAsync(r => r.Job.ProjectId == projectId && r.Accepted);

                    return jobFinished && jobAccepted;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error checking job acceptance for project {ProjectId}", projectId);
                    return false;
                }
            });

        // ✅ Create Notification
        public static Task<bool> CreateNotificationAsync(Notifications notification) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                try
                {
                    if (notification == null)
                    {
                        _logger?.LogWarning("Attempted to create a null notification.");
                        return false;
                    }

                    notification.NotifyDate ??= DateTime.UtcNow;

                    await db.Notifications.AddAsync(notification);
                    await db.SaveChangesAsync();

                    _logger?.LogInformation("✅ Notification created successfully for recipient {Recipient}", notification.Recipient);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error creating notification for recipient {Recipient}", notification?.Recipient);
                    return false;
                }
            });

        // ✅ Get all notifications
        public static Task<IEnumerable<Notifications>> GetAllNotificationsAsync() =>
            DbContextHelper.WithDbAsync(async db =>
            {
                try
                {
                    return await db.Notifications.AsNoTracking().ToListAsync();
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error fetching all notifications.");
                    return Enumerable.Empty<Notifications>();
                }
            });

        // ✅ Get notification by ID
        public static Task<Notifications?> GetNotificationByIdAsync(int id) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                try
                {
                    return await db.Notifications.AsNoTracking().FirstOrDefaultAsync(n => n.Id == id);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error fetching notification with ID {Id}", id);
                    return null;
                }
            });
        // ✅ UPDATE Notification
        // ✅ UPDATE Notification
        public static Task<bool> UpdateNotificationAsync(Notifications updatedNotification) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                try
                {
                    if (updatedNotification == null)
                    {
                        _logger?.LogWarning("⚠️ Null notification passed to UpdateNotificationAsync.");
                        return false;
                    }

                    var existing = await db.Notifications.FirstOrDefaultAsync(n => n.NotifyId == updatedNotification.NotifyId);
                    if (existing == null)
                    {
                        _logger?.LogWarning("⚠️ Notification not found for update: ID {Id}", updatedNotification.NotifyId);
                        return false;
                    }

                    existing.NotifyDate = updatedNotification.NotifyDate ?? existing.NotifyDate;
                    existing.Type = updatedNotification.Type ?? existing.Type;
                    existing.Recipient = updatedNotification.Recipient ?? existing.Recipient;

                    db.Notifications.Update(existing);
                    await db.SaveChangesAsync();

                    _logger?.LogInformation("✅ Notification ID {Id} updated successfully.", updatedNotification.NotifyId);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error updating notification ID: {Id}", updatedNotification?.NotifyId);
                    return false;
                }
            });

        // ✅ DELETE Notification
        public static Task<bool> DeleteNotificationAsync(int id) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                try
                {
                    var notification = await db.Notifications.FirstOrDefaultAsync(n => n.NotifyId == id);
                    if (notification == null)
                    {
                        _logger?.LogWarning("⚠️ Notification not found for deletion: ID {Id}", id);
                        return false;
                    }

                    db.Notifications.Remove(notification);
                    await db.SaveChangesAsync();

                    _logger?.LogInformation("✅ Notification ID {Id} deleted successfully.", id);
                    return true;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error deleting notification ID: {Id}", id);
                    return false;
                }
            });

        // ✅ Get Full File URL for a Project
        public static Task<string?> GetFileUrlAsync(string projectId, string projectTitle) =>
            DbContextHelper.WithDbAsync(async db =>
            {
                try
                {
                    var job = await db.Jobs
                        .AsNoTracking()
                        .FirstOrDefaultAsync(j => j.ProjectId == projectId);

                    if (job == null || string.IsNullOrEmpty(job.FileName) || _env == null)
                        return null;

                    string sanitizedTitle = RemoveWhitespace(projectTitle);
                    string filePath = Path.Combine(_env.WebRootPath, "Uploads", sanitizedTitle, job.FileName);

                    return File.Exists(filePath) ? filePath : null;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error getting file URL for project {ProjectId}", projectId);
                    return null;
                }
            });

        // ✅ Calculate Job End Date
        public static Task<DateTime?> GetEndDateAsync(string projectId) =>
            DbContextHelper.WithDbAsync<DateTime?>(async db =>
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(projectId))
                        return (DateTime?)null;

                    var job = await db.Jobs
                        .AsNoTracking()
                        .FirstOrDefaultAsync(j => j.ProjectId == projectId);

                    if (job == null || string.IsNullOrEmpty(job.DaysLeft) || job.ApprovalDate == null)
                        return (DateTime?)null;

                    if (int.TryParse(job.DaysLeft, out int days))
                        return job.ApprovalDate.Value.AddDays(days);

                    return (DateTime?)null;
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "❌ Error calculating end date for project {ProjectId}", projectId);
                    return (DateTime?)null;
                }
            });

        //public static async Task<DateTime?> GetEndDateAsync(string projectId)
        //{ 
        //    var job = (await _unitOfWork.Jobs.FindAsync(p => p.ProjectId == projectId)).FirstOrDefault();
        //    if (job == null || string.IsNullOrEmpty(job.DaysLeft) || job.ApprovalDate == null) return null; 
        //    return job.ApprovalDate.Value.AddDays(int.Parse(job.DaysLeft)); }


        // ✅ Utility: Remove Whitespace

        //public static string RemoveWhitespace(string input)
        //{
        //    if (string.IsNullOrWhiteSpace(input))
        //        return string.Empty;

        //    Span<char> buffer = stackalloc char[input.Length];
        //    int j = 0;
        //    foreach (var c in input)
        //    {
        //        if (!char.IsWhiteSpace(c))
        //            buffer[j++] = c;
        //    }

        //    return new string(buffer[..j]);
        //}


        //public static async Task<string> UploadImageAsync(IFormFile file, int? width = null, int? height = null)
        //{
        //    if (file == null || file.Length == 0)
        //        throw new ArgumentException("No file was uploaded.");

        //    // Validate file type
        //    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        //    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        //    if (!allowedExtensions.Contains(extension))
        //        throw new InvalidOperationException("Only image files (.jpg, .jpeg, .png, .gif) are allowed.");

        //    // Build upload path using IWebHostEnvironment
        //    var uploadFolder = Path.Combine(_env.WebRootPath, "Uploads", "img");
        //    if (!Directory.Exists(uploadFolder))
        //        Directory.CreateDirectory(uploadFolder);

        //    // Generate safe, unique file name
        //    var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
        //    var timeStamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        //    var safeFileName = $"{fileNameWithoutExt}_{timeStamp}{extension}";
        //    var filePath = Path.Combine(uploadFolder, safeFileName);

        //    // Copy and resize if requested
        //    using (var memoryStream = new MemoryStream())
        //    {
        //        await file.CopyToAsync(memoryStream);
        //        memoryStream.Position = 0;

        //        using (var originalImage = System.Drawing.Image.FromStream(memoryStream))
        //        {
        //            int targetWidth = width ?? originalImage.Width;
        //            int targetHeight = height ?? originalImage.Height;

        //            // Resize if requested
        //            using (var resizedImage = new Bitmap(originalImage, new Size(targetWidth, targetHeight)))
        //            {
        //                resizedImage.Save(filePath);
        //            }
        //        }
        //    }

        //    return safeFileName;
        //}

        public static async Task<string> UploadFileAsync(IFormFile file, string folderPath, string projectId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file upload.");

            string sanitizedFolder = PageHelper.RemoveWhitespace(folderPath);
            string uploadDir = Path.Combine(_env.WebRootPath, "Uploads", sanitizedFolder);

            if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

            string extension = Path.GetExtension(file.FileName);
            string fileName = $"{projectId}_{DateTime.Now:MMddyyHHmmss}{extension}";
            string filePath = Path.Combine(uploadDir, fileName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        public static async Task<string> UploadImageAsync(IFormFile file, int? width = null, int? height = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file was uploaded.");

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Only image files (.jpg, .jpeg, .png, .gif) are allowed.");

            var uploadFolder = Path.Combine(_env.WebRootPath, "Uploads", "img");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);

            var fileNameWithoutExt = Path.GetFileNameWithoutExtension(file.FileName);
            var timeStamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
            var safeFileName = $"{fileNameWithoutExt}_{timeStamp}{extension}";
            var filePath = Path.Combine(uploadFolder, safeFileName);

            using (var image = await SixLabors.ImageSharp.Image.LoadAsync(file.OpenReadStream()))
            {
                int targetWidth = width ?? image.Width;
                int targetHeight = height ?? image.Height;

                // Resize only if different from original
                if (targetWidth != image.Width || targetHeight != image.Height)
                {
                    image.Mutate(x => x.Resize(targetWidth, targetHeight));
                }

                // Save the image in the same format as uploaded
                switch (extension)
                {
                    case ".jpg":
                    case ".jpeg":
                        await image.SaveAsync(filePath, new JpegEncoder());
                        break;
                    case ".png":
                        await image.SaveAsync(filePath, new PngEncoder());
                        break;
                    case ".gif":
                        await image.SaveAsync(filePath, new GifEncoder());
                        break;
                }
            }

            return safeFileName;
        }


        /// <summary>
        /// Gets a file name from a URL.
        /// </summary>
        public static string GetUrlFileName(string url)
        {
            var parts = url.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            return Path.GetFileNameWithoutExtension(parts.Last());
        }

       

        /// <summary>
        /// Downloads and returns an image from a URL.
        /// </summary>
        public static async Task<Bitmap?> GetImageFromUrlAsync(string url)
        {
            if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
                return null;

            using var ms = new MemoryStream();
            var request = WebRequest.Create(url);

            using var response = await request.GetResponseAsync();
            await using var stream = response.GetResponseStream();

            await stream.CopyToAsync(ms);
            return new Bitmap(ms);
        }




        /// <summary>
        /// Scales an image to the desired width and height.
        /// </summary>
        public static Bitmap ScaleImage(System.Drawing.Image original, int width, int height)
        {
            var dest = new Bitmap(width, height);
            dest.SetResolution(original.HorizontalResolution, original.VerticalResolution);

            using (var g = Graphics.FromImage(dest))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, width, height);
            }

            return dest;
        }

        public static string GetEnumDescription(this Enum enumValue)
        {
            var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());

            var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

            return descriptionAttributes.Length > 0 ? descriptionAttributes[0].Description : enumValue.ToString();
        }
        public static IEnumerable<ClientEnum> EnumToList<T>(T enumType, bool showDesc = true) where T : Type
        {
            foreach (var value in Enum.GetValues(enumType))
                if (!showDesc)
                {
                    yield return new ClientEnum { Key = (int)Enum.Parse(enumType, value.ToString()), Value = value.ToString() };


                }
                else
                {

                    yield return new ClientEnum { Key = (int)Enum.Parse(enumType, value.ToString()), Value = ToDescriptionString(value) };
                }

        }

        public static bool IsNull(this object T)
        {
            return T == null;
        }


        public static bool CheckField(string fld, string tbl, IConfiguration configuration)
        {
            // Get connection string from appsettings.json
            string sqlConnectionString = configuration.GetConnectionString("PostgresConnection");

            using var conn = new NpgsqlConnection(sqlConnectionString);
            conn.Open();

            // PostgreSQL system catalog query
            string query = @"
            SELECT column_name 
            FROM information_schema.columns 
            WHERE table_name = @TableName AND column_name = @ColumnName;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TableName", tbl);
            cmd.Parameters.AddWithValue("@ColumnName", fld);

            using var reader = cmd.ExecuteReader();
            return reader.HasRows; // true if field exists
        }
        public static string GetDescription<T>(this T e) where T : IConvertible
        {
            if (e is Enum)
            {
                Type type = e.GetType();
                Array values = System.Enum.GetValues(type);

                foreach (int val in values)
                {
                    if (val == e.ToInt32(CultureInfo.InvariantCulture))
                    {
                        var memInfo = type.GetMember(type.GetEnumName(val));
                        var descriptionAttribute = memInfo[0]
                            .GetCustomAttributes(typeof(DescriptionAttribute), false)
                            .FirstOrDefault() as DescriptionAttribute;

                        if (descriptionAttribute != null)
                        {
                            return descriptionAttribute.Description;
                        }
                    }
                }
            }

            return null; // could also return string.Empty


            // return description;
        }
        public static async Task<string?> GetCompanyAsync(string username, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("PostgresConnection");

            await using var conn = new NpgsqlConnection(connectionString);
            await conn.OpenAsync();

            string query = "SELECT \"Company\" FROM \"AspNetUsers\" WHERE \"UserName\" = @UserName LIMIT 1;";

            await using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@UserName", username);

            var result = await cmd.ExecuteScalarAsync();
            return result?.ToString();
        }

        public static class DropdownHelper
        {
            public static IEnumerable<SelectListItem> GetDropDownList<T>(
                string textProperty,
                string valueProperty,
                IEnumerable<T> items,
                string selectedValue = ""
            ) where T : class
            {
                var list = new List<SelectListItem>
        {
            new SelectListItem { Text = "-Please select-", Value = string.Empty }
        };

                if (items == null || !items.Any())
                    return list;

                // Cache PropertyInfo (avoid repeated reflection)
                PropertyInfo? textProp = typeof(T).GetProperty(textProperty);
                PropertyInfo? valueProp = typeof(T).GetProperty(valueProperty);

                if (textProp == null || valueProp == null)
                    throw new ArgumentException("Invalid property names provided.");

                var data = items.Select(item => new SelectListItem
                {
                    Text = textProp.GetValue(item)?.ToString() ?? string.Empty,
                    Value = valueProp.GetValue(item)?.ToString() ?? string.Empty,
                    Selected = !string.IsNullOrEmpty(selectedValue) &&
                               valueProp.GetValue(item)?.ToString() == selectedValue
                });

                list.AddRange(data);
                return list;
            }
        }

        public static string RemoveWhitespace(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return new string(input.Where(c => !char.IsWhiteSpace(c)).ToArray());
        }

        //public static string RemoveWhitespace(this string input)
        //{
        //    int j = 0, inputlen = input.Length;
        //    char[] newarr = new char[inputlen];

        //    for (int i = 0; i < inputlen; ++i)
        //    {
        //        char tmp = input[i];

        //        if (!char.IsWhiteSpace(tmp))
        //        {
        //            newarr[j] = tmp;
        //            ++j;
        //        }
        //    }
        //    return new String(newarr, 0, j);
        //}

        public static string GetAutoNumber(string prefix,string tbl) {
            var result = "";
            var d = DateTime.Now.ToString();
            string[] a = d.IndexOf('/')>0? d.Split('/'): d.Split('-');
            string[] c = a[2].Split(' ');


        string b = a[0] + a[1] + c[0];

         prefix= (prefix !=null) ? prefix + "-": "";

           

        return   result = prefix + RandomCodeGeneration.Generate(4,5,false,true) + "-" + b;
        }

       
        public static string ToDescriptionString(this object val)
        {
            DescriptionAttribute[] attributes = (DescriptionAttribute[])val
               .GetType()
               .GetField(val.ToString())
               .GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : string.Empty;
        }
        //public static string GetEnumDescription(this Enum enumValue)
        //{
        //    var fieldInfo = enumValue.GetType().GetField(enumValue.ToString());

        //    var descriptionAttributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);

        //    return descriptionAttributes.Length > 0 ? descriptionAttributes[0].Description : enumValue.ToString();
        //}
        //public static IEnumerable<ClientEnum> EnumToList<T>(T enumType ,bool showDesc=true) where T : Type
        //{
        //    foreach (var value in Enum.GetValues(enumType))
        //        if (!showDesc) { 
        //        yield return new ClientEnum { Key = (int)Enum.Parse(enumType, value.ToString()), Value = value.ToString() };


        //  }
        //        else
        //        {

        //            yield return new ClientEnum { Key = (int)Enum.Parse(enumType, value.ToString()), Value = ToDescriptionString(value) };
        //        }     

        //}


        public static class RandomCodeGeneration
        {
            // Define default min and max password lengths.
            private static int DEFAULT_MIN_PASSWORD_LENGTH = 8;
            private static int DEFAULT_MAX_PASSWORD_LENGTH = 10;

            // Define supported password characters divided into groups.
            // You can add (or remove) characters to (from) these groups.
            private static string PASSWORD_CHARS_LCASE = "abcdefgijkmnopqrstwxyz";
            private static string PASSWORD_CHARS_UCASE = "ABCDEFGHJKLMNPQRSTWXYZ";
            private static string PASSWORD_CHARS_NUMERIC = "0123456789";
            private static string PASSWORD_CHARS_SPECIAL = "*$-+?_&=!%{}/";

            /// <summary>
            /// Generates a random password.
            /// </summary>
            /// <returns>
            /// Randomly generated password.
            /// </returns>
            /// <remarks>
            /// The length of the generated password will be determined at
            /// random. It will be no shorter than the minimum default and
            /// no longer than maximum default.
            /// </remarks>
            public static string Generate()
            {
                return Generate(DEFAULT_MIN_PASSWORD_LENGTH,
                                DEFAULT_MAX_PASSWORD_LENGTH, false);
            }

            /// <summary>
            /// Generates a random password of the exact length.
            /// </summary>
            /// <param name="length">
            /// Exact password length.
            /// </param>
            /// <returns>
            /// Randomly generated password.
            /// </returns>
            public static string Generate(int length, bool isMerchantCode)
            {
                return Generate(length, length, isMerchantCode);
            }

            /// <summary>
            /// Generates a random password.
            /// </summary>
            /// <param name="minLength">
            /// Minimum password length.
            /// </param>
            /// <param name="maxLength">
            /// Maximum password length.
            /// </param>
            /// <returns>
            /// Randomly generated password.
            /// </returns>
            /// <remarks>
            /// The length of the generated password will be determined at
            /// random and it will fall with the range determined by the
            /// function parameters.
            /// </remarks>
            public static string Generate(int minLength,
                                          int maxLength, bool isAlphaNum, bool isNumberOnly = false)
            {
                // Make sure that input parameters are valid.
                if (minLength <= 0 || maxLength <= 0 || minLength > maxLength)
                    return null;

                // Create a local array containing supported password characters
                // grouped by types. You can remove character groups from this
                // array, but doing so will weaken the password strength.
                char[][] charGroups = new char[][]
                    {
                    PASSWORD_CHARS_LCASE.ToCharArray(),
                    PASSWORD_CHARS_UCASE.ToCharArray(),
                    PASSWORD_CHARS_NUMERIC.ToCharArray(),
                    PASSWORD_CHARS_SPECIAL.ToCharArray()
                    };

                // code has only uppercase letters and numbers
                if (isAlphaNum)
                {
                    charGroups = new char[][]
                    {
                    PASSWORD_CHARS_UCASE.ToCharArray(),
                    PASSWORD_CHARS_NUMERIC.ToCharArray(),
                    };
                }

                // has only numbers
                if (isNumberOnly)
                {
                    charGroups = new char[][]
                    {
                    PASSWORD_CHARS_NUMERIC.ToCharArray(),
                    };
                }

                // Use this array to track the number of unused characters in each
                // character group.
                int[] charsLeftInGroup = new int[charGroups.Length];

                // Initially, all characters in each group are not used.
                for (int i = 0; i < charsLeftInGroup.Length; i++)
                    charsLeftInGroup[i] = charGroups[i].Length;

                // Use this array to track (iterate through) unused character groups.
                int[] leftGroupsOrder = new int[charGroups.Length];

                // Initially, all character groups are not used.
                for (int i = 0; i < leftGroupsOrder.Length; i++)
                    leftGroupsOrder[i] = i;

                // Because we cannot use the default randomizer, which is based on the
                // current time (it will produce the same "random" number within a
                // second), we will use a random number generator to seed the
                // randomizer.

                // Use a 4-byte array to fill it with random bytes and convert it then
                // to an integer value.
                byte[] randomBytes = new byte[4];

                // Generate 4 random bytes.
                RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider();
                rng.GetBytes(randomBytes);

                // Convert 4 bytes into a 32-bit integer value.
                int seed = BitConverter.ToInt32(randomBytes, 0);

                // Now, this is real randomization.
                Random random = new Random(seed);

                // This array will hold password characters.
                char[] password = null;

                // Allocate appropriate memory for the password.
                if (minLength < maxLength)
                    password = new char[random.Next(minLength, maxLength + 1)];
                else
                    password = new char[minLength];

                // Index of the next character to be added to password.
                int nextCharIdx;

                // Index of the next character group to be processed.
                int nextGroupIdx;

                // Index which will be used to track not processed character groups.
                int nextLeftGroupsOrderIdx;

                // Index of the last non-processed character in a group.
                int lastCharIdx;

                // Index of the last non-processed group.
                int lastLeftGroupsOrderIdx = leftGroupsOrder.Length - 1;

                // Generate password characters one at a time.
                for (int i = 0; i < password.Length; i++)
                {
                    // If only one character group remained unprocessed, process it;
                    // otherwise, pick a random character group from the unprocessed
                    // group list. To allow a special character to appear in the
                    // first position, increment the second parameter of the Next
                    // function call by one, i.e. lastLeftGroupsOrderIdx + 1.
                    if (lastLeftGroupsOrderIdx == 0)
                        nextLeftGroupsOrderIdx = 0;
                    else
                        nextLeftGroupsOrderIdx = random.Next(0,
                                                             lastLeftGroupsOrderIdx);

                    // Get the actual index of the character group, from which we will
                    // pick the next character.
                    nextGroupIdx = leftGroupsOrder[nextLeftGroupsOrderIdx];

                    // Get the index of the last unprocessed characters in this group.
                    lastCharIdx = charsLeftInGroup[nextGroupIdx] - 1;

                    // If only one unprocessed character is left, pick it; otherwise,
                    // get a random character from the unused character list.
                    if (lastCharIdx == 0)
                        nextCharIdx = 0;
                    else
                        nextCharIdx = random.Next(0, lastCharIdx + 1);

                    // Add this character to the password.
                    password[i] = charGroups[nextGroupIdx][nextCharIdx];

                    // If we processed the last character in this group, start over.
                    if (lastCharIdx == 0)
                        charsLeftInGroup[nextGroupIdx] =
                                                  charGroups[nextGroupIdx].Length;
                    // There are more unprocessed characters left.
                    else
                    {
                        // Swap processed character with the last unprocessed character
                        // so that we don't pick it until we process all characters in
                        // this group.
                        if (lastCharIdx != nextCharIdx)
                        {
                            char temp = charGroups[nextGroupIdx][lastCharIdx];
                            charGroups[nextGroupIdx][lastCharIdx] =
                                        charGroups[nextGroupIdx][nextCharIdx];
                            charGroups[nextGroupIdx][nextCharIdx] = temp;
                        }
                        // Decrement the number of unprocessed characters in
                        // this group.
                        charsLeftInGroup[nextGroupIdx]--;
                    }

                    // If we processed the last group, start all over.
                    if (lastLeftGroupsOrderIdx == 0)
                        lastLeftGroupsOrderIdx = leftGroupsOrder.Length - 1;
                    // There are more unprocessed groups left.
                    else
                    {
                        // Swap processed group with the last unprocessed group
                        // so that we don't pick it until we process all groups.
                        if (lastLeftGroupsOrderIdx != nextLeftGroupsOrderIdx)
                        {
                            int temp = leftGroupsOrder[lastLeftGroupsOrderIdx];
                            leftGroupsOrder[lastLeftGroupsOrderIdx] =
                                        leftGroupsOrder[nextLeftGroupsOrderIdx];
                            leftGroupsOrder[nextLeftGroupsOrderIdx] = temp;
                        }
                        // Decrement the number of unprocessed groups.
                        lastLeftGroupsOrderIdx--;
                    }
                }

                // Convert password characters into a string and return the result.
                return new string(password);
            }







        }





    }



}
