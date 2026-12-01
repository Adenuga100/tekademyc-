using Microsoft.ApplicationInsights.Extensibility.Implementation;
using Microsoft.Extensions.DependencyModel;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Linq;
using System.Numerics;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;
using static Microsoft.Playwright.Assertions;
using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace Tekademy1C.PageObjects
//{
//    internal class Tekademypage
//    {
//    }
//}


namespace Tekademy1C.PageObjects
{
    public class Tekademypage
    {
        private readonly IPage _page;

        public Tekademypage(IPage page)
        {
            _page = page;
        }

        public ILocator emailInput()
        {
            return _page.Locator("input[id='email']");
        }

        public ILocator passwordInput()
        {
            return _page.Locator("input[id='password']");
        }

        public ILocator loginbtn()
        {
            return _page.GetByRole(AriaRole.Button, new() { Name = "Continue with this email" });
            //return _page.Locator("button[type='submit']");
        }

        public ILocator selectRoles()
        {
            return _page.Locator("//button[contains(@class,'inline-flex items-center gap-2 rounded-lg border px-3 py-2 text-sm font-medium transition-colors border-[#E5E7EB] bg-white text-[#374151] hover:border-[#D1D5DB]')]") // Update 'label' to match your role container/checkbox locator
                .Filter(new LocatorFilterOptions { HasNotText = "SuperAdmin" });
        }

        public ILocator selectSuperRoles(string super)
        {
            return _page.Locator("//button[contains(@class,'inline-flex items-center gap-2 rounded-lg border px-3 py-2 text-sm font-medium transition-colors border-[#E5E7EB] bg-white text-[#374151] hover:border-[#D1D5DB]')]") // Update 'label' to match your role container/checkbox locator
                .Filter(new LocatorFilterOptions { HasText = super });
        }
        
        public ILocator selectARole(string role)
        {
            return _page.Locator("[class='flex flex-wrap gap-2'] [type='button']") // Update 'label' to match your role container/checkbox locator
                .Filter(new LocatorFilterOptions { HasText = role });
        }

        public ILocator firstname()
        {
            return _page.Locator("input[id='user-firstName']");
        }

        public ILocator password()
        {
            return _page.Locator("input[id='user-password']");
        }

        public ILocator eyeIcon()
        {
            return _page.Locator("button[aria-label='Show password']");
        }

        public ILocator eyeHideIcon()
        {
            return _page.Locator("button[aria-label='Hide password']");
        }
        
        public ILocator lastname()
        {
            return _page.Locator("input[id='user-lastName']");
        }

        public ILocator userDateOfBirth()
        {
            return _page.Locator("input[id='user-dateOfBirth']");
        }
        
        public ILocator emailAddress()
        {
            return _page.Locator("input[id='user-email']");
        }

        public ILocator enterCategoryAsync()
        {
            return _page.Locator("input[id='resource-category-name']");
        }
       
        public ILocator enterDisplay()
        {
            return _page.Locator("input[placeholder='0']");
        }
        
        public ILocator checkBox()
        {
            return _page.Locator("input[type='checkbox']");
        }

        public ILocator assignIcon()
        {
            return _page.Locator("(//p[contains(text(),'@example.com')]/following::button[contains(@aria-label,'Assign role')])[1]");
        }

        public ILocator suspendedIcon()
        {
            return _page.Locator("(//tr[.//p[contains(text(),'@example.com')]] //button[@aria-label='Suspend user'])[1]");
        }

        public ILocator deleteIcon()
        {
            return _page.Locator("(//tr[.//p[contains(text(),'@example.com')]]//button[@aria-label='Delete user'])[1]");
        }

        public ILocator deleteRoles()
        {
            return _page.Locator("(//tr[.//button[@aria-label='Delete user']]//p[contains(text(),'@example.com')])[1]");
        }


        public ILocator activeIcon()
        {
            return _page.Locator("(//tr[.//p[contains(text(),'@example.com')]]//button[@aria-label='Unsuspend user'])[1]");
        }

        
        public ILocator nextButton()
        {
            return _page.Locator("//button[@aria-label='Next page']");
        }

        
        public ILocator menu(string menus)
        {
            return  _page.GetByRole(AriaRole.Link, new() { Name = $"{menus}" });
           

            //return _page.Locator($"span:has-text('{menus}')");
        }

