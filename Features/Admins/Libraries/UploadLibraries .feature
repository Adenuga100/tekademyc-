Feature: Library 

A short summary of the feature

Background: login
Given User navigates to takademy "https://tekademy-admin-app.vercel.app/auth/login"
	When User enters  email "superAdmin@tekademy.io"
	And User enters  password "Password123!"
	And User clicks on login button

@tag1
Scenario: Upload a file to Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Upload a file to Library uncheck Publish immediately
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	And user unclick Publish immediately
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Upload a video less than 50MB.to Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "c:\Users\NUGA\Videos\IMG_5567.MOV"
	And user click on "Upload" button
	Then A message should be displayed "File must be at most 50 MB."

Scenario: Upload a video to Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Upload a video to Library uncheck Publish immediately
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user unclick Publish immediately
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Replace a file in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	And user select a file "C:\Users\NUGA\Documents\clinc\Cleveland Clinic Executive Health.docx"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

	
Scenario: Remove a file and upload a new one in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	And user click on "Remove" button
	And user select a file "C:\Users\NUGA\Documents\clinc\Cleveland Clinic Executive Health.docx"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Replace a video in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Remove a video  and upload a new one in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Remove" button
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Remove a file or a video from Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	And user click on "Remove" button
	Then user is unable to click on "Upload" button
	
Scenario: Empty title file in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title ""
	And user select categories
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	And user clear title field
	Then user is unable to click on "Upload" button

Scenario: Empty category  in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user enter descriptions "Test Description"
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Documents\clinc\Chenot Palace Weggis.docx"
	Then user is unable to click on "Upload" button

Scenario: Empty description in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "  "
	And user enter tags "c#"
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Remove" button
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"

Scenario: Empty tags in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions "Test automation"
	And user enter tags " "
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Remove" button
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Upload" button
	Then A message should be displayed "Resource uploaded"


Scenario: Verify that user can click on cancel button in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions " Test Description"
	And user enter tags " "
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Remove" button
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Cancel" button
	Then user redirected to "Library & Resources" page

Scenario: Verify that user can click on X button in Library
	When user click on "Library" menus
	And user click on "Upload Resource" button
	And user enter title "Test Title"
	And user select categories
	And user enter descriptions " Test Description"
	And user enter tags " "
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on "Remove" button
	And user select a file "C:\Users\NUGA\Pictures\Camera Roll\WIN_20260115_03_11_12_Pro.mp4"
	And user click on x button
	Then user redirected to "Library & Resources" page
	

Scenario: Admin Publish or Draft user in Library
	When user click on "Library" menus
	And user click on the three parallel lines
	And user click on publish or unpublish
	Then A message should be displayed "Resource"

Scenario: Admin delete user in Library
	When user click on "Library" menus
	And user click on the three parallel lines
	And user click on delete 
	And user click on "Delete" button
	Then A message should be displayed "Resource deleted"

Scenario: Admin cancel delete user in Library
	When user click on "Library" menus
	And user click on the three parallel lines
	And user click on delete 
	And user click on "Cancel" button
	Then A message should be displayed "Test Title"

Scenario: Admin Open file URL user in Library
	When user click on "Library" menus
	And user click on the three parallel lines
	And user click on Open file URL
	Then User view the Open file URL

Scenario: Admin eye icon user in Library
	When user click on "Library" menus
	And user click on the eye icon parallel lines
	Then User view the Open file

Scenario: Admin Search resources by title or URL user in Library
	When user click on "Library" menus
	And user enter title or url  in search bar as 'Test Title'
	Then User view the result on 'Resource' column

Scenario: Admin select Type user in Library
	When user click on "Library" menus
	And user select any types 
	Then User view the results on 'Type' column

Scenario: Admin select Category user in Library
	When user click on "Library" menus
	And user select any Category 
	Then User view the results on 'Category' column

Scenario: Admin select Status user in Library
	When user click on "Library" menus
	And user select any Status 
	Then User view the results on 'Status' column
