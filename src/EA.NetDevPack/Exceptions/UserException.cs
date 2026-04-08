using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EA.NetDevPack.Exceptions
{
    public static class UserException
    {
        public class UserNotFoundException : NotFoundException
        {
            public UserNotFoundException(string userName)
                : base($"The user with the {userName} was not found.") { }
        }

        public class UserExistedException : NotFoundException
        {
            public UserExistedException(string userName)
                : base($"The user with the {userName} was existed.") { }
        }

        public class UserFieldException : NotFoundException
        {
            public UserFieldException(string productField)
                : base($"The user with the field {productField} is not correct.") { }
        }

        public class UserLockException : DomainException
        {
            public UserLockException(string userName)
                : base(nameof(UserLockException), $"The user with {userName} has been locked.") { }
        }

        public class UserPasswordException : DomainException
        {
            public UserPasswordException()
                : base(nameof(UserPasswordException), $"Password is not correct!") { }
        }

        public class UserEmailConfirmException : DomainException
        {
            public UserEmailConfirmException(string email)
                : base(nameof(UserPasswordException), $"Email is not confirm!") { }
        }
    }
}
