rem nuget push WebView2\bin\Release\*.nupkg -Source https://api.nuget.org/v3/index.json -SkipDuplicate
gh workflow run publish.yml --repo smourier/WebView2Aot -f publish=true
