package androidx.startup;

import android.content.ContentProvider;
import android.content.ContentValues;
import android.database.Cursor;
import android.net.Uri;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class InitializationProvider extends ContentProvider {
    @Override // android.content.ContentProvider
    public final int delete(Uri uri, String str, String[] strArr) {
        throw new IllegalStateException("Not allowed.");
    }

    @Override // android.content.ContentProvider
    public final String getType(Uri uri) {
        throw new IllegalStateException("Not allowed.");
    }

    @Override // android.content.ContentProvider
    public final Uri insert(Uri uri, ContentValues contentValues) {
        throw new IllegalStateException("Not allowed.");
    }

    /* JADX WARN: Bottom block not found for handler: all -> 0x003a */
    @Override // android.content.ContentProvider
    /*
        Code decompiled incorrectly, please refer to instructions dump.
        To view partially-correct code enable 'Show inconsistent code' option in preferences
    */
    public final boolean onCreate() {
        /*
            r3 = this;
            android.content.Context r0 = r3.getContext()
            if (r0 == 0) goto L41
            android.content.Context r1 = r0.getApplicationContext()
            if (r1 == 0) goto L3f
            androidx.startup.AppInitializer r0 = androidx.startup.AppInitializer.getInstance(r0)
            java.lang.Class r3 = r3.getClass()
            android.content.Context r1 = r0.c
            java.lang.String r2 = "Startup"
            androidx.tracing.Trace.beginSection(r2)     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            android.content.ComponentName r2 = new android.content.ComponentName     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            r2.<init>(r1, r3)     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            android.content.pm.PackageManager r3 = r1.getPackageManager()     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            r1 = 128(0x80, float:1.8E-43)
            android.content.pm.ProviderInfo r3 = r3.getProviderInfo(r2, r1)     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            android.os.Bundle r3 = r3.metaData     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            r0.a(r3)     // Catch: android.content.pm.PackageManager.NameNotFoundException -> L33 java.lang.Throwable -> L3a
            androidx.tracing.Trace.endSection()
            goto L3f
        L33:
            r3 = move-exception
            androidx.startup.StartupException r0 = new androidx.startup.StartupException     // Catch: java.lang.Throwable -> L3a
            r0.<init>(r3)     // Catch: java.lang.Throwable -> L3a
            throw r0     // Catch: java.lang.Throwable -> L3a
        L3a:
            r3 = move-exception
            androidx.tracing.Trace.endSection()
            throw r3
        L3f:
            r3 = 1
            return r3
        L41:
            androidx.startup.StartupException r3 = new androidx.startup.StartupException
            java.lang.String r0 = "Context cannot be null"
            r3.<init>(r0)
            throw r3
        */
        throw new UnsupportedOperationException("Method not decompiled: androidx.startup.InitializationProvider.onCreate():boolean");
    }

    @Override // android.content.ContentProvider
    public final Cursor query(Uri uri, String[] strArr, String str, String[] strArr2, String str2) {
        throw new IllegalStateException("Not allowed.");
    }

    @Override // android.content.ContentProvider
    public final int update(Uri uri, ContentValues contentValues, String str, String[] strArr) {
        throw new IllegalStateException("Not allowed.");
    }
}
