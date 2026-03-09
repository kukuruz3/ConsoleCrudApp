using ConsoleCrudApp.ADO;

namespace ConsoleCrudApp.EF
{
    public class UserEfRepository
    {
        public List<User> GetUsers()
        {
            try
            {
                using var db = new AppDbContext();
                return db.Users.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Database error while getting users (EF)", ex);
            }
        }

        public void AddUser(User user)
        {
            try
            {
                using var db = new AppDbContext();

                db.Users.Add(user);
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception("Database error while adding user (EF)", ex);
            }
        }

        public void DeleteUser(int id)
        {
            try
            {
                using var db = new AppDbContext();

                var user = db.Users.Find(id);

                if (user != null)
                {
                    db.Users.Remove(user);
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database error while deleting user (EF)", ex);
            }
        }
    }
}