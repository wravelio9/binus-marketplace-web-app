#### **.NET C# IT BOOTCAMP TEST 2026/2027** 

#### **Binus Marketplace Web App** 

Binus Marketplace adalah proyek aplikasi dari IT Division yang bertujuan untuk membangun _platform e-commerce_ menggunakan bahasa C# pada _framework_ .NET 8. Proyek ini dirancang menggunakan arsitektur _Separation of Concerns_ , di mana sistem dipisah menjadi dua proyek utama: **WebClient (Frontend/UI)** dan **Backend API** . 

WebClient hanya bertindak sebagai _consumer_ (pengonsumsi) data. Seluruh proses bisnis, logika aplikasi, dan persistensi/penyimpanan data dikelola secara terpusat di Backend API. 

**Alur Bisnis Inti** Proyek ini mensimulasikan alur bisnis inti sebuah _marketplace_ . Pengguna dapat: 

- Mendaftar ( _Register_ ) dan masuk ( _Login_ ). 

- Menjelajahi katalog produk dan melakukan chating dengan penjual. 

- Menambahkan dan mengelola barang jualan (sebagai penjual). 

- Mengelola profil dan data pribadi. 

Tampilan dan interaksi aplikasi harus mengacu pada _UI Mockup_ yang telah disediakan. Mahasiswa diminta untuk mengimplementasikan rancangan tersebut menggunakan teknologi yang ditentukan, dengan tetap menjaga konsistensi _User Experience_ (UX) dan gaya visual. 

#### **Tujuan Pembelajaran** 

<mark>1.</mark> **<mark>Arsitektur Sistem:</mark>** <mark>Mempraktikkan arsitektur</mark> _<mark>Separation of Concerns</mark>_ <mark>(Pemisahan antara UI dan API).</mark> 

2. **Integrasi API:** Mendesain dan mengonsumsi RESTful API untuk fitur CRUD produk, autentikasi, _<u>get notification</u>_ , dan pengelolaan data profile. 

3. **State Management:** Mengelola _state_ pada sisi WebClient (seperti _auth token_ , _cart state_ , dan _filter/report state_ ). 

4. **Keamanan & Validasi:** Menerapkan validasi input data di sisi klien ( _client-side_ ) maupun server ( _server-side_ ). 

5. **Desain Database:** Merancang dan mengelola relasi data ( _Entity Relationship Diagram_ / ERD) sesuai dengan proses bisnis aplikasi. 

#### **Aturan Teknis** 

- **Platform:** Wajib menggunakan ASP.NET Core C# dengan Framework **.NET 8** . 

- • **Frontend (WebClient):** Gunakan ASP.NET Core Razor Pages, MVC, atau Blazor WebAssembly. **Catatan:** Tidak diperbolehkan menggunakan _framework_ CSS Bootstrap. Frontend dilarang keras memiliki akses langsung ke _database_ ; seluruh data harus didapat melalui HTTP Request ke Backend API. 

- **Backend API:** Gunakan ASP.NET Core API dengan .NET 8(berbasis _Controller_ atau _Minimal API_ ). Gunakan **Entity Framework (EF) Core** sebagai ORM. 

- **Standar API:** Gunakan format komunikasi JSON dan terapkan _endpoint versioning_ (misalnya: /api/v1/products). 

- **Media & Gambar:** Pengunggahan gambar produk dapat disimpan langsung di _database_ (mengubahnya menjadi _Base64 string_ / _Byte Array_ ), atau diunggah sebagai file fisik ( _local folder_ / _storage_ ). 

- **Error Handling:** Tampilkan penanganan _error_ yang informatif kepada pengguna menggunakan UI _Popup Message_ (misal: _Toast_ / _Alert_ ) atau _Label Message_ . 

- **I18N/Format:** Gunakan format lokal Indonesia untuk tampilan mata uang Rupiah (IDR) di seluruh UI. 

#### **Kriteria Penerimaan (Acceptance Criteria)** 

- Seluruh halaman tersedia dan fungsional sesuai dengan desain _UI Mockup_ . 

- WebClient 100% bergantung pada API (tidak ada koneksi langsung ke _database_ dari WebClient). 

- Autentikasi dan otorisasi berjalan dengan baik ( _endpoint_ dan halaman yang memerlukan _role_ khusus harus terlindungi dari akses ilegal). 

