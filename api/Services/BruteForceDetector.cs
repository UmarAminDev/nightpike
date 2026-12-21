using Microsoft.EntityFrameworkCore;
using Nightpike.Api.Data;
using Nightpike.Api.Models;

namespace Nightpike.Api.Services;

public class BruteForceDetector
{
    private const int Threshold = 5;
    private static readonly TimeSpan Window = TimeSpan.FromMinutes(2);

    private readonly AppDbContext _db;

    public BruteForceDetector(AppDbContext db)
    {
        _db = db;
    }
}