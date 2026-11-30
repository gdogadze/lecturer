# Weeks 5, 6, 7, and 9 stay inside one runnable example each

Week 5 runs three score loads with `Task.WhenAll`, counts passing scores with `Parallel.ForEach`, sums a `Span` window, and awaits one cached `ValueTask`. Weeks 6 and 7 keep that grade rule and move it from a local URL to the names of the hosts. Week 9 writes 85, tracks a change to 90, drops an untracked 0, and reads 90 with Dapper. SIMD, a cloud account, a cluster, MongoDB, and Redis are named and not installed.

**Evidence**: The syllabus puts async and Span in week 5, cloud in weeks 6 and 7 with a 2-hour lecture, the midterm in week 8, and EF Core, Dapper, CQRS, MongoDB, and Redis in week 9. The room is Mac and Windows. `Microsoft.EntityFrameworkCore.Sqlite` 11.0.0 refused `net10.0` on 23 November 2026. Version 10.0.15 ran.

**Implications**: Do not open syllabus week 10 by re-teaching `await`. The next performance hour can start from a `Span` that already cannot cross `await`. Do not open the data week by deploying the week 6 URL. The SQLite file is local.