        public ILocator select()
        {
            return _page.Locator("select");
        }

        public ILocator buttons(string button)
        {
            return _page.GetByRole(AriaRole.Button, new() { Name = button });
        }

        public ILocator enterOnSearchBar()
        {
            return _page.Locator("//input[@placeholder='Search users by name or email...']");
        }


        public ILocator RolesField()
        {
            return _page.GetByRole(AriaRole.Combobox).Filter(new() { HasText = "All Roles" });
        }

        public ILocator statusField()
        {
            return _page.GetByRole(AriaRole.Combobox).Filter(new() { HasText = "All Status" });
        }
        
        public ILocator anyRole()
        {
            UserData user = GenerateRandomName();
            return _page.GetByLabel(user.SelectAnyRole).GetByText(user.SelectAnyRole);
        }

        public ILocator anyStatus()
        {
            UserData user = GenerateRandomName();
            return _page.GetByLabel(user.selectStatus).GetByText(user.selectStatus);
        }
        public ILocator deleteBtn()
        {
            return _page.Locator("(//span[contains(text(),'DEVS')]/following::button[@aria-label='Delete category'])[1]");
        }

        public ILocator editBtn()
        {
            return _page.Locator("(//span[contains(text(),'DEVS')]/following::button[@aria-label='Edit category'])[1]");
        }

        

        public ILocator xButton()
        {
            return _page.Locator("span:has-text('Close')");
        }

        public ILocator enterTitle()
        {
            return _page.Locator("input[id='resource-title']");
        }

        public ILocator unCheckPublishImmediately()
        {
            return _page.Locator("input[type='checkbox']");
        }

        public ILocator selectFileAsync()
        {
            return _page.Locator("input[type='file']");
        }

        public ILocator enterTags()
        {
            return _page.Locator("input[id='resource-tags']");
        }

        public ILocator enterDescriptions()
        {
            return _page.Locator("textarea[id='resource-description']");
        }

        public ILocator clickOnPublishOrUnpublish()
        {
            return _page.Locator("//div[text()='Unpublish' or text()='Publish']");
        }

        public ILocator clickOnDelete()
        {
            return _page.Locator("//div[text()='Delete']");
        }

        public ILocator clickOnOpenFileURL()
        {
            return _page.Locator("//div[text()='Open file URL']");
        }
        

