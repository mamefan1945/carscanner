package com.microsoft.maui;

import android.util.Log;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PlatformLogger {
    public final String a;
    public final boolean isVerboseLoggable;

    public PlatformLogger(String str) {
        this.a = str;
        this.isVerboseLoggable = Log.isLoggable(str, 2);
    }

    public void v(String str) {
        Log.v(this.a, str);
    }
}