#### **<mark>Instruksi Pengumpulan Proyek</mark>** 

Mahasiswa WAJIB mengumpulkan file proyek secara lengkap yang mencakup empat komponen di bawah ini (termasuk folder aset gambar, file appsettings.json, file .sln, dan .csproj): 

1. Folder Frontend (UI/WebClient) 

2. Folder Backend (API) 

3. Query SQL (Script Database) - Sertakan _script_ .sql yang berisi _Query Create Table_ (DDL) dan _Query Insert Data_ (DML/Seeding) agar aplikasi bisa langsung diuji coba. 

4. Dokumen ERD - Desain struktur _database_ yang baik dan logis sesuai dengan kebutuhan fitur aplikasi. 

**<mark>Peringatan Penting: Segala bentuk kecurangan, plagiarisme, atau pelanggaran aturan teknis (seperti melakukan akses</mark>** **_<mark>database</mark>_** **<mark>langsung dari WebClient) akan mengakibatkan diskualif</mark> i** **<mark>kasi dan tidak mendapatkan nilai.</mark>** 

#### 1. Login Page 



<!-- Start of picture text -->
BM Binus Marketplace<br>Login to BM<br>Username<br>Enter username<br>Password<br>Enter password<br>Login<br>or<br>Register New Account<br><!-- End of picture text -->

Halaman Login pada Binus Marketplace berfungsi sebagai gerbang utama untuk proses autentikasi dan otorisasi pengguna sebelum dapat mengakses fitur-fitur di dalam aplikasi. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) Feedback Login Gagal: Jika username atau password yang dimasukkan tidak valid, sistem harus menampilkan popup message (sesuai aturan standar error handling) dengan pesan: "Username atau password salah". 

- b) Validasi Wajib Isi (Required): Kolom Username dan Password tidak boleh kosong. Jika tombol "Login" ditekan saat kolom masih kosong, sistem harus menampilkan pesan error secara inline (misalnya berupa teks berwarna merah tepat di bawah kolom input yang bersangkutan), dan tidak menggunakan popup alert. 

- c) Sanitasi Input: Spasi ekstra di awal dan di akhir pada teks Username harus dihapus secara otomatis (trim) di sisi klien sebelum data dikirimkan ke backend API. 

- d) Keamanan Visual : Karakter yang diketik pada kolom Password wajib disamarkan (masked) menjadi titik atau asterisk (•) dengan menggunakan tipe input HTML standar untuk password. 

- e) Navigasi Halaman : Tombol "Register New Account" berfungsi murni sebagai navigasi untuk mengarahkan (redirect) pengguna ke halaman Pendaftaran. Mengeklik tombol ini tidak boleh memicu proses validasi error pada form Login. 

- f) Feedback Login Sukses : Jika proses autentikasi berhasil divalidasi oleh API, sistem harus langsung mengarahkan (redirect) pengguna masuk ke Halaman Utama (Katalog Produk / Dashboard). 

- g) Pencegahan Bruteforce (Opsional): Jika pengguna mengalami gagal login berturutturut pada akun yang sama (misal: 5 kali percobaan), API akan menolak akses dengan status HTTP 429 Too Many Requests. UI harus mendeteksi status ini dan memunculkan pesan perigean: "Terlalu banyak percobaan, coba lagi nanti". 

#### 2. Register Page 

# BM Binus Marketplace 



<!-- Start of picture text -->
Register Account<br>Username<br>First Name Last Name<br>Password<br>Re-type Password<br>Birth of Date (BOD) Gender<br>mm/dd/yyyy 国 Male<br>Phone Number<br>Address<br>Register<br>Back to Login<br><!-- End of picture text -->

Halaman "Register Account" ini berfungsi untuk mengumpulkan data pengguna baru yang ingin bergabung ke platform Binus Marketplace. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) Pemilih Tanggal & Dropdown: Kolom Birth of Date (BOD) menggunakan komponen pemilih tanggal (Date Picker) dengan format standar mm/dd/yyyy. 

- b) Wajib Isi (Required): Seluruh kolom dalam formulir ini wajib diisi. Pengguna tidak boleh melanjutkan proses jika ada yang kosong. 

- c) Pencocokan Kata Sandi: Teks pada kolom Password dan Re-type Password harus sama persis. Jika berbeda, sistem harus menolak dan memunculkan error seperti "Kata sandi tidak cocok". 

