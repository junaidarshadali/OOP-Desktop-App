RESTAURANT MANAGEMENT SYSTEM - SETUP

1. Extract the ZIP file first.
2. Open DesktopApp.slnx in Visual Studio.
3. In Solution Explorer, expand the DesktopApp project and the Admin folder.
4. Double-click AdminLoginForm.cs, AdminDashboardForm.cs, FoodManagementForm.cs,
   DrinkManagementForm.cs, or OrderHistoryForm.cs, then choose View Designer
   (or right-click the form and choose View Designer).
   These are real Windows Forms Designer forms. Their layouts are stored in
   the matching .Designer.cs files and can be edited visually in Visual Studio.
5. Make sure Microsoft.Data.SqlClient is installed (the project already references it).
6. Open Database_Setup.sql in SQL Server Management Studio.
7. Execute the complete script against your local SQL Server instance.
8. Check Data/DbConnection.cs. It currently uses:
   Server=.\SQLEXPRESS; Database=RestaurantDB; Integrated Security=True;
   If your SQL Server instance has a different name, change Server=... .
9. Run the project.

ADMIN LOGIN
Username: admin
Password: 123

CUSTOMER
- Enter a customer name.
- Select a food or drink row.
- Click Add Food or Add Drink and enter a quantity.
- Select a cart row and click Remove to remove it.
- Click Checkout to save the order to SQL Server.

ADMIN
- Food Management: add, select/update, delete, and refresh food records.
- Drink Management: add, select/update, delete, and refresh drink records.
- Order History: select an order to see its saved item details.

IMPORTANT
- Food and drink prices are whole numbers in this beginner version.
- A food or drink that is already used in a saved order cannot be deleted because
  the database preserves the order history.
- The admin login is hardcoded for this student project. It is not intended for
  production security.
