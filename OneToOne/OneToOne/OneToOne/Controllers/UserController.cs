using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using OneToOne.Databse;
using OneToOne.Model;
using OneToOne.Request;


namespace OneToOne.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        public readonly apiDbContext mapiDbContext;
        public UserController (apiDbContext iapiDbContext)
        {
            mapiDbContext = iapiDbContext;
        }

        [HttpPost("create")]
        public IActionResult create(UserRequest userRequest)
        {

            if (userRequest == null || userRequest.adharRequest == null)
            {

                return BadRequest("Invaild Payload");

            }
            else
            {

               //  way 1
                //User user = new User
                //{
                //    name = userRequest.name,
                //    age = userRequest.age,
                //    gender = userRequest.gender,

                //        adhar  = new Adhar
                //        { 
                //            country = userRequest.adharRequest.country,
                //            number = userRequest.adharRequest.number
                //      }

                //};

                //mapiDbContext.User.Add(user);
                //mapiDbContext.SaveChanges();


                //return Ok(user);



                //way 2
                User user = new User
                {
                    name = userRequest.name,
                    age = userRequest.age,
                    gender = userRequest.gender,

                };
                mapiDbContext.User.Add(user);
                mapiDbContext.SaveChanges();

                Adhar adhar = new Adhar
                {
                    userId = user.id,
                    country = userRequest.adharRequest.country,
                    number = userRequest.adharRequest.number
                };


                mapiDbContext.Adhar.Add(adhar);
                mapiDbContext.SaveChanges();




                return Ok(new { user, adhar });

            }


        }


        [HttpPut("update{id}")]
        public IActionResult update(int id, UserRequest request)
        {
            var findUser = mapiDbContext.User.FirstOrDefault(x => x.id == id);

            if (findUser == null)
            {
                return NotFound("This Id Cannot " + id);
            }
            else
            {

                findUser.name = request.name;
                findUser.age = request.age;
                findUser.gender = request.gender;


                mapiDbContext.User.Update(findUser);
                mapiDbContext.SaveChanges();

                var findAdhar = mapiDbContext.Adhar.FirstOrDefault(x => x.userId == id);

                findAdhar.country = request.adharRequest.country;
                findAdhar.number = request.adharRequest.number;


                mapiDbContext.Adhar.Update(findAdhar);
                mapiDbContext.SaveChanges();

                return Ok(new { findUser, findAdhar });
            }

        }


        [HttpDelete("deleteOne/{id}")]
        public IActionResult deleteOne(int id)
        {

            //  way 1
            //var aadhar= mapiDbContext.Adhar.Where(x=> x.userId == id).FirstOrDefault();
            //var user = mapiDbContext.User.Where(u => u.id == id).FirstOrDefault();

            //if (aadhar == null && user == null)
            //{
            //    return null;
            //}
            //else
            //{

            //    mapiDbContext.Adhar.Remove(aadhar);
            //    mapiDbContext.User.Remove(user);
            //    mapiDbContext.SaveChanges();
            //    return Ok("Delated");
            //}
            


            //  way 2
            //var getUser = (from u in mapiDbContext.User
            //               where u.id == id
            //               select u).FirstOrDefault();

            //var getAdhar = (from u in mapiDbContext.Adhar
            //               where u.userId == id
            //               select u).FirstOrDefault();

            //if (getUser == null && getAdhar == null)
            //{
            //    return NotFound("not");
            //}
            //else
            //{
            //    mapiDbContext.Remove(getAdhar);
            //    mapiDbContext.Remove(getUser);
            //    mapiDbContext.SaveChanges();

            //    return Ok("Deleted This");

            //}


            //  way 3
            var getUserOne = mapiDbContext.User.FirstOrDefault(x => x.id == id);

            if (getUserOne == null)
            {
                return NotFound();
            }
            else
            {
                var result = (from users in mapiDbContext.User
                              join adhar in mapiDbContext.Adhar
                              on users.id equals adhar.userId
                              where users.id == id
                              select new
                              {
                                  User = users,
                                  Adhar = adhar

                              }).FirstOrDefault();

                mapiDbContext.Adhar.Remove(result.Adhar);
                mapiDbContext.User.Remove(result.User);

                mapiDbContext.SaveChanges();
                return Ok("Deleted This");
            }
        }


        [HttpDelete("deleteAll")]
        public String deleteAll()
        {
            var findAllData = (from users in mapiDbContext.User
                               join adhars in mapiDbContext.Adhar
                               on users.id equals adhars.userId
                               select new
                               {
                                   User = users,
                                   Adhar = adhars
                               }).ToList();

            if (findAllData == null || findAllData.Count == 0)
            {

                return (" Not Found Any record");

            }
            else
            {

                foreach (var item in findAllData)
                {
                    mapiDbContext.Adhar.Remove(item.Adhar);
                    mapiDbContext.User.Remove(item.User);


                }

                mapiDbContext.SaveChanges();

                return ("Delete ALl");
            }
        }


        [HttpGet("getOne{id}")]
        public IActionResult getOne(int id)
        {
            //way 1
            var getOne = (from users in mapiDbContext.User
                          join adhars in mapiDbContext.Adhar
                          on users.id equals adhars.userId
                          where users.id == id
                          select new
                          {
                              User = users,
                              Adhar = adhars
                          }).FirstOrDefault();

            //way 2
            //var getOnceUser = mapiDbContext.User.FirstOrDefault(x => x.id == id);
            //var getOnceAdhar = mapiDbContext.Adhar.FirstOrDefault(x => x.userId == id);

            if (getOne == null)
            {
                return NotFound("Not");
            }
            else
            {
                //return Ok(new { getOnceUser ,getOnceAdhar} );
                return Ok(getOne);
            }

        }


        [HttpGet("getAll")]
        public IActionResult getAll()
        {
            var getAll = (from users in mapiDbContext.User
                          join adhars in mapiDbContext.Adhar
                          on users.id equals adhars.userId
                          select new
                          {
                              User = users,
                              Adhar = adhars
                          }).ToList();


            if (getAll == null || getAll.Count == 0)
            {
                return NotFound("not");
            }
            else
            {
                return Ok(getAll);
            }


        }


          

        }

    }