- d) Format Telepon: Kolom Phone Number hanya boleh menerima input angka murni. 

- e) Pesan Error Inline: Pesan error (seperti kolom kosong atau password tidak cocok) dimunculkan secara langsung di bawah masing-masing kolom, bukan menggunakan popup alert. 

- f) Keamanan Visual: Input pada Password dan Re-type Password wajib disamarkan menjadi titik atau asterisk (•). 

- g) Feedback Pendaftaran: Jika sukses, munculkan pesan berhasil dan menggunakan popup UI ("Registrasi berhasil!"). 

- h) Username Sudah Terdaftar: Jika username yang dimasukkan sudah ada di database, Backend API akan merespons dengan error (umumnya HTTP 400 atau 409). UI harus membaca pesan error tersebut dan menampilkannya di layar: "Username telah digunakan, silakan pilih yang lain". 

- i) Tanggal Lahir Tidak Valid: Jika pengguna mengisi tanggal dari masa depan atau masih terlalu muda (misalnya belum 13 tahun), sistem di sisi klien dan API harus memblokir pendaftaran tersebut dengan pesan peringatan. 

#### 3. Home Page 

## BM Binus Marketplace 

#### My Listings 



<!-- Start of picture text -->
+ Create Listing<br><!-- End of picture text -->



<!-- Start of picture text -->
Search in My Listings...<br><!-- End of picture text -->



<!-- Start of picture text -->
Raket Padel Hirostar Raket Padel Metalbone<br>Alien Pro CTRL 3.4 2025<br>IDR 2.500.000 IDR 3.500.000<br><!-- End of picture text -->



<!-- Start of picture text -->
«Prev Next »<br><!-- End of picture text -->

#### Marketplace 



<!-- Start of picture text -->
Search items in Marketplace..<br><!-- End of picture text -->



<!-- Start of picture text -->
Crocs Classic Clog iPhone 15 1TB Yamaha R6 2012<br>IDR 300.000 IDR 18.000.000 IDR 100.000.000<br>« Prev 2 ε 4 Next»<br><!-- End of picture text -->

Sepatu tennis Lotto IDR 1.500.000 

Halaman utama (Dashboard/Katalog) ini berfungsi sebagai pusat kontrol untuk mengelola barang jualan pribadi sekaligus menjelajahi produk dari pengguna lain. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) Format Mata Uang : Angka mentah yang diterima dari backend wajib dikonversi ke format tampilan mata uang lokal (IDR) di sisi client. 

- b) Validasi Pencarian : Input pada bilah pencarian tidak memiliki aturan wajib isi (required). Jika kosong dan pengguna menekan Enter (atau saat sistem memuat ulang), aplikasi akan menampilkan seluruh data tanpa filter dengan batas maksimum 30 data teratas. 

- c) Paginasi Dinamis: Berpindah halaman via tombol paginasi (1, 2, 3, Next) hanya akan memuat ulang grid produk di seksi tersebut tanpa melakukan refresh keseluruhan halaman web (Single Page Application behavior). 

- d) Teks Terlalu Panjang: Jika judul produk melebihi batas lebar kartu, teks harus dipotong secara visual menggunakan elipsis (misal: "Raket Padel Metalbone CTRL..."). 

- e) Gambar Gagal Dimuat: Jika URL gambar dari API rusak atau gagal ditarik, UI harus secara otomatis menampilkan fallback image (gambar placeholder default abu-abu) agar tata letak kartu tidak hancur. 

- f) Notifikasi Lonceng : Saat pengguna mengeklik ikon lonceng, sistem akan menampilkan jendela dropdown berisi daftar pemberitahuan pesan masuk dari calon pembeli terkait produk yang dijual. Setiap item notifikasi di dalamnya wajib menampilkan informasi yang mencakup nama calon pembeli, cuplikan pesan singkat (message preview), serta keterangan waktu pengiriman pesan yang diformat menjadi waktu relatif (relative timestamp), seperti "2 mins ago", "2 hour ago", atau "2 day ago". 



<!-- Start of picture text -->
Notifications<br>Alex B 2 mins ago<br>Can the price be negotiated to 2000k? I want to buy the racket.<br>Jane S 1 hour ago<br>Halo, apakah barang ini masih ada? Saya butuh secepatnya. Tolong kabari ya, terima kasih banyak!<br><!-- End of picture text -->

