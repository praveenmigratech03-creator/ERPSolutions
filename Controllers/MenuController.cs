using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Claims;
using System.Threading.Tasks;

public class MenuController : Controller
{
    private readonly IConfiguration _config;
    public MenuController(IConfiguration config) { _config = config; }

    [HttpGet]
    public async Task<IActionResult> SearchSubMenu(string keyword)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(keyword))
            return Json(new List<object>());

        var results = new List<object>();
        var connStr = _config.GetConnectionString("DefaultConnection");
       // using var conn = new SqlConnection(connStr);
        using var conn = new SqlConnection(connStr);
        using var cmd = new SqlCommand(@"
             SELECT distinct  MainMenu, SubMenuItem,t3.Controller,t3.Action   
             FROM AspNetUserRoles t1
             inner join AspnetRolePermission t2 on t2.RoleId = t1.RoleId
             inner join SidebarMenu t3 on t3.Id = t2.PermissionId
             WHERE UserId = @UserId AND (MainMenu LIKE @kw OR SubMenuItem LIKE @kw)
            ORDER BY MainMenu, SubMenuItem,t3.Controller,t3.Action", conn);
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@kw", $"%{keyword}%");
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new
            {
                mainMenu = reader["MainMenu"].ToString(),
                subMenu = reader["SubMenuItem"].ToString(),
                controller = reader["Controller"].ToString(),
                action = reader["Action"].ToString()
            });
        }
        return Json(results);
    }
    [HttpPost]
    public async Task<IActionResult> AddFavorite([FromBody] FavoriteRequest req)
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(req.controller) || string.IsNullOrEmpty(req.action))
            return BadRequest();

        var connStr = _config.GetConnectionString("DefaultConnection");
        using var conn = new SqlConnection(connStr);
        using var cmd = new SqlCommand("AddUserFavoriteMenu", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@UserId", userId);
        cmd.Parameters.AddWithValue("@Controller", req.controller);
        cmd.Parameters.AddWithValue("@Action", req.action);
        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
        return Ok();
    }
    [HttpGet]
    public async Task<IActionResult> GetFavorites()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
            return Json(new List<object>());

        var results = new List<object>();
        var connStr = _config.GetConnectionString("DefaultConnection");
        using var conn = new SqlConnection(connStr);
        using var cmd = new SqlCommand("GetUserFavoriteMenus", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@UserId", userId);

        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(new
            {
                controller = reader["Controller"].ToString(),
                action = reader["Action"].ToString(),
                subMenu = reader["SubMenuItem"].ToString()
            });
        }
        return Json(results);
    }


    public class FavoriteRequest
    {
        public string controller { get; set; }
        public string action { get; set; }
    }

}