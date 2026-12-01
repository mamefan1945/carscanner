package net.dot.android;

import android.content.Context;
import crc6488302ad6e9e4df1a.MauiApplication;
import crc6499ccedf271453986.MainApplication;
import mono.android.Runtime;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ApplicationRegistration {
    public static Context Context;

    public static void registerApplications() {
        Runtime.register("Microsoft.Maui.MauiApplication, Microsoft.Maui, Version=10.0.0.0, Culture=neutral, PublicKeyToken=null", MauiApplication.class, MauiApplication.__md_methods);
        Runtime.register("CarScannerMaui.Droid.MainApplication, CarScannerMaui.Droid, Version=2.2.53.0, Culture=neutral, PublicKeyToken=null", MainApplication.class, MainApplication.__md_methods);
    }
}
