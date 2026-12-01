package com.google.android.datatransport.runtime.logging;

import android.os.Build;
import android.util.Log;
import defpackage.b2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Logging {
    private Logging() {
    }

    public static String a(String str) {
        if (Build.VERSION.SDK_INT >= 26) {
            return b2.p("TRuntime.", str);
        }
        String strP = b2.p("TRuntime.", str);
        return strP.length() > 23 ? strP.substring(0, 23) : strP;
    }

    public static void d(String str, String str2, Object obj, Object obj2) {
        String strA = a(str);
        if (Log.isLoggable(strA, 3)) {
            Log.d(strA, String.format(str2, obj, obj2));
        }
    }

    public static void e(String str, String str2, Throwable th) {
        String strA = a(str);
        if (Log.isLoggable(strA, 6)) {
            Log.e(strA, str2, th);
        }
    }

    public static void i(String str, String str2, Object obj) {
        String strA = a(str);
        if (Log.isLoggable(strA, 4)) {
            Log.i(strA, String.format(str2, obj));
        }
    }

    public static void w(String str, String str2, Object obj) {
        String strA = a(str);
        if (Log.isLoggable(strA, 5)) {
            Log.w(strA, String.format(str2, obj));
        }
    }

    public static void d(String str, String str2, Object obj) {
        String strA = a(str);
        if (Log.isLoggable(strA, 3)) {
            Log.d(strA, String.format(str2, obj));
        }
    }

    public static void d(String str, String str2) {
        String strA = a(str);
        if (Log.isLoggable(strA, 3)) {
            Log.d(strA, str2);
        }
    }

    public static void d(String str, String str2, Object... objArr) {
        String strA = a(str);
        if (Log.isLoggable(strA, 3)) {
            Log.d(strA, String.format(str2, objArr));
        }
    }
}
