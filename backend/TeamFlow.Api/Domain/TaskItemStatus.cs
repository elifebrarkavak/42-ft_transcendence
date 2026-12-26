namespace TeamFlow.Api.Domain;

// Task akışı: TODO → IN_PROGRESS → DONE (geçişler serbest, geri dönmek de olur).
// Adı TaskStatus değil: System.Threading.Tasks.TaskStatus ile çakışır.
public enum TaskItemStatus
{
    TODO,
    IN_PROGRESS,
    DONE
}
