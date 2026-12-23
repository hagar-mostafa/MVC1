/*
 
Note : I don't have any attachment so i will make repo of my notes 

Intro 

 MVC (Model , view , controller ) => is a design pattern splits into 3 part
model = data 
view = UI
controller = Logic (send request , have response )

good with CRUD system , admin dashboard , company website , e-commerce
it return html 

if mobile app | Angular | react we need web API

 ====================================================================

1. MVC request flow

Broswer (get)/products => routing "find the action" (product.index()) => controller "Product.index()"
controller asks => Model Product data and Model return product to controller => View "index.cshtml"

BaseURL in url like "https://localhost/product this link from view product is a segment called controller "
=> server in it middelware => Routing across segments URL

Notes :

1.from get we will know the required action like (index , edit , delete , create , getById , ..)
2.Controller manage http request and http response
3.Model go to data base 
4. In MVC no json return 

========================================================================

2.Template structure 

-Project C# => MVC (ASP.NET core Web App (Model - view - controller )) choose the one that with c#
-framework for know .net9
-Dont use top level 'check it'

Launch => Http , Https

In controller 
1. if i make hagerController by convension it understand it's controller as by index it ends with controller but it's bad behavior it should inherit from controller class
2. Why inherit is a good behavior ? 
getallProduct  => return View()

viewData
TempData
ViewBag
ViewComponent
ParialView
all of them are inside class controller

--IN Case API 
MCV inherites from Controller inherits from ControllerBase and API inherit from ControllerBase
anothor resone 
Ok
NotFound
all of them inside controllerBase

if the action named index and u need view so name it like the action 'index'
so controller by default go to view as they are same name

shared folder => any fixed things
inside it layout 
inside layout the only thing changes renderbody()=> it takes each body for each view

view => Folder Hamada => index (check it right)
if not 
view => shared => index 
if not 
Exception

appSettings  inside it we write
but u make appsettings.Development
connectionstring and any configuration 

Program.cs
builder.Service.AddControllersWithViews();
this give me controller without razorpages

builder.Service.AddControllers(); 
gives controller without any view 

builder.Service.AddRazorPages();
only razor pages

builder.Service.AddMvc(); add controller , views , razor pages

builder.Service.AddMvcCore(); // nothing u will make every thing 

it also contain middelwares , routing , authoraization 
app.run () last thing in progra

==============================================================
3.Actions 
any method public in controller that can bereached throw URL is called action
it handel request and returns action result

example :

Public class ProductController : Controller {
[HttpGet] // Default

public void Index(){

ContentResult contentresult = new ContentResult(){
content = "<h1> Ahmed Shaker"</h1> ,
StatusCode = 200 , 
ContentType = "text/html"
};
return contentResult;
}

we can return json as we inherit from controller 

public JsonResult GetProducts(){

var products = new list<product>(){
new product {ID= 1 , Name ="product1"},
new product {ID= 2 , Name ="product2"}

}
علشان اريح دماغى من الهبل ده اعمل النوع IActionResult

}
 }
BaseURL / Controller / action => the order to reach it 
 
 */