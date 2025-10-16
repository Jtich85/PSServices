namespace ps.domain.Responses
{
    public class GenericResponse<T>
    {
        public string? Message { get; set; }
        public T? Data { get; set; }
    }
}
