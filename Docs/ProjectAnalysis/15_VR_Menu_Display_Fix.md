> **最新選角VR修正**：[16_CharacterSelect_VR_Fix.md](16_CharacterSelect_VR_Fix.md)。已補處理原本就是World Space的Canvas與選角／結算控制器空綁定；先前「跟隨Camera」的描述已被本次固定場景面板取代。

# Skyward_4：只有城市、看不到開始選單

## 已確認的證據

使用者回報安裝Skyward_4.apk後只有城市。工作目錄Build Settings的第一個啟用Scene為MainMenu；最近Android DataBuildDirtyInfo也以MainMenu為首。Skyward_4.apk內assets/bin/Data/data.unity3d與最近Gradle輸出快取的內容指紋相同，支持它使用該次場景資料。

MainMenu.GameCanvas啟用但Canvas.m_RenderMode=0（Screen Space - Overlay），m_Camera=0。這不是目前專案頭顯中的World Space UI配置。MainMenu本來也包含城市，所以只看到城市不能直接證明跳過MainMenu。尚未讀取眼鏡上的啟動Log，不能把APK內證據說成已確認真機activeScene。

## 本次修改

新增VRMenuCanvas：XR裝置與Camera.main完成初始化後，將非World Space的選單轉成World Space、放在相機前方2世界單位，1920×1080邏輯尺寸、有效寬2.4世界單位，補償父層縮放；跟隨相機。設定worldCamera，加入TrackedDeviceGraphicRaycaster；當前EventSystem採XRUIInputModule，停用其他同場景EventSystem與舊輸入模組。未啟用XR的桌面環境維持原本Canvas。

GameStartMenu、CharacterSelectionManager、ResultUIController及ResultOverlayController在相應UI出現時呼叫Prepare。加入[Startup]與[VRMenuCanvas]紀錄，讓下一次可以分開查「錯Scene」或「正確Scene但UI未顯示」。

## 驗證狀態與下一步

25支自訂C#通過引用專案現有Unity managed assemblies的Roslyn編譯，exit=0；未進Unity Play Mode、未Build新APK、未實測頭顯射線點擊。顯示與點擊仍需測試清單V01～V03確認。

請在Unity重新Build為Skyward_5.apk（名稱可自訂但需明確辨識），安裝新檔後完全退出App再啟動。既有Skyward_4不含這次修改，不能用它驗收。若仍只有城市，附[Startup]/[VRMenuCanvas]紀錄；若看得到但不能按，優先查XR Ray Interactor與UI輸入，不再改Scene啟動順序。
