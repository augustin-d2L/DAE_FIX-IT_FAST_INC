using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace MainApp.Models
{
    [Flags]
    public enum Permission : long
    {
        NONE = 0,
        CREATE_TICKET = 1L << 0,
        EDIT_TICKET = 1L << 1,
        ADD_COMMENT = 1L << 2,

        TAKE_TICKET = 1L << 3,
        ASSIGN_TICKET = 1L << 4,
        ESCALATE_TICKET = 1L << 5,

        ARCHIVE_TICKET = 1L << 6,
       
        CREATE_CLIENT = 1L << 7,
        EDIT_CLIENT = 1L << 8,

        MANAGE_EMPLOYEES = 1L << 9,
        MANAGE_COMPANY = 1L << 10,
        MANAGE_ROLES = 1L << 11,
        MANAGE_DISTRICTS = 1L << 12,
        MANAGE_TICKETS = 1L << 13,
        MANAGE_TICKET_URGENCIES = 1L << 14,

        VIEW_STATS = 1L << 14,
        VIEW_WALLBOARD = 1L << 15,
        VIEW_KNOWLEDGE_BASE = 1L << 17,
        CREATE_KNOWLEDGE_ARTICLE = 1L << 18,
        MANAGE_KNOWLEDGE_BASE = 1L << 19,
        ALL = long.MaxValue
    }
    public static class PermissionExtensions
    {
        public static Permission CombinePermission(List<Permission> permissions)
        {
            Permission combinedPermission = Permission.NONE;
            foreach (var permission in permissions)
            {
                combinedPermission |= permission;
            }
            return combinedPermission;
        }

        public static bool HasPermission(Permission userPermissions, Permission permissionToCheck)
        {
            return (userPermissions & permissionToCheck) == permissionToCheck;
        }
    }
}
