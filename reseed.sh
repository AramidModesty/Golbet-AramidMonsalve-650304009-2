# First, make yourself sure the app is not running
#  then make yourself sure you drop either the table
#  or the database that you want to reseed.
# You should be able to find the database in your dbms.
# Remember that reseeding is deleting the user data like bets and stuff.

# Then run this:
dotnet ef migrations add InitialDomain -p GolBet.Repositories -s GolBet.Web
dotnet ef migrations add IdentitySchema -p GolBet.Repositories -s GolBet.Web
dotnet ef database update -p GolBet.Repositories -s GolBet.Web
#Then delete your cookies from the page of betting in case you were inside a sesion before,
# as it makes the webpage break a bit.
# And execute your app.

# Why not to put a reseeder in the project?
# Because to my believe, that's part of the admin work part.
# I'll get it working but not this time.