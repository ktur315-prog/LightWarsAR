LIGHT WARS AR — UNITY STARTER
==============================

Bu paket tam oyun deyil; AR prototipinin başlanğıc skriptləridir.

TƏLƏBLƏR
- Unity 2022.3 LTS və ya daha yeni uyğun Unity LTS
- Android Build Support (SDK, NDK, OpenJDK)
- AR Foundation
- Google ARCore XR Plugin
- TextMeshPro (HUD üçün)

UNITY QURAŞDIRMA
1. Yeni 3D (URP və ya Built-in) Unity layihəsi yarat.
2. Package Manager-dən AR Foundation və Google ARCore XR Plugin quraşdır.
3. Project Settings > XR Plug-in Management > Android bölməsində ARCore-u aktiv et.
4. Scene-ə XR Origin (Mobile AR) əlavə et. Unity versiyasından asılı olaraq menyu adı dəyişə bilər.
5. XR Origin-in AR Camera obyektində AR Camera Manager və AR Camera Background olduğuna əmin ol.
6. XR Origin obyektinə ARPlaneManager və ARRaycastManager əlavə et.
7. ARPlaneManager-in Plane Prefab sahəsinə AR Plane prefabı təyin et (Unity AR default plane prefabı istifadə oluna bilər).
8. ARRobotPlacer.cs faylını XR Origin obyektinə əlavə et.
9. Robot GLB-ni Project pəncərəsinə import et. Modeli Scene-ə çək, ölçüsünü yoxla, sonra Prefab kimi Project pəncərəsinə sürüklə.
10. ARRobotPlacer içində Robot Prefab sahəsinə həmin prefabı ver.
11. ARPlaneVisibility istifadə etmək istəyirsənsə, onu ayrıca obyektə əlavə et və Plane Manager sahəsini bağla.
12. HUD üçün Canvas yarat, TMP_Text və Button əlavə et; LaserTagHUD sahələrinə bağla.
13. Build Settings-də Android seç, telefonunda ARCore dəstəyini yoxla və Build et.

QEYDLƏR
- ARCore yalnız dəstəklənən Android cihazlarda işləyir.
- İlk testdə robotu kiçik miqyasla (məsələn, 0.3–0.6) yoxla.
- Modelin materialları GLB-dən tam gəlməzsə, Unity-də materialları ayrıca düzəlt.
- Bu starterdə hələ düşmən AI, multiplayer, real silah animasiyası və atəş VFX-i yoxdur.
- Atəş düyməsi yalnız prototip sursat sayğacını azaldır; növbəti mərhələdə vizual lazer effekti qoşulmalıdır.
