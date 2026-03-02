plugins {
    id ("com.android.library")
    //id ("org.jetbrains.kotlin.android")
    //id ("org.jetbrains.kotlin.plugin.compose")
}

android {
    namespace = "isl.mapbox.thinbindings.android"
    compileSdk {
        version = release(36) {
            minorApiLevel = 1
        }
    }

    defaultConfig {
        minSdk = 29
        //targetSdk = 36
        //versionCode = 1
        //versionName = "1.0"

        testInstrumentationRunner = "androidx.test.runner.AndroidJUnitRunner"
        //consumerProguardFiles "consumer-rules.pro"
    }

    buildTypes {
        release {
            isMinifyEnabled = false
            proguardFiles(
                getDefaultProguardFile("proguard-android-optimize.txt"),
                "proguard-rules.pro"
            )
            buildConfigField("String", "VERSION", "\"0.72.0\"")
        }
        debug {
            buildConfigField("String", "VERSION", "\"0.72.0\"")
        }
    }
    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_11
        targetCompatibility = JavaVersion.VERSION_11
    }
    /*
    kotlinOptions {
        jvmTarget = "11"
    }
     */

    buildFeatures {
        buildConfig = true
    }

    dependencies {

        implementation ("androidx.core:core-ktx:1.17.0")
        implementation ("androidx.appcompat:appcompat:1.7.1")
        implementation ("com.google.android.material:material:1.13.0")
        testImplementation ("junit:junit:4.13.2")
        androidTestImplementation ("androidx.test.ext:junit:1.3.0")
        androidTestImplementation ("androidx.test.espresso:espresso-core:3.7.0")

        implementation ("com.mapbox.mapboxsdk:mapbox-sdk-turf:7.7.0")
        //implementation ("com.mapbox.mapboxsdk:mapbox-sdk-geojson:7.7.0")

        implementation("com.mapbox.maps:android-ndk27:11.18.2")
    }
}
apply ("https://raw.githubusercontent.com/xamarin/XamarinComponents/main/Util/AndroidGradleDependencyInfo.gradle")
java {
    toolchain {
        languageVersion = JavaLanguageVersion.of(21)
    }
}
// Manually run the gradle task 'listXamarinDependencies' or 'copyXamarinDependencies', this will copy all dependent aars to 'ISL.Mapbox.ThinBindings.Android\MapRendererKotlin\xamarin'
// Running gradle task 'app:androidDependencies' also provides a similar list but with a bit more info about the namespaces making it easier to identify the Mapbox aars.