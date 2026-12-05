using ERPSolutions.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace ERPSolutions.Services
{

    public class SidebarMenuService : ISidebarMenuService
    {
        private readonly string _connectionString;

        public SidebarMenuService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<SidebarMenuItem> GetSidebarMenu(string userId)
        {
            var menuItems = new List<SidebarMenuItem>();

            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("GetSidebarMenuByUser", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    // Never pass a null UserId: the procedure rejects a missing parameter.
                    command.Parameters.AddWithValue("@UserId", userId ?? (object)string.Empty);

                    connection.Open();
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var item = new SidebarMenuItem
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                MainMenu = reader["MainMenu"].ToString(),
                                SubMenuItem = reader["SubMenuItem"].ToString(),
                                Controller = reader["Controller"].ToString(),
                                Action = reader["Action"].ToString(),
                                Permission = reader["Permission"].ToString(),
                                Icon = reader["Icon"] == DBNull.Value ? null : reader["Icon"].ToString()
                            };
                            menuItems.Add(item);
                        }
                    }
                }
            }

            return menuItems;
        }

    }

}