4. Profile & Logout 

BM Binus Marketplace 



<!-- Start of picture text -->
Edit Profile<br>My Listings + Logout<br><!-- End of picture text -->

Berikut spesifikasi teknis untuk mengimplementasikan antarmuka tersebut: 

- a) Visual Hover : Saat kursor mouse diarahkan (hover) ke teks "Edit Profile" atau "Logout", area latar belakang teks tersebut harus berubah warna (misalnya abu-abu sangat muda) untuk menandakan bahwa elemen tersebut dapat diklik. 

- b) Logout : Sistem menghapus Auth Token pengguna dari penyimpanan peramban (browser storage) dan langsung melempar (redirect) pengguna kembali ke Halaman Login. 

#### 5. Create New Listing 



<!-- Start of picture text -->
BM Binus Marketplace<br>Cancel<br>Create New Listing<br>Upload Photos (Min 1, Max 10)<br>Choose FilesNo file chosen<br>Format: JPG, PNG<br>Item Name<br>e.g. Mechanical Keyboard<br>Price (IDR)<br>0.00<br>Description<br>Describe the item's condition, features, etc.<br>Submit Listing<br><!-- End of picture text -->

Halaman "Create New Listing" berfungsi sebagai antarmuka bagi pengguna untuk menambahkan produk baru yang ingin mereka jual ke dalam sistem marketplace. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) Validasi Berkas Gambar: UI harus memvalidasi jumlah file yang dipilih agar minimal 1 dan maksimal 10. Format berkas dibatasi secara ketat hanya untuk .jpg, .jpeg, dan .png. 

- b) Wajib Isi (Required): Seluruh kolom (Nama, Harga, Deskripsi, dan Foto) wajib diisi. Sistem harus menolak pengiriman jika ada yang kosong. 

- c) Validasi Harga: Kolom Price (IDR) wajib berupa angka murni dan nilainya harus lebih besar dari 0 (tidak boleh negatif atau nol). 

- d) Pesan Error Inline : Jika pengguna melakukan kesalahan input, pesan peringatan harus muncul tepat di bawah kolom yang bermasalah secara inline (bukan popup alert). 

- e) Time-out Koneksi: Mengunggah banyak gambar berpotensi memakan waktu. Jika di tengah proses submit koneksi terputus (Request Timeout), UI harus menangkap error 503/504 dan menginformasikan pengguna: "Koneksi terputus saat mengunggah, silakan coba lagi". 

#### 6. Detail Product sebagai pembeli 



<!-- Start of picture text -->
BM Binus Marketplace<br><!-- End of picture text -->



<!-- Start of picture text -->
Back to Marketplace<br><!-- End of picture text -->



<!-- Start of picture text -->
Crocs Classic Clog<br>IDR 300.000<br><!-- End of picture text -->

Set sail with this stunning One Piece "Thousand Sunny" edition of the Crocs Classic Clog, a must-have piece for true fans and collectors. This pair is in absolutely pristine condition and has never been wom. It was purchased strictly as a collector's item and kept purely for display purposes on a sheif. Featuring intricate Thousand Sunny ship elements—including the iconic lion figurehead, Jolly Roger sais, and wood-plank deck styling-this is a flawless piece of memorabilia perfect for anyone looking to showcase their love for the series rather than just everyday footwear. 



<!-- Start of picture text -->
John Doe<br>Active 2 hours ago<br>Comments<br>Ask a question about this item..<br>Steven: Is this still available?<br>John Doe (Seller): Yes. it is Let me know if you want to COD at campus.<br><!-- End of picture text -->

Halaman Detail Produk ini berfungsi sebagai antarmuka utama bagi pembeli untuk melihat spesifikasi barang, profil penjual, dan berinteraksi melalui kolom komentar. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) Galeri Media: Terdiri dari satu penampil gambar utama berukuran besar, dan deretan gambar kecil (thumbnails) di bawahnya. 

- b) Interaksi Galeri Gambar: Saat pengguna mengeklik salah satu thumbnail di bagian bawah, gambar utama di atasnya harus langsung berganti menampilkan gambar yang dipilih tanpa perlu memuat ulang (refresh) halaman. 

- c) Seller Info : Kotak profil yang menampilkan avatar, nama penjual, dan keterangan waktu terakhir aktif login. 

