using Microsoft.EntityFrameworkCore;
using todo_list.Models;

namespace todo.list.Services;

public class TodoService
{
    private readonly TodoContext context;
    public TodoService(TodoContext context)
    {
        this.context = context;
    }

    // GetActiveTodos
    public async Task<List<Todo>> GetActiveTodosAsync()
    {
        var list = await context.Todos
            .Where(e => !e.Done)
            .OrderByDescending(e => e.Priority > 0)
            .ThenBy(e => e.Priority)
            .ToListAsync();
        return list;
    }
    //NewTodo
    public async Task NewTodoAsync()
    {
        context.Todos.Add(new Todo
        {
            Title = $"Tarefa: {DateTime.Now}",
            Description = $"Tarefa: {DateTime.Now}",
            CategoryId = 1,
        });
        await context.SaveChangesAsync();
    }
    //Update
    public async Task<Todo>UpdateAsync(Todo todo)
    {
        context.Update(todo);
        await context.SaveChangesAsync();
        return todo;
    }
    //Remove
    public async Task RemoveAsync(Todo todo)
    {
        context.Remove(todo);
        await context.SaveChangesAsync();
    }
}
