Hien tai server sql thuc hanh nhom co ve bi loi 
(Cannot connect to current database in its current state)

Cac buoc setup local server:
1. Double click file database.sql trong folder MainTab
2. Chay script trong sql server mangagement studio
3. Vao visual studio, View->Server Explorer
3a. Neu da tao mot connection string truoc day, chuot phai va modify connection do
3b. Tao connection moi bang add connection
3.5. Nhap vao thong tin server cua minh va chon database StudyMateDB
4. Sau khi tao, chon vao connection, trong cua so properties, sao chep connection string
5. Vao MainTab/Data/Database.cs, duoi phan class Database, thay chuoi bang connection string
(Xoa phan trong dau "" va paste chuoi moi vao)
6. Build va chay
