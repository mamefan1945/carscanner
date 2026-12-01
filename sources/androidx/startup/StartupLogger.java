package androidx.startup;

import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class StartupLogger {
    private StartupLogger() {
    }

    public static void e(String str, Throwable th) {
        Log.e("StartupLogger", str, th);
    }

    public static void i(String str) {
        Log.i("StartupLogger", str);
    }

    public static void w(String str) {
        Log.w("StartupLogger", str);
    }
}
