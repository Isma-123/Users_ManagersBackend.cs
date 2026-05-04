

namespace e_CommerceBackend.cs.Reponses.cs
{
    public class Result<T>
    {   
         // resultado de la api
        public T? data { get; }
        public string? mensage { get;  }   
        public bool? Status { get; }
        public Result(T? data, string? mensage, bool? status)
        {
            this.data = data;
            this.mensage = mensage;
            Status = status;
        } 

        public static Result<T> Ok(T? data, string mensage)
        {
            return Result<T>.Ok(data, mensage);
        }  

        public static Result<T> Fail(string mensage)
        {
            return Result<T>.Fail(mensage);
        }
     }
}
