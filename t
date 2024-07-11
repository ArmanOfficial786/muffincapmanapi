[1mdiff --git a/src/Onboarding/Onboarding.Application/EventHandlers/TransferKYCEventHandler.cs b/src/Onboarding/Onboarding.Application/EventHandlers/TransferKYCEventHandler.cs[m
[1mindex 46aa542..9e1f3e7 100644[m
[1m--- a/src/Onboarding/Onboarding.Application/EventHandlers/TransferKYCEventHandler.cs[m
[1m+++ b/src/Onboarding/Onboarding.Application/EventHandlers/TransferKYCEventHandler.cs[m
[36m@@ -1,5 +1,6 @@[m
 ﻿using System.Text;[m
 using Azure.Core;[m
[32m+[m[32musing Microsoft.Data.SqlClient;[m
 using BCrypter = BCrypt.Net.BCrypt;[m
 [m
 namespace Onboarding.Application.EventHandlers;[m
[36m@@ -66,7 +67,7 @@[m [mpublic class TransferKYCEventHandler : INotificationHandler<TransferKYCEvent>[m
             {[m
                 var cleanPerson = user.Person.ToCleanPerson();[m
                 Customer? customerToadd = new(cleanPerson, null, user, company);[m
[31m-                customerRepo.Insert(customerToadd);[m
[32m+[m[32m                // customerRepo.Insert(customerToadd);[m
 [m
                 //user creation[m
                 string name = $"{cleanPerson.FirstName} {cleanPerson.LastName}";[m
[36m@@ -91,6 +92,10 @@[m [mpublic class TransferKYCEventHandler : INotificationHandler<TransferKYCEvent>[m
         }[m
         catch (Exception ex)[m
         {[m
[32m+[m[32m            if (ex.InnerException != null && ex.InnerException.Message.Contains("duplicate") && ex.InnerException.Message.Contains("boid"))[m
[32m+[m[32m            {[m
[32m+[m[32m                throw new RequestProcessingException("This BOID is already a customer");[m
[32m+[m[32m            }[m
             throw new RequestProcessingException(ex);[m
         }[m
     }[m
[1mdiff --git a/src/Shared/Shared.Application/Common/Exceptions/RequestProcessingException.cs b/src/Shared/Shared.Application/Common/Exceptions/RequestProcessingException.cs[m
[1mindex ca9e725..01f330d 100644[m
[1m--- a/src/Shared/Shared.Application/Common/Exceptions/RequestProcessingException.cs[m
[1m+++ b/src/Shared/Shared.Application/Common/Exceptions/RequestProcessingException.cs[m
[36m@@ -1,6 +1,8 @@[m
 ﻿namespace Shared.Application.Common.Exceptions;[m
 public class RequestProcessingException : Exception[m
 {[m
[32m+[m[32m    public RequestProcessingException(string message) : base(message)[m
[32m+[m[32m    { }[m
     public RequestProcessingException(Exception? ex = null) : base("Unable to create Request Processing", ex)[m
     { }[m
 }[m
