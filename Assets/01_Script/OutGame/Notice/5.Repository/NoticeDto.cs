using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

// Supabase notices 테이블의 한 행
[Table("notices")]
public class NoticeDto : BaseModel
{
    [PrimaryKey("id")] public long Id { get; set; }
    [Column("title")] public string Title { get; set; }
    [Column("type")] public string Type { get; set; }
    [Column("description")] public string Description { get; set; }
}
