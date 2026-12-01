package com.microsoft.maui;

import android.os.Handler;
import android.os.Looper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class PlatformDispatcher extends Handler {
    public static PlatformDispatcher create() {
        Looper looperMyLooper = Looper.myLooper();
        if (looperMyLooper == null || looperMyLooper != Looper.getMainLooper()) {
            return null;
        }
        return new PlatformDispatcher(looperMyLooper);
    }

    public boolean isDispatchRequired() {
        return Looper.myLooper() != getLooper();
    }
}
