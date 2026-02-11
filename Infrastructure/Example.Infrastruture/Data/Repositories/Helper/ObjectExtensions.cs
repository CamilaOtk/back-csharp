namespace Example.Infrastruture.Data.Repositories.Helper
{
    public static class ObjectExtensions
    {

        public static dynamic GetPropertyValue<T>(this T entity, string property)
        {
            return entity.GetType().GetProperty(property).GetValue(entity);
        }
    }
}