        public ILocator clickOnTheThreeParallelLines()
        {
            return _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='More options'])[1]");
        }

        public ILocator clickOnTheEyeIconParallelLines()
        {
            return _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='Open file'])[1]");
        }

        public ILocator enterTitleOrUrlInSearchBarAs()
        {
            return _page.Locator("//input[@placeholder='Search resources by title or URL...']");
        }

        public ILocator selectAnyTypes()
        {
            return _page.GetByText("All Types");
        }

        public ILocator selectAnyCategory()
        {
            return _page.GetByText("All Categories");
        }

        public ILocator selectAnyStatus()
        {
            return _page.GetByText("All Status");
        }
        
        public ILocator anyTypes()
        {
            UserData user = GenerateRandomName();
            return _page.GetByLabel(user.allType).GetByText(user.allType);
        }

        public ILocator anyCategory()
        {
            UserData user = GenerateRandomName();
            return _page.GetByLabel(user.anyCategory).GetByText(user.anyCategory);
        }

        public ILocator anyLibraryStatus()
        {
            UserData user = GenerateRandomName();
            return _page.GetByLabel(user.anyStatuss).GetByText(user.anyStatuss);
        }
      
        public ILocator Dashboard()
        {
            //return _page.GetByAltText("Tekademy");
           return _page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard Overview" });

        }


        public ILocator pickRole()
        {
            //return _page.GetByAltText("Tekademy");
            return _page.Locator($"//span[contains(text(),'{role}')]").First;


        }

        

        public ILocator viewSuspendedRole()
        {
            //return _page.GetByAltText("Tekademy");
            return _page.Locator("(//p[contains(text(),'@example.com')]/following::span[contains(text(),'Suspended')])[1]").First;
        }
        public ILocator viewActiveRole()
        {
            //return _page.GetByAltText("Tekademy");
            return _page.Locator("(//p[contains(text(),'@example.com')]/following::span[contains(text(),'Active')])[1]");
        }

        public ILocator deleteUserHasBeenDeleted()
        {
            //return _page.GetByAltText("Tekademy");
            return _page.Locator($"(//p[contains(text(),'{deleteuser}')])[1]");
        }

        

        public ILocator displayed(string message)
        {
            return _page.GetByText(message, new() { Exact = true }).First;

        }

        public ILocator passwordMessage()
        {
            return _page.Locator("ul[id='user-password-errors']");
        }
        
        public ILocator displayedOnField(string locator)
        {
            return _page.Locator($"input[id='user-{locator}']");
        }
        

        public ILocator redirected(string page)
        {
            return _page.GetByText(page).First;
        }
        //public class UserData
        //{
        //    public string Category { get; set; }
        //    public string FirstName { get; set; }
        //    public string LastName { get; set; }
        //    public string Email { get; set; }
        //    public string DateOfBirth { get; set; }
        //    public string Least13DateOfBirth { get; set; } = DateTime.Now.AddYears(-11).ToString("yyyy-MM-dd");
        //}
        public class UserData
        {
            public required string anyStatuss { get; set; }
            public required string anyCategory { get; set; }
            public required string allType { get; set; }
            public required string selectStatus { get; set; }
            public required string SelectAnyRole { get; set; }

            public required string Category { get; set; }
            public required string FirstName { get; set; }
            public required string LastName { get; set; }
            public required string Email { get; set; }
            public required string DateOfBirth { get; set; }
            public string Least13DateOfBirth { get; set; } = DateTime.Now.AddYears(-11).ToString("yyyy-MM-dd");
        }
        
        public UserData GenerateRandomName()
        {
            string[] allStatus = { "Published", "Draft" };
            string[] allCategories = { "DEv", "Tester", "QA", "Tester2", "Tester22" };
            string[] allTypes = { "Documents", "Videos", "Images" };
            string[] selectAnyStatuss = { "Active", "Inactive", "Suspended", "Pending"};
            string[] SelectAnyRoles = { "Student User", "Course Admin", "Live Class Admin", "Payment Admin", "Instructor", "Admin", "Resource Admin", "Test admin", "Marketing", "Sales" };
            string[] categories = { "Tester", "QA"};
            string[] firstNames = { "Yemi", "Bj", "Alice", "Bob", "Charlie", "David", "Eve", "Frank" };
            string[] lastNames = { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis" };
            string[] years = { "1990", "1991", "1992", "1993", "1994", "1995", "1996", "1997", "1998", "1999", "2000", "2001", "2002", "2003", "2004", "2005" };
            string[] months = { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" };
            string[] days = { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12",
                              "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23",
                              "24", "25", "26", "27", "28" };
            Random random = new Random();
            string allStatuss = allStatus[random.Next(allStatus.Length)];
            string allCategory = allCategories[random.Next(allCategories.Length)];
            string alltype = allTypes[random.Next(allTypes.Length)];
            string selectAnyStatus = selectAnyStatuss[random.Next(selectAnyStatuss.Length)];
            string SelectAnyRole = SelectAnyRoles[random.Next(SelectAnyRoles.Length)];
            string category = categories[random.Next(categories.Length)];
            string firstNameValue = firstNames[random.Next(firstNames.Length)];
            string lastName = lastNames[random.Next(lastNames.Length)];
            string email = $"{firstNameValue.ToLower()}.{lastName.ToLower()}{random.Next(0, 10000)}@example.com";
            string dateOfBirth = $"{years[random.Next(years.Length)]}-{months[random.Next(months.Length)]}-{days[random.Next(days.Length)]}";

            // 2. Return matching UserData properties
            return new UserData
            {
                anyStatuss = allStatuss,
                anyCategory = allCategory,
                allType = alltype,
                selectStatus = selectAnyStatus,
                SelectAnyRole = SelectAnyRole,
                Category = category,
                FirstName = firstNameValue,
                LastName = lastName,
                Email = email,
                DateOfBirth = dateOfBirth
            };
        }

        public async Task OpenAsync(string url)
        {
            await _page.GotoAsync(url);
        }
        
        public async Task enterEmailAsync(string email)
        {
            await emailInput().FillAsync(email);
        }

        public async Task enterPasswordAsync(string password)
        {
            await passwordInput().FillAsync(password);
        }

       
        public async Task clickMenus(string menus)
        {
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            await Expect(menu(menus)).ToBeVisibleAsync(new() { Timeout = 60_000 });

            await menu(menus).ClickAsync();
        }

        //public async Task clickLoginButton()
        //{
        //    await loginbtn().ScrollIntoViewIfNeededAsync();

        //    await loginbtn().ClickAsync();

        //    //await loginbtn().ClickAsync();

        //    //await loginbtn().ClickAsync();

        //    //await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        //    //Console.WriteLine(await _page.Locator("body").InnerTextAsync());

        //    await _page.WaitForURLAsync("**/dashboard**", new()
        //    {
        //        Timeout = 60_000
        //    });

        //    await Expect(menu(menus))
        //        .ToBeVisibleAsync(new() { Timeout = 60_000 });

        //}


        //public async Task clickLoginButton()
        //{
        //    await loginbtn().ScrollIntoViewIfNeededAsync();

        //    await loginbtn().ClickAsync();

        //    //await _page.WaitForURLAsync("**/dashboard**", new()
        //    //{
        //    //    Timeout = 60_000
        //    //});
        //    //await _page.WaitForURLAsync("**/dashboard**", new()
        //    //{
        //    //    Timeout = 60_000
        //    //});



        //    //try
        //    //{
        //    //    await Expect(menu("Library")).ToBeVisibleAsync(new()
        //    //    {
        //    //        Timeout = 60_000
        //    //    });
        //    //}
        //    //catch
        //    //{
        //    //    await _page.ScreenshotAsync(new()
        //    //    {
        //    //        Path = "login-failure.png",
        //    //        FullPage = true
        //    //    });
        //    //    Console.WriteLine($"Current URL: {_page.Url}");
        //    //    Console.WriteLine(await _page.Locator("body").InnerTextAsync());
        //    //    throw;
        //    //}

        //    response =>
        //    response.Request.Method == "POST" &&
        //    response.Url.Contains("auth", StringComparison.OrdinalIgnoreCase),
        //new()
        //{
        //    Timeout = 60_000
        //});

        //    Console.WriteLine($"Request URL: {loginResponse.Url}");
        //    Console.WriteLine($"Request method: {loginResponse.Request.Method}");
        //    Console.WriteLine($"Response status: {loginResponse.Status}");

        //    var responseBody = await loginResponse.TextAsync();
        //    Console.WriteLine($"Response body: {responseBody}");

        //    await Expect(menu("Library")).ToBeVisibleAsync(new()
        //    {
        //        Timeout = 60_000
        //    });
        //    //await Expect(_page.Locator("body")).ToContainTextAsync("Overview");
        //}

        public async Task clickLoginButton()
        {
            await loginbtn().ScrollIntoViewIfNeededAsync();

            await loginbtn().ClickAsync();
        }

        public async Task enterCategoryNameAsync(string categoryName)
        {
            Random random = new Random();
            string displayOrder = random.Next(1, 10000).ToString();


            await enterCategoryAsync().FillAsync(categoryName+displayOrder);
        }

        public async Task clearCategoryNameAsync()
        {
   
            await enterCategoryAsync().ClearAsync();
        }
        
        public async Task existingCategoryName(string name)
        {
            await enterCategoryAsync().FillAsync(name);
        }

        public async Task enterDisplayed()
        {
            Random random = new Random();
            string displayOrder = random.Next(1, 15).ToString();

            await enterDisplay().FillAsync(displayOrder);
        }

        public async Task userSelectAnyRole()
        {
            // 1. Target all role elements EXCEPT SuperAdmin


            int totalCount = await selectRoles().CountAsync();
            if (totalCount == 0) return;

            // 2. Pick a single random index from available roles
            int randomIndex = Random.Shared.Next(0, totalCount);

            // 3. Click the selected role
            await selectRoles().Nth(randomIndex).ClickAsync();
        }

        string role;
        public async Task userSelectAnyRoles()
        {
            var roles = selectRoles();
            int totalCount = await roles.CountAsync();

            if (totalCount == 0)
                throw new InvalidOperationException("No selectable roles were found.");

            var selectedRole = roles.Nth(Random.Shared.Next(totalCount));
            role = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();

        }

        public async Task userSelectSuperRoles(string super)
        {
            
            await selectSuperRoles(super).ClickAsync();

        }
        


        public async Task userSelectARole(string role)
        {
            // 1. Target all role elements EXCEPT SuperAdmin


           

            // 3. Click the selected role
            await selectARole(role).ClickAsync();
        }
        public string PasswordVisible { get; set; }
        public async Task enterPassword(string pass)
        {
            await password().FillAsync(pass);
            PasswordVisible = await password().GetAttributeAsync("value");
        }

        public async Task <bool>isAbleToSeeThePasswordHeOrSheEnteredInThePasswordField()
        {
            // Fetch current input value from the password field
            string currentInputValue = await password().GetAttributeAsync("value");

            // Check if current value matches the stored password string
            return PasswordVisible == currentInputValue;
        }

        public async Task<bool> isUnableToSeeThePasswordHeOrSheEnteredInThePasswordField()
        {
            // Fetch current input value from the password field
            string currentInputValue = await password().GetAttributeAsync("value");

            // Check if current value matches the stored password string
            return PasswordVisible != currentInputValue;
        }
        
        public async Task eyeIconOnPasswordField()
        {
            await eyeIcon().ClickAsync();
        }

        public async Task eyeHideIconOnPasswordField()
        {
            await eyeHideIcon().ClickAsync();
        }
        
        public async Task enterFirstName()
        {
            UserData user = GenerateRandomName();
            await firstname().FillAsync(user.FirstName);
        }

        public async Task enterLastName()
        {
            UserData user = GenerateRandomName();
            await lastname().FillAsync(user.LastName);
        }

        public async Task enterEmailAddress(string email)
        {
            await emailAddress().FillAsync(email);
        }
        
        public async Task enterDateOfBirth()
        {
            UserData user = GenerateRandomName();
            await userDateOfBirth().FillAsync(user.DateOfBirth);
        }

        public async Task enterLeast13DateOfBirth()
        {
            UserData user = GenerateRandomName();
            await userDateOfBirth().FillAsync(user.Least13DateOfBirth);
            // Implementation for entering date of birth (at least 13 years old)
        }

        public async Task enterEmailAsync()
        {
            UserData user = GenerateRandomName();
            await emailAddress().FillAsync(user.Email);
        }
   

        public async Task clickCheckbox()
        {
            await checkBox().ClickAsync();
        }

        
        public async Task clickAssignIcon()
        {
            await assignIcon().ClickAsync();
        }

        string deleteuser;
        public async Task clickDeleteIcon()
        {
            while (true)
            {
                await Task.Delay(1000);

                var deleteIcons = _page.Locator("(//tr[.//p[contains(text(),'@example.com')]]//button[@aria-label='Delete user'])[1]");
                int count = await deleteIcons.CountAsync();


                if (count > 0)
                {
                    var deleteusers = deleteRoles();
                    int totalCount = await deleteusers.CountAsync();

                    if (totalCount == 0)
                        throw new InvalidOperationException("No selectable roles were found.");

                    var selectedRole = deleteusers.Nth(Random.Shared.Next(totalCount));
                    deleteuser = (await selectedRole.InnerTextAsync()).Trim();
                    await deleteIcon().ScrollIntoViewIfNeededAsync();
                    await deleteIcon().ClickAsync();
                    break;
                }
                else
                {
                    await nextButton().ScrollIntoViewIfNeededAsync();
                    await nextButton().ClickAsync();
                }

            }

        }



        public async Task clickActiveIcon()
        {
            while (true)
            {
                await Task.Delay(1000);
         
                var activeIcons = _page.Locator("(//tr[.//p[contains(text(),'@example.com')]]//button[@aria-label='Unsuspend user'])[1]");
                int count = await activeIcons.CountAsync();


                if (count > 0)
                {
                    
                    await activeIcon().ScrollIntoViewIfNeededAsync();
                    await activeIcon().ClickAsync();
                    break;
                }
                else
                {
                    await suspendedIcon().ScrollIntoViewIfNeededAsync();
                    await suspendedIcon().ClickAsync();
                }

            }

        }
        
        public async Task clickSuspendedIcon()
        {
            while (true)
            {
                await Task.Delay(1000);

                var suspendedIcons = _page.Locator("(//tr[.//p[contains(text(),'@example.com')]]//button[@aria-label='Suspend user'])[1]");
                int count = await suspendedIcons.CountAsync();


                if (count > 0)
                {
                    await suspendedIcon().ScrollIntoViewIfNeededAsync();
                    await suspendedIcon().ClickAsync();
                    break;
                }
                else
                {
                    await nextButton().ScrollIntoViewIfNeededAsync();
                    await nextButton().ClickAsync();
                }

            }
           
        }
        
        public async Task selectCategory()
        {
            // Generate all data once
            UserData user = GenerateRandomName();

            // Access individual properties
           
            
            await select().SelectOptionAsync(user.Category);
        }

        public async Task clickButton(string button)
        {

            await buttons(button).ClickAsync();
        }
        string searchBar;
        public async Task userEnterOnSearchBar(string name)
        {
            await enterOnSearchBar().FillAsync(name);

            searchBar = (await enterOnSearchBar().InnerTextAsync()).Trim();
        }

        public async Task userSelectAnyStatusOnAllStatusField()
        {
            await statusField().ClickAsync();
            var selectedRole = anyLibraryStatus();
            searchBar = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();

        }
        
        public async Task userSelectAnyRoleOnAllRolesField()
        {
            await RolesField().ClickAsync();
            var selectedRole = anyRole();
            searchBar = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();


        }

        public async Task userSelectAnyRolesOnAllRolesField()
        {
            await RolesField().ClickAsync();
            var selectedRole = anyRole();
            searchBar = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();

            while (true)
            {  

                var noUsersyet = _page.Locator("//h3[contains(text(),'No users yet')]");
                int count = await noUsersyet.CountAsync();

                if (count > 0)
                {
                    clickButton("Add User");
                    enterFirstName();
                    enterLastName();
                    enterEmailAsync();
                    enterPassword("Password123!");
                    enterDateOfBirth();
                    userSelectARole(searchBar);
                    clickButton("Add User");
                }
                else
                {
                    break;
                }

            }
           


        }

        public async Task userSelectNonexistingUserOnAllRolesField()
        {

            while(true){
                var nousersyet = _page.Locator("//h3[contains(text(),'No users yet')]");
                int count = await nousersyet.CountAsync();
                if (count>0)
                {
                    await RolesField().ClickAsync();
                    var selectedRole = anyRole();
                    searchBar = (await selectedRole.InnerTextAsync()).Trim();

                    await selectedRole.ClickAsync();
                }
                else
                {
                    await RolesField().ClickAsync();
                }
               
            }
           


        }
        

        public async Task deletebutn()
        {
            await deleteBtn().ClickAsync();
        }

        public async Task editbtn()
        {
            await editBtn().ClickAsync();
        }

        

        public async Task clickXButton()
        {
            await xButton().ClickAsync();
        }
        

        public async Task<bool> unableToClick(string button)
        {
            //await buttons(button).IsEnabledAsync();
            Assert.That(await buttons(button).IsEnabledAsync(), Is.False);
            return true;
        }

        public async Task enterTitleAsync(string title)
        {
            await enterTitle().FillAsync(title);
        }

        public async Task clearTitle()
        {
            await enterTitle().ClearAsync();
        }
        

        public async Task unCheckPublishImmediatelyAsync()
        {
            await unCheckPublishImmediately().ClickAsync();
        }

        public async Task selectFileAsync(string filePath)
        {
            await selectFileAsync().SetInputFilesAsync(filePath);
        }
      
        public async Task enterTagsAsync(string tags)
        {
            await enterTags().FillAsync(tags);
        }


        public async Task enterDescription(string title)
        {
            await enterDescriptions().FillAsync(title);
        }

        public async Task userClickOnPublishOrUnpublish()
        {
            await clickOnPublishOrUnpublish().ClickAsync();
        }

        public async Task userClickOnDelete()
        {
            await clickOnDelete().ClickAsync();
        }

        public async Task userClickOnOpenFileURL()
        {
            await clickOnOpenFileURL().ClickAsync();
        }
        


        public async Task userClickOnTheThreeParallelLines()
        {
            while (true) {

                var threeParalle = _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='More options'])[1]");

                await Expect(threeParalle).ToBeVisibleAsync(new()
                {
                    Timeout = 120_000
                });
                int count = await threeParalle.CountAsync();

                if (count > 0)
                {
                    await clickOnTheThreeParallelLines().ScrollIntoViewIfNeededAsync();
                    await clickOnTheThreeParallelLines().ClickAsync();
                    break;
                }
                else
                {
                    
                        await nextButton().ClickAsync();
                }
                    
            }
            
        }

        public async Task userClickOnTheEyeIconParallelLines()
        {
            while (true)
            {

                var eyeicon = _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='Open file'])[1]");

                await Expect(eyeicon).ToBeVisibleAsync(new()
                {
                    Timeout = 120_000
                });
                int count = await eyeicon.CountAsync();

                if (count > 0)
                {
                    await clickOnTheEyeIconParallelLines().ScrollIntoViewIfNeededAsync();
                    await clickOnTheEyeIconParallelLines().ClickAsync();
                    break;
                }
                else
                {

                    await nextButton().ClickAsync();
                }

            }

        }

        string library;

        public async Task userEnterTitleOrUrlInSearchBarAs(string title)
        {
            await enterTitleOrUrlInSearchBarAs().FillAsync(title);

            library = (await enterTitleOrUrlInSearchBarAs().InputValueAsync()).Trim();


        }
        string search;
        public async Task userSelectAnyTypes()
        {
            
            await selectAnyTypes().ClickAsync();
            var selectedRole = anyTypes();
            search = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();
        }

        public async Task userSelectAnyCategory()
        {

            await selectAnyCategory().ClickAsync();
            var selectedRole = anyCategory();
            search = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();
        }

        public async Task userSelectAnyStatus()
        {

            await selectAnyStatus().ClickAsync();
            var selectedRole = anyStatus();
            search = (await selectedRole.InnerTextAsync()).Trim();

            await selectedRole.ClickAsync();
        }
        

        public async Task<bool> VerifyDashboardIsVisible()
        {
            await Expect(Dashboard()).ToBeVisibleAsync();
            return true;
        }

        public async Task<bool> pickedRole()
        {
            await Expect(pickRole()).ToBeVisibleAsync();
            return true;
        }

        public async Task<bool> suspendedRole()
        {
            await Expect(viewSuspendedRole()).ToBeVisibleAsync();
            return true;
        }


        public async Task<bool> activeRole()
        {
            await Expect(viewActiveRole()).ToBeVisibleAsync();
            return true;
        }

        public async Task<bool> userVerifyTheDeleteUserHasBeenDeletedUserManagementPage()
        {
            Assert.That(await deleteUserHasBeenDeleted().CountAsync(), Is.EqualTo(0));
            return true;
        }

        public async Task<bool> UserVerifyUserHaveNotDelete()
        {
            Assert.That(await deleteUserHasBeenDeleted().CountAsync(), Is.EqualTo(1));
            return true;
        }

        public async Task<bool> userViewTheSearchNameOnTheTable(string table)
        {
            await Task.Delay(1000);
            var rows = _page.Locator($"//table[@data-slot='table']/tbody/tr/td[position() = count(//table[@data-slot='table']//th[normalize-space()='{table}']/preceding-sibling::th) + 1]");

            int count = await rows.CountAsync();

            for (int i = 0; i < count; i++)
            {
                var rowText = await rows.Nth(i).InnerTextAsync();

                Assert.That(
                    rowText,
                    Does.Contain(searchBar),
                    $"Expected Student User in row {i+1}, but found: {rowText}"
                );
            }

            return true;
        }

        

        public async Task<bool> displayedMessage(string message)
        {
            await Expect(displayed(message)).ToBeVisibleAsync(new()
            {
                Timeout = 120_000
            });


            return true;
        }

        public async Task<bool> userViewTheOpenFileURL()
        {
            await Task.Delay(100);
            var pages =  _page.Context.Pages;

            var videoPage = pages.Count > 1 ? pages[1] : pages[0];

            string currentUrl = videoPage.Url;

            if (currentUrl.StartsWith("https://tekademy-admin-app.vercel.app/",StringComparison.OrdinalIgnoreCase))
            {
                               
                   //var threeParalle = _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='More options'])[1]");
                 
                        userClickOnTheThreeParallelLines();
                       
                        var page4 = await _page.RunAndWaitForPopupAsync(async () =>
                        {
                            var download1 = await _page.RunAndWaitForDownloadAsync(async () =>
                            {
                                await _page.GetByRole(AriaRole.Menuitem, new() { Name = "Open file URL" }).ClickAsync();
                            });
                        });
        
               
            }
            else if (currentUrl.StartsWith("https://res.cloudinary.com/", StringComparison.OrdinalIgnoreCase))
            {
               
                Assert.That(currentUrl, Does.StartWith("https://res.cloudinary.com/"));
            }


            return true;
        }

        public async Task<bool> userViewTheOpenFile()
        {
            await Task.Delay(100);
            var pages = _page.Context.Pages;

            var videoPage = pages.Count > 1 ? pages[1] : pages[0];

            string currentUrl = videoPage.Url;

            if (currentUrl.StartsWith("https://tekademy-admin-app.vercel.app/", StringComparison.OrdinalIgnoreCase))
            {

                //var threeParalle = _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='More options'])[1]");

                userClickOnTheEyeIconParallelLines();

                var page4 = await _page.RunAndWaitForPopupAsync(async () =>
                {
                    var download1 = await _page.RunAndWaitForDownloadAsync(async () =>
                    {
                        await _page.Locator("(//tr[.//p[text()='Test Title']]//button[@aria-label='Open file'])[1]").ClickAsync();
                    });
                });


            }
            else if (currentUrl.StartsWith("https://res.cloudinary.com/", StringComparison.OrdinalIgnoreCase))
            {

                Assert.That(currentUrl, Does.StartWith("https://res.cloudinary.com/"));
            }


            return true;
        }

        public async Task<bool> userViewTheResultOnColumn(string column)
        {
            await Task.Delay(1000);

            var rows = _page.Locator("//table[@data-slot='table']//th[normalize-space()='Resource']/ancestor::table//tbody/tr/td[1]//p[contains(@class,'font-medium')]");

          


            var allRows = await rows.AllAsync();

            Assert.That(allRows.Count, Is.GreaterThan(0), "No results found.");

            for (int i = 0; i < allRows.Count; i++)
            {
                var rowText = (await allRows[i].InnerTextAsync()).Trim();
                

              
                Assert.That(
                    rowText,
                    Is.EqualTo(library),
                    $"Expected '{library}' in row {i + 1}, but found '{rowText}'."
                );
            }

            return true;
        }


        public async Task<bool> userViewTheResultsOnColumn(string columns)
        {
            await Task.Delay(1000);

        
            var rows = _page.Locator($"//table[@data-slot='table']/tbody/tr/td[position() = count(//table[@data-slot='table']//th[normalize-space()='{columns}']/preceding-sibling::th) + 1]");

            var allRows = await rows.AllAsync();

            Assert.That(allRows.Count, Is.GreaterThan(0), "No results found.");

            for (int i = 0; i < allRows.Count; i++)
            {
                var rowText = (await allRows[i].InnerTextAsync()).Trim();
                var expected = search.Trim();

                if (expected.EndsWith("s", StringComparison.OrdinalIgnoreCase))
                    expected = expected[..^1];
                Assert.That(
                    rowText,
                    Is.EqualTo(expected),
                    $"Expected '{expected}' in row {i + 1}, but found '{rowText}'."
                );
            }

            return true;
        }
        

        public async Task<bool> passwordMessageShouldBeDisplayed()
        {
            //await displayed(message).WaitForAsync();

            //Assert.That(await displayed(message).IsVisibleAsync(), Is.True);
            await passwordMessage().WaitForAsync();

            Assert.That(await passwordMessage().IsVisibleAsync(), Is.True);
            return true;
        }
        
        public async Task<bool> aMessageShouldBeDisplayedOnField(string pop , string locator)
        {
            // 1. Get the browser's native validation popup text
            string validationMessage = await displayedOnField(locator).EvaluateAsync<string>("el => el.validationMessage");

            // 2. Assert the message text matches
            Assert.That(validationMessage, Is.EqualTo(pop));
            return true;
        }

       

        public async Task<bool> redirectedTopage(string page)
        {
            //await displayed(message).WaitForAsync();

            //Assert.That(await displayed(message).IsVisibleAsync(), Is.True);
            await redirected(page).WaitForAsync();

            Assert.That(await redirected(page).IsVisibleAsync(), Is.True);
            return true;
        }
        

        public async Task<string> GetTitleAsync()
        {
            return await _page.TitleAsync();
        }


    }
}






