- d) Validasi Teks Komentar: Kolom input komentar wajib isi. Sistem harus mencegah pengiriman (submit) jika input kosong atau hanya berisi spasi (whitespace). 

- e) Batas Karakter: Batasi panjang maksimal satu komentar (500 karakter) agar UI tidak berantakan oleh satu komentar yang terlalu panjang. 

- f) Pesan Error: Jika komentar kosong dan pengguna memaksa menekan "Post", munculkan peringatan inline berwarna merah seperti: "Komentar tidak boleh kosong". 

- g) Sistem Notifikasi (Trigger): pengiriman komentar yang berhasil tidak hanya menyimpan teks, tetapi sistem (di sisi Backend API) juga harus menambahkan data untuk notifikasi yang ditujukan kepada penjual. 

#### 7. Detail Product sebagai Penjual 

### BM Binus Marketplace 



<!-- Start of picture text -->
- Back to My Listings<br><!-- End of picture text -->

Mark as Sold Delete Product 



<!-- Start of picture text -->
Edit Product<br>HIROSTAR<br><!-- End of picture text -->

###### Raket Padel Hirostar Alien Pro 

##### IDR 2.500.000 

Raket padel Hirostar Alien Pro (Tolito Aguirre Signature) dirancang khusus untuk pemain agresif yang ingin mendominasi area net. Profil raket ini menawarkan keseimbangan yang solid, memberikan transisi sempurna bagi pemain yang ingin beralih dari raket hybrid yang lebih ringan ke opsi high-power tanpa mengorbankan stabilitas pukulan. 

###### Spesifikasi & Kondisi Barang: 

- Tipe Permainan: Power & Attack (Cocok untuk volleyball agresif dan smash keras). 

- Fitur Khusus: Dilengkapi teknologi Anti-Vibration Core (terlihat pada penampang face raket) untuk meredam getaran maksimal saat benturan berintensitas tinggi. 

- Kondisi: Bekas pakai (pre-loved), material face dan frame masih sangat solid dan terawat sesuai tampilan pada foto asli. 

- Kelengkapan: Dilengkapi grip hitam bawaan yang masih tebal dan nyaman. • Harga: IDR 2.500.000. Silakan manfaatkan kolom komentar di bawah untuk berdiskusi atau melakukan penawaran harga. 

Comments 

Reply to a comment... 

Reply 

Alex B: Apakah harganya bisa di nego menjadi 2.200.000 ? 

Halaman Detail Produk ini merupakan tampilan khusus bagi penjual ( _seller_ ) untuk meninjau dan mengelola barang yang sedang mereka tawarkan. Secara struktural, antarmuka ini identik dengan tampilan dari sisi pembeli, namun dengan penyesuaian hak akses manajemen. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) **Elemen Dihilangkan:** Kartu informasi penjual ( _Seller Info_ ) ditiadakan karena pengguna sedang melihat daftar barang miliknya sendiri. 

- b) **Navigasi Edit:** Mengeklik tombol "Edit Product" langsung memindahkan ( _routing_ ) pengguna ke halaman _form_ edit dengan menyertakan ID produk terkait. 

- c) **Tombol Delete:** digunakan untuk mendelete data produk 

- d) **Tombol Mask as Sold :** akan mengupdate data produk di database sebagai “sold”, maka pada section My Listing di home page sebagai penjual akan menambahkan info “SOLD”, dan menghapus data dari marketplace  untuk pembeli (pembeli tidak akan menemukan data produk yang sudah di mark sebagai sold) 

#### 8. Edit Product 



<!-- Start of picture text -->
BM Binus Marketplace<br>← Back to My Listings<br>Edit Product Information<br>Manage Photos (Max 10)<br>d<br>Photo<br>Click the X to delete a photo, or click "+ Add Photo" to upload more.<br>Item Name<br>Raket Padel Hirostar Alien Pro<br>Price (IDR)<br>2500000<br>Description<br>Raket padel Hirostar Alien Pro (Tolito Aguirre Signature) dirancang khusus untuk pemain agresif yang ingin<br>mendominasi area net. Profil raket ini menawarkan keseimbangan yang solid, memberikan transisi sempurna bagi<br>pemain yang ingin beralih dari raket hybrid yang lebih ringan ke opsi high-power tanpa mengorbankan stabilitas<br>pukulan.<br>Spesifikasi & Kondisi Barang:<br>- Tipe Permainan: Power & Attack (Cocok untuk volleyball agresif dan smash keras).<br>- Fitur Khusus: Dilengkapi teknologi Anti-Vibration Core untuk meredam getaran maksimal.<br>- Kondisi: Bekas pakai (pre-loved), material face dan frame masih sangat solid.<br>- Kelengkapan: Dilengkapi grip hitam bawaan yang masih tebal dan nyaman.<br>Save Changes Cancel<br><!-- End of picture text -->

Halaman "Edit Product Information" memungkinkan penjual untuk memodifikasi rincian data dan media dari barang yang sudah mereka unggah sebelumnya. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) **Manajemen Media (Manage Photos):** Area galeri yang menampilkan _thumbnail_ gambar produk saat ini. Setiap gambar memiliki tombol silang merah ("X") untuk menghapus. Terdapat tombol "+ Add Photo" bergaris putus-putus untuk mengunggah gambar baru. 

- **b) Validasi Gambar:** Jumlah foto yang dilampirkan minimal 1 dan maksimal 10. Sistem harus menolak _submit_ jika seluruh foto dihapus hingga kosong. 

- c) **Validasi Harga:** Input pada _Price (IDR)_ wajib berupa angka murni tanpa pemisah ribuan (tidak boleh mengandung titik atau koma). 

- d) **Batas Karakter:** Kolom _Description_ dibatasi maksimal 2000 karakter. 

- e) **Wajib Isi:** Seluruh kolom teks (Nama, Harga, Deskripsi) bersifat _required_ dan tidak boleh dikosongkan. 

- f) **Feedback Simpan (Save Changes):** Setelah tombol ditekan dan API mengembalikan status sukses, tampilkan notifikasi menggunakan **Custom UI Popup** (seperti _modal dialog_ atau _toast message_ bawaan aplikasi), tidak menggunakan _native browser alert_ (window.alert). 

#### 9. Edit Profile & Change Password 



<!-- Start of picture text -->
BM Binus Marketplace<br>- Back to Home<br>Edit Profile<br>Change Photo<br>Format: JPG, PNG. Max size: 2MB.<br>Personal Information<br>Username * Cannot be changed<br>steven_alokie25<br>First Name Last Name<br>Steven<br>Phone Number<br>081234567890<br>Address<br>JI. Daan mogot Blok G No. 77<br>Save Profile Changes<br>Reset Password<br>Current Password<br>Enter your current password<br>New Password<br>Enter new password<br>Confirm New Password<br>Re-type new password<br>Update Password<br><!-- End of picture text -->

Halaman **Management Profile** berfungsi sebagai pusat kontrol personal bagi pengguna untuk mengelola identitas dan menjaga keamanan akun di Binus Marketplace. Melalui 

antarmuka ini, pengguna dapat memperbarui informasi kontak utama, menyesuaikan foto profil, serta melakukan pergantian kata sandi secara mandiri untuk memastikan data tetap akurat dan akun selalu terlindungi. Berikut adalah spesifikasi teknis (requirements) yang harus diimplementasikan pada halaman ini: 

- a) **Validasi Profil:** _First Name_ , _Phone Number_ , dan _Address_ wajib diisi ( _required_ ). _Phone Number_ wajib berupa angka murni. Jika foto diunggah, UI harus mencegat berkas jika ukurannya melebihi 2MB atau bukan berformat JPG/PNG. 

- b) **Validasi Sandi:** Saat memperbarui sandi, ketiga kolom wajib diisi. Input New Password dan Confirm New Password harus identik. Jika tidak, munculkan _error inline_ : "Sandi baru tidak cocok". 

- c) **Isolasi Aksi:** Formulir Profil dan Sandi harus diperlakukan terpisah. Mengeklik "Save Profile Changes" tidak boleh memvalidasi kolom sandi yang kosong, dan sebaliknya. 

- d) **Feedback Simpan (Save Changes):** Setelah tombol ditekan dan API mengembalikan status sukses, tampilkan notifikasi menggunakan **Custom UI Popup** (seperti _modal dialog_ atau _toast message_ bawaan aplikasi), tidak menggunakan _native browser alert_ (window.alert). 

_---GOOD LUCK---_ 

